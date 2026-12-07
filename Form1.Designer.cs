namespace cSharp3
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
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonProcessCluster = new System.Windows.Forms.Button();
            this.buttonAddToCluster = new System.Windows.Forms.Button();
            this.listBoxCluster = new System.Windows.Forms.ListBox();
            this.labelHint = new System.Windows.Forms.Label();
            this.comboBoxObjectType = new System.Windows.Forms.ComboBox();
            this.comboBoxOperation = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxInput2 = new System.Windows.Forms.TextBox();
            this.buttonSet = new System.Windows.Forms.Button();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.btnClean = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonSaveToFile = new System.Windows.Forms.Button();
            this.buttonLoadFromFile = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 227);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 16);
            this.label5.TabIndex = 33;
            this.label5.Text = "Додатково:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(85, 255);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 16);
            this.label4.TabIndex = 32;
            this.label4.Text = "Оберіть дію:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(553, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 16);
            this.label3.TabIndex = 31;
            this.label3.Text = "Поліморфний розрахунок:";
            // 
            // buttonProcessCluster
            // 
            this.buttonProcessCluster.Location = new System.Drawing.Point(556, 208);
            this.buttonProcessCluster.Name = "buttonProcessCluster";
            this.buttonProcessCluster.Size = new System.Drawing.Size(211, 23);
            this.buttonProcessCluster.TabIndex = 30;
            this.buttonProcessCluster.Text = "Розрахувати весь кластер";
            this.buttonProcessCluster.UseVisualStyleBackColor = true;
            this.buttonProcessCluster.Click += new System.EventHandler(this.buttonProcessCluster_Click_1);
            // 
            // buttonAddToCluster
            // 
            this.buttonAddToCluster.Location = new System.Drawing.Point(556, 174);
            this.buttonAddToCluster.Name = "buttonAddToCluster";
            this.buttonAddToCluster.Size = new System.Drawing.Size(211, 23);
            this.buttonAddToCluster.TabIndex = 29;
            this.buttonAddToCluster.Text = "Додати до кластера";
            this.buttonAddToCluster.UseVisualStyleBackColor = true;
            this.buttonAddToCluster.Click += new System.EventHandler(this.buttonAddToCluster_Click_1);
            // 
            // listBoxCluster
            // 
            this.listBoxCluster.FormattingEnabled = true;
            this.listBoxCluster.ItemHeight = 16;
            this.listBoxCluster.Location = new System.Drawing.Point(511, 301);
            this.listBoxCluster.Name = "listBoxCluster";
            this.listBoxCluster.Size = new System.Drawing.Size(374, 132);
            this.listBoxCluster.TabIndex = 28;
            // 
            // labelHint
            // 
            this.labelHint.AutoSize = true;
            this.labelHint.Location = new System.Drawing.Point(87, 92);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(0, 16);
            this.labelHint.TabIndex = 27;
            // 
            // comboBoxObjectType
            // 
            this.comboBoxObjectType.FormattingEnabled = true;
            this.comboBoxObjectType.Items.AddRange(new object[] {
            "Дійсне число",
            "Комплексне число",
            "Вектор",
            "Матриця",
            "Вектор комплексних чисел"});
            this.comboBoxObjectType.Location = new System.Drawing.Point(88, 46);
            this.comboBoxObjectType.Name = "comboBoxObjectType";
            this.comboBoxObjectType.Size = new System.Drawing.Size(231, 24);
            this.comboBoxObjectType.TabIndex = 26;
            this.comboBoxObjectType.SelectedIndexChanged += new System.EventHandler(this.comboBoxOperation_SelectedIndexChanged);
            // 
            // comboBoxOperation
            // 
            this.comboBoxOperation.FormattingEnabled = true;
            this.comboBoxOperation.Items.AddRange(new object[] {
            "+",
            "-",
            "*",
            "/"});
            this.comboBoxOperation.Location = new System.Drawing.Point(90, 286);
            this.comboBoxOperation.Name = "comboBoxOperation";
            this.comboBoxOperation.Size = new System.Drawing.Size(121, 24);
            this.comboBoxOperation.TabIndex = 25;
            this.comboBoxOperation.SelectedIndexChanged += new System.EventHandler(this.comboBoxOperation_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(295, 32);
            this.label2.TabIndex = 24;
            this.label2.Text = "Введіть число:\r\n(для розрахунку норми/внесення в кластер)\r\n";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 332);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 32);
            this.label1.TabIndex = 23;
            this.label1.Text = "Введіть додаткове число\r\n(для копіювання/зміни значення/дій)\r\n";
            // 
            // textBoxInput2
            // 
            this.textBoxInput2.Location = new System.Drawing.Point(88, 389);
            this.textBoxInput2.Name = "textBoxInput2";
            this.textBoxInput2.Size = new System.Drawing.Size(199, 22);
            this.textBoxInput2.TabIndex = 22;
            // 
            // buttonSet
            // 
            this.buttonSet.Location = new System.Drawing.Point(556, 101);
            this.buttonSet.Name = "buttonSet";
            this.buttonSet.Size = new System.Drawing.Size(189, 23);
            this.buttonSet.TabIndex = 21;
            this.buttonSet.Text = "Змінити значення";
            this.buttonSet.UseVisualStyleBackColor = true;
            this.buttonSet.Click += new System.EventHandler(this.buttonSet_Click);
            // 
            // buttonCopy
            // 
            this.buttonCopy.Location = new System.Drawing.Point(556, 59);
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(189, 23);
            this.buttonCopy.TabIndex = 20;
            this.buttonCopy.Text = "Копіювати";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(236, 464);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(83, 16);
            this.labelResult.TabIndex = 19;
            this.labelResult.Text = "Результат: ";
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(88, 160);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(199, 22);
            this.textBoxInput.TabIndex = 18;
            // 
            // buttonCalculate
            // 
            this.buttonCalculate.Location = new System.Drawing.Point(57, 464);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(130, 23);
            this.buttonCalculate.TabIndex = 17;
            this.buttonCalculate.Text = "Розрахувати";
            this.buttonCalculate.UseVisualStyleBackColor = true;
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click_1);
            // 
            // btnClean
            // 
            this.btnClean.Location = new System.Drawing.Point(57, 511);
            this.btnClean.Name = "btnClean";
            this.btnClean.Size = new System.Drawing.Size(130, 23);
            this.btnClean.TabIndex = 35;
            this.btnClean.Text = "Очистити все";
            this.btnClean.UseVisualStyleBackColor = true;
            this.btnClean.Click += new System.EventHandler(this.button1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(87, 13);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(204, 16);
            this.label7.TabIndex = 36;
            this.label7.Text = "Оберіть математичний об\'єкт:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(539, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 16);
            this.label6.TabIndex = 37;
            this.label6.Text = "Додатково:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(508, 270);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(189, 16);
            this.label8.TabIndex = 38;
            this.label8.Text = "Додані об\'єкти до кластера:";
            // 
            // buttonSaveToFile
            // 
            this.buttonSaveToFile.Location = new System.Drawing.Point(800, 174);
            this.buttonSaveToFile.Name = "buttonSaveToFile";
            this.buttonSaveToFile.Size = new System.Drawing.Size(133, 23);
            this.buttonSaveToFile.TabIndex = 39;
            this.buttonSaveToFile.Text = "Зберегти у файл";
            this.buttonSaveToFile.UseVisualStyleBackColor = true;
            this.buttonSaveToFile.Click += new System.EventHandler(this.buttonSaveToFile_Click);
            // 
            // buttonLoadFromFile
            // 
            this.buttonLoadFromFile.Location = new System.Drawing.Point(800, 208);
            this.buttonLoadFromFile.Name = "buttonLoadFromFile";
            this.buttonLoadFromFile.Size = new System.Drawing.Size(133, 23);
            this.buttonLoadFromFile.TabIndex = 40;
            this.buttonLoadFromFile.Text = "Зчитати з файлу";
            this.buttonLoadFromFile.UseVisualStyleBackColor = true;
            this.buttonLoadFromFile.Click += new System.EventHandler(this.buttonLoadFromFile_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(810, 574);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(75, 23);
            this.buttonExit.TabIndex = 41;
            this.buttonExit.Text = "Вихід";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 653);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonLoadFromFile);
            this.Controls.Add(this.buttonSaveToFile);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnClean);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonProcessCluster);
            this.Controls.Add(this.buttonAddToCluster);
            this.Controls.Add(this.listBoxCluster);
            this.Controls.Add(this.labelHint);
            this.Controls.Add(this.comboBoxObjectType);
            this.Controls.Add(this.comboBoxOperation);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxInput2);
            this.Controls.Add(this.buttonSet);
            this.Controls.Add(this.buttonCopy);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.buttonCalculate);
            this.Name = "Form1";
            this.Text = "Калькулятор";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonProcessCluster;
        private System.Windows.Forms.Button buttonAddToCluster;
        private System.Windows.Forms.ListBox listBoxCluster;
        private System.Windows.Forms.Label labelHint;
        private System.Windows.Forms.ComboBox comboBoxObjectType;
        private System.Windows.Forms.ComboBox comboBoxOperation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxInput2;
        private System.Windows.Forms.Button buttonSet;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxInput;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Button btnClean;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonSaveToFile;
        private System.Windows.Forms.Button buttonLoadFromFile;
        private System.Windows.Forms.Button buttonExit;
    }
}

