namespace gym2
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblPlan = new System.Windows.Forms.Label();
            this.lblCoach = new System.Windows.Forms.Label();
            this.lblGoal = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.lblWorkoutTitle = new System.Windows.Forms.Label();
            this.lblWorkout = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnClasses = new System.Windows.Forms.Button();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlCard.Controls.Add(this.btnClasses);
            this.pnlCard.Controls.Add(this.btnLogout);
            this.pnlCard.Controls.Add(this.lblWorkout);
            this.pnlCard.Controls.Add(this.lblWorkoutTitle);
            this.pnlCard.Controls.Add(this.lblEnd);
            this.pnlCard.Controls.Add(this.lblGoal);
            this.pnlCard.Controls.Add(this.lblCoach);
            this.pnlCard.Controls.Add(this.lblPlan);
            this.pnlCard.Controls.Add(this.lblCode);
            this.pnlCard.Controls.Add(this.lblWelcome);
            this.pnlCard.Location = new System.Drawing.Point(160, 25);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(560, 500);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);
            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblWelcome.Location = new System.Drawing.Point(0, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(560, 50);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCode
            // 
            this.lblCode.BackColor = System.Drawing.Color.Transparent;
            this.lblCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.ForeColor = System.Drawing.Color.White;
            this.lblCode.Location = new System.Drawing.Point(40, 80);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(480, 25);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Code";
            // 
            // lblPlan
            // 
            this.lblPlan.BackColor = System.Drawing.Color.Transparent;
            this.lblPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlan.ForeColor = System.Drawing.Color.White;
            this.lblPlan.Location = new System.Drawing.Point(40, 110);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(480, 25);
            this.lblPlan.TabIndex = 2;
            this.lblPlan.Text = "Plan";
            // 
            // lblCoach
            // 
            this.lblCoach.BackColor = System.Drawing.Color.Transparent;
            this.lblCoach.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCoach.ForeColor = System.Drawing.Color.White;
            this.lblCoach.Location = new System.Drawing.Point(40, 140);
            this.lblCoach.Name = "lblCoach";
            this.lblCoach.Size = new System.Drawing.Size(480, 25);
            this.lblCoach.TabIndex = 3;
            this.lblCoach.Text = "Coach";
            // 
            // lblGoal
            // 
            this.lblGoal.BackColor = System.Drawing.Color.Transparent;
            this.lblGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGoal.ForeColor = System.Drawing.Color.White;
            this.lblGoal.Location = new System.Drawing.Point(40, 170);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new System.Drawing.Size(480, 25);
            this.lblGoal.TabIndex = 4;
            this.lblGoal.Text = "Goal";
            this.lblGoal.Click += new System.EventHandler(this.lblGoal_Click);
            // 
            // lblEnd
            // 
            this.lblEnd.BackColor = System.Drawing.Color.Transparent;
            this.lblEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnd.ForeColor = System.Drawing.Color.White;
            this.lblEnd.Location = new System.Drawing.Point(40, 200);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(480, 25);
            this.lblEnd.TabIndex = 5;
            this.lblEnd.Text = "Ends";
            // 
            // lblWorkoutTitle
            // 
            this.lblWorkoutTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblWorkoutTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkoutTitle.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblWorkoutTitle.Location = new System.Drawing.Point(40, 245);
            this.lblWorkoutTitle.Name = "lblWorkoutTitle";
            this.lblWorkoutTitle.Size = new System.Drawing.Size(480, 30);
            this.lblWorkoutTitle.TabIndex = 6;
            this.lblWorkoutTitle.Text = "Your workout plan";
            // 
            // lblWorkout
            // 
            this.lblWorkout.BackColor = System.Drawing.Color.Transparent;
            this.lblWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkout.ForeColor = System.Drawing.Color.White;
            this.lblWorkout.Location = new System.Drawing.Point(40, 280);
            this.lblWorkout.Name = "lblWorkout";
            this.lblWorkout.Size = new System.Drawing.Size(480, 150);
            this.lblWorkout.TabIndex = 7;
            this.lblWorkout.Text = "Plan text";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(290, 445);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(230, 40);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnClasses
            // 
            this.btnClasses.BackColor = System.Drawing.Color.DarkOrange;
            this.btnClasses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClasses.FlatAppearance.BorderSize = 0;
            this.btnClasses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClasses.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClasses.ForeColor = System.Drawing.Color.White;
            this.btnClasses.Location = new System.Drawing.Point(40, 445);
            this.btnClasses.Name = "btnClasses";
            this.btnClasses.Size = new System.Drawing.Size(230, 40);
            this.btnClasses.TabIndex = 9;
            this.btnClasses.Text = "My classes";
            this.btnClasses.UseVisualStyleBackColor = false;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::gym2.Properties.Resources._1_1_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.pnlCard);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Profile";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.pnlCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblWorkoutTitle;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Label lblGoal;
        private System.Windows.Forms.Label lblCoach;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblWorkout;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnClasses;
    }
}