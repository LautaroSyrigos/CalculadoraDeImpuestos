namespace CalculadoraDeIVA
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Calcular_Boton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Cf_TextBox = new System.Windows.Forms.TextBox();
            this.Retenciones1_TextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Map_TextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Retenciones2_TextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Vt_TextBox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Df_TextBox = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.Cfdf_TextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Limpiar_Boton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Calcular_Boton
            // 
            this.Calcular_Boton.Location = new System.Drawing.Point(336, 244);
            this.Calcular_Boton.Name = "Calcular_Boton";
            this.Calcular_Boton.Size = new System.Drawing.Size(164, 23);
            this.Calcular_Boton.TabIndex = 0;
            this.Calcular_Boton.Text = "CALCULAR";
            this.Calcular_Boton.UseVisualStyleBackColor = true;
            this.Calcular_Boton.Click += new System.EventHandler(this.Calcular_Boton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Credito Fiscal";
            // 
            // Cf_TextBox
            // 
            this.Cf_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cf_TextBox.Location = new System.Drawing.Point(112, 92);
            this.Cf_TextBox.Name = "Cf_TextBox";
            this.Cf_TextBox.Size = new System.Drawing.Size(210, 26);
            this.Cf_TextBox.TabIndex = 2;
            // 
            // Retenciones1_TextBox
            // 
            this.Retenciones1_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Retenciones1_TextBox.Location = new System.Drawing.Point(112, 125);
            this.Retenciones1_TextBox.Name = "Retenciones1_TextBox";
            this.Retenciones1_TextBox.Size = new System.Drawing.Size(210, 26);
            this.Retenciones1_TextBox.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Retenciones 1";
            // 
            // Map_TextBox
            // 
            this.Map_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Map_TextBox.Location = new System.Drawing.Point(112, 189);
            this.Map_TextBox.Name = "Map_TextBox";
            this.Map_TextBox.Size = new System.Drawing.Size(210, 26);
            this.Map_TextBox.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Monto a pagar";
            // 
            // Retenciones2_TextBox
            // 
            this.Retenciones2_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Retenciones2_TextBox.Location = new System.Drawing.Point(112, 157);
            this.Retenciones2_TextBox.Name = "Retenciones2_TextBox";
            this.Retenciones2_TextBox.Size = new System.Drawing.Size(210, 26);
            this.Retenciones2_TextBox.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 165);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Retenciones 2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(95, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(214, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "INGRESAR DATOS PARA CALCULAR IVA";
            // 
            // Vt_TextBox
            // 
            this.Vt_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Vt_TextBox.Location = new System.Drawing.Point(532, 66);
            this.Vt_TextBox.Name = "Vt_TextBox";
            this.Vt_TextBox.ReadOnly = true;
            this.Vt_TextBox.Size = new System.Drawing.Size(256, 26);
            this.Vt_TextBox.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(432, 69);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Venta Total";
            // 
            // Df_TextBox
            // 
            this.Df_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Df_TextBox.Location = new System.Drawing.Point(112, 60);
            this.Df_TextBox.Name = "Df_TextBox";
            this.Df_TextBox.ReadOnly = true;
            this.Df_TextBox.Size = new System.Drawing.Size(210, 26);
            this.Df_TextBox.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 66);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Debito Fiscal";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(595, 32);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 13);
            this.label10.TabIndex = 18;
            this.label10.Text = "RESULTADOS";
            // 
            // Cfdf_TextBox
            // 
            this.Cfdf_TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cfdf_TextBox.Location = new System.Drawing.Point(532, 92);
            this.Cfdf_TextBox.Name = "Cfdf_TextBox";
            this.Cfdf_TextBox.ReadOnly = true;
            this.Cfdf_TextBox.Size = new System.Drawing.Size(256, 26);
            this.Cfdf_TextBox.TabIndex = 20;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(457, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 19;
            this.label6.Text = "CF - DF";
            // 
            // Limpiar_Boton
            // 
            this.Limpiar_Boton.Location = new System.Drawing.Point(511, 244);
            this.Limpiar_Boton.Name = "Limpiar_Boton";
            this.Limpiar_Boton.Size = new System.Drawing.Size(164, 23);
            this.Limpiar_Boton.TabIndex = 21;
            this.Limpiar_Boton.Text = "LIMPIAR";
            this.Limpiar_Boton.UseVisualStyleBackColor = true;
            this.Limpiar_Boton.Click += new System.EventHandler(this.Limpiar_Boton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 291);
            this.Controls.Add(this.Limpiar_Boton);
            this.Controls.Add(this.Cfdf_TextBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.Vt_TextBox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Df_TextBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Retenciones2_TextBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Map_TextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Retenciones1_TextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Cf_TextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Calcular_Boton);
            this.Name = "Form1";
            this.Text = "Calculadora IVA 0.0.1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Calcular_Boton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Cf_TextBox;
        private System.Windows.Forms.TextBox Retenciones1_TextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Map_TextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Retenciones2_TextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox Vt_TextBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox Df_TextBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox Cfdf_TextBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button Limpiar_Boton;
    }
}

