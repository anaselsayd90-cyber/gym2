using System;
using System.Windows.Forms;

namespace gym2
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();

            SetupGrid();      // نجهّز أعمدة الجدول

            // قائمة الباقات اللي هنجدد بيها
            for (int i = 0; i < Gym.PlanNames.Length; i++)
                cmbRenewPlan.Items.Add(Gym.PlanNames[i] + " - " + Gym.PlanPrices[i] + " EGP");
            cmbRenewPlan.SelectedIndex = 0;

            ShowAll();        // نعرض كل الأعضاء

            btnSearch.Click += BtnSearch_Click;
            btnShowAll.Click += BtnShowAll_Click;
            btnSort.Click += BtnSort_Click;
            btnDelete.Click += BtnDelete_Click;
            btnUndo.Click += BtnUndo_Click;
            btnRenew.Click += BtnRenew_Click;
            btnProcess.Click += BtnProcess_Click;
            btnClose.Click += BtnClose_Click;
        }

        // بتجهّز شكل وأعمدة الجدول
        private void SetupGrid()
        {
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.ReadOnly = true;
            dgvMembers.MultiSelect = false;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvMembers.Columns.Add("colCode", "Code");
            dgvMembers.Columns.Add("colName", "Name");
            dgvMembers.Columns.Add("colPhone", "Phone");
            dgvMembers.Columns.Add("colPlan", "Plan");
            dgvMembers.Columns.Add("colCoach", "Coach");
            dgvMembers.Columns.Add("colGoal", "Goal");
            dgvMembers.Columns.Add("colEnd", "Ends");
            dgvMembers.Columns.Add("colDays", "Days left");
        }

        // بتلف على الـ Linked List وتعرض كل الأعضاء - O(n)
        private void ShowAll()
        {
            dgvMembers.Rows.Clear();

            Node cur = Gym.Members.Head;
            while (cur != null)
            {
                AddRow(cur.Data);
                cur = cur.Next;
            }

            lblCount.Text = "Members: " + Gym.Members.Count;
            UpdateQueueLabel();
        }

        // بتحدّث عدد الطلبات المنتظرة في طابور التجديد
        private void UpdateQueueLabel()
        {
            lblQueue.Text = "Renewal queue: " + Gym.Renewals.Count;
        }

        // بتضيف عضو واحد كصف في الجدول
        private void AddRow(Member m)
        {
            string coach = "-";
            if (m.HasCoach)
                coach = Gym.Coaches[m.CoachIndex];

            dgvMembers.Rows.Add(
                m.Code(),
                m.Name,
                m.Phone,
                Gym.PlanNames[m.PlanIndex],
                coach,
                Gym.Goals[m.GoalIndex],
                m.EndDate().ToString("yyyy-MM-dd"),
                m.DaysLeft());
        }

        // البحث بالاسم أو الكود أو التليفون - O(n)
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim().ToLower();

            if (text == "")
            {
                ShowAll();
                return;
            }

            dgvMembers.Rows.Clear();
            int found = 0;

            Node cur = Gym.Members.Head;
            while (cur != null)
            {
                Member m = cur.Data;

                if (m.Name.ToLower().Contains(text) ||
                    m.Code().ToLower().Contains(text) ||
                    m.Phone.Contains(text))
                {
                    AddRow(m);
                    found++;
                }
                cur = cur.Next;
            }

            lblCount.Text = "Found: " + found;
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            ShowAll();
        }

        // ترتيب الأعضاء بالاسم
        private void BtnSort_Click(object sender, EventArgs e)
        {
            Gym.Members.SortByName();
            Gym.Save();          // نحفظ الترتيب الجديد
            txtSearch.Clear();
            ShowAll();
        }

        // حذف العضو المختار في الجدول
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member first.");
                return;
            }

            string code = dgvMembers.SelectedRows[0].Cells[0].Value.ToString();
            string name = dgvMembers.SelectedRows[0].Cells[1].Value.ToString();

            DialogResult answer = MessageBox.Show(
                "Delete " + name + " (" + code + ")?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            // نلاقي العضو بالكود، وبعدين نحذفه من الـ Linked List بالـ Id
            Node n = Gym.Members.FindByCode(code);
            if (n != null)
            {
                Member deleted = n.Data;
                Gym.Members.Delete(deleted.Id);
                Gym.DeletedStack.Push(deleted);   // نحط العضو المحذوف في الـ Stack
                Gym.Save();                       // نحفظ التغيير في الملف
            }

            txtSearch.Clear();
            ShowAll();
        }

        // تراجع عن آخر حذف: بنطلّع آخر عضو من الـ Stack ونرجّعه
        private void BtnUndo_Click(object sender, EventArgs e)
        {
            if (Gym.DeletedStack.IsEmpty())
            {
                MessageBox.Show("Nothing to undo.");
                return;
            }

            Member m = Gym.DeletedStack.Pop();
            Gym.Members.AddLast(m);
            Gym.Save();

            txtSearch.Clear();
            ShowAll();

            MessageBox.Show(m.Name + " (" + m.Code() + ") has been restored.");
        }

        // طلب تجديد: بنحط العضو المختار في آخر طابور التجديد
        private void BtnRenew_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member first.");
                return;
            }

            string code = dgvMembers.SelectedRows[0].Cells[0].Value.ToString();
            Node n = Gym.Members.FindByCode(code);
            if (n == null) return;

            Member m = n.Data;

            if (Gym.Renewals.Contains(m.Id))
            {
                MessageBox.Show(m.Name + " already has a pending renewal request.");
                return;
            }

            Gym.Renewals.Enqueue(new RenewalRequest(m, cmbRenewPlan.SelectedIndex));
            UpdateQueueLabel();

            MessageBox.Show(m.Name + " was added to the renewal queue.\r\n" +
                            "Position in queue: " + Gym.Renewals.Count);
        }

        // تنفيذ أول طلب في الطابور (FIFO)
        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (Gym.Renewals.IsEmpty())
            {
                MessageBox.Show("No renewal requests in the queue.");
                return;
            }

            RenewalRequest r = Gym.Renewals.Dequeue();

            // ممكن العضو يكون اتحذف وهو في الطابور
            if (Gym.Members.Find(r.Member.Id) == null)
            {
                MessageBox.Show("This member no longer exists. Request skipped.");
                UpdateQueueLabel();
                return;
            }

            r.Member.Renew(r.NewPlanIndex);
            Gym.Save();
            ShowAll();

            MessageBox.Show("Renewed: " + r.Member.Name + " (" + r.Member.Code() + ")\r\n" +
                            "Plan: " + Gym.PlanNames[r.Member.PlanIndex] + "\r\n" +
                            "New end date: " + r.Member.EndDate().ToString("yyyy-MM-dd"));
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ---- دوال فاضية الـ Designer رابطها بالعناصر، فلازم تفضل موجودة ----
        private void Form4_Load(object sender, EventArgs e)
        {
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}