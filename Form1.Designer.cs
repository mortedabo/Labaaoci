namespace Lab1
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
            this.pbOriginal = new System.Windows.Forms.PictureBox();
            this.pbResult = new System.Windows.Forms.PictureBox();
            this.btnLoad1 = new System.Windows.Forms.Button();
            this.btnLoad2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnSepia = new System.Windows.Forms.Button();
            this.btnGray = new System.Windows.Forms.Button();
            this.btnBlue = new System.Windows.Forms.Button();
            this.btnGreen = new System.Windows.Forms.Button();
            this.btnRed = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tbV = new System.Windows.Forms.TrackBar();
            this.tbS = new System.Windows.Forms.TrackBar();
            this.tbH = new System.Windows.Forms.TrackBar();
            this.tbContrast = new System.Windows.Forms.TrackBar();
            this.tbBrightness = new System.Windows.Forms.TrackBar();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnXor = new System.Windows.Forms.Button();
            this.btnIntersection = new System.Windows.Forms.Button();
            this.btnUnion = new System.Windows.Forms.Button();
            this.btnMedian = new System.Windows.Forms.Button();
            this.btnWindowFilter = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbResult)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbH)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrightness)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbOriginal
            // 
            this.pbOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbOriginal.Location = new System.Drawing.Point(10, 10);
            this.pbOriginal.Name = "pbOriginal";
            this.pbOriginal.Size = new System.Drawing.Size(500, 350);
            this.pbOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbOriginal.TabIndex = 2;
            this.pbOriginal.TabStop = false;
            // 
            // pbResult
            // 
            this.pbResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbResult.Location = new System.Drawing.Point(530, 10);
            this.pbResult.Name = "pbResult";
            this.pbResult.Size = new System.Drawing.Size(500, 350);
            this.pbResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbResult.TabIndex = 2;
            this.pbResult.TabStop = false;
            // 
            // btnLoad1
            // 
            this.btnLoad1.Location = new System.Drawing.Point(20, 30);
            this.btnLoad1.Name = "btnLoad1";
            this.btnLoad1.Size = new System.Drawing.Size(150, 30);
            this.btnLoad1.TabIndex = 3;
            this.btnLoad1.Text = "Загрузить 1";
            this.btnLoad1.UseVisualStyleBackColor = true;
            this.btnLoad1.Click += new System.EventHandler(this.btnLoad1_Click);
            // 
            // btnLoad2
            // 
            this.btnLoad2.Location = new System.Drawing.Point(200, 30);
            this.btnLoad2.Name = "btnLoad2";
            this.btnLoad2.Size = new System.Drawing.Size(150, 30);
            this.btnLoad2.TabIndex = 4;
            this.btnLoad2.Text = "Загрузить 2";
            this.btnLoad2.UseVisualStyleBackColor = true;
            this.btnLoad2.Click += new System.EventHandler(this.btnLoad2_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLoad1);
            this.groupBox1.Controls.Add(this.btnLoad2);
            this.groupBox1.Location = new System.Drawing.Point(10, 380);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1020, 80);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Загрузка";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSepia);
            this.groupBox3.Controls.Add(this.btnGray);
            this.groupBox3.Controls.Add(this.btnBlue);
            this.groupBox3.Controls.Add(this.btnGreen);
            this.groupBox3.Controls.Add(this.btnRed);
            this.groupBox3.Location = new System.Drawing.Point(10, 470);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1020, 80);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Базовые операции";
            // 
            // btnSepia
            // 
            this.btnSepia.Location = new System.Drawing.Point(774, 30);
            this.btnSepia.Name = "btnSepia";
            this.btnSepia.Size = new System.Drawing.Size(150, 30);
            this.btnSepia.TabIndex = 4;
            this.btnSepia.Text = "Сепия";
            this.btnSepia.UseVisualStyleBackColor = true;
            this.btnSepia.Click += new System.EventHandler(this.btnSepia_Click);
            // 
            // btnGray
            // 
            this.btnGray.Location = new System.Drawing.Point(587, 30);
            this.btnGray.Name = "btnGray";
            this.btnGray.Size = new System.Drawing.Size(150, 30);
            this.btnGray.TabIndex = 3;
            this.btnGray.Text = "Черно-белое";
            this.btnGray.UseVisualStyleBackColor = true;
            this.btnGray.Click += new System.EventHandler(this.btnGray_Click);
            // 
            // btnBlue
            // 
            this.btnBlue.Location = new System.Drawing.Point(391, 30);
            this.btnBlue.Name = "btnBlue";
            this.btnBlue.Size = new System.Drawing.Size(150, 30);
            this.btnBlue.TabIndex = 2;
            this.btnBlue.Text = "Синий канал";
            this.btnBlue.UseVisualStyleBackColor = true;
            this.btnBlue.Click += new System.EventHandler(this.btnBlue_Click);
            // 
            // btnGreen
            // 
            this.btnGreen.Location = new System.Drawing.Point(200, 30);
            this.btnGreen.Name = "btnGreen";
            this.btnGreen.Size = new System.Drawing.Size(150, 30);
            this.btnGreen.TabIndex = 1;
            this.btnGreen.Text = "Зеленый канал";
            this.btnGreen.UseVisualStyleBackColor = true;
            this.btnGreen.Click += new System.EventHandler(this.btnGreen_Click);
            // 
            // btnRed
            // 
            this.btnRed.Location = new System.Drawing.Point(20, 30);
            this.btnRed.Name = "btnRed";
            this.btnRed.Size = new System.Drawing.Size(150, 30);
            this.btnRed.TabIndex = 0;
            this.btnRed.Text = "Красный канал";
            this.btnRed.UseVisualStyleBackColor = true;
            this.btnRed.Click += new System.EventHandler(this.btnRed_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.btnWindowFilter);
            this.groupBox4.Controls.Add(this.btnMedian);
            this.groupBox4.Controls.Add(this.tbV);
            this.groupBox4.Controls.Add(this.tbS);
            this.groupBox4.Controls.Add(this.tbH);
            this.groupBox4.Controls.Add(this.tbContrast);
            this.groupBox4.Controls.Add(this.tbBrightness);
            this.groupBox4.Location = new System.Drawing.Point(10, 560);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1020, 135);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Фильтры";
            // 
            // tbV
            // 
            this.tbV.Location = new System.Drawing.Point(537, 32);
            this.tbV.Maximum = 255;
            this.tbV.Name = "tbV";
            this.tbV.Size = new System.Drawing.Size(104, 45);
            this.tbV.TabIndex = 6;
            this.tbV.Scroll += new System.EventHandler(this.tbV_Scroll);
            // 
            // tbS
            // 
            this.tbS.Location = new System.Drawing.Point(427, 32);
            this.tbS.Maximum = 255;
            this.tbS.Name = "tbS";
            this.tbS.Size = new System.Drawing.Size(104, 45);
            this.tbS.TabIndex = 5;
            this.tbS.Scroll += new System.EventHandler(this.tbS_Scroll);
            // 
            // tbH
            // 
            this.tbH.Location = new System.Drawing.Point(292, 34);
            this.tbH.Maximum = 180;
            this.tbH.Name = "tbH";
            this.tbH.Size = new System.Drawing.Size(104, 45);
            this.tbH.TabIndex = 4;
            this.tbH.Scroll += new System.EventHandler(this.tbH_Scroll);
            // 
            // tbContrast
            // 
            this.tbContrast.Location = new System.Drawing.Point(156, 35);
            this.tbContrast.Maximum = 100;
            this.tbContrast.Minimum = -100;
            this.tbContrast.Name = "tbContrast";
            this.tbContrast.Size = new System.Drawing.Size(104, 45);
            this.tbContrast.TabIndex = 3;
            this.tbContrast.Scroll += new System.EventHandler(this.tbContrast_Scroll);
            // 
            // tbBrightness
            // 
            this.tbBrightness.Location = new System.Drawing.Point(20, 35);
            this.tbBrightness.Maximum = 100;
            this.tbBrightness.Minimum = -100;
            this.tbBrightness.Name = "tbBrightness";
            this.tbBrightness.Size = new System.Drawing.Size(104, 45);
            this.tbBrightness.TabIndex = 2;
            this.tbBrightness.Scroll += new System.EventHandler(this.tbBrightness_Scroll);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnXor);
            this.groupBox2.Controls.Add(this.btnIntersection);
            this.groupBox2.Controls.Add(this.btnUnion);
            this.groupBox2.Location = new System.Drawing.Point(12, 701);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1020, 80);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Логика";
            // 
            // btnXor
            // 
            this.btnXor.Location = new System.Drawing.Point(391, 32);
            this.btnXor.Name = "btnXor";
            this.btnXor.Size = new System.Drawing.Size(150, 30);
            this.btnXor.TabIndex = 2;
            this.btnXor.Text = "Исключение";
            this.btnXor.UseVisualStyleBackColor = true;
            this.btnXor.Click += new System.EventHandler(this.btnXor_Click);
            // 
            // btnIntersection
            // 
            this.btnIntersection.Location = new System.Drawing.Point(200, 32);
            this.btnIntersection.Name = "btnIntersection";
            this.btnIntersection.Size = new System.Drawing.Size(150, 30);
            this.btnIntersection.TabIndex = 1;
            this.btnIntersection.Text = "Пересечение";
            this.btnIntersection.UseVisualStyleBackColor = true;
            this.btnIntersection.Click += new System.EventHandler(this.btnIntersection_Click);
            // 
            // btnUnion
            // 
            this.btnUnion.Location = new System.Drawing.Point(20, 32);
            this.btnUnion.Name = "btnUnion";
            this.btnUnion.Size = new System.Drawing.Size(150, 30);
            this.btnUnion.TabIndex = 0;
            this.btnUnion.Text = "Объединение";
            this.btnUnion.UseVisualStyleBackColor = true;
            this.btnUnion.Click += new System.EventHandler(this.btnUnion_Click);
            // 
            // btnMedian
            // 
            this.btnMedian.Location = new System.Drawing.Point(32, 85);
            this.btnMedian.Name = "btnMedian";
            this.btnMedian.Size = new System.Drawing.Size(150, 30);
            this.btnMedian.TabIndex = 7;
            this.btnMedian.Text = "Медианный фильтр";
            this.btnMedian.UseVisualStyleBackColor = true;
            this.btnMedian.Click += new System.EventHandler(this.btnMedian_Click);
            // 
            // btnWindowFilter
            // 
            this.btnWindowFilter.Location = new System.Drawing.Point(200, 85);
            this.btnWindowFilter.Name = "btnWindowFilter";
            this.btnWindowFilter.Size = new System.Drawing.Size(150, 30);
            this.btnWindowFilter.TabIndex = 3;
            this.btnWindowFilter.Text = "Оконный фильтр";
            this.btnWindowFilter.UseVisualStyleBackColor = true;
            this.btnWindowFilter.Click += new System.EventHandler(this.btnWindowFilter_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Яркость";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(170, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Контраст";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(337, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "H";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(470, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(14, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "S";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(581, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(14, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "V";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 868);
            this.Controls.Add(this.pbResult);
            this.Controls.Add(this.pbOriginal);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Обработка изображений";
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbResult)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbH)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrightness)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbOriginal;
        private System.Windows.Forms.PictureBox pbResult;
        private System.Windows.Forms.Button btnLoad1;
        private System.Windows.Forms.Button btnLoad2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSepia;
        private System.Windows.Forms.Button btnGray;
        private System.Windows.Forms.Button btnBlue;
        private System.Windows.Forms.Button btnGreen;
        private System.Windows.Forms.Button btnRed;
        private System.Windows.Forms.Button btnXor;
        private System.Windows.Forms.Button btnIntersection;
        private System.Windows.Forms.Button btnUnion;
        private System.Windows.Forms.TrackBar tbContrast;
        private System.Windows.Forms.TrackBar tbBrightness;
        private System.Windows.Forms.TrackBar tbS;
        private System.Windows.Forms.TrackBar tbH;
        private System.Windows.Forms.TrackBar tbV;
        private System.Windows.Forms.Button btnWindowFilter;
        private System.Windows.Forms.Button btnMedian;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}

