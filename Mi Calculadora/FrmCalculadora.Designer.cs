namespace Mi_Calculadora
{
	partial class FrmCalculadora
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
			if (disposing && ( components != null ))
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
            ctPantalla = new TextBox();
            btMas = new Button();
            btMenos = new Button();
            btIgual = new Button();
            btReset = new Button();
            btBackspace = new Button();
            btDivision = new Button();
            btMultiplicacion = new Button();
            btNum1 = new Button();
            btPunto = new Button();
            btNum7 = new Button();
            btNum0 = new Button();
            btNum6 = new Button();
            btNum5 = new Button();
            btNum9 = new Button();
            btNum8 = new Button();
            btNum4 = new Button();
            btNum3 = new Button();
            btNum2 = new Button();
            btExponencial = new Button();
            btXCuadrado = new Button();
            btUnoSobreX = new Button();
            btRaizCuadrada = new Button();
            btMemoryClear = new Button();
            btMemoryRecall = new Button();
            btMemoryAdd = new Button();
            btpi = new Button();
            btMemorySubstract = new Button();
            btexpo = new Button();
            log = new Button();
            SuspendLayout();
            // 
            // ctPantalla
            // 
            ctPantalla.BorderStyle = BorderStyle.None;
            ctPantalla.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctPantalla.Location = new Point(10, 9);
            ctPantalla.Margin = new Padding(3, 2, 3, 2);
            ctPantalla.Multiline = true;
            ctPantalla.Name = "ctPantalla";
            ctPantalla.ReadOnly = true;
            ctPantalla.Size = new Size(317, 32);
            ctPantalla.TabIndex = 0;
            ctPantalla.TextAlign = HorizontalAlignment.Right;
            // 
            // btMas
            // 
            btMas.BackColor = Color.Fuchsia;
            btMas.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMas.ForeColor = SystemColors.ButtonHighlight;
            btMas.Location = new Point(265, 286);
            btMas.Margin = new Padding(3, 2, 3, 2);
            btMas.Name = "btMas";
            btMas.Size = new Size(62, 40);
            btMas.TabIndex = 1;
            btMas.Text = "+";
            btMas.UseVisualStyleBackColor = false;
            btMas.Click += btMas_Click;
            // 
            // btMenos
            // 
            btMenos.BackColor = Color.Fuchsia;
            btMenos.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMenos.ForeColor = SystemColors.ButtonHighlight;
            btMenos.Location = new Point(265, 241);
            btMenos.Margin = new Padding(3, 2, 3, 2);
            btMenos.Name = "btMenos";
            btMenos.Size = new Size(62, 40);
            btMenos.TabIndex = 2;
            btMenos.Text = "-";
            btMenos.UseVisualStyleBackColor = false;
            btMenos.Click += btMenos_Click;
            // 
            // btIgual
            // 
            btIgual.BackColor = Color.Fuchsia;
            btIgual.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btIgual.ForeColor = SystemColors.ButtonHighlight;
            btIgual.Location = new Point(265, 331);
            btIgual.Margin = new Padding(3, 2, 3, 2);
            btIgual.Name = "btIgual";
            btIgual.Size = new Size(62, 40);
            btIgual.TabIndex = 3;
            btIgual.Text = "=";
            btIgual.UseVisualStyleBackColor = false;
            btIgual.Click += btIgual_Click;
            // 
            // btReset
            // 
            btReset.BackColor = Color.FromArgb(255, 192, 255);
            btReset.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btReset.ForeColor = SystemColors.ButtonHighlight;
            btReset.Location = new Point(264, 62);
            btReset.Margin = new Padding(3, 2, 3, 2);
            btReset.Name = "btReset";
            btReset.Size = new Size(62, 40);
            btReset.TabIndex = 4;
            btReset.Text = "CE";
            btReset.UseVisualStyleBackColor = false;
            btReset.Click += btReset_Click;
            // 
            // btBackspace
            // 
            btBackspace.BackColor = Color.FromArgb(255, 192, 255);
            btBackspace.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btBackspace.ForeColor = SystemColors.ButtonHighlight;
            btBackspace.Location = new Point(265, 106);
            btBackspace.Margin = new Padding(3, 2, 3, 2);
            btBackspace.Name = "btBackspace";
            btBackspace.Size = new Size(62, 40);
            btBackspace.TabIndex = 5;
            btBackspace.Text = "BA";
            btBackspace.UseVisualStyleBackColor = false;
            btBackspace.Click += btBackspace_Click;
            // 
            // btDivision
            // 
            btDivision.BackColor = Color.Fuchsia;
            btDivision.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btDivision.ForeColor = SystemColors.ButtonHighlight;
            btDivision.Location = new Point(265, 151);
            btDivision.Margin = new Padding(3, 2, 3, 2);
            btDivision.Name = "btDivision";
            btDivision.Size = new Size(62, 40);
            btDivision.TabIndex = 6;
            btDivision.Text = "/";
            btDivision.UseVisualStyleBackColor = false;
            btDivision.Click += btDivision_Click;
            // 
            // btMultiplicacion
            // 
            btMultiplicacion.BackColor = Color.Fuchsia;
            btMultiplicacion.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMultiplicacion.ForeColor = SystemColors.ButtonHighlight;
            btMultiplicacion.Location = new Point(265, 196);
            btMultiplicacion.Margin = new Padding(3, 2, 3, 2);
            btMultiplicacion.Name = "btMultiplicacion";
            btMultiplicacion.Size = new Size(62, 40);
            btMultiplicacion.TabIndex = 7;
            btMultiplicacion.Text = "x";
            btMultiplicacion.UseVisualStyleBackColor = false;
            btMultiplicacion.Click += btMultiplicacion_Click;
            // 
            // btNum1
            // 
            btNum1.BackColor = SystemColors.ScrollBar;
            btNum1.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum1.ForeColor = SystemColors.ButtonHighlight;
            btNum1.Location = new Point(10, 286);
            btNum1.Margin = new Padding(3, 2, 3, 2);
            btNum1.Name = "btNum1";
            btNum1.Size = new Size(62, 40);
            btNum1.TabIndex = 8;
            btNum1.Text = "1";
            btNum1.UseVisualStyleBackColor = false;
            btNum1.Click += btNum1_Click;
            // 
            // btPunto
            // 
            btPunto.BackColor = SystemColors.ScrollBar;
            btPunto.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btPunto.ForeColor = SystemColors.ButtonHighlight;
            btPunto.Location = new Point(105, 331);
            btPunto.Margin = new Padding(3, 2, 3, 2);
            btPunto.Name = "btPunto";
            btPunto.Size = new Size(62, 40);
            btPunto.TabIndex = 9;
            btPunto.Text = ".";
            btPunto.UseVisualStyleBackColor = false;
            btPunto.Click += btPunto_Click;
            // 
            // btNum7
            // 
            btNum7.BackColor = SystemColors.ScrollBar;
            btNum7.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum7.ForeColor = SystemColors.ButtonHighlight;
            btNum7.Location = new Point(10, 196);
            btNum7.Margin = new Padding(3, 2, 3, 2);
            btNum7.Name = "btNum7";
            btNum7.Size = new Size(62, 40);
            btNum7.TabIndex = 10;
            btNum7.Text = "7";
            btNum7.UseVisualStyleBackColor = false;
            btNum7.Click += btNum7_Click;
            // 
            // btNum0
            // 
            btNum0.BackColor = SystemColors.ScrollBar;
            btNum0.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum0.ForeColor = SystemColors.ButtonHighlight;
            btNum0.Location = new Point(10, 331);
            btNum0.Margin = new Padding(3, 2, 3, 2);
            btNum0.Name = "btNum0";
            btNum0.Size = new Size(59, 40);
            btNum0.TabIndex = 11;
            btNum0.Text = "0";
            btNum0.UseVisualStyleBackColor = false;
            btNum0.Click += btNum0_Click;
            // 
            // btNum6
            // 
            btNum6.BackColor = SystemColors.ScrollBar;
            btNum6.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum6.ForeColor = SystemColors.ButtonHighlight;
            btNum6.Location = new Point(190, 241);
            btNum6.Margin = new Padding(3, 2, 3, 2);
            btNum6.Name = "btNum6";
            btNum6.Size = new Size(62, 40);
            btNum6.TabIndex = 12;
            btNum6.Text = "6";
            btNum6.UseVisualStyleBackColor = false;
            btNum6.Click += btNum6_Click;
            // 
            // btNum5
            // 
            btNum5.BackColor = SystemColors.ScrollBar;
            btNum5.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum5.ForeColor = SystemColors.ButtonHighlight;
            btNum5.Location = new Point(105, 241);
            btNum5.Margin = new Padding(3, 2, 3, 2);
            btNum5.Name = "btNum5";
            btNum5.Size = new Size(62, 40);
            btNum5.TabIndex = 13;
            btNum5.Text = "5";
            btNum5.UseVisualStyleBackColor = false;
            btNum5.Click += btNum5_Click;
            // 
            // btNum9
            // 
            btNum9.BackColor = SystemColors.ScrollBar;
            btNum9.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum9.ForeColor = SystemColors.ButtonHighlight;
            btNum9.Location = new Point(190, 196);
            btNum9.Margin = new Padding(3, 2, 3, 2);
            btNum9.Name = "btNum9";
            btNum9.Size = new Size(62, 40);
            btNum9.TabIndex = 14;
            btNum9.Text = "9";
            btNum9.UseVisualStyleBackColor = false;
            btNum9.Click += btNum9_Click;
            // 
            // btNum8
            // 
            btNum8.BackColor = SystemColors.ScrollBar;
            btNum8.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum8.ForeColor = SystemColors.ButtonHighlight;
            btNum8.Location = new Point(105, 196);
            btNum8.Margin = new Padding(3, 2, 3, 2);
            btNum8.Name = "btNum8";
            btNum8.Size = new Size(62, 40);
            btNum8.TabIndex = 15;
            btNum8.Text = "8";
            btNum8.UseVisualStyleBackColor = false;
            btNum8.Click += btNum8_Click;
            // 
            // btNum4
            // 
            btNum4.BackColor = SystemColors.ScrollBar;
            btNum4.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum4.ForeColor = SystemColors.ButtonHighlight;
            btNum4.Location = new Point(10, 241);
            btNum4.Margin = new Padding(3, 2, 3, 2);
            btNum4.Name = "btNum4";
            btNum4.Size = new Size(62, 40);
            btNum4.TabIndex = 16;
            btNum4.Text = "4";
            btNum4.UseVisualStyleBackColor = false;
            btNum4.Click += btNum4_Click;
            // 
            // btNum3
            // 
            btNum3.BackColor = SystemColors.ScrollBar;
            btNum3.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum3.ForeColor = SystemColors.ButtonHighlight;
            btNum3.Location = new Point(190, 286);
            btNum3.Margin = new Padding(3, 2, 3, 2);
            btNum3.Name = "btNum3";
            btNum3.Size = new Size(62, 40);
            btNum3.TabIndex = 17;
            btNum3.Text = "3";
            btNum3.UseVisualStyleBackColor = false;
            btNum3.Click += btNum3_Click;
            // 
            // btNum2
            // 
            btNum2.BackColor = SystemColors.ScrollBar;
            btNum2.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btNum2.ForeColor = SystemColors.ButtonHighlight;
            btNum2.Location = new Point(105, 286);
            btNum2.Margin = new Padding(3, 2, 3, 2);
            btNum2.Name = "btNum2";
            btNum2.Size = new Size(62, 40);
            btNum2.TabIndex = 18;
            btNum2.Text = "2";
            btNum2.UseVisualStyleBackColor = false;
            btNum2.Click += btNum2_Click;
            // 
            // btExponencial
            // 
            btExponencial.BackColor = Color.Fuchsia;
            btExponencial.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btExponencial.ForeColor = SystemColors.ButtonHighlight;
            btExponencial.Location = new Point(10, 151);
            btExponencial.Margin = new Padding(3, 2, 3, 2);
            btExponencial.Name = "btExponencial";
            btExponencial.Size = new Size(62, 40);
            btExponencial.TabIndex = 19;
            btExponencial.Text = "x^y";
            btExponencial.UseVisualStyleBackColor = false;
            btExponencial.Click += btExponencial_Click;
            // 
            // btXCuadrado
            // 
            btXCuadrado.BackColor = Color.Fuchsia;
            btXCuadrado.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btXCuadrado.ForeColor = SystemColors.ButtonHighlight;
            btXCuadrado.Location = new Point(105, 151);
            btXCuadrado.Margin = new Padding(3, 2, 3, 2);
            btXCuadrado.Name = "btXCuadrado";
            btXCuadrado.Size = new Size(62, 40);
            btXCuadrado.TabIndex = 20;
            btXCuadrado.Text = "x^2";
            btXCuadrado.UseVisualStyleBackColor = false;
            btXCuadrado.Click += btXCuadrado_Click;
            // 
            // btUnoSobreX
            // 
            btUnoSobreX.BackColor = Color.Fuchsia;
            btUnoSobreX.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btUnoSobreX.ForeColor = SystemColors.ButtonHighlight;
            btUnoSobreX.Location = new Point(190, 151);
            btUnoSobreX.Margin = new Padding(3, 2, 3, 2);
            btUnoSobreX.Name = "btUnoSobreX";
            btUnoSobreX.Size = new Size(62, 40);
            btUnoSobreX.TabIndex = 21;
            btUnoSobreX.Text = "1/x";
            btUnoSobreX.UseVisualStyleBackColor = false;
            btUnoSobreX.Click += btUnoSobreX_Click;
            // 
            // btRaizCuadrada
            // 
            btRaizCuadrada.BackColor = Color.Fuchsia;
            btRaizCuadrada.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btRaizCuadrada.ForeColor = SystemColors.ButtonHighlight;
            btRaizCuadrada.Location = new Point(10, 106);
            btRaizCuadrada.Margin = new Padding(3, 2, 3, 2);
            btRaizCuadrada.Name = "btRaizCuadrada";
            btRaizCuadrada.Size = new Size(59, 40);
            btRaizCuadrada.TabIndex = 22;
            btRaizCuadrada.Text = "√";
            btRaizCuadrada.UseVisualStyleBackColor = false;
            btRaizCuadrada.Click += btRaizCuadrada_Click;
            // 
            // btMemoryClear
            // 
            btMemoryClear.BackColor = Color.Fuchsia;
            btMemoryClear.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMemoryClear.ForeColor = SystemColors.ButtonHighlight;
            btMemoryClear.Location = new Point(10, 61);
            btMemoryClear.Margin = new Padding(3, 2, 3, 2);
            btMemoryClear.Name = "btMemoryClear";
            btMemoryClear.Size = new Size(59, 40);
            btMemoryClear.TabIndex = 23;
            btMemoryClear.Text = "MC";
            btMemoryClear.UseVisualStyleBackColor = false;
            btMemoryClear.Click += btMemoryClear_Click;
            // 
            // btMemoryRecall
            // 
            btMemoryRecall.BackColor = Color.Fuchsia;
            btMemoryRecall.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMemoryRecall.ForeColor = SystemColors.ButtonHighlight;
            btMemoryRecall.Location = new Point(74, 61);
            btMemoryRecall.Margin = new Padding(3, 2, 3, 2);
            btMemoryRecall.Name = "btMemoryRecall";
            btMemoryRecall.Size = new Size(59, 40);
            btMemoryRecall.TabIndex = 24;
            btMemoryRecall.Text = "MR";
            btMemoryRecall.UseVisualStyleBackColor = false;
            btMemoryRecall.Click += btMemoryRecall_Click;
            // 
            // btMemoryAdd
            // 
            btMemoryAdd.BackColor = Color.Fuchsia;
            btMemoryAdd.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMemoryAdd.ForeColor = SystemColors.ButtonHighlight;
            btMemoryAdd.Location = new Point(138, 61);
            btMemoryAdd.Margin = new Padding(3, 2, 3, 2);
            btMemoryAdd.Name = "btMemoryAdd";
            btMemoryAdd.Size = new Size(59, 40);
            btMemoryAdd.TabIndex = 25;
            btMemoryAdd.Text = "M+";
            btMemoryAdd.UseVisualStyleBackColor = false;
            btMemoryAdd.Click += btMemoryAdd_Click;
            // 
            // btpi
            // 
            btpi.BackColor = Color.Fuchsia;
            btpi.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btpi.ForeColor = SystemColors.ButtonHighlight;
            btpi.Location = new Point(105, 105);
            btpi.Margin = new Padding(3, 2, 3, 2);
            btpi.Name = "btpi";
            btpi.Size = new Size(59, 40);
            btpi.TabIndex = 26;
            btpi.Text = "π";
            btpi.UseVisualStyleBackColor = false;
            btpi.Click += btMemoryStore_Click;
            // 
            // btMemorySubstract
            // 
            btMemorySubstract.BackColor = Color.Fuchsia;
            btMemorySubstract.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btMemorySubstract.ForeColor = SystemColors.ButtonHighlight;
            btMemorySubstract.Location = new Point(202, 61);
            btMemorySubstract.Margin = new Padding(3, 2, 3, 2);
            btMemorySubstract.Name = "btMemorySubstract";
            btMemorySubstract.Size = new Size(59, 40);
            btMemorySubstract.TabIndex = 27;
            btMemorySubstract.Text = "M-";
            btMemorySubstract.UseVisualStyleBackColor = false;
            btMemorySubstract.Click += btMemorySubstract_Click;
            // 
            // btexpo
            // 
            btexpo.BackColor = Color.Fuchsia;
            btexpo.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btexpo.ForeColor = SystemColors.ButtonHighlight;
            btexpo.Location = new Point(193, 107);
            btexpo.Margin = new Padding(3, 2, 3, 2);
            btexpo.Name = "btexpo";
            btexpo.Size = new Size(59, 40);
            btexpo.TabIndex = 28;
            btexpo.Text = "^";
            btexpo.UseVisualStyleBackColor = false;
            btexpo.Click += btexpo_Click;
            // 
            // log
            // 
            log.BackColor = Color.Fuchsia;
            log.Font = new Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            log.ForeColor = SystemColors.ButtonHighlight;
            log.Location = new Point(193, 331);
            log.Margin = new Padding(3, 2, 3, 2);
            log.Name = "log";
            log.Size = new Size(59, 40);
            log.TabIndex = 29;
            log.Text = "Log";
            log.UseVisualStyleBackColor = false;
            log.Click += log_Click;
            // 
            // FrmCalculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 0, 64);
            ClientSize = new Size(338, 380);
            Controls.Add(log);
            Controls.Add(btexpo);
            Controls.Add(btMemorySubstract);
            Controls.Add(btpi);
            Controls.Add(btMemoryAdd);
            Controls.Add(btMemoryRecall);
            Controls.Add(btMemoryClear);
            Controls.Add(btRaizCuadrada);
            Controls.Add(btUnoSobreX);
            Controls.Add(btXCuadrado);
            Controls.Add(btExponencial);
            Controls.Add(btNum2);
            Controls.Add(btNum3);
            Controls.Add(btNum4);
            Controls.Add(btNum8);
            Controls.Add(btNum9);
            Controls.Add(btNum5);
            Controls.Add(btNum6);
            Controls.Add(btNum0);
            Controls.Add(btNum7);
            Controls.Add(btPunto);
            Controls.Add(btNum1);
            Controls.Add(btMultiplicacion);
            Controls.Add(btDivision);
            Controls.Add(btBackspace);
            Controls.Add(btReset);
            Controls.Add(btIgual);
            Controls.Add(btMenos);
            Controls.Add(btMas);
            Controls.Add(ctPantalla);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FrmCalculadora";
            Text = "Form1";
            Load += FrmCalculadora_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ctPantalla;
		private Button btMas;
		private Button btMenos;
		private Button btIgual;
		private Button btReset;
		private Button btBackspace;
		private Button btDivision;
		private Button btMultiplicacion;
		private Button btNum1;
		private Button btPunto;
		private Button btNum7;
		private Button btNum0;
		private Button btNum6;
		private Button btNum5;
		private Button btNum9;
		private Button btNum8;
		private Button btNum4;
		private Button btNum3;
		private Button btNum2;
		private Button btExponencial;
		private Button btXCuadrado;
		private Button btUnoSobreX;
		private Button btRaizCuadrada;
		private Button btMemoryClear;
		private Button btMemoryRecall;
		private Button btMemoryAdd;
		private Button btpi;
		private Button btMemorySubstract;
        private Button btexpo;
        private Button log;
    }
}
