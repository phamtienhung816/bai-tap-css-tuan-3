using System.Net;
using System.Net.Mail;
using _31241025521_PhamTienHung.Models;
namespace _31241025521_PhamTienHung.Services;

public class ReceiptMailer(IConfiguration config, ILogger<ReceiptMailer> log, IWebHostEnvironment environment) {
    public async Task<bool> Send(SalesOrder order) {
        var from=config["Mail:User"]; var pass=config["Mail:AppPassword"];
        var pickup = environment.IsDevelopment() ? config["Mail:PickupDirectory"] : null;
        if (string.IsNullOrWhiteSpace(from) || (string.IsNullOrWhiteSpace(pickup) && string.IsNullOrWhiteSpace(pass))) return false;
        try {
            using var client=new SmtpClient("smtp.gmail.com",587);
            if (string.IsNullOrWhiteSpace(pickup)) {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(from,pass);
            } else {
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = Path.GetFullPath(pickup);
                Directory.CreateDirectory(client.PickupDirectoryLocation);
            }
            using var message=new MailMessage(from,order.ShippingDetail.Email);
            message.Subject=$"Mộc Bản | Xác nhận đơn MB-{order.Id:D5}";
            message.Body=$"Chào {order.ShippingDetail.Name},\n\nMộc Bản đã nhận đơn của bạn.\n"
                + string.Join("\n",order.Lines.Select(l=>$"{l.ProductName} × {l.Quantity} — {Money.Format(l.UnitPrice*l.Quantity)}"))
                + $"\nTổng cộng: {Money.Format(order.Total)}\nGiao đến: {order.ShippingDetail.Address}";
            await client.SendMailAsync(message); return true;
        } catch (SmtpException e) { log.LogWarning("SMTP chưa gửi được thư. Mã: {Code}",e.StatusCode); return false; }
    }
}
