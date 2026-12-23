using GHLearning.GmailSmtpSample.Domain.EmailMessages;

namespace GHLearning.GmailSmtpSample.Application.Abstractions;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
