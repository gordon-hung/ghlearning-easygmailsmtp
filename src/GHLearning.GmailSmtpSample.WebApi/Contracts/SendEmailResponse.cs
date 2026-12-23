namespace GHLearning.GmailSmtpSample.WebApi.Contracts;

public sealed record SendEmailResponse(bool Success, string? Error);
