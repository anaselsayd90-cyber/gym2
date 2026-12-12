using System;
using System.Windows.Forms;

namespace gym2
{
    public partial class Form5 : Form
    {
        private Member current;      // العضو اللي دخل

        internal Form5(Member m)
        {
            InitializeComponent();
            current = m;

            // نعبّي قائمة الكلاسات
            for (int i = 0; i < Gym.Classes.Length; i++)
                cmbClass.Items.Add(Gym.Classes[i].Name + " - " + Gym.Classes[i].Time);
            cmbClass.SelectedIndex = 0;

            // ربط الأحداث
            cmbClass.SelectedIndexChanged += CmbClass_SelectedIndexChanged;
            btnBook.Click += BtnBook_Click;
            btnCancelBooking.Click += BtnCancelBooking_Click;
            btnBack.Click += BtnBack_Click;

            RefreshView();
        }

        // الكلاس المختار حالياً
        private GymClass SelectedClass()
        {
            return Gym.Classes[cmbClass.SelectedIndex];
        }

        // بتحدّث الشاشة: المحجوزين، والطابور، والحالة
        private void RefreshView()
        {
            GymClass c = SelectedClass();

            lstBooked.Items.Clear();
            lstWaiting.Items.Clear();

            // المرور على المحجوزين
            Node cur = c.Booked.Head;
            while (cur != null)
            {
                lstBooked.Items.Add(cur.Data.Name + " (" + cur.Data.Code() + ")");
                cur = cur.Next;
            }

            // المرور على الطابور بالترتيب
            int position = 1;
            cur = c.Waiting.Head;
            while (cur != null)
            {
                lstWaiting.Items.Add(position + ". " + cur.Data.Name + " (" + cur.Data.Code() + ")");
                cur = cur.Next;
                position++;
            }

            lblInfo.Text = "Capacity: " + c.Capacity +
                           "    Booked: " + c.Booked.Count +
                           "    Waiting: " + c.Waiting.Count;

            if (c.IsBooked(current.Id))
                lblStatus.Text = "You are booked in this class.";
            else if (c.IsWaiting(current.Id))
                lblStatus.Text = "You are on the waiting list.";
            else
                lblStatus.Text = "You are not in this class.";
        }

        private void CmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            GymClass c = SelectedClass();

            if (c.IsBooked(current.Id) || c.IsWaiting(current.Id))
            {
                MessageBox.Show("You are already in this class.");
                return;
            }

            int result = c.Book(current);

            if (result == 0)
                MessageBox.Show("Booked successfully!");
            else
                MessageBox.Show("The class is full. You are number " + result + " in the waiting list.");

            RefreshView();
        }

        private void BtnCancelBooking_Click(object sender, EventArgs e)
        {
            GymClass c = SelectedClass();

            if (!c.IsBooked(current.Id))
            {
                MessageBox.Show("You have no booking in this class.");
                return;
            }

            Member promoted = c.Cancel(current.Id);

            if (promoted != null)
                MessageBox.Show("Booking cancelled. " + promoted.Name +
                                " moved from the waiting list into the class.");
            else
                MessageBox.Show("Booking cancelled.");

            RefreshView();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}