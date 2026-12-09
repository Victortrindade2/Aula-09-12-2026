namespace CadastroCliente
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
            txtNome = new TextBox();
            txtIdade = new TextBox();
            label2 = new Label();
            btnCadastrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Banner", 9F);
            label1.Location = new Point(13, 46);
            label1.Name = "label1";
            label1.Size = new Size(57, 26);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(84, 43);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(287, 31);
            txtNome.TabIndex = 1;
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(84, 91);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(287, 31);
            txtIdade.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Banner", 9F);
            label2.Location = new Point(13, 94);
            label2.Name = "label2";
            label2.Size = new Size(55, 26);
            label2.TabIndex = 2;
            label2.Text = "Idade:";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Sitka Banner", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(112, 218);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(189, 76);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ze_gotinha_sus;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(383, 413);
            Controls.Add(btnCadastrar);
            Controls.Add(txtIdade);
            Controls.Add(label2);
            Controls.Add(txtNome);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNome;
        private TextBox txtIdade;
        private Label label2;
        private Button btnCadastrar;
    }
}
