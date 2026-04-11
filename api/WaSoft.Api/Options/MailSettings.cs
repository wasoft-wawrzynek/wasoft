namespace WaSoft.Api.Options;

public class MailSettings
{
    public required string ApiKey { get; set; }
    public required Guid TemplateId { get; set; }
    public required string FromEmail { get; set; }
    public required string FromName { get; set; }
    public required string ToEmail { get; set; }
    public required string ToName { get; set; }
}
