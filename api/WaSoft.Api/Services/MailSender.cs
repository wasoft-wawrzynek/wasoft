using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Resend;
using WaSoft.Api.Dto;
using MailSettings = WaSoft.Api.Options.MailSettings;

namespace WaSoft.Api.Services;

public interface IMailSender
{
    Task<bool> SendAsync(ContactFormData contactForm);
}

public class MailSender(ILogger<MailSender> logger, IOptions<MailSettings> mailConfig, IResend resend) : IMailSender
{
    public async Task<bool> SendAsync(ContactFormData contactForm)
    {
        try
        {
            logger.LogInformation("Sending message from {Email} via Resend...", contactForm.Email);
            var message = CreateMessage(contactForm);

            var response = await resend.EmailSendAsync(message);
            if (!response.Success)
            {
                logger.LogError("Resend reported a failed send for {Email}. Error: {ErrorMessage}", contactForm.Email, response.Exception?.Message);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Something went wrong when sending mail for: {ContactData}", contactForm);
            return false;
        }
    }

    private EmailMessage CreateMessage(ContactFormData contactForm)
    {
        return new EmailMessage
        {
            From = new EmailAddress { DisplayName = mailConfig.Value.FromName, Email = mailConfig.Value.FromEmail },
            Subject = $"New contact form submission from {contactForm.Name}",
            To = $"{mailConfig.Value.ToName} <{mailConfig.Value.ToEmail}>",
            ReplyTo = contactForm.Email,
            Template = new EmailMessageTemplate
            {
                TemplateId = mailConfig.Value.TemplateId,
                Variables = new Dictionary<string, object>
                {
                    ["date"] = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm"),
                    ["name"] = contactForm.Name,
                    ["company"] = contactForm.Company ?? string.Empty,
                    ["email"] = contactForm.Email,
                    ["message"] = contactForm.Message.ReplaceLineEndings("<br>")
                }
            }
        };
    }
}
