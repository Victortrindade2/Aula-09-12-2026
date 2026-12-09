namespace MecanicaSistema_VTB
{
    partial class Sobre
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
            lblSobre = new Label();
            label1 = new Label();
            btnSair = new Button();
            SuspendLayout();
            // 
            // lblSobre
            // 
            lblSobre.AutoEllipsis = true;
            lblSobre.BackColor = Color.White;
            lblSobre.Font = new Font("Segoe UI", 25F);
            lblSobre.Location = new Point(254, 9);
            lblSobre.Name = "lblSobre";
            lblSobre.Size = new Size(248, 47);
            lblSobre.TabIndex = 0;
            lblSobre.Text = "Sobre nós";
            lblSobre.TextAlign = ContentAlignment.MiddleCenter;
            lblSobre.Click += lblSobre_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(178, 72);
            label1.Name = "label1";
            label1.Size = new Size(407, 266);
            label1.TabIndex = 1;
            label1.Text = "Feito por:\r\n\r\nVictor Trindade Bertolon\r\n\r\nOrientado por:\r\n\r\nMatheus Nardes Rodrigues\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Segoe UI", 20F);
            btnSair.Location = new Point(279, 369);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(195, 50);
            btnSair.TabIndex = 2;
            btnSair.Text = "Voltar";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // Sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSair);
            Controls.Add(label1);
            Controls.Add(lblSobre);
            Name = "Sobre";
            Text = "Sobre";
            ResumeLayout(false);
        }

        #endregion

        private Label lblSobre;
        private Label label1;
        private Button btnSair;
    }
}