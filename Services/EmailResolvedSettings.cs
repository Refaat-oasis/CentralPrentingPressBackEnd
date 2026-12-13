using MailKit.Security;

namespace CentralPress.API.Services;

public sealed record EmailResolvedSettings(
    bool IsConfigured,
    string Host,
    int Port,
    bool EnableSsl,
    SecureSocketOptions SocketOptions,
    bool EnableAuthentication,
    string? UserName,
    string? SenderEmail,
    string SenderName,
    string Password);
