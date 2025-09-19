namespace Verifica_esercizio_2
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.btnSpostaDx = new System.Windows.Forms.Button();
            this.btnSpostaSx = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lst1 = new System.Windows.Forms.ListBox();
            this.lst2 = new System.Windows.Forms.ListBox();
            this.txtTotale = new System.Windows.Forms.TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSpostaDx
            // 
            this.btnSpostaDx.Location = new System.Drawing.Point(340, 84);
            this.btnSpostaDx.Name = "btnSpostaDx";
            this.btnSpostaDx.Size = new System.Drawing.Size(75, 23);
            this.btnSpostaDx.TabIndex = 0;
            this.btnSpostaDx.Text = ">>>>>>";
            this.btnSpostaDx.UseVisualStyleBackColor = true;
            this.btnSpostaDx.Click += new System.EventHandler(this.btnSpostaDx_Click);
            // 
            // btnSpostaSx
            // 
            this.btnSpostaSx.Location = new System.Drawing.Point(340, 217);
            this.btnSpostaSx.Name = "btnSpostaSx";
            this.btnSpostaSx.Size = new System.Drawing.Size(75, 23);
            this.btnSpostaSx.TabIndex = 1;
            this.btnSpostaSx.Text = "<<<<<<<";
            this.btnSpostaSx.UseVisualStyleBackColor = true;
            this.btnSpostaSx.Click += new System.EventHandler(this.spostaSinistra_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lst1
            // 
            this.lst1.FormattingEnabled = true;
            this.lst1.Location = new System.Drawing.Point(90, 31);
            this.lst1.Name = "lst1";
            this.lst1.Size = new System.Drawing.Size(140, 329);
            this.lst1.TabIndex = 2;
            // 
            // lst2
            // 
            this.lst2.FormattingEnabled = true;
            this.lst2.Location = new System.Drawing.Point(506, 31);
            this.lst2.Name = "lst2";
            this.lst2.Size = new System.Drawing.Size(140, 329);
            this.lst2.TabIndex = 3;
            // 
            // txtTotale
            // 
            this.txtTotale.Location = new System.Drawing.Point(506, 386);
            this.txtTotale.Name = "txtTotale";
            this.txtTotale.Size = new System.Drawing.Size(139, 20);
            this.txtTotale.TabIndex = 4;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(420, 391);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(40, 13);
            this.lbl1.TabIndex = 5;
            this.lbl1.Text = "Totale:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.txtTotale);
            this.Controls.Add(this.lst2);
            this.Controls.Add(this.lst1);
            this.Controls.Add(this.btnSpostaSx);
            this.Controls.Add(this.btnSpostaDx);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSpostaDx;
        private System.Windows.Forms.Button btnSpostaSx;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ListBox lst1;
        private System.Windows.Forms.ListBox lst2;
        private System.Windows.Forms.TextBox txtTotale;
        private System.Windows.Forms.Label lbl1;
    }
}

