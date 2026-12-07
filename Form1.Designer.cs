namespace BaiTapHoTen
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtHo = new TextBox();
            btnHo = new Button();
            label2 = new Label();
            txtTen = new TextBox();
            btnHoTen = new Button();
            btnTen = new Button();
            btnKetThuc = new Button();
            lblHoTen = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 109);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 0;
            label1.Text = "Họ lót";
            label1.Click += label1_Click;
            // 
            // txtHo
            // 
            txtHo.Location = new Point(259, 106);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(474, 27);
            txtHo.TabIndex = 1;
            // 
            // btnHo
            // 
            btnHo.Location = new Point(94, 284);
            btnHo.Name = "btnHo";
            btnHo.Size = new Size(179, 59);
            btnHo.TabIndex = 2;
            btnHo.Text = "Họ Lót";
            btnHo.UseVisualStyleBackColor = true;
            btnHo.Click += btnHo_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 191);
            label2.Name = "label2";
            label2.Size = new Size(32, 20);
            label2.TabIndex = 3;
            label2.Text = "Tên";
            // 
            // txtTen
            // 
            txtTen.Location = new Point(259, 184);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(474, 27);
            txtTen.TabIndex = 4;
            // 
            // btnHoTen
            // 
            btnHoTen.Location = new Point(572, 284);
            btnHoTen.Name = "btnHoTen";
            btnHoTen.Size = new Size(200, 59);
            btnHoTen.TabIndex = 5;
            btnHoTen.Text = "Họ và Tên";
            btnHoTen.UseVisualStyleBackColor = true;
            btnHoTen.Click += btnHoTen_Click;
            // 
            // btnTen
            // 
            btnTen.Location = new Point(329, 284);
            btnTen.Name = "btnTen";
            btnTen.Size = new Size(195, 59);
            btnTen.TabIndex = 6;
            btnTen.Text = "Tên";
            btnTen.UseVisualStyleBackColor = true;
            btnTen.Click += btnTen_Click;
            // 
            // btnKetThuc
            // 
            btnKetThuc.Location = new Point(259, 370);
            btnKetThuc.Name = "btnKetThuc";
            btnKetThuc.Size = new Size(328, 68);
            btnKetThuc.TabIndex = 7;
            btnKetThuc.Text = "Thoát Chương Trình";
            btnKetThuc.UseVisualStyleBackColor = true;
            btnKetThuc.Click += btnKetThuc_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.BackColor = SystemColors.HotTrack;
            lblHoTen.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHoTen.ForeColor = SystemColors.ControlLightLight;
            lblHoTen.Location = new Point(303, 30);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(375, 47);
            lblHoTen.TabIndex = 8;
            lblHoTen.Text = "lblHoTen";
            lblHoTen.TextAlign = ContentAlignment.MiddleCenter;
            lblHoTen.Click += lblHoTen_Click_1;
            lblHoTen.DoubleClick += lblHoTen_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(lblHoTen);
            Controls.Add(btnKetThuc);
            Controls.Add(btnTen);
            Controls.Add(btnHoTen);
            Controls.Add(txtTen);
            Controls.Add(label2);
            Controls.Add(btnHo);
            Controls.Add(txtHo);
            Controls.Add(label1);
            ForeColor = SystemColors.Desktop;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHo;
        private Button btnHo;
        private Label label2;
        private TextBox txtTen;
        private Button btnHoTen;
        private Button btnTen;
        private Button btnKetThuc;
        private Label lblHoTen;
    }
}
