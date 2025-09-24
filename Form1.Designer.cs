namespace MailGonderme
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBox2;
        private RichTextBox richTextBox1;
        private Button button1;
        private Button btPencereGoster;
        private Label label1;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            textBox2 = new TextBox();
            richTextBox1 = new RichTextBox();
            button1 = new Button();
            btPencereGoster = new Button();
            label1 = new Label();
            label2 = new Label();
            btDosyaEkle = new Button(); // Dosya ekleme butonu

            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(101, 56);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(661, 27);
            textBox2.TabIndex = 0;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(101, 98);
            richTextBox1.Margin = new Padding(3, 4, 3, 4);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(661, 210);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(329, 392);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(134, 43);
            button1.TabIndex = 10;
            button1.Text = "Gönder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btPencereGoster
            // 
            btPencereGoster.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btPencereGoster.Location = new Point(624, 334);
            btPencereGoster.Margin = new Padding(3, 4, 3, 4);
            btPencereGoster.Name = "btPencereGoster";
            btPencereGoster.Size = new Size(138, 42);
            btPencereGoster.TabIndex = 11;
            btPencereGoster.Text = "Biçim Ayarları";
            btPencereGoster.UseVisualStyleBackColor = true;
            btPencereGoster.Click += btPencereGoster_Click;

            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(12, 56);
            label1.Name = "label1";
            label1.Size = new Size(54, 23);
            label1.TabIndex = 12;
            label1.Text = "Konu:";
            // label2
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(12, 98);
            label2.Name = "label2";
            label2.Size = new Size(56, 23);
            label2.TabIndex = 13;
            label2.Text = "İçerik:";
            // 
            // btDosyaEkle
            // 
            btDosyaEkle.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btDosyaEkle.Location = new Point(470, 334); // Dosya ekleme butonunun konumu
            btDosyaEkle.Margin = new Padding(3, 4, 3, 4);
            btDosyaEkle.Name = "btDosyaEkle";
            btDosyaEkle.Size = new Size(138, 42);
            btDosyaEkle.TabIndex = 12;
            btDosyaEkle.Text = "Dosya Ekle";
            btDosyaEkle.UseVisualStyleBackColor = true;
            btDosyaEkle.Click += btDosyaEkle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 478);
            Controls.Add(btDosyaEkle); // Dosya ekleme butonunu form'a ekle
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btPencereGoster);
            Controls.Add(button1);
            Controls.Add(richTextBox1);
            Controls.Add(textBox2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = " Toplu Mail Gönderme";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
