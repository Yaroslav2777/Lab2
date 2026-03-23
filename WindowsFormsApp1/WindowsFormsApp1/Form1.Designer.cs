namespace WindowsFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabFood = new System.Windows.Forms.TabPage();
            this.tabDrinks = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.numHam = new System.Windows.Forms.NumericUpDown();
            this.numCheese = new System.Windows.Forms.NumericUpDown();
            this.numBigMac = new System.Windows.Forms.NumericUpDown();
            this.txtPriceHam = new System.Windows.Forms.TextBox();
            this.txtPriceCheese = new System.Windows.Forms.TextBox();
            this.txtPriceBigMac = new System.Windows.Forms.TextBox();
            this.txtPriceCola = new System.Windows.Forms.TextBox();
            this.txtPriceCoffee = new System.Windows.Forms.TextBox();
            this.txtPriceTea = new System.Windows.Forms.TextBox();
            this.numCola = new System.Windows.Forms.NumericUpDown();
            this.numCoffee = new System.Windows.Forms.NumericUpDown();
            this.numTea = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabFood.SuspendLayout();
            this.tabDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheese)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBigMac)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCola)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCoffee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.buttonPanel.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabFood);
            this.tabControl.Controls.Add(this.tabDrinks);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(776, 426);
            this.tabControl.TabIndex = 0;
            // 
            // tabFood
            // 
            this.tabFood.Controls.Add(this.label8);
            this.tabFood.Controls.Add(this.label7);
            this.tabFood.Controls.Add(this.buttonPanel);
            this.tabFood.Controls.Add(this.pictureBox1);
            this.tabFood.Controls.Add(this.txtPriceBigMac);
            this.tabFood.Controls.Add(this.txtPriceCheese);
            this.tabFood.Controls.Add(this.txtPriceHam);
            this.tabFood.Controls.Add(this.numBigMac);
            this.tabFood.Controls.Add(this.numCheese);
            this.tabFood.Controls.Add(this.numHam);
            this.tabFood.Controls.Add(this.label3);
            this.tabFood.Controls.Add(this.label2);
            this.tabFood.Controls.Add(this.label1);
            this.tabFood.Location = new System.Drawing.Point(4, 22);
            this.tabFood.Name = "tabFood";
            this.tabFood.Padding = new System.Windows.Forms.Padding(3);
            this.tabFood.Size = new System.Drawing.Size(768, 400);
            this.tabFood.TabIndex = 0;
            this.tabFood.Text = "Їжа";
            this.tabFood.UseVisualStyleBackColor = true;
            this.tabFood.Click += new System.EventHandler(this.tabFood_Click);
            // 
            // tabDrinks
            // 
            this.tabDrinks.Controls.Add(this.label9);
            this.tabDrinks.Controls.Add(this.label10);
            this.tabDrinks.Controls.Add(this.flowLayoutPanel1);
            this.tabDrinks.Controls.Add(this.pictureBox2);
            this.tabDrinks.Controls.Add(this.txtPriceCola);
            this.tabDrinks.Controls.Add(this.txtPriceCoffee);
            this.tabDrinks.Controls.Add(this.txtPriceTea);
            this.tabDrinks.Controls.Add(this.numCola);
            this.tabDrinks.Controls.Add(this.numCoffee);
            this.tabDrinks.Controls.Add(this.numTea);
            this.tabDrinks.Controls.Add(this.label4);
            this.tabDrinks.Controls.Add(this.label5);
            this.tabDrinks.Controls.Add(this.label6);
            this.tabDrinks.Location = new System.Drawing.Point(4, 22);
            this.tabDrinks.Name = "tabDrinks";
            this.tabDrinks.Padding = new System.Windows.Forms.Padding(3);
            this.tabDrinks.Size = new System.Drawing.Size(768, 400);
            this.tabDrinks.TabIndex = 1;
            this.tabDrinks.Text = "Напої";
            this.tabDrinks.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Гамбургер";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Чизбургер";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Біг Мак";
            // 
            // numHam
            // 
            this.numHam.Location = new System.Drawing.Point(131, 44);
            this.numHam.Name = "numHam";
            this.numHam.Size = new System.Drawing.Size(75, 20);
            this.numHam.TabIndex = 3;
            // 
            // numCheese
            // 
            this.numCheese.Location = new System.Drawing.Point(131, 80);
            this.numCheese.Name = "numCheese";
            this.numCheese.Size = new System.Drawing.Size(75, 20);
            this.numCheese.TabIndex = 4;
            // 
            // numBigMac
            // 
            this.numBigMac.Location = new System.Drawing.Point(131, 118);
            this.numBigMac.Name = "numBigMac";
            this.numBigMac.Size = new System.Drawing.Size(75, 20);
            this.numBigMac.TabIndex = 5;
            // 
            // txtPriceHam
            // 
            this.txtPriceHam.Location = new System.Drawing.Point(229, 44);
            this.txtPriceHam.Name = "txtPriceHam";
            this.txtPriceHam.Size = new System.Drawing.Size(100, 20);
            this.txtPriceHam.TabIndex = 6;
            this.txtPriceHam.Text = "20";
            // 
            // txtPriceCheese
            // 
            this.txtPriceCheese.Location = new System.Drawing.Point(229, 80);
            this.txtPriceCheese.Name = "txtPriceCheese";
            this.txtPriceCheese.Size = new System.Drawing.Size(100, 20);
            this.txtPriceCheese.TabIndex = 7;
            this.txtPriceCheese.Text = "30";
            // 
            // txtPriceBigMac
            // 
            this.txtPriceBigMac.Location = new System.Drawing.Point(229, 118);
            this.txtPriceBigMac.Name = "txtPriceBigMac";
            this.txtPriceBigMac.Size = new System.Drawing.Size(100, 20);
            this.txtPriceBigMac.TabIndex = 8;
            this.txtPriceBigMac.Text = "40";
            // 
            // txtPriceCola
            // 
            this.txtPriceCola.Location = new System.Drawing.Point(235, 119);
            this.txtPriceCola.Name = "txtPriceCola";
            this.txtPriceCola.Size = new System.Drawing.Size(100, 20);
            this.txtPriceCola.TabIndex = 17;
            this.txtPriceCola.Text = "10";
            // 
            // txtPriceCoffee
            // 
            this.txtPriceCoffee.Location = new System.Drawing.Point(235, 81);
            this.txtPriceCoffee.Name = "txtPriceCoffee";
            this.txtPriceCoffee.Size = new System.Drawing.Size(100, 20);
            this.txtPriceCoffee.TabIndex = 16;
            this.txtPriceCoffee.Text = "25";
            // 
            // txtPriceTea
            // 
            this.txtPriceTea.Location = new System.Drawing.Point(235, 45);
            this.txtPriceTea.Name = "txtPriceTea";
            this.txtPriceTea.Size = new System.Drawing.Size(100, 20);
            this.txtPriceTea.TabIndex = 15;
            this.txtPriceTea.Text = "20";
            // 
            // numCola
            // 
            this.numCola.Location = new System.Drawing.Point(137, 119);
            this.numCola.Name = "numCola";
            this.numCola.Size = new System.Drawing.Size(75, 20);
            this.numCola.TabIndex = 14;
            // 
            // numCoffee
            // 
            this.numCoffee.Location = new System.Drawing.Point(137, 81);
            this.numCoffee.Name = "numCoffee";
            this.numCoffee.Size = new System.Drawing.Size(75, 20);
            this.numCoffee.TabIndex = 13;
            // 
            // numTea
            // 
            this.numTea.Location = new System.Drawing.Point(137, 45);
            this.numTea.Name = "numTea";
            this.numTea.Size = new System.Drawing.Size(75, 20);
            this.numTea.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Кола";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Кава";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(34, 52);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Чай";
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(432, 44);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(202, 160);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.ErrorImage = null;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(496, 45);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(202, 160);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 18;
            this.pictureBox2.TabStop = false;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.btnOrder);
            this.buttonPanel.Controls.Add(this.btnCancel);
            this.buttonPanel.Controls.Add(this.btnExit);
            this.buttonPanel.Location = new System.Drawing.Point(31, 195);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(95, 99);
            this.buttonPanel.TabIndex = 10;
            // 
            // btnOrder
            // 
            this.btnOrder.Location = new System.Drawing.Point(3, 3);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(75, 23);
            this.btnOrder.TabIndex = 11;
            this.btnOrder.Text = "Замовити";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(3, 32);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Відмінити";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(3, 61);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "Вихід";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.button1);
            this.flowLayoutPanel1.Controls.Add(this.button2);
            this.flowLayoutPanel1.Controls.Add(this.button3);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(37, 187);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(95, 99);
            this.flowLayoutPanel1.TabIndex = 19;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "Замовити";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(3, 32);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 12;
            this.button2.Text = "Відмінити";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(3, 61);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 13;
            this.button3.Text = "Вихід";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(128, 13);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 13);
            this.label7.TabIndex = 11;
            this.label7.Text = "Кількість";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(226, 13);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Ціна ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(232, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(32, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "Ціна ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(134, 16);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 20;
            this.label10.Text = "Кількість";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl.ResumeLayout(false);
            this.tabFood.ResumeLayout(false);
            this.tabFood.PerformLayout();
            this.tabDrinks.ResumeLayout(false);
            this.tabDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheese)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBigMac)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCola)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCoffee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.buttonPanel.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabFood;
        private System.Windows.Forms.TabPage tabDrinks;
        private System.Windows.Forms.NumericUpDown numBigMac;
        private System.Windows.Forms.NumericUpDown numCheese;
        private System.Windows.Forms.NumericUpDown numHam;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPriceBigMac;
        private System.Windows.Forms.TextBox txtPriceCheese;
        private System.Windows.Forms.TextBox txtPriceHam;
        private System.Windows.Forms.TextBox txtPriceCola;
        private System.Windows.Forms.TextBox txtPriceCoffee;
        private System.Windows.Forms.TextBox txtPriceTea;
        private System.Windows.Forms.NumericUpDown numCola;
        private System.Windows.Forms.NumericUpDown numCoffee;
        private System.Windows.Forms.NumericUpDown numTea;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
    }
}

