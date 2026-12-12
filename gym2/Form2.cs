using System;
using System.Windows.Forms;

namespace gym2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // 1) تعبئة القوائم من بيانات الجيم
            for (int i = 0; i < Gym.PlanNames.Length; i++)
                cmbPlan.Items.Add(Gym.PlanNames[i] + " - " + Gym.PlanPrices[i] + " EGP");

            for (int i = 0; i < Gym.Goals.Length; i++)
                cmbGoal.Items.Add(Gym.Goals[i]);

            for (int i = 0; i < Gym.Coaches.Length; i++)
                cmbCoach.Items.Add(Gym.Coaches[i]);

            // 2) قيمة مبدئية لكل قائمة
            cmbPlan.SelectedIndex = 0;
            cmbGoal.SelectedIndex = 0;
            cmbCoach.SelectedIndex = 0;
            cmbCoach.Enabled = false;      // مقفولة لحد ما يعلّم على الكوتش

            // 3) ربط الأحداث بالدوال (بنربطها بإيدينا هنا)
            cmbPlan.SelectedIndexChanged += CmbPlan_SelectedIndexChanged;
            chkCoach.CheckedChanged += ChkCoach_CheckedChanged;
            btnRegister.Click += BtnRegister_Click;
            btnCancel.Click += BtnCancel_Click;

            UpdatePrice();                 // نعرض السعر المبدئي
        }

        // بتحسب السعر الكلي وتعرضه
        private void UpdatePrice()
        {
            int plan = cmbPlan.SelectedIndex;
            double total = Gym.PlanPrices[plan];

            if (chkCoach.Checked)
                total += Gym.CoachFeePerMonth * Gym.PlanMonths[plan];

            lblPrice.Text = "Total: " + total + " EGP";
        }

        private void CmbPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void ChkCoach_CheckedChanged(object sender, EventArgs e)
        {
            cmbCoach.Enabled = chkCoach.Checked;
            UpdatePrice();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            Gym.NextId++;
            Gym.Save();     // السطر الجديد
            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                return;
            }
            if (phone.Length != 11 || !IsDigitsOnly(phone))
            {
                MessageBox.Show("Phone must be 11 digits.");
                return;
            }

            // لو مختارش كوتش نخزن -1
            int coachIndex = -1;
            if (chkCoach.Checked)
                coachIndex = cmbCoach.SelectedIndex;

            Member m = new Member(Gym.NextId, name, phone,
                                  cmbPlan.SelectedIndex, cmbGoal.SelectedIndex,
                                  chkCoach.Checked, coachIndex);
            Gym.Members.AddLast(m);
            Gym.NextId++;

            MessageBox.Show(
                "Welcome " + name + "!\r\n" +
                "Your code: " + m.Code() + "\r\n" +
                "Keep it, you will use it to login.\r\n\r\n" +
                "Your workout plan (" + Gym.Goals[m.GoalIndex] + "):\r\n" +
                Gym.WorkoutPlans[m.GoalIndex],
                "Registration successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // هل النص كله أرقام؟
        private bool IsDigitsOnly(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                    return false;

            }
            return true;
        }
        // الـ Designer رابطها بالشاشة، فلازم تفضل موجودة
        private void Form2_Load(object sender, EventArgs e)
        {
        }
    }
}