namespace Logistics_delivery_calculator
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.To_ComboBox = new System.Windows.Forms.ComboBox();
            this.From_ComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.volume_TextBox = new System.Windows.Forms.TextBox();
            this.weight_TextBox = new System.Windows.Forms.TextBox();
            this.type_ComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.transport_ComboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.value_TextBox = new System.Windows.Forms.TextBox();
            this.Customs_clearance_CheckBox = new System.Windows.Forms.CheckBox();
            this.insurance_CheckBox = new System.Windows.Forms.CheckBox();
            this.exspres_CheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label9 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.time_label = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.suma_label = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.calculate_Button = new System.Windows.Forms.Button();
            this.clear_button = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.To_ComboBox);
            this.groupBox1.Controls.Add(this.From_ComboBox);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(12, 44);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(286, 211);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Машрут";
            // 
            // To_ComboBox
            // 
            this.To_ComboBox.FormattingEnabled = true;
            this.To_ComboBox.Items.AddRange(new object[] {
            "Київ",
            "Одеса",
            "Львів",
            "Харків",
            "Дніпро ",
            "Запоріжжя ",
            "Вінниця ",
            "Житомир ",
            "Чернігів ",
            "Полтава",
            "Черкаси ",
            "Суми ",
            "Херсон ",
            "Миколаїв",
            "Івано-Франківськ ",
            "Тернопіль ",
            "Рівне ",
            "Луцьк ",
            "Ужгород ",
            "Кропивницьк ",
            "Чернівці ",
            "",
            "Варшава ",
            "Берлін ",
            "Прага ",
            "Париж",
            "Лондон",
            "Рим ",
            "Мадрит ",
            "Вашингтон ",
            "Оттава ",
            "Пекін ",
            "Токіо ",
            "Анкара ",
            "Астана ",
            "Будапешт ",
            "Відень ",
            "Бухарест ",
            "Софія ",
            "Стокгольм ",
            "Осло ",
            "Копенгаген"});
            this.To_ComboBox.Location = new System.Drawing.Point(21, 143);
            this.To_ComboBox.Name = "To_ComboBox";
            this.To_ComboBox.Size = new System.Drawing.Size(190, 33);
            this.To_ComboBox.TabIndex = 3;
            // 
            // From_ComboBox
            // 
            this.From_ComboBox.FormattingEnabled = true;
            this.From_ComboBox.Items.AddRange(new object[] {
            "Київ",
            "Одеса",
            "Львів",
            "Харків",
            "Дніпро ",
            "Запоріжжя ",
            "Вінниця ",
            "Житомир ",
            "Чернігів ",
            "Полтава",
            "Черкаси ",
            "Суми ",
            "Херсон ",
            "Миколаїв",
            "Івано-Франківськ ",
            "Тернопіль ",
            "Рівне ",
            "Луцьк ",
            "Ужгород ",
            "Кропивницьк ",
            "Чернівці ",
            "",
            "Варшава ",
            "Берлін ",
            "Прага ",
            "Париж",
            "Лондон",
            "Рим ",
            "Мадрит ",
            "Вашингтон ",
            "Оттава ",
            "Пекін ",
            "Токіо ",
            "Анкара ",
            "Астана ",
            "Будапешт ",
            "Відень ",
            "Бухарест ",
            "Софія ",
            "Стокгольм ",
            "Осло ",
            "Копенгаген"});
            this.From_ComboBox.Location = new System.Drawing.Point(21, 74);
            this.From_ComboBox.Name = "From_ComboBox";
            this.From_ComboBox.Size = new System.Drawing.Size(190, 33);
            this.From_ComboBox.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(17, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Куди:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(17, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Звідки:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.volume_TextBox);
            this.groupBox2.Controls.Add(this.weight_TextBox);
            this.groupBox2.Controls.Add(this.type_ComboBox);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(12, 252);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(286, 224);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Вантаж";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(17, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 20);
            this.label5.TabIndex = 6;
            this.label5.Text = "Тип вантажу:";
            // 
            // volume_TextBox
            // 
            this.volume_TextBox.Location = new System.Drawing.Point(119, 84);
            this.volume_TextBox.Name = "volume_TextBox";
            this.volume_TextBox.Size = new System.Drawing.Size(107, 31);
            this.volume_TextBox.TabIndex = 5;
            // 
            // weight_TextBox
            // 
            this.weight_TextBox.Location = new System.Drawing.Point(119, 37);
            this.weight_TextBox.Name = "weight_TextBox";
            this.weight_TextBox.Size = new System.Drawing.Size(107, 31);
            this.weight_TextBox.TabIndex = 4;
            // 
            // type_ComboBox
            // 
            this.type_ComboBox.FormattingEnabled = true;
            this.type_ComboBox.Items.AddRange(new object[] {
            "Звичайний",
            "Крихкий",
            "Продукти харчування",
            "Швидкопсувний"});
            this.type_ComboBox.Location = new System.Drawing.Point(21, 172);
            this.type_ComboBox.Name = "type_ComboBox";
            this.type_ComboBox.Size = new System.Drawing.Size(190, 33);
            this.type_ComboBox.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(17, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Об\'єм (м^3)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(17, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Вага (кг): ";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.transport_ComboBox);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.value_TextBox);
            this.groupBox3.Controls.Add(this.Customs_clearance_CheckBox);
            this.groupBox3.Controls.Add(this.insurance_CheckBox);
            this.groupBox3.Controls.Add(this.exspres_CheckBox);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(317, 44);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(292, 490);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Додатково";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(14, 235);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(93, 20);
            this.label10.TabIndex = 7;
            this.label10.Text = "Транспорт:";
            // 
            // transport_ComboBox
            // 
            this.transport_ComboBox.FormattingEnabled = true;
            this.transport_ComboBox.Items.AddRange(new object[] {
            "Авто",
            "Авіа",
            "Морський ",
            "Залізниця"});
            this.transport_ComboBox.Location = new System.Drawing.Point(17, 258);
            this.transport_ComboBox.Name = "transport_ComboBox";
            this.transport_ComboBox.Size = new System.Drawing.Size(190, 33);
            this.transport_ComboBox.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(14, 168);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 20);
            this.label6.TabIndex = 7;
            this.label6.Text = "Цінність (грн):";
            // 
            // value_TextBox
            // 
            this.value_TextBox.Location = new System.Drawing.Point(18, 191);
            this.value_TextBox.Name = "value_TextBox";
            this.value_TextBox.Size = new System.Drawing.Size(205, 31);
            this.value_TextBox.TabIndex = 7;
            // 
            // Customs_clearance_CheckBox
            // 
            this.Customs_clearance_CheckBox.AutoSize = true;
            this.Customs_clearance_CheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Customs_clearance_CheckBox.Location = new System.Drawing.Point(17, 120);
            this.Customs_clearance_CheckBox.Name = "Customs_clearance_CheckBox";
            this.Customs_clearance_CheckBox.Size = new System.Drawing.Size(206, 28);
            this.Customs_clearance_CheckBox.TabIndex = 2;
            this.Customs_clearance_CheckBox.Text = "Митне оформлення";
            this.Customs_clearance_CheckBox.UseVisualStyleBackColor = true;
            // 
            // insurance_CheckBox
            // 
            this.insurance_CheckBox.AutoSize = true;
            this.insurance_CheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.insurance_CheckBox.Location = new System.Drawing.Point(17, 79);
            this.insurance_CheckBox.Name = "insurance_CheckBox";
            this.insurance_CheckBox.Size = new System.Drawing.Size(145, 28);
            this.insurance_CheckBox.TabIndex = 1;
            this.insurance_CheckBox.Text = "Страхування";
            this.insurance_CheckBox.UseVisualStyleBackColor = true;
            // 
            // exspres_CheckBox
            // 
            this.exspres_CheckBox.AutoSize = true;
            this.exspres_CheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.exspres_CheckBox.Location = new System.Drawing.Point(17, 37);
            this.exspres_CheckBox.Name = "exspres_CheckBox";
            this.exspres_CheckBox.Size = new System.Drawing.Size(192, 28);
            this.exspres_CheckBox.TabIndex = 0;
            this.exspres_CheckBox.Text = "Експрес доставка";
            this.exspres_CheckBox.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dataGridView1);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.panel2);
            this.groupBox4.Controls.Add(this.panel1);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox4.Location = new System.Drawing.Point(629, 44);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(539, 490);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Результат розрахунку";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Location = new System.Drawing.Point(25, 191);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(492, 293);
            this.dataGridView1.TabIndex = 9;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Параметр";
            this.Column1.Name = "Column1";
            this.Column1.Width = 200;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Значення";
            this.Column2.Name = "Column2";
            this.Column2.Width = 150;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(21, 156);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(213, 20);
            this.label9.TabIndex = 8;
            this.label9.Text = "Детализація розрахунку";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightSeaGreen;
            this.panel2.Controls.Add(this.time_label);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(290, 37);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(227, 100);
            this.panel2.TabIndex = 1;
            // 
            // time_label
            // 
            this.time_label.AutoSize = true;
            this.time_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.time_label.Location = new System.Drawing.Point(24, 42);
            this.time_label.Name = "time_label";
            this.time_label.Size = new System.Drawing.Size(148, 31);
            this.time_label.TabIndex = 9;
            this.time_label.Text = "0 год 00 хв";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(15, 8);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(135, 24);
            this.label8.TabIndex = 8;
            this.label8.Text = "Час доставки:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.panel1.Controls.Add(this.suma_label);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Location = new System.Drawing.Point(25, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(227, 100);
            this.panel1.TabIndex = 0;
            // 
            // suma_label
            // 
            this.suma_label.AutoSize = true;
            this.suma_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.suma_label.Location = new System.Drawing.Point(26, 42);
            this.suma_label.Name = "suma_label";
            this.suma_label.Size = new System.Drawing.Size(114, 31);
            this.suma_label.TabIndex = 8;
            this.suma_label.Text = "0.00 грн";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(16, 8);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(182, 24);
            this.label7.TabIndex = 7;
            this.label7.Text = "Вартість доставки:";
            // 
            // calculate_Button
            // 
            this.calculate_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.calculate_Button.Location = new System.Drawing.Point(12, 482);
            this.calculate_Button.Name = "calculate_Button";
            this.calculate_Button.Size = new System.Drawing.Size(286, 52);
            this.calculate_Button.TabIndex = 5;
            this.calculate_Button.Text = "Розрахувати ";
            this.calculate_Button.UseVisualStyleBackColor = true;
            this.calculate_Button.Click += new System.EventHandler(this.calculate_Button_Click);
            // 
            // clear_button
            // 
            this.clear_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clear_button.Location = new System.Drawing.Point(12, 540);
            this.clear_button.Name = "clear_button";
            this.clear_button.Size = new System.Drawing.Size(286, 52);
            this.clear_button.TabIndex = 6;
            this.clear_button.Text = "Очистити";
            this.clear_button.UseVisualStyleBackColor = true;
            this.clear_button.Click += new System.EventHandler(this.clear_button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 630);
            this.Controls.Add(this.clear_button);
            this.Controls.Add(this.calculate_Button);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Логістичний калькулятор доставки";
            
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button clear_button;
        private System.Windows.Forms.Label suma_label;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label time_label;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button calculate_Button;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox transport_ComboBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox value_TextBox;
        private System.Windows.Forms.CheckBox Customs_clearance_CheckBox;
        private System.Windows.Forms.CheckBox insurance_CheckBox;
        private System.Windows.Forms.CheckBox exspres_CheckBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox volume_TextBox;
        private System.Windows.Forms.TextBox weight_TextBox;
        private System.Windows.Forms.ComboBox type_ComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox To_ComboBox;
        private System.Windows.Forms.ComboBox From_ComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}

