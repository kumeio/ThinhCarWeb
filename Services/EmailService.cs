using System.Net;
using System.Net.Mail;

namespace ThinhCarWeb.Services
{
    // Gửi email thông báo — CHỈ hoạt động nếu đã khai báo "Smtp:Host" trong appsettings.json
    // (mục 5 yêu cầu nâng cấp: "Có thể qua Website / Email / SMS nếu hệ thống có").
    // Dự án hiện chưa có tài khoản SMTP thật nào nên mặc định KHÔNG cấu hình — IsConfigured sẽ
    // trả về false và SendAsync() sẽ bỏ qua êm re, không throw lỗi, không ảnh hưởng tới luồng
    // chính (tạo Notification / xử lý deal giá vẫn chạy bình thường dù gửi mail thất bại hoặc
    // chưa cấu hình). Khi nào có tài khoản SMTP thật (Gmail, SendGrid, v.v.), chỉ cần điền đủ
    // các khóa "Smtp:Host/Port/User/Password/From" vào appsettings.json (hoặc appsettings.Production.json
    // / biến môi trường trên somee.com) là email sẽ tự động được gửi mà không cần sửa code.
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public bool IsConfigured => !string.IsNullOrWhiteSpace(_config["Smtp:Host"]);

        // Chạy nền (Task.Run) để không chặn luồng xử lý request HTTP hiện tại khi gửi mail thật
        // (kết nối SMTP là I/O đồng bộ, có thể mất vài trăm ms tới vài giây). Notification ở
        // Website đã được lưu xong trước khi gọi hàm này nên khách/Admin không bị ảnh hưởng gì
        // nếu việc gửi mail chạy chậm hoặc thất bại.
        public void SendAsync(string? toEmail, string subject, string body)
        {
            if (!IsConfigured || string.IsNullOrWhiteSpace(toEmail)) return;
            Task.Run(() => SendCore(toEmail, subject, body));
        }

        private void SendCore(string toEmail, string subject, string body)
        {
            try
            {
                var host = _config["Smtp:Host"]!;
                var port = int.TryParse(_config["Smtp:Port"], out var p) ? p : 587;
                var user = _config["Smtp:User"];
                var pass = _config["Smtp:Password"];
                var from = string.IsNullOrWhiteSpace(_config["Smtp:From"]) ? (user ?? "no-reply@thinhcar.com") : _config["Smtp:From"]!;
                var enableSsl = !bool.TryParse(_config["Smtp:EnableSsl"], out var sslConfigured) || sslConfigured;

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = enableSsl
                };
                if (!string.IsNullOrWhiteSpace(user))
                {
                    client.Credentials = new NetworkCredential(user, pass);
                }

                using var mail = new MailMessage(from, toEmail, subject, body) { IsBodyHtml = false };
                client.Send(mail);
            }
            catch (Exception ex)
            {
                // Không để lỗi gửi email làm hỏng luồng nghiệp vụ chính (Notification vẫn đã lưu
                // vào Website rồi) — chỉ ghi log để biết mà kiểm tra cấu hình SMTP sau.
                Console.Error.WriteLine("[EmailService] Gửi email thất bại: " + ex.Message);
            }
        }
    }
}
