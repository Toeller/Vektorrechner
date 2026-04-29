namespace Vektorrechner
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelY = new System.Windows.Forms.Label();
            this.labelZ = new System.Windows.Forms.Label();
            this.labelX = new System.Windows.Forms.Label();
            this.groupBoxVektor1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxLaengeV1 = new System.Windows.Forms.TextBox();
            this.textBoxZV1 = new System.Windows.Forms.TextBox();
            this.textBoxXV1 = new System.Windows.Forms.TextBox();
            this.textBoxYV1 = new System.Windows.Forms.TextBox();
            this.buttonAddieren = new System.Windows.Forms.Button();
            this.buttonLaengeBerechnenV1 = new System.Windows.Forms.Button();
            this.groupBoxVektor2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxLaengeV2 = new System.Windows.Forms.TextBox();
            this.textBoxZV2 = new System.Windows.Forms.TextBox();
            this.textBoxYV2 = new System.Windows.Forms.TextBox();
            this.textBoxXV2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBoxErgebnisvektor = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxLaengeVErg = new System.Windows.Forms.TextBox();
            this.textBoxZVErg = new System.Windows.Forms.TextBox();
            this.textBoxYVErg = new System.Windows.Forms.TextBox();
            this.textBoxXVErg = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.buttonScalarProduct = new System.Windows.Forms.Button();
            this.buttonGetAngel = new System.Windows.Forms.Button();
            this.textBoxAngle = new System.Windows.Forms.TextBox();
            this.textBoxScalarProduct = new System.Windows.Forms.TextBox();
            this.labelScalarProduct = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.buttonLaengeBerechnenV2 = new System.Windows.Forms.Button();
            this.buttonLaengeBerechnenVErg = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.groupBoxVektor1.SuspendLayout();
            this.groupBoxVektor2.SuspendLayout();
            this.groupBoxErgebnisvektor.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelY
            // 
            this.labelY.AutoSize = true;
            this.labelY.Location = new System.Drawing.Point(6, 59);
            this.labelY.Name = "labelY";
            this.labelY.Size = new System.Drawing.Size(17, 13);
            this.labelY.TabIndex = 0;
            this.labelY.Text = "Y:";
            // 
            // labelZ
            // 
            this.labelZ.AutoSize = true;
            this.labelZ.Location = new System.Drawing.Point(6, 86);
            this.labelZ.Name = "labelZ";
            this.labelZ.Size = new System.Drawing.Size(17, 13);
            this.labelZ.TabIndex = 1;
            this.labelZ.Text = "Z:";
            // 
            // labelX
            // 
            this.labelX.AutoSize = true;
            this.labelX.Location = new System.Drawing.Point(6, 33);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(20, 13);
            this.labelX.TabIndex = 2;
            this.labelX.Text = "X: ";
            // 
            // groupBoxVektor1
            // 
            this.groupBoxVektor1.Controls.Add(this.label7);
            this.groupBoxVektor1.Controls.Add(this.textBoxLaengeV1);
            this.groupBoxVektor1.Controls.Add(this.textBoxZV1);
            this.groupBoxVektor1.Controls.Add(this.textBoxXV1);
            this.groupBoxVektor1.Controls.Add(this.labelY);
            this.groupBoxVektor1.Controls.Add(this.labelX);
            this.groupBoxVektor1.Controls.Add(this.textBoxYV1);
            this.groupBoxVektor1.Controls.Add(this.labelZ);
            this.groupBoxVektor1.Location = new System.Drawing.Point(12, 12);
            this.groupBoxVektor1.Name = "groupBoxVektor1";
            this.groupBoxVektor1.Size = new System.Drawing.Size(155, 149);
            this.groupBoxVektor1.TabIndex = 3;
            this.groupBoxVektor1.TabStop = false;
            this.groupBoxVektor1.Text = "Vektor 1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1, 111);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Länge";
            // 
            // textBoxLaengeV1
            // 
            this.textBoxLaengeV1.Enabled = false;
            this.textBoxLaengeV1.Location = new System.Drawing.Point(44, 105);
            this.textBoxLaengeV1.Name = "textBoxLaengeV1";
            this.textBoxLaengeV1.Size = new System.Drawing.Size(100, 20);
            this.textBoxLaengeV1.TabIndex = 9;
            // 
            // textBoxZV1
            // 
            this.textBoxZV1.Location = new System.Drawing.Point(44, 79);
            this.textBoxZV1.Name = "textBoxZV1";
            this.textBoxZV1.Size = new System.Drawing.Size(100, 20);
            this.textBoxZV1.TabIndex = 3;
            // 
            // textBoxXV1
            // 
            this.textBoxXV1.Location = new System.Drawing.Point(44, 27);
            this.textBoxXV1.Name = "textBoxXV1";
            this.textBoxXV1.Size = new System.Drawing.Size(100, 20);
            this.textBoxXV1.TabIndex = 1;
            // 
            // textBoxYV1
            // 
            this.textBoxYV1.Location = new System.Drawing.Point(44, 53);
            this.textBoxYV1.Name = "textBoxYV1";
            this.textBoxYV1.Size = new System.Drawing.Size(100, 20);
            this.textBoxYV1.TabIndex = 2;
            // 
            // buttonAddieren
            // 
            this.buttonAddieren.Location = new System.Drawing.Point(197, 71);
            this.buttonAddieren.Name = "buttonAddieren";
            this.buttonAddieren.Size = new System.Drawing.Size(155, 23);
            this.buttonAddieren.TabIndex = 7;
            this.buttonAddieren.Text = "addieren";
            this.buttonAddieren.UseVisualStyleBackColor = true;
            this.buttonAddieren.Click += new System.EventHandler(this.buttonAddieren_Click);
            // 
            // buttonLaengeBerechnenV1
            // 
            this.buttonLaengeBerechnenV1.Location = new System.Drawing.Point(12, 167);
            this.buttonLaengeBerechnenV1.Name = "buttonLaengeBerechnenV1";
            this.buttonLaengeBerechnenV1.Size = new System.Drawing.Size(155, 23);
            this.buttonLaengeBerechnenV1.TabIndex = 8;
            this.buttonLaengeBerechnenV1.Text = "Länge berechnen";
            this.buttonLaengeBerechnenV1.UseVisualStyleBackColor = true;
            this.buttonLaengeBerechnenV1.Click += new System.EventHandler(this.buttonLaengeBerechnenV1_Click);
            // 
            // groupBoxVektor2
            // 
            this.groupBoxVektor2.Controls.Add(this.label1);
            this.groupBoxVektor2.Controls.Add(this.textBoxLaengeV2);
            this.groupBoxVektor2.Controls.Add(this.textBoxZV2);
            this.groupBoxVektor2.Controls.Add(this.textBoxYV2);
            this.groupBoxVektor2.Controls.Add(this.textBoxXV2);
            this.groupBoxVektor2.Controls.Add(this.label2);
            this.groupBoxVektor2.Controls.Add(this.label3);
            this.groupBoxVektor2.Controls.Add(this.label4);
            this.groupBoxVektor2.Location = new System.Drawing.Point(378, 12);
            this.groupBoxVektor2.Name = "groupBoxVektor2";
            this.groupBoxVektor2.Size = new System.Drawing.Size(155, 149);
            this.groupBoxVektor2.TabIndex = 11;
            this.groupBoxVektor2.TabStop = false;
            this.groupBoxVektor2.Text = "Vektor 2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Länge";
            // 
            // textBoxLaengeV2
            // 
            this.textBoxLaengeV2.Enabled = false;
            this.textBoxLaengeV2.Location = new System.Drawing.Point(44, 105);
            this.textBoxLaengeV2.Name = "textBoxLaengeV2";
            this.textBoxLaengeV2.Size = new System.Drawing.Size(100, 20);
            this.textBoxLaengeV2.TabIndex = 9;
            // 
            // textBoxZV2
            // 
            this.textBoxZV2.Location = new System.Drawing.Point(44, 79);
            this.textBoxZV2.Name = "textBoxZV2";
            this.textBoxZV2.Size = new System.Drawing.Size(100, 20);
            this.textBoxZV2.TabIndex = 6;
            // 
            // textBoxYV2
            // 
            this.textBoxYV2.Location = new System.Drawing.Point(44, 53);
            this.textBoxYV2.Name = "textBoxYV2";
            this.textBoxYV2.Size = new System.Drawing.Size(100, 20);
            this.textBoxYV2.TabIndex = 5;
            // 
            // textBoxXV2
            // 
            this.textBoxXV2.Location = new System.Drawing.Point(44, 27);
            this.textBoxXV2.Name = "textBoxXV2";
            this.textBoxXV2.Size = new System.Drawing.Size(100, 20);
            this.textBoxXV2.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Y:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "X: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Z:";
            // 
            // groupBoxErgebnisvektor
            // 
            this.groupBoxErgebnisvektor.Controls.Add(this.label5);
            this.groupBoxErgebnisvektor.Controls.Add(this.textBoxLaengeVErg);
            this.groupBoxErgebnisvektor.Controls.Add(this.textBoxZVErg);
            this.groupBoxErgebnisvektor.Controls.Add(this.textBoxYVErg);
            this.groupBoxErgebnisvektor.Controls.Add(this.textBoxXVErg);
            this.groupBoxErgebnisvektor.Controls.Add(this.label6);
            this.groupBoxErgebnisvektor.Controls.Add(this.label8);
            this.groupBoxErgebnisvektor.Controls.Add(this.label9);
            this.groupBoxErgebnisvektor.Location = new System.Drawing.Point(539, 12);
            this.groupBoxErgebnisvektor.Name = "groupBoxErgebnisvektor";
            this.groupBoxErgebnisvektor.Size = new System.Drawing.Size(155, 149);
            this.groupBoxErgebnisvektor.TabIndex = 12;
            this.groupBoxErgebnisvektor.TabStop = false;
            this.groupBoxErgebnisvektor.Text = "Ergebnisvektor";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Länge";
            // 
            // textBoxLaengeVErg
            // 
            this.textBoxLaengeVErg.Enabled = false;
            this.textBoxLaengeVErg.Location = new System.Drawing.Point(44, 105);
            this.textBoxLaengeVErg.Name = "textBoxLaengeVErg";
            this.textBoxLaengeVErg.Size = new System.Drawing.Size(100, 20);
            this.textBoxLaengeVErg.TabIndex = 9;
            // 
            // textBoxZVErg
            // 
            this.textBoxZVErg.Location = new System.Drawing.Point(44, 79);
            this.textBoxZVErg.Name = "textBoxZVErg";
            this.textBoxZVErg.Size = new System.Drawing.Size(100, 20);
            this.textBoxZVErg.TabIndex = 5;
            // 
            // textBoxYVErg
            // 
            this.textBoxYVErg.Location = new System.Drawing.Point(44, 53);
            this.textBoxYVErg.Name = "textBoxYVErg";
            this.textBoxYVErg.Size = new System.Drawing.Size(100, 20);
            this.textBoxYVErg.TabIndex = 4;
            // 
            // textBoxXVErg
            // 
            this.textBoxXVErg.Location = new System.Drawing.Point(44, 27);
            this.textBoxXVErg.Name = "textBoxXVErg";
            this.textBoxXVErg.Size = new System.Drawing.Size(100, 20);
            this.textBoxXVErg.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 59);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(17, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Y:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 33);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(20, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "X: ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 86);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(17, 13);
            this.label9.TabIndex = 1;
            this.label9.Text = "Z:";
            // 
            // buttonScalarProduct
            // 
            this.buttonScalarProduct.Location = new System.Drawing.Point(197, 234);
            this.buttonScalarProduct.Name = "buttonScalarProduct";
            this.buttonScalarProduct.Size = new System.Drawing.Size(155, 23);
            this.buttonScalarProduct.TabIndex = 11;
            this.buttonScalarProduct.Text = "Skalar Produkt ( * )";
            this.buttonScalarProduct.UseVisualStyleBackColor = true;
            this.buttonScalarProduct.Click += new System.EventHandler(this.buttonScalarProduct_Click);
            // 
            // buttonGetAngel
            // 
            this.buttonGetAngel.Location = new System.Drawing.Point(197, 272);
            this.buttonGetAngel.Name = "buttonGetAngel";
            this.buttonGetAngel.Size = new System.Drawing.Size(155, 23);
            this.buttonGetAngel.TabIndex = 12;
            this.buttonGetAngel.Text = "Winkel berechnen";
            this.buttonGetAngel.UseVisualStyleBackColor = true;
            this.buttonGetAngel.Click += new System.EventHandler(this.buttonGetAngel_Click);
            // 
            // textBoxAngle
            // 
            this.textBoxAngle.Location = new System.Drawing.Point(583, 274);
            this.textBoxAngle.Name = "textBoxAngle";
            this.textBoxAngle.Size = new System.Drawing.Size(100, 20);
            this.textBoxAngle.TabIndex = 15;
            // 
            // textBoxScalarProduct
            // 
            this.textBoxScalarProduct.Location = new System.Drawing.Point(583, 236);
            this.textBoxScalarProduct.Name = "textBoxScalarProduct";
            this.textBoxScalarProduct.Size = new System.Drawing.Size(100, 20);
            this.textBoxScalarProduct.TabIndex = 11;
            // 
            // labelScalarProduct
            // 
            this.labelScalarProduct.AutoSize = true;
            this.labelScalarProduct.Location = new System.Drawing.Point(500, 239);
            this.labelScalarProduct.Name = "labelScalarProduct";
            this.labelScalarProduct.Size = new System.Drawing.Size(77, 13);
            this.labelScalarProduct.TabIndex = 16;
            this.labelScalarProduct.Text = "Skalar Produkt";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(437, 277);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(140, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "Winkel zwischen V1 und V2";
            // 
            // buttonLaengeBerechnenV2
            // 
            this.buttonLaengeBerechnenV2.Location = new System.Drawing.Point(378, 167);
            this.buttonLaengeBerechnenV2.Name = "buttonLaengeBerechnenV2";
            this.buttonLaengeBerechnenV2.Size = new System.Drawing.Size(155, 23);
            this.buttonLaengeBerechnenV2.TabIndex = 9;
            this.buttonLaengeBerechnenV2.Text = "Länge berechnen";
            this.buttonLaengeBerechnenV2.UseVisualStyleBackColor = true;
            this.buttonLaengeBerechnenV2.Click += new System.EventHandler(this.buttonLaengeBerechnenV2_Click);
            // 
            // buttonLaengeBerechnenVErg
            // 
            this.buttonLaengeBerechnenVErg.Location = new System.Drawing.Point(539, 167);
            this.buttonLaengeBerechnenVErg.Name = "buttonLaengeBerechnenVErg";
            this.buttonLaengeBerechnenVErg.Size = new System.Drawing.Size(155, 23);
            this.buttonLaengeBerechnenVErg.TabIndex = 10;
            this.buttonLaengeBerechnenVErg.Text = "Länge berechnen";
            this.buttonLaengeBerechnenVErg.UseVisualStyleBackColor = true;
            this.buttonLaengeBerechnenVErg.Click += new System.EventHandler(this.buttonLaengeBerechnenVErg_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(12, 308);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(155, 23);
            this.buttonClear.TabIndex = 13;
            this.buttonClear.Text = "Clear";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 343);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonLaengeBerechnenVErg);
            this.Controls.Add(this.buttonLaengeBerechnenV2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.labelScalarProduct);
            this.Controls.Add(this.textBoxScalarProduct);
            this.Controls.Add(this.textBoxAngle);
            this.Controls.Add(this.buttonGetAngel);
            this.Controls.Add(this.buttonScalarProduct);
            this.Controls.Add(this.groupBoxErgebnisvektor);
            this.Controls.Add(this.groupBoxVektor2);
            this.Controls.Add(this.buttonLaengeBerechnenV1);
            this.Controls.Add(this.buttonAddieren);
            this.Controls.Add(this.groupBoxVektor1);
            this.Name = "Form1";
            this.Text = "Vektorrechner V0.1";
            this.groupBoxVektor1.ResumeLayout(false);
            this.groupBoxVektor1.PerformLayout();
            this.groupBoxVektor2.ResumeLayout(false);
            this.groupBoxVektor2.PerformLayout();
            this.groupBoxErgebnisvektor.ResumeLayout(false);
            this.groupBoxErgebnisvektor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelY;
        private System.Windows.Forms.Label labelZ;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.GroupBox groupBoxVektor1;
        private System.Windows.Forms.TextBox textBoxZV1;
        private System.Windows.Forms.TextBox textBoxYV1;
        private System.Windows.Forms.TextBox textBoxXV1;
        private System.Windows.Forms.Button buttonAddieren;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxLaengeV1;
        private System.Windows.Forms.Button buttonLaengeBerechnenV1;
        private System.Windows.Forms.GroupBox groupBoxVektor2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxLaengeV2;
        private System.Windows.Forms.TextBox textBoxZV2;
        private System.Windows.Forms.TextBox textBoxYV2;
        private System.Windows.Forms.TextBox textBoxXV2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxErgebnisvektor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxLaengeVErg;
        private System.Windows.Forms.TextBox textBoxZVErg;
        private System.Windows.Forms.TextBox textBoxYVErg;
        private System.Windows.Forms.TextBox textBoxXVErg;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button buttonScalarProduct;
        private System.Windows.Forms.Button buttonGetAngel;
        private System.Windows.Forms.TextBox textBoxAngle;
        private System.Windows.Forms.TextBox textBoxScalarProduct;
        private System.Windows.Forms.Label labelScalarProduct;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button buttonLaengeBerechnenV2;
        private System.Windows.Forms.Button buttonLaengeBerechnenVErg;
        private System.Windows.Forms.Button buttonClear;
    }
}

