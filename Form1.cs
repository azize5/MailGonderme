using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using RtfPipe;


namespace MailGonderme
{
    public partial class Form1 : Form
    {
        private Button btDosyaEkle; // Dosya ekleme butonu
        private OpenFileDialog openFileDialog; // Dosya seçme ile ilgili deðiþken

        public Form1()
        {
            InitializeComponent();
            openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true; // Birden fazla dosya seçimine izin ver
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> emailList = GetEmailAddressesFromDatabase();

            using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
            {
                client.Credentials = new System.Net.NetworkCredential("Þirket maili", "eposta þifresi");
                client.EnableSsl = true;

                foreach (string email in emailList)
                {
                    using (MailMessage mailMessage = new MailMessage())
                    {
                        mailMessage.To.Add(email);
                        mailMessage.From = new MailAddress("þirket maili");
                        mailMessage.Subject = textBox2.Text;
                        mailMessage.Body = ConvertRtfToHtml(richTextBox1.Rtf);
                        mailMessage.IsBodyHtml = true;

                        // Attach files selected by the user
                        foreach (string fileName in openFileDialog.FileNames)
                        {
                            Attachment attachment = new Attachment(fileName);
                            mailMessage.Attachments.Add(attachment);
                        }

                        try
                        {
                            client.Send(mailMessage);
                            MessageBox.Show($"E-posta {email} adresine baþarýyla gönderildi.", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"E-posta {email} adresine gönderilemedi. Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private List<string> GetEmailAddressesFromDatabase()
        {
            List<string> emailList = new List<string>();
            string connectionString = "Server=your server name;Database=your database;Integrated Security=True;";//Sql baðlantýsý 

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT email FROM MailTablosu";//tablo ve hangi sütünun iþleneceðini belirtiyoruz
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(reader.GetOrdinal("email")))
                                {
                                    string email = reader["email"].ToString();
                                    if (!string.IsNullOrEmpty(email)) // Null kontrolü ekledim
                                    {
                                        emailList.Add(email);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Veritabaný baðlantý hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return emailList;
        }

        private string ConvertRtfToHtml(string rtf)
        {
            // RTF içeriðini HTML'e dönüþtür
            string htmlContent = Rtf.ToHtml(rtf);
            return htmlContent;
        }

        private string GetPlainTextFromRtf(string rtf)
        {
            // RTF içeriðinden düz metni al
            System.Windows.Forms.RichTextBox rtBox = new System.Windows.Forms.RichTextBox();
            rtBox.Rtf = rtf;
            return rtBox.Text;
        }

        private string PlainTextToHtml(string plainText)
        {
            // Düz metni HTML formatýna çevir, linkleri týklanabilir hale getir
            string html = $"<html><body>{plainText.Replace("\n", "<br>")}</body></html>";
            html = ConvertLinksToClickable(html);
            return html;
        }

        private string ConvertLinksToClickable(string html)
        {
            // Linkleri týklanabilir hale getir
            html = Regex.Replace(html, @"(http[s]?://[^\s]+)", m => $"<a href=\"{m.Value}\">{m.Value}</a>");
            return html;
        }
        private void btDosyaEkle_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    // Ýsteðe baðlý olarak dosya yollarýný saklayabilir veya dosyalarý burada iþleyebilirsiniz
                    // Örnek: Dosya yollarýný bir liste olarak ekleyebilir veya dosya adlarýný bir yerde gösterebilirsiniz
                }
            }
        }

        private void btPencereGoster_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog.Font;
            }

        }
        private void ToggleFontStyle(FontStyle fontStyle)
        {
            if (richTextBox1.SelectionFont != null)
            {
                System.Drawing.Font currentFont = richTextBox1.SelectionFont;
                System.Drawing.FontStyle newFontStyle;

                if (richTextBox1.SelectionFont.Style.HasFlag(fontStyle))
                {
                    newFontStyle = currentFont.Style & ~fontStyle;
                }
                else
                {
                    newFontStyle = currentFont.Style | fontStyle;
                }

                richTextBox1.SelectionFont = new System.Drawing.Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }
    }
}