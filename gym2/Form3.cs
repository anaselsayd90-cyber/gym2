using System;
using System.Windows.Forms;

namespace gym2
{
    public partial class Form3 : Form
    {
        private Member current;      // العضو اللي دخل

        // الشاشة بتستلم العضو اللي دخل، وتعرض بياناته
        internal Form3(Member m)
        {
            InitializeComponent();
            current = m;

            lblWelcome.Text = "Welcome, " + m.Name;
            lblCode.Text = "Code: " + m.Code();
            lblPlan.Text = "Plan: " + Gym.PlanNames[m.PlanIndex] +
                           " (" + m.TotalPrice() + " EGP)";

            if (m.HasCoach)
                lblCoach.Text = "Private coach: " + Gym.Coaches[m.CoachIndex];
            else
                lblCoach.Text = "Private coach: none";

            lblGoal.Text = "Goal: " + Gym.Goals[m.GoalIndex];
            lblEnd.Text = "Subscription ends: " + m.EndDate().ToString("yyyy-MM-dd");

            // جدول التمارين حسب هدف العضو
            lblWorkout.Text = Gym.WorkoutPlans[m.GoalIndex];

            btnLogout.Click += BtnLogout_Click;
            btnClasses.Click += BtnClasses_Click;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // زرار الكلاسات: بيفتح شاشة الحجز ومعاها العضو الحالي
        private void BtnClasses_Click(object sender, EventArgs e)
        {
            Form5 f = new Form5(current);
            f.ShowDialog();
        }

        // ---- دوال فاضية الـ Designer رابطها بالعناصر، فلازم تفضل موجودة ----
        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblGoal_Click(object sender, EventArgs e)
        {
        }

        private void Form3_Load(object sender, EventArgs e)
        {
        }
    }
}