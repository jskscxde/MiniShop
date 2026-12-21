using Microsoft.AspNetCore.Identity.UI.Services;

namespace MiniShop.Services;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogWarning("=== EMAIL ===");
        _logger.LogWarning("To: {Email}", email);
        _logger.LogWarning("Subject: {Subject}", subject);
        _logger.LogWarning("Message: {HtmlMessage}", htmlMessage);
        _logger.LogWarning("=============");

        Console.WriteLine($"\n[EMAIL] Кому: {email}\nТема: {subject}\nСообщение: {htmlMessage}\n");
        return Task.CompletedTask;
    }
}