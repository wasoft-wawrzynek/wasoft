using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resend;

namespace WaSoft.Api.Extensions;

internal static class ServiceCollectionExtensions
{
    public static void AddResend(this IServiceCollection services, IConfiguration configuration)
    {
        var resendApiKey = configuration.GetValue<string>("MailSettings:ApiKey");
        if (string.IsNullOrWhiteSpace(resendApiKey))
        {
            throw new InvalidOperationException("Configuration value 'MailSettings:ApiKey' is required.");
        }

        services.AddHttpClient<ResendClient>();
        services.Configure<ResendClientOptions>(o => o.ApiToken = resendApiKey);
        services.AddTransient<IResend, ResendClient>();
    }
}
