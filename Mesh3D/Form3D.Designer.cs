namespace Mesh3D
{
    partial class Form3D
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.panel = new System.Windows.Forms.Panel();
            this.buttonInputFiles = new System.Windows.Forms.Button();
            this.buttonInputBase = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.labelCountMesh = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.checkBoxSample = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonShell = new System.Windows.Forms.Button();
            this.buttonSection = new System.Windows.Forms.Button();
            this.buttonWire = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonBruteForce = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonIsomorphism = new System.Windows.Forms.Button();
            this.buttonAssignment = new System.Windows.Forms.Button();
            this.checkBoxBuiltGuides = new System.Windows.Forms.CheckBox();
            this.checkBoxKnownGuides = new System.Windows.Forms.CheckBox();
            this.checkBoxFigure = new System.Windows.Forms.CheckBox();
            this.checkBoxFinishMesh = new System.Windows.Forms.CheckBox();
            this.checkBoxStartMesh = new System.Windows.Forms.CheckBox();
            this.checkBoxAxes = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(25)))));
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(1283, 690);
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            this.pictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseDown);
            this.pictureBox.MouseEnter += new System.EventHandler(this.pictureBox_MouseEnter);
            this.pictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseMove);
            this.pictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseUp);
            this.pictureBox.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.pictureBox_MouseWheel);
            this.pictureBox.Resize += new System.EventHandler(this.pictureBox_Resize);
            // 
            // panel
            // 
            this.panel.BackColor = System.Drawing.Color.White;
            this.panel.Controls.Add(this.buttonInputFiles);
            this.panel.Controls.Add(this.buttonInputBase);
            this.panel.Controls.Add(this.label7);
            this.panel.Controls.Add(this.labelCountMesh);
            this.panel.Controls.Add(this.label6);
            this.panel.Controls.Add(this.label5);
            this.panel.Controls.Add(this.textBox2);
            this.panel.Controls.Add(this.label4);
            this.panel.Controls.Add(this.textBox1);
            this.panel.Controls.Add(this.checkBoxSample);
            this.panel.Controls.Add(this.label3);
            this.panel.Controls.Add(this.buttonShell);
            this.panel.Controls.Add(this.buttonSection);
            this.panel.Controls.Add(this.buttonWire);
            this.panel.Controls.Add(this.label2);
            this.panel.Controls.Add(this.buttonBruteForce);
            this.panel.Controls.Add(this.label1);
            this.panel.Controls.Add(this.buttonIsomorphism);
            this.panel.Controls.Add(this.buttonAssignment);
            this.panel.Controls.Add(this.checkBoxBuiltGuides);
            this.panel.Controls.Add(this.checkBoxKnownGuides);
            this.panel.Controls.Add(this.checkBoxFigure);
            this.panel.Controls.Add(this.checkBoxFinishMesh);
            this.panel.Controls.Add(this.checkBoxStartMesh);
            this.panel.Controls.Add(this.checkBoxAxes);
            this.panel.Location = new System.Drawing.Point(917, 9);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(357, 669);
            this.panel.TabIndex = 1;
            // 
            // buttonInputFiles
            // 
            this.buttonInputFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonInputFiles.Location = new System.Drawing.Point(199, 234);
            this.buttonInputFiles.Name = "buttonInputFiles";
            this.buttonInputFiles.Size = new System.Drawing.Size(148, 25);
            this.buttonInputFiles.TabIndex = 25;
            this.buttonInputFiles.Text = "Files";
            this.buttonInputFiles.UseVisualStyleBackColor = true;
            this.buttonInputFiles.Click += new System.EventHandler(this.buttonInputFiles_Click);
            // 
            // buttonInputBase
            // 
            this.buttonInputBase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonInputBase.Location = new System.Drawing.Point(199, 203);
            this.buttonInputBase.Name = "buttonInputBase";
            this.buttonInputBase.Size = new System.Drawing.Size(149, 25);
            this.buttonInputBase.TabIndex = 24;
            this.buttonInputBase.Text = "Example";
            this.buttonInputBase.UseVisualStyleBackColor = true;
            this.buttonInputBase.Click += new System.EventHandler(this.buttonInputBase_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(246, 175);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 24);
            this.label7.TabIndex = 23;
            this.label7.Text = "Input";
            // 
            // labelCountMesh
            // 
            this.labelCountMesh.AutoSize = true;
            this.labelCountMesh.Location = new System.Drawing.Point(308, 143);
            this.labelCountMesh.Name = "labelCountMesh";
            this.labelCountMesh.Size = new System.Drawing.Size(35, 13);
            this.labelCountMesh.TabIndex = 22;
            this.labelCountMesh.Text = "label7";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(263, 142);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 16);
            this.label6.TabIndex = 21;
            this.label6.Text = "out of";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(184, 142);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 16);
            this.label5.TabIndex = 20;
            this.label5.Text = "to";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(208, 140);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(49, 20);
            this.textBox2.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(16, 142);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 16);
            this.label4.TabIndex = 18;
            this.label4.Text = "For Section: from";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(129, 140);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(49, 20);
            this.textBox1.TabIndex = 17;
            // 
            // checkBoxSample
            // 
            this.checkBoxSample.AutoSize = true;
            this.checkBoxSample.Checked = true;
            this.checkBoxSample.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxSample.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxSample.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxSample.Location = new System.Drawing.Point(19, 280);
            this.checkBoxSample.Name = "checkBoxSample";
            this.checkBoxSample.Size = new System.Drawing.Size(70, 20);
            this.checkBoxSample.TabIndex = 16;
            this.checkBoxSample.Text = "Sample";
            this.checkBoxSample.UseVisualStyleBackColor = true;
            this.checkBoxSample.CheckedChanged += new System.EventHandler(this.checkBoxSample_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(45, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 24);
            this.label3.TabIndex = 15;
            this.label3.Text = "Rendering";
            // 
            // buttonShell
            // 
            this.buttonShell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonShell.Location = new System.Drawing.Point(199, 78);
            this.buttonShell.Name = "buttonShell";
            this.buttonShell.Size = new System.Drawing.Size(148, 25);
            this.buttonShell.TabIndex = 14;
            this.buttonShell.Text = "Shell";
            this.buttonShell.UseVisualStyleBackColor = true;
            this.buttonShell.Click += new System.EventHandler(this.buttonShell_Click);
            // 
            // buttonSection
            // 
            this.buttonSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSection.Location = new System.Drawing.Point(199, 109);
            this.buttonSection.Name = "buttonSection";
            this.buttonSection.Size = new System.Drawing.Size(148, 25);
            this.buttonSection.TabIndex = 13;
            this.buttonSection.Text = "Section";
            this.buttonSection.UseVisualStyleBackColor = true;
            this.buttonSection.Click += new System.EventHandler(this.buttonSection_Click);
            // 
            // buttonWire
            // 
            this.buttonWire.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonWire.Location = new System.Drawing.Point(199, 47);
            this.buttonWire.Name = "buttonWire";
            this.buttonWire.Size = new System.Drawing.Size(149, 25);
            this.buttonWire.TabIndex = 12;
            this.buttonWire.Text = "Wire";
            this.buttonWire.UseVisualStyleBackColor = true;
            this.buttonWire.Click += new System.EventHandler(this.buttonWire_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(241, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 24);
            this.label2.TabIndex = 11;
            this.label2.Text = "Mode";
            // 
            // buttonBruteForce
            // 
            this.buttonBruteForce.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonBruteForce.Location = new System.Drawing.Point(19, 47);
            this.buttonBruteForce.Name = "buttonBruteForce";
            this.buttonBruteForce.Size = new System.Drawing.Size(149, 25);
            this.buttonBruteForce.TabIndex = 10;
            this.buttonBruteForce.Text = "Brute Force";
            this.buttonBruteForce.UseVisualStyleBackColor = true;
            this.buttonBruteForce.Click += new System.EventHandler(this.buttonBruteForce_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(51, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 24);
            this.label1.TabIndex = 9;
            this.label1.Text = "Matching";
            // 
            // buttonIsomorphism
            // 
            this.buttonIsomorphism.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonIsomorphism.Location = new System.Drawing.Point(19, 109);
            this.buttonIsomorphism.Name = "buttonIsomorphism";
            this.buttonIsomorphism.Size = new System.Drawing.Size(149, 25);
            this.buttonIsomorphism.TabIndex = 8;
            this.buttonIsomorphism.Text = "Isomorphism";
            this.buttonIsomorphism.UseVisualStyleBackColor = true;
            this.buttonIsomorphism.Click += new System.EventHandler(this.buttonIsomorphism_Click);
            // 
            // buttonAssignment
            // 
            this.buttonAssignment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAssignment.Location = new System.Drawing.Point(19, 78);
            this.buttonAssignment.Name = "buttonAssignment";
            this.buttonAssignment.Size = new System.Drawing.Size(149, 25);
            this.buttonAssignment.TabIndex = 7;
            this.buttonAssignment.Text = "Assignment";
            this.buttonAssignment.UseVisualStyleBackColor = true;
            this.buttonAssignment.Click += new System.EventHandler(this.buttonAssignment_Click);
            // 
            // checkBoxBuiltGuides
            // 
            this.checkBoxBuiltGuides.AutoSize = true;
            this.checkBoxBuiltGuides.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxBuiltGuides.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxBuiltGuides.Location = new System.Drawing.Point(91, 280);
            this.checkBoxBuiltGuides.Name = "checkBoxBuiltGuides";
            this.checkBoxBuiltGuides.Size = new System.Drawing.Size(91, 20);
            this.checkBoxBuiltGuides.TabIndex = 6;
            this.checkBoxBuiltGuides.Text = "BuiltGuides";
            this.checkBoxBuiltGuides.UseVisualStyleBackColor = true;
            this.checkBoxBuiltGuides.CheckedChanged += new System.EventHandler(this.checkBoxBuiltGuides_CheckedChanged);
            // 
            // checkBoxKnownGuides
            // 
            this.checkBoxKnownGuides.AutoSize = true;
            this.checkBoxKnownGuides.Checked = true;
            this.checkBoxKnownGuides.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxKnownGuides.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxKnownGuides.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxKnownGuides.Location = new System.Drawing.Point(91, 254);
            this.checkBoxKnownGuides.Name = "checkBoxKnownGuides";
            this.checkBoxKnownGuides.Size = new System.Drawing.Size(105, 20);
            this.checkBoxKnownGuides.TabIndex = 5;
            this.checkBoxKnownGuides.Text = "KnownGuides";
            this.checkBoxKnownGuides.UseVisualStyleBackColor = true;
            this.checkBoxKnownGuides.CheckedChanged += new System.EventHandler(this.checkBoxKnownGuides_CheckedChanged);
            // 
            // checkBoxFigure
            // 
            this.checkBoxFigure.AutoSize = true;
            this.checkBoxFigure.Checked = true;
            this.checkBoxFigure.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxFigure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxFigure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxFigure.Location = new System.Drawing.Point(19, 254);
            this.checkBoxFigure.Name = "checkBoxFigure";
            this.checkBoxFigure.Size = new System.Drawing.Size(61, 20);
            this.checkBoxFigure.TabIndex = 4;
            this.checkBoxFigure.Text = "Figure";
            this.checkBoxFigure.UseVisualStyleBackColor = true;
            this.checkBoxFigure.CheckedChanged += new System.EventHandler(this.checkBoxFigure_CheckedChanged);
            // 
            // checkBoxFinishMesh
            // 
            this.checkBoxFinishMesh.AutoSize = true;
            this.checkBoxFinishMesh.Checked = true;
            this.checkBoxFinishMesh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxFinishMesh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxFinishMesh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxFinishMesh.Location = new System.Drawing.Point(91, 228);
            this.checkBoxFinishMesh.Name = "checkBoxFinishMesh";
            this.checkBoxFinishMesh.Size = new System.Drawing.Size(91, 20);
            this.checkBoxFinishMesh.TabIndex = 3;
            this.checkBoxFinishMesh.Text = "FinishMesh";
            this.checkBoxFinishMesh.UseVisualStyleBackColor = true;
            this.checkBoxFinishMesh.CheckedChanged += new System.EventHandler(this.checkBoxFinishMesh_CheckedChanged);
            // 
            // checkBoxStartMesh
            // 
            this.checkBoxStartMesh.AutoSize = true;
            this.checkBoxStartMesh.Checked = true;
            this.checkBoxStartMesh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxStartMesh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxStartMesh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxStartMesh.Location = new System.Drawing.Point(91, 203);
            this.checkBoxStartMesh.Name = "checkBoxStartMesh";
            this.checkBoxStartMesh.Size = new System.Drawing.Size(79, 19);
            this.checkBoxStartMesh.TabIndex = 2;
            this.checkBoxStartMesh.Text = "StartMesh";
            this.checkBoxStartMesh.UseVisualStyleBackColor = true;
            this.checkBoxStartMesh.CheckedChanged += new System.EventHandler(this.checkBoxStartMesh_CheckedChanged);
            // 
            // checkBoxAxes
            // 
            this.checkBoxAxes.AutoSize = true;
            this.checkBoxAxes.Checked = true;
            this.checkBoxAxes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAxes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxAxes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxAxes.Location = new System.Drawing.Point(19, 228);
            this.checkBoxAxes.Name = "checkBoxAxes";
            this.checkBoxAxes.Size = new System.Drawing.Size(53, 20);
            this.checkBoxAxes.TabIndex = 1;
            this.checkBoxAxes.Text = "Axes";
            this.checkBoxAxes.UseVisualStyleBackColor = true;
            this.checkBoxAxes.CheckedChanged += new System.EventHandler(this.checkBoxAxes_CheckedChanged);
            // 
            // Form3D
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(5)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(1283, 690);
            this.Controls.Add(this.panel);
            this.Controls.Add(this.pictureBox);
            this.Name = "Form3D";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.CheckBox checkBoxBuiltGuides;
        private System.Windows.Forms.CheckBox checkBoxKnownGuides;
        private System.Windows.Forms.CheckBox checkBoxFigure;
        private System.Windows.Forms.CheckBox checkBoxFinishMesh;
        private System.Windows.Forms.CheckBox checkBoxStartMesh;
        private System.Windows.Forms.CheckBox checkBoxAxes;
        private System.Windows.Forms.Button buttonAssignment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonIsomorphism;
        private System.Windows.Forms.Button buttonBruteForce;
        private System.Windows.Forms.Button buttonShell;
        private System.Windows.Forms.Button buttonSection;
        private System.Windows.Forms.Button buttonWire;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBoxSample;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label labelCountMesh;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonInputFiles;
        private System.Windows.Forms.Button buttonInputBase;
    }
}

