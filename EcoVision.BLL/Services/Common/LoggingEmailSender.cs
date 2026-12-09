using EcoVision.BLL.Interfaces;
using Microsoft.Extensions.Logging;

namespace EcoVision.BLL.Services.Common;

// Development stand-in: it just writes the reset link to the console so we can test the flow
// without an SMTP server. Never register this in production, the link is a secret.
public class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;
    public LoggingEmailSender(ILogger<LoggingEmailSender> logger) => _logger = logger;

    public Task SendPasswordResetAsync(string toEmail, string toName, string resetLink, CancellationToken ct = default)
    {
        _logger.LogInformation("DEV ONLY - password reset email generated for {Email}", toEmail);
        return Task.CompletedTask;
    }
}
