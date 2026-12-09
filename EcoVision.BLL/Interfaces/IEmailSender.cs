namespace EcoVision.BLL.Interfaces;

public interface IEmailSender
{
    Task SendPasswordResetAsync(string toEmail, string toName, string resetLink, CancellationToken ct = default);
}