namespace DrawingShapes
{
    partial class MainForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ButtonSquare = new System.Windows.Forms.RadioButton();
            this.ButtonTriangle = new System.Windows.Forms.RadioButton();
            this.RButtonCircle = new System.Windows.Forms.RadioButton();
            this.ButtonDelete = new System.Windows.Forms.Button();
            this.ButtonClear = new System.Windows.Forms.Button();
            this.Panel = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ButtonSquare);
            this.groupBox1.Controls.Add(this.ButtonTriangle);
            this.groupBox1.Controls.Add(this.RButtonCircle);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(174, 49);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "図形";
            // 
            // ButtonSquare
            // 
            this.ButtonSquare.Appearance = System.Windows.Forms.Appearance.Button;
            this.ButtonSquare.Location = new System.Drawing.Point(118, 20);
            this.ButtonSquare.Name = "ButtonSquare";
            this.ButtonSquare.Size = new System.Drawing.Size(50, 23);
            this.ButtonSquare.TabIndex = 2;
            this.ButtonSquare.TabStop = true;
            this.ButtonSquare.Text = "四角";
            this.ButtonSquare.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ButtonSquare.UseVisualStyleBackColor = true;
            this.ButtonSquare.CheckedChanged += new System.EventHandler(this.ButtonSquare_CheckedChanged);
            // 
            // ButtonTriangle
            // 
            this.ButtonTriangle.Appearance = System.Windows.Forms.Appearance.Button;
            this.ButtonTriangle.Location = new System.Drawing.Point(62, 20);
            this.ButtonTriangle.Name = "ButtonTriangle";
            this.ButtonTriangle.Size = new System.Drawing.Size(50, 23);
            this.ButtonTriangle.TabIndex = 1;
            this.ButtonTriangle.TabStop = true;
            this.ButtonTriangle.Text = "三角";
            this.ButtonTriangle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ButtonTriangle.UseVisualStyleBackColor = true;
            this.ButtonTriangle.CheckedChanged += new System.EventHandler(this.ButtonTriangle_CheckedChanged);
            // 
            // RButtonCircle
            // 
            this.RButtonCircle.Appearance = System.Windows.Forms.Appearance.Button;
            this.RButtonCircle.Location = new System.Drawing.Point(7, 19);
            this.RButtonCircle.Name = "RButtonCircle";
            this.RButtonCircle.Size = new System.Drawing.Size(50, 25);
            this.RButtonCircle.TabIndex = 0;
            this.RButtonCircle.TabStop = true;
            this.RButtonCircle.Text = "丸";
            this.RButtonCircle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.RButtonCircle.UseVisualStyleBackColor = true;
            this.RButtonCircle.CheckedChanged += new System.EventHandler(this.RButtonCircle_CheckedChanged);
            // 
            // ButtonDelete
            // 
            this.ButtonDelete.Location = new System.Drawing.Point(229, 30);
            this.ButtonDelete.Name = "ButtonDelete";
            this.ButtonDelete.Size = new System.Drawing.Size(50, 23);
            this.ButtonDelete.TabIndex = 3;
            this.ButtonDelete.Text = "削除";
            this.ButtonDelete.UseVisualStyleBackColor = true;
            this.ButtonDelete.Click += new System.EventHandler(this.ButtonDelete_Click);
            // 
            // ButtonClear
            // 
            this.ButtonClear.Location = new System.Drawing.Point(285, 30);
            this.ButtonClear.Name = "ButtonClear";
            this.ButtonClear.Size = new System.Drawing.Size(50, 23);
            this.ButtonClear.TabIndex = 4;
            this.ButtonClear.Text = "クリア";
            this.ButtonClear.UseVisualStyleBackColor = true;
            this.ButtonClear.Click += new System.EventHandler(this.ButtonClear_Click);
            // 
            // Panel
            // 
            this.Panel.BackColor = System.Drawing.Color.Black;
            this.Panel.Location = new System.Drawing.Point(13, 68);
            this.Panel.Name = "Panel";
            this.Panel.Size = new System.Drawing.Size(322, 250);
            this.Panel.TabIndex = 2;
            this.Panel.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Paint);
            this.Panel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseClick);
            this.Panel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseMove);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 330);
            this.Controls.Add(this.Panel);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ButtonClear);
            this.Controls.Add(this.ButtonDelete);
            this.Name = "MainForm";
            this.Text = "DrawingShapes";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button ButtonDelete;
        private System.Windows.Forms.Button ButtonClear;
        private System.Windows.Forms.Panel Panel;
        private System.Windows.Forms.RadioButton RButtonCircle;
        private System.Windows.Forms.RadioButton ButtonSquare;
        private System.Windows.Forms.RadioButton ButtonTriangle;
    }
}

