namespace anamnezOtomasyonu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            ekleToolStripMenuItem = new ToolStripMenuItem();
            yeniToolStripMenuItem = new ToolStripMenuItem();
            açToolStripMenuItem = new ToolStripMenuItem();
            hakkındaToolStripMenuItem = new ToolStripMenuItem();
            hakkındaToolStripMenuItem1 = new ToolStripMenuItem();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtAge = new TextBox();
            listBox1 = new ListBox();
            label3 = new Label();
            listBoxSecilenler = new ListBox();
            button1 = new Button();
            label4 = new Label();
            listBox2 = new ListBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            panel1 = new Panel();
            button5 = new Button();
            listBox3 = new ListBox();
            textBox1 = new TextBox();
            tabControl1 = new TabControl();
            sistemikTab = new TabPage();
            ilacTab = new TabPage();
            secilenTab = new TabPage();
            richTextBox1 = new RichTextBox();
            panel2 = new Panel();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            sistemikTab.SuspendLayout();
            ilacTab.SuspendLayout();
            secilenTab.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ekleToolStripMenuItem, hakkındaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1134, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ekleToolStripMenuItem
            // 
            ekleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yeniToolStripMenuItem, açToolStripMenuItem });
            ekleToolStripMenuItem.Name = "ekleToolStripMenuItem";
            ekleToolStripMenuItem.Size = new Size(64, 24);
            ekleToolStripMenuItem.Text = "Dosya";
            // 
            // yeniToolStripMenuItem
            // 
            yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
            yeniToolStripMenuItem.Size = new Size(119, 26);
            yeniToolStripMenuItem.Text = "Yeni";
            // 
            // açToolStripMenuItem
            // 
            açToolStripMenuItem.Name = "açToolStripMenuItem";
            açToolStripMenuItem.Size = new Size(119, 26);
            açToolStripMenuItem.Text = "Aç";
            // 
            // hakkındaToolStripMenuItem
            // 
            hakkındaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hakkındaToolStripMenuItem1 });
            hakkındaToolStripMenuItem.Name = "hakkındaToolStripMenuItem";
            hakkındaToolStripMenuItem.Size = new Size(85, 24);
            hakkındaToolStripMenuItem.Text = "Hakkında";
            // 
            // hakkındaToolStripMenuItem1
            // 
            hakkındaToolStripMenuItem1.Name = "hakkındaToolStripMenuItem1";
            hakkındaToolStripMenuItem1.Size = new Size(154, 26);
            hakkındaToolStripMenuItem1.Text = "Hakkında";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(220, 40);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 1;
            label1.Text = "İsim:";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top;
            txtName.Location = new Point(265, 37);
            txtName.Name = "txtName";
            txtName.Size = new Size(412, 27);
            txtName.TabIndex = 2;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(710, 40);
            label2.Name = "label2";
            label2.Size = new Size(33, 20);
            label2.TabIndex = 3;
            label2.Text = "Yaş:";
            // 
            // txtAge
            // 
            txtAge.Anchor = AnchorStyles.Top;
            txtAge.Location = new Point(749, 37);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(60, 27);
            txtAge.TabIndex = 4;
            // 
            // listBox1
            // 
            listBox1.Dock = DockStyle.Fill;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(3, 23);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(305, 614);
            listBox1.TabIndex = 5;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            listBox1.DoubleClick += listBox1_DoubleClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(3, 3);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 6;
            label3.Text = "Sistemik Hastalık:";
            // 
            // listBoxSecilenler
            // 
            listBoxSecilenler.FormattingEnabled = true;
            listBoxSecilenler.Location = new Point(3, 38);
            listBoxSecilenler.Name = "listBoxSecilenler";
            listBoxSecilenler.Size = new Size(305, 484);
            listBoxSecilenler.TabIndex = 7;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Bottom;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(3, 577);
            button1.Name = "button1";
            button1.Size = new Size(305, 60);
            button1.TabIndex = 8;
            button1.Text = "<-";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Top;
            label4.Location = new Point(3, 3);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 9;
            label4.Text = "Kullanılan İlaç:";
            // 
            // listBox2
            // 
            listBox2.Dock = DockStyle.Fill;
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(3, 23);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(305, 614);
            listBox2.TabIndex = 10;
            listBox2.DoubleClick += listBox2_DoubleClick;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Dock = DockStyle.Bottom;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(3, 577);
            button2.Name = "button2";
            button2.Size = new Size(305, 60);
            button2.TabIndex = 11;
            button2.Text = "Sil";
            button2.UseMnemonic = false;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Dock = DockStyle.Bottom;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(3, 517);
            button3.Name = "button3";
            button3.Size = new Size(305, 60);
            button3.TabIndex = 12;
            button3.Text = "Not Ekle";
            button3.UseMnemonic = false;
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.Lime;
            button4.Dock = DockStyle.Top;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(3, 3);
            button4.Name = "button4";
            button4.Size = new Size(305, 29);
            button4.TabIndex = 13;
            button4.Text = "Kaydet";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(button5);
            panel1.Controls.Add(listBox3);
            panel1.Controls.Add(textBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(214, 673);
            panel1.TabIndex = 14;
            // 
            // button5
            // 
            button5.BackColor = Color.Red;
            button5.Dock = DockStyle.Bottom;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(0, 644);
            button5.Name = "button5";
            button5.Size = new Size(214, 29);
            button5.TabIndex = 18;
            button5.Text = "SİL";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // listBox3
            // 
            listBox3.Dock = DockStyle.Fill;
            listBox3.FormattingEnabled = true;
            listBox3.Location = new Point(0, 27);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(214, 646);
            listBox3.TabIndex = 1;
            listBox3.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Top;
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(214, 27);
            textBox1.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(sistemikTab);
            tabControl1.Controls.Add(ilacTab);
            tabControl1.Controls.Add(secilenTab);
            tabControl1.Dock = DockStyle.Right;
            tabControl1.Location = new Point(815, 28);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(319, 673);
            tabControl1.TabIndex = 15;
            // 
            // sistemikTab
            // 
            sistemikTab.BackColor = SystemColors.AppWorkspace;
            sistemikTab.Controls.Add(button1);
            sistemikTab.Controls.Add(listBox1);
            sistemikTab.Controls.Add(label3);
            sistemikTab.Location = new Point(4, 29);
            sistemikTab.Name = "sistemikTab";
            sistemikTab.Padding = new Padding(3);
            sistemikTab.Size = new Size(311, 640);
            sistemikTab.TabIndex = 0;
            sistemikTab.Text = "Sistemik Hastalık";
            sistemikTab.Click += sistemikTab_Click;
            // 
            // ilacTab
            // 
            ilacTab.BackColor = SystemColors.AppWorkspace;
            ilacTab.Controls.Add(listBox2);
            ilacTab.Controls.Add(label4);
            ilacTab.Location = new Point(4, 29);
            ilacTab.Name = "ilacTab";
            ilacTab.Padding = new Padding(3);
            ilacTab.Size = new Size(311, 640);
            ilacTab.TabIndex = 1;
            ilacTab.Text = "İlaç";
            ilacTab.Click += tabPage2_Click;
            // 
            // secilenTab
            // 
            secilenTab.Controls.Add(button4);
            secilenTab.Controls.Add(button3);
            secilenTab.Controls.Add(button2);
            secilenTab.Controls.Add(listBoxSecilenler);
            secilenTab.Location = new Point(4, 29);
            secilenTab.Name = "secilenTab";
            secilenTab.Padding = new Padding(3);
            secilenTab.Size = new Size(311, 640);
            secilenTab.TabIndex = 2;
            secilenTab.Text = "Seçililer";
            secilenTab.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Bottom;
            richTextBox1.Font = new Font("Segoe UI", 14F);
            richTextBox1.Location = new Point(214, 100);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(601, 601);
            richTextBox1.TabIndex = 16;
            richTextBox1.Text = "";
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1134, 701);
            panel2.TabIndex = 17;
            panel2.Paint += panel2_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1134, 701);
            Controls.Add(richTextBox1);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            Controls.Add(txtAge);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(panel2);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            ShowIcon = false;
            Text = "Dental Anamnez Otomasyonu";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            sistemikTab.ResumeLayout(false);
            sistemikTab.PerformLayout();
            ilacTab.ResumeLayout(false);
            ilacTab.PerformLayout();
            secilenTab.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem ekleToolStripMenuItem;
        private ToolStripMenuItem hakkındaToolStripMenuItem;
        private ToolStripMenuItem yeniToolStripMenuItem;
        private ToolStripMenuItem açToolStripMenuItem;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtAge;
        private ListBox listBox1;
        private Label label3;
        private ListBox listBoxSecilenler;
        private Button button1;
        private Label label4;
        private ListBox listBox2;
        private Button button2;
        private Button button3;
        private Button button4;
        private Panel panel1;
        private ListBox listBox3;
        private TextBox textBox1;
        private TabControl tabControl1;
        private TabPage sistemikTab;
        private TabPage ilacTab;
        private TabPage secilenTab;
        private RichTextBox richTextBox1;
        private Panel panel2;
        private ToolStripMenuItem hakkındaToolStripMenuItem1;
        private Button button5;
    }
}
