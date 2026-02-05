using LibraryManagement.Application.Interfaces;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Persistence.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendPasswordEmailAsync(string email, string fullName, string password)
        {
            var subject = "ERÜ Kütüphane Sistemi - Hesap Bilgileriniz";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                    <div style='text-align: center; margin-bottom: 30px;'>
                        <h2 style='color: #667eea;'>🏛️ ERÜ Kütüphane Yönetim Sistemi</h2>
                        <p style='color: #666;'>Erciyes Üniversitesi Bilgi İşlem Daire Başkanlığı</p>
                    </div>
                    
                    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                        <h3>Merhaba {fullName},</h3>
                        <p>ERÜ Kütüphane Sistemi hesabınız başarıyla oluşturulmuştur.</p>
                    </div>
                    
                    <div style='background: #f8f9fa; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                        <h4 style='color: #333; margin-bottom: 15px;'>📧 Giriş Bilgileriniz:</h4>
                        <p><strong>Email:</strong> {email}</p>
                        <p><strong>Şifre:</strong> <code style='background: #e9ecef; padding: 5px 10px; border-radius: 4px; font-size: 16px; color: #d63384;'>{password}</code></p>
                    </div>
                    
                    <div style='background: #fff3cd; border: 1px solid #ffeaa7; padding: 15px; border-radius: 8px; margin-bottom: 20px;'>
                        <h4 style='color: #856404; margin-bottom: 10px;'>⚠️ Güvenlik Uyarısı:</h4>
                        <ul style='color: #856404; margin: 0; padding-left: 20px;'>
                            <li>İlk girişinizde şifrenizi değiştirmeniz önerilir</li>
                            <li>Şifrenizi kimseyle paylaşmayın</li>
                            <li>Bu e-postayı güvenli bir yerde saklayın</li>
                        </ul>
                    </div>
                    
                    <div style='text-align: center; margin-top: 30px;'>
                        <a href='#' style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 12px 30px; text-decoration: none; border-radius: 25px; display: inline-block;'>
                            🔐 Sisteme Giriş Yap
                        </a>
                    </div>
                    
                    <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee; color: #666; font-size: 12px;'>
                        <p>Bu e-posta ERÜ Bilgi İşlem Daire Başkanlığı tarafından gönderilmiştir.</p>
                        <p>© 2026 Erciyes Üniversitesi - Tüm hakları saklıdır.</p>
                    </div>
                </div>";

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string email, string fullName)
        {
            var subject = "ERÜ Kütüphane Sistemi'ne Hoş Geldiniz";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2>Hoş Geldiniz {fullName}!</h2>
                    <p>ERÜ Kütüphane Yönetim Sistemi'ne başarıyla kaydoldunuz.</p>
                    <p>Sistem özelliklerini keşfetmeye başlayabilirsiniz.</p>
                </div>";

            await SendEmailAsync(email, subject, body);
        }

        private async Task SendEmailAsync(string email, string subject, string body)
        {
            try
            {
                // SMTP ayarları - appsettings.json'dan gelecek
                var smtpHost = _configuration["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var smtpUsername = _configuration["EmailSettings:Username"] ?? "";
                var smtpPassword = _configuration["EmailSettings:Password"] ?? "";
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "test.eru.library@gmail.com";
                var fromName = _configuration["EmailSettings:FromName"] ?? "ERÜ Kütüphane Sistemi";

                using var client = new SmtpClient(smtpHost, smtpPort);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
                
                // Başarılı gönderim logu
                Console.WriteLine($"✅ Email başarıyla gönderildi: {email}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Email gönderme hatası: {ex.Message}");
                throw; // Hatayı yukarı fırlat ki AccountController'da yakalanabilsin
            }
        }
    }
}