using System;
using System.Drawing;
using System.Windows.Forms;

namespace gym2
{
    public partial class Form1 : Form
    {
        // باسورد الأدمن (غيّره زي ما تحب)
        private const string AdminPassword = "admin123";

        public Form1()
        {
            InitializeComponent();
            Gym.Load();                              // نحمّل الأعضاء من الملف
            btnAdmin.Click += BtnAdmin_Click;        // نربط زرار الأدمن
        }

        // دوال الـ Designer رابطها بالعناصر، فلازم تفضل موجودة
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        // زرار التسجيل: بيفتح شاشة العضو الجديد
        private void btnNew_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog();
        }

        // زرار الدخول
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text.Trim();

            if (code == "")
            {
                MessageBox.Show("Please enter your code.");
                return;
            }

            Node n = Gym.Members.FindByCode(code);

            if (n == null)
            {
                MessageBox.Show("Invalid code. Check it or register as a new member.",
                                "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form3 f = new Form3(n.Data);
            f.ShowDialog();
            txtCode.Clear();
        }

        // زرار الأدمن: بيطلب الباسورد الأول، وبعدين يفتح الشاشة
        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            if (!AskAdminPassword())
                return;

            Form4 f = new Form4();
            f.ShowDialog();
        }

        // نافذة صغيرة بنبنيها بالكود، بترجع true لو الباسورد صح
        private bool AskAdminPassword()
        {
            Form prompt = new Form();
            prompt.Text = "Admin login";
            prompt.ClientSize = new Size(320, 140);
            prompt.StartPosition = FormStartPosition.CenterParent;
            prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
            prompt.MaximizeBox = false;
            prompt.MinimizeBox = false;

            Label lbl = new Label();
            lbl.Text = "Enter admin password:";
            lbl.Location = new Point(20, 15);
            lbl.AutoSize = true;

            TextBox txt = new TextBox();
            txt.Location = new Point(20, 45);
            txt.Size = new Size(280, 25);
            txt.UseSystemPasswordChar = true;       // نقط بدل الحروف

            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(130, 90);
            ok.Size = new Size(80, 30);
            ok.DialogResult = DialogResult.OK;

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.Location = new Point(220, 90);
            cancel.Size = new Size(80, 30);
            cancel.DialogResult = DialogResult.Cancel;

            prompt.Controls.Add(lbl);
            prompt.Controls.Add(txt);
            prompt.Controls.Add(ok);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = ok;               // Enter = OK
            prompt.CancelButton = cancel;           // Esc = Cancel

            if (prompt.ShowDialog() != DialogResult.OK)
                return false;

            if (txt.Text != AdminPassword)
            {
                MessageBox.Show("Wrong password.", "Access denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}