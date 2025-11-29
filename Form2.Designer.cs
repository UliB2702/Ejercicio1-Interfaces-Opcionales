namespace EjercicioOpcional1
{
    partial class Form2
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
            this.label1 = new System.Windows.Forms.Label();
            this.espanolButton = new System.Windows.Forms.RadioButton();
            this.englishButton = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(105, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(256, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "Punto de inicio:       Longitud de selección:                \r\nCantidad de frases" +
    ":\r\nCandidad de palabras:\r\nCantidad de caracteres:";
            // 
            // espanolButton
            // 
            this.espanolButton.AutoSize = true;
            this.espanolButton.Checked = true;
            this.espanolButton.Location = new System.Drawing.Point(57, 32);
            this.espanolButton.Name = "espanolButton";
            this.espanolButton.Size = new System.Drawing.Size(63, 17);
            this.espanolButton.TabIndex = 1;
            this.espanolButton.TabStop = true;
            this.espanolButton.Text = "Español";
            this.espanolButton.UseVisualStyleBackColor = true;
            this.espanolButton.CheckedChanged += new System.EventHandler(this.radiobutton_checkedCanged);
            // 
            // englishButton
            // 
            this.englishButton.AutoSize = true;
            this.englishButton.Location = new System.Drawing.Point(57, 56);
            this.englishButton.Name = "englishButton";
            this.englishButton.Size = new System.Drawing.Size(59, 17);
            this.englishButton.TabIndex = 2;
            this.englishButton.Text = "English";
            this.englishButton.UseVisualStyleBackColor = true;
            this.englishButton.CheckedChanged += new System.EventHandler(this.radiobutton_checkedCanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.espanolButton);
            this.groupBox1.Controls.Add(this.englishButton);
            this.groupBox1.Location = new System.Drawing.Point(135, 159);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Idioma";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(501, 314);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Información del documento";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.RadioButton espanolButton;
        public System.Windows.Forms.RadioButton englishButton;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}