using System;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Hangfire;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace CentralPress.API.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _config;
    private readonly IBackgroundJobClient? _backgroundJobClient;

    public EmailService(
        ILogger<EmailService> logger,
        IConfiguration config,
        IBackgroundJobClient? backgroundJobClient = null)
    {
        _logger = logger;
        _config = config;
        _backgroundJobClient = backgroundJobClient;
    }

    public async Task<(bool Success, string? ErrorMessage)> SendPasswordResetCodeAsync(string email, string employeeName, string resetCode)
    {
        _logger.LogInformation("[EMAIL DISPATCH] Password Reset Code dispatched for {Name} ({Email})", employeeName, email);

        var safeName = WebUtility.HtmlEncode(employeeName);
        var safeCode = WebUtility.HtmlEncode(CentralPress.API.Helpers.ArabicDigits.ToArabic(resetCode));
        var subject = "مطبعة جامعة أسيوط - رمز استعادة كلمة المرور";
        var bodyHtml = $@"
            <div dir=""rtl"" style=""font-family: 'Segoe UI', Tahoma, -apple-system, BlinkMacSystemFont, Roboto, sans-serif; max-width: 620px; margin: 20px auto; background-color: #ffffff; border: 1px solid #cbd5e1; border-radius: 18px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.08); color: #0f172a;"">
                <!-- Header Banner -->
                <div style=""background: linear-gradient(135deg, #064e3b 0%, #047857 50%, #0f766e 100%); padding: 28px 24px; text-align: center; color: #ffffff;"">
                    <div style=""display: inline-block; background-color: rgba(255,255,255,0.18); border: 1px solid rgba(255,255,255,0.3); border-radius: 9999px; padding: 5px 16px; margin-bottom: 10px; font-size: 12px; font-weight: bold; color: #ffffff; letter-spacing: 0.5px;"">
                        جامعة أسيوط • جمهورية مصر العربية
                    </div>
                    <h1 style=""color: #ffffff !important; margin: 0; font-size: 22px; font-weight: 900; letter-spacing: -0.5px;"">مطبعة جامعة أسيوط المركزية</h1>
                    <p style=""color: #a7f3d0 !important; font-size: 13px; margin: 6px 0 0 0; font-weight: 600;"">استعادة كلمة المرور وتأمين الحساب</p>
                </div>

                <!-- Body Content -->
                <div style=""padding: 30px 26px; background-color: #ffffff; color: #0f172a;"">
                    <p style=""font-size: 16px; color: #0f172a !important; margin: 0 0 12px 0; font-weight: 700; line-height: 1.5;"">
                        مرحباً <strong style=""color: #0f766e !important;"">{safeName}</strong>،
                    </p>
                    <p style=""font-size: 14px; color: #334155 !important; line-height: 1.7; margin: 0 0 24px 0; font-weight: 500;"">
                        لقد تلقينا طلباً لاستعادة وتعيين كلمة المرور الخاصة بحسابك على منظومة المطبعة المركزية. يرجى استخدام رمز التحقق المؤقت التالي لإتمام العملية:
                    </p>

                    <!-- OTP Code Box -->
                    <div style=""background-color: #ecfdf5; border: 2px dashed #059669; border-radius: 16px; padding: 24px 16px; text-align: center; margin: 0 0 24px 0;"">
                        <div style=""font-size: 13px; font-weight: 800; color: #065f46 !important; margin-bottom: 8px; text-transform: uppercase; letter-spacing: 0.5px;"">
                            رمز التحقق المؤقت (OTP)
                        </div>
                        <div style=""font-family: monospace, Consolas, Courier, sans-serif; font-size: 36px; font-weight: 900; letter-spacing: 8px; color: #065f46 !important; background-color: #ffffff; border: 1px solid #a7f3d0; border-radius: 10px; display: inline-block; padding: 10px 24px; box-shadow: 0 2px 8px rgba(4,120,87,0.1);"">
                            {safeCode}
                        </div>
                        <div style=""font-size: 12px; font-weight: 700; color: #047857 !important; margin-top: 10px;"">
                            ⏱️ هذا الرمز صالح لمدة ١٥ دقيقة فقط للاستخدام لمرة واحدة
                        </div>
                    </div>

                    <p style=""font-size: 13px; color: #64748b !important; line-height: 1.6; margin: 0 0 8px 0; font-weight: 500;"">
                        إذا لم تكن أنت من قام بطلب استعادة كلمة المرور، يرجى تجاهل هذه الرسالة، فحسابك لا يزال آمناً تماماً.
                    </p>
                </div>

                <!-- Footer -->
                <div style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 18px 24px; text-align: center; color: #64748b; font-size: 12px;"">
                    <p style=""margin: 0 0 4px 0; font-weight: 700; color: #334155 !important;"">إدارة نظم المعلومات والتحول الرقمي • مطبعة جامعة أسيوط المركزية</p>
                    <p style=""margin: 0; color: #94a3b8 !important; font-size: 11px;"">هذه رسالة آلية تم إنشاؤها وتأمينها تلقائياً من خادم التطبيق المركزي.</p>
                </div>
            </div>";

        return await SendWithHangfireFallbackAsync(email, employeeName, subject, bodyHtml);
    }

    public async Task<(bool Success, string? ErrorMessage)> SendNewUserInvitationCodeAsync(string email, string employeeName, string employeeCode, string initialCode)
    {
        _logger.LogInformation("[EMAIL DISPATCH] New Employee Account Invitation dispatched for {Name} ({Email}), Code: {EmpCode}", employeeName, email, employeeCode);

        var safeName = WebUtility.HtmlEncode(employeeName);
        var safeEmpCode = WebUtility.HtmlEncode(employeeCode);
        var safeEmail = WebUtility.HtmlEncode(email);
        var safeInitialCode = WebUtility.HtmlEncode(initialCode);
        var subject = "مطبعة جامعة أسيوط - بيانات حسابك الجديد للدخول للنظام";
        var bodyHtml = $@"
            <div dir=""rtl"" style=""font-family: 'Segoe UI', Tahoma, -apple-system, BlinkMacSystemFont, Roboto, sans-serif; max-width: 620px; margin: 20px auto; background-color: #ffffff; border: 1px solid #cbd5e1; border-radius: 18px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.08); color: #0f172a;"">
                <!-- Header Banner -->
                <div style=""background: linear-gradient(135deg, #064e3b 0%, #047857 50%, #0f766e 100%); padding: 28px 24px; text-align: center; color: #ffffff;"">
                    <div style=""display: inline-block; background-color: rgba(255,255,255,0.18); border: 1px solid rgba(255,255,255,0.3); border-radius: 9999px; padding: 5px 16px; margin-bottom: 10px; font-size: 12px; font-weight: bold; color: #ffffff; letter-spacing: 0.5px;"">
                        جامعة أسيوط • جمهورية مصر العربية
                    </div>
                    <h1 style=""color: #ffffff !important; margin: 0; font-size: 22px; font-weight: 900; letter-spacing: -0.5px;"">مطبعة جامعة أسيوط المركزية</h1>
                    <p style=""color: #a7f3d0 !important; font-size: 13px; margin: 6px 0 0 0; font-weight: 600;"">المنظومة المحاسبية والإدارية المركزية الموحدة</p>
                </div>

                <!-- Body Content -->
                <div style=""padding: 30px 26px; background-color: #ffffff; color: #0f172a;"">
                    <p style=""font-size: 16px; color: #0f172a !important; margin: 0 0 12px 0; font-weight: 800; line-height: 1.5;"">
                        مرحباً بالزميل <strong style=""color: #0f766e !important;"">{safeName}</strong>،
                    </p>
                    <p style=""font-size: 14px; color: #334155 !important; line-height: 1.7; margin: 0 0 22px 0; font-weight: 500;"">
                        تم إنشاء حساب وظيفي معتمد لك على منظومة مطبعة جامعة أسيوط. فيما يلي بيانات الدخول المبدئية الخاصة بك:
                    </p>

                    <!-- Main High-Contrast Credentials Table Card -->
                    <div style=""background-color: #f8fafc; border: 2px solid #0f766e; border-radius: 14px; padding: 18px 20px; margin: 0 0 22px 0; box-shadow: inset 0 1px 3px rgba(0,0,0,0.03);"">
                        <div style=""border-bottom: 2px solid #e2e8f0; padding-bottom: 10px; margin-bottom: 14px; font-size: 14px; font-weight: 900; color: #065f46 !important;"">
                            📋 بيانات تسجيل الدخول المعتمدة
                        </div>

                        <table style=""width: 100%; border-collapse: separate; border-spacing: 0 10px;"">
                            <!-- Row 1: Code -->
                            <tr>
                                <td style=""padding: 10px 14px; width: 145px; font-size: 14px; font-weight: 800; color: #1e293b !important; background-color: #f1f5f9; border-radius: 8px 0 0 8px; border: 1px solid #cbd5e1; border-left: none;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">كود الموظف:</span>
                                </td>
                                <td style=""padding: 10px 16px; font-family: monospace, Consolas, sans-serif; font-size: 16px; font-weight: 900; color: #065f46 !important; background-color: #ecfdf5; border-radius: 0 8px 8px 0; border: 1px solid #a7f3d0; border-right: none;"">
                                    <span style=""color: #065f46 !important; font-weight: 900;"">{safeEmpCode}</span>
                                </td>
                            </tr>
                            <!-- Row 2: Email -->
                            <tr>
                                <td style=""padding: 10px 14px; width: 145px; font-size: 14px; font-weight: 800; color: #1e293b !important; background-color: #f1f5f9; border-radius: 8px 0 0 8px; border: 1px solid #cbd5e1; border-left: none;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">البريد الإلكتروني:</span>
                                </td>
                                <td style=""padding: 10px 16px; font-family: monospace, Consolas, sans-serif; font-size: 14px; font-weight: 800; color: #0369a1 !important; background-color: #f0f9ff; border-radius: 0 8px 8px 0; border: 1px solid #bae6fd; border-right: none;"">
                                    <span style=""color: #0369a1 !important; font-weight: 800;"">{safeEmail}</span>
                                </td>
                            </tr>
                            <!-- Row 3: Password -->
                            <tr>
                                <td style=""padding: 12px 14px; width: 145px; font-size: 14px; font-weight: 800; color: #1e293b !important; background-color: #f1f5f9; border-radius: 8px 0 0 8px; border: 1px solid #cbd5e1; border-left: none;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">كلمة المرور المؤقتة:</span>
                                </td>
                                <td style=""padding: 12px 16px; font-family: monospace, Consolas, sans-serif; font-size: 18px; font-weight: 900; color: #b91c1c !important; background-color: #fef2f2; border-radius: 0 8px 8px 0; border: 1px solid #fecaca; border-right: none; letter-spacing: 1px;"">
                                    <span style=""color: #b91c1c !important; font-weight: 900;"">{safeInitialCode}</span>
                                </td>
                            </tr>
                        </table>
                    </div>

                    <!-- Security Alert Callout -->
                    <div style=""background-color: #fffbeb; border: 1px solid #fde68a; border-right: 5px solid #d97706; border-radius: 10px; padding: 14px 18px; margin: 0 0 22px 0;"">
                        <div style=""font-size: 14px; font-weight: 900; color: #92400e !important; margin-bottom: 4px;"">
                            ⚠️ تنبيه أمني هام وإرشادات الدخول:
                        </div>
                        <p style=""font-size: 13px; color: #78350f !important; line-height: 1.6; margin: 0; font-weight: 600;"">
                            هذه كلمة مرور مؤقتة للاستخدام لمرة واحدة فقط. بمجرد تسجيل الدخول لأول مرة، سيطلب منك النظام مباشرةً تعيين كلمة مرور شخصية جديدة وتأكيدها.
                        </p>
                    </div>

                    <p style=""font-size: 13px; color: #64748b !important; line-height: 1.6; margin: 0; font-weight: 500;"">
                        للدخول للنظام، توجه لرابط المنظومة وأدخل البريد الإلكتروني وكلمة المرور المؤقتة المذكورة أعلاه.
                    </p>
                </div>

                <!-- Footer -->
                <div style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 18px 24px; text-align: center; color: #64748b; font-size: 12px;"">
                    <p style=""margin: 0 0 4px 0; font-weight: 700; color: #334155 !important;"">إدارة نظم المعلومات والتحول الرقمي • مطبعة جامعة أسيوط المركزية</p>
                    <p style=""margin: 0; color: #94a3b8 !important; font-size: 11px;"">تم إرسال هذا البريد تلقائياً من خادم التطبيق المركزي.</p>
                </div>
            </div>";

        return await SendWithHangfireFallbackAsync(email, employeeName, subject, bodyHtml);
    }

    public async Task<(bool Success, string Message, string? Details)> TestSmtpConnectionAsync(string testRecipientEmail)
    {
        var settings = ResolveEmailSettings();
        var safeHost = WebUtility.HtmlEncode(settings.Host);
        var safeSenderEmail = WebUtility.HtmlEncode(settings.SenderEmail ?? "");
        var safeRecipient = WebUtility.HtmlEncode(testRecipientEmail);

        var subject = "مطبعة جامعة أسيوط - اختبار إرسال البريد الإلكتروني (SMTP Test)";
        var bodyHtml = $@"
            <div dir=""rtl"" style=""font-family: 'Segoe UI', Tahoma, -apple-system, BlinkMacSystemFont, Roboto, sans-serif; max-width: 620px; margin: 20px auto; background-color: #ffffff; border: 1px solid #cbd5e1; border-radius: 18px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.08); color: #0f172a;"">
                <!-- Header Banner -->
                <div style=""background: linear-gradient(135deg, #064e3b 0%, #047857 50%, #0f766e 100%); padding: 28px 24px; text-align: center; color: #ffffff;"">
                    <div style=""display: inline-block; background-color: rgba(255,255,255,0.18); border: 1px solid rgba(255,255,255,0.3); border-radius: 9999px; padding: 5px 16px; margin-bottom: 10px; font-size: 12px; font-weight: bold; color: #ffffff;"">
                        جامعة أسيوط • جمهورية مصر العربية
                    </div>
                    <h1 style=""color: #ffffff !important; margin: 0; font-size: 22px; font-weight: 900;"">مطبعة جامعة أسيوط المركزية</h1>
                    <p style=""color: #a7f3d0 !important; font-size: 13px; margin: 6px 0 0 0; font-weight: 600;"">اختبار الاتصال بخادم البريد الإلكتروني (SMTP Test) ✅</p>
                </div>

                <!-- Body Content -->
                <div style=""padding: 30px 26px; background-color: #ffffff; color: #0f172a;"">
                    <p style=""font-size: 16px; color: #0f172a !important; margin: 0 0 12px 0; font-weight: 700;"">
                        تحية طيبة إلى مسؤول المنظومة،
                    </p>
                    <p style=""font-size: 14px; color: #334155 !important; line-height: 1.7; margin: 0 0 20px 0; font-weight: 500;"">
                        تم استلام هذه الرسالة بنجاح كاختبار مباشر لاتصال خادم البريد (SMTP) الخاص بمنظومة مطبعة جامعة أسيوط المركزية.
                    </p>

                    <!-- Technical Connection Specs Card -->
                    <div style=""background-color: #f8fafc; border: 2px solid #059669; border-radius: 14px; padding: 18px 20px; margin: 0 0 24px 0;"">
                        <div style=""font-size: 14px; font-weight: 900; color: #065f46 !important; margin-bottom: 12px;"">
                            ⚙️ تقرير مواصفات الاتصال الناجح:
                        </div>
                        <table style=""width: 100%; border-collapse: collapse;"">
                            <tr>
                                <td style=""padding: 8px 0; width: 130px; font-size: 13px; font-weight: 800; color: #1e293b !important;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">خادم البريد:</span>
                                </td>
                                <td style=""padding: 8px 0; font-family: monospace; font-size: 14px; font-weight: 800; color: #047857 !important;"">
                                    <span style=""color: #047857 !important; font-weight: 800;"">{safeHost}</span>
                                </td>
                            </tr>
                            <tr>
                                <td style=""padding: 8px 0; width: 130px; font-size: 13px; font-weight: 800; color: #1e293b !important;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">البريد المرسل:</span>
                                </td>
                                <td style=""padding: 8px 0; font-family: monospace; font-size: 14px; font-weight: 800; color: #0284c7 !important;"">
                                    <span style=""color: #0284c7 !important; font-weight: 800;"">{safeSenderEmail}</span>
                                </td>
                            </tr>
                            <tr>
                                <td style=""padding: 8px 0; width: 130px; font-size: 13px; font-weight: 800; color: #1e293b !important;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">المستلم التجريبي:</span>
                                </td>
                                <td style=""padding: 8px 0; font-family: monospace; font-size: 14px; font-weight: 800; color: #0f172a !important;"">
                                    <span style=""color: #0f172a !important; font-weight: 800;"">{safeRecipient}</span>
                                </td>
                            </tr>
                            <tr>
                                <td style=""padding: 8px 0; width: 130px; font-size: 13px; font-weight: 800; color: #1e293b !important;"">
                                    <span style=""color: #1e293b !important; font-weight: 800;"">توقيت الإرسال:</span>
                                </td>
                                <td style=""padding: 8px 0; font-family: monospace; font-size: 13px; font-weight: 700; color: #475569 !important;"">
                                    <span style=""color: #475569 !important; font-weight: 700;"">{CentralPress.API.Helpers.ArabicDigits.FormatDate(DateTime.UtcNow, "yyyy-MM-dd HH:mm:ss")} ت.ع.م</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>

                <!-- Footer -->
                <div style=""background-color: #f8fafc; border-top: 1px solid #e2e8f0; padding: 18px 24px; text-align: center; color: #64748b; font-size: 12px;"">
                    <p style=""margin: 0 0 4px 0; font-weight: 700; color: #334155 !important;"">إدارة نظم المعلومات والتحول الرقمي • مطبعة جامعة أسيوط المركزية</p>
                    <p style=""margin: 0; color: #94a3b8 !important; font-size: 11px;"">تم إرسال هذا البريد التجريبي تلقائياً من التطبيق المركزي.</p>
                </div>
            </div>";

        var (success, error) = await SendDirectSmtpAsync(testRecipientEmail, "مسؤول النظام", subject, bodyHtml);
        if (success)
        {
            return (true, $"تم إرسال بريد الاختبار بنجاح إلى ({testRecipientEmail}) عبر خادم ({settings.Host}:{settings.Port})", null);
        }
        else
        {
            return (false, "فشل إرسال بريد الاختبار عبر SMTP", error);
        }
    }

    private async Task<(bool Success, string? ErrorMessage)> SendWithHangfireFallbackAsync(
        string recipientEmail,
        string recipientName,
        string subject,
        string htmlContent)
    {
        var (success, error) = await SendDirectSmtpAsync(recipientEmail, recipientName, subject, htmlContent);
        if (!success && _backgroundJobClient != null)
        {
            try
            {
                var jobId = _backgroundJobClient.Enqueue<IEmailRetryJob>(
                    job => job.SendEmailWithRetryAsync(recipientEmail, recipientName, subject, htmlContent));
                _logger.LogWarning(
                    "[HANGFIRE QUEUED] Email to {Email} failed immediately ({Error}); queued background retry job #{JobId}.",
                    recipientEmail,
                    error,
                    jobId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[HANGFIRE ENQUEUE FAILED] Could not schedule email retry job for {Email}.", recipientEmail);
            }
        }
        return (success, error);
    }

    public static string NormalizeAppPassword(string? rawPassword)
    {
        if (string.IsNullOrWhiteSpace(rawPassword)) return string.Empty;
        return string.Concat(rawPassword.Where(c => !char.IsWhiteSpace(c)));
    }

    public static SecureSocketOptions ResolveSocketOptions(int port, bool enableSsl, bool? useImplicitSsl)
    {
        bool implicitSsl = useImplicitSsl ?? (port == 465 && enableSsl);
        if (implicitSsl)
        {
            return SecureSocketOptions.SslOnConnect;
        }
        return enableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None;
    }

    public EmailResolvedSettings ResolveEmailSettings()
    {
        var rawEmail = _config["EmailSettings:Email"]
            ?? _config["EmailSettings:SenderEmail"]
            ?? _config["SmtpSettings:SenderEmail"];
        var rawUserName = _config["EmailSettings:UserName"]
            ?? _config["SmtpSettings:UserName"];
        var rawPassword = _config["EmailSettings:AppPassword"]
            ?? _config["EmailSettings:Password"]
            ?? _config["SmtpSettings:AppPassword"]
            ?? _config["SmtpSettings:Password"];

        var host = !string.IsNullOrWhiteSpace(_config["EmailSettings:Host"])
            ? _config["EmailSettings:Host"]!.Trim()
            : (!string.IsNullOrWhiteSpace(_config["SmtpSettings:Host"])
                ? _config["SmtpSettings:Host"]!.Trim()
                : "smtp.gmail.com");

        var portStr = _config["EmailSettings:Port"] ?? _config["SmtpSettings:Port"];
        int port = 465;
        if (!string.IsNullOrWhiteSpace(portStr) && int.TryParse(portStr, out var parsedPort) && parsedPort > 0)
        {
            port = parsedPort;
        }

        var sslStr = _config["EmailSettings:EnableSsl"] ?? _config["SmtpSettings:EnableSsl"];
        bool enableSsl = string.IsNullOrWhiteSpace(sslStr) || (bool.TryParse(sslStr, out var ssl) && ssl);

        var implicitStr = _config["EmailSettings:UseImplicitSsl"] ?? _config["SmtpSettings:UseImplicitSsl"];
        bool? explicitImplicit = !string.IsNullOrWhiteSpace(implicitStr) && bool.TryParse(implicitStr, out var parsedImplicit)
            ? parsedImplicit
            : null;

        var authStr = _config["EmailSettings:EnableAuthentication"] ?? _config["SmtpSettings:EnableAuthentication"];
        bool enableAuthentication = string.IsNullOrWhiteSpace(authStr) || (bool.TryParse(authStr, out var parsedAuth) && parsedAuth);

        var senderEmail = (!string.IsNullOrWhiteSpace(rawEmail) ? rawEmail : rawUserName)?.Trim();
        var userName = (!string.IsNullOrWhiteSpace(rawUserName) ? rawUserName : rawEmail)?.Trim();
        var senderName = _config["EmailSettings:SenderName"]
            ?? _config["SmtpSettings:SenderName"]
            ?? "مطبعة جامعة أسيوط المركزية";

        var password = NormalizeAppPassword(rawPassword);
        var socketOptions = ResolveSocketOptions(port, enableSsl, explicitImplicit);

        bool isConfigured = !string.IsNullOrWhiteSpace(host)
            && !string.IsNullOrWhiteSpace(senderEmail)
            && !IsPlaceholder(senderEmail)
            && (!enableAuthentication || (!string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(password) && !IsPlaceholder(password)));

        return new EmailResolvedSettings(
            isConfigured,
            host,
            port,
            enableSsl,
            socketOptions,
            enableAuthentication,
            userName,
            senderEmail,
            senderName,
            password);
    }

    private static bool IsPlaceholder(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        return value.Contains("YOUR_GMAIL", StringComparison.OrdinalIgnoreCase)
            || value.Contains("YOUR_16_CHAR", StringComparison.OrdinalIgnoreCase)
            || value.Contains("REPLACE_WITH", StringComparison.OrdinalIgnoreCase)
            || value.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<(bool Success, string? ErrorMessage)> SendDirectSmtpAsync(string recipientEmail, string recipientName, string subject, string htmlContent)
    {
        try
        {
            var settings = ResolveEmailSettings();

            if (!settings.IsConfigured || string.IsNullOrWhiteSpace(settings.SenderEmail))
            {
                _logger.LogWarning("[SMTP SKIPPED] Incomplete EmailSettings/SmtpSettings configuration.");
                return (false, "إعدادات البريد الإلكتروني (Gmail AppPassword / Host / Port) غير مكتملة في إعدادات الخادم.");
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.To.Add(new MailboxAddress(string.IsNullOrWhiteSpace(recipientName) ? recipientEmail : recipientName, recipientEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlContent }.ToMessageBody();

            using var client = new SmtpClient();
            client.Timeout = 12000;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));

            await client.ConnectAsync(settings.Host, settings.Port, settings.SocketOptions, cts.Token);
            if (settings.EnableAuthentication)
            {
                await client.AuthenticateAsync(settings.UserName!, settings.Password, cts.Token);
            }
            await client.SendAsync(message, cts.Token);
            await client.DisconnectAsync(true, CancellationToken.None);

            _logger.LogInformation("[SMTP SUCCESS] Email successfully dispatched to {Email} via {Host}:{Port} ({SocketOptions})",
                recipientEmail, settings.Host, settings.Port, settings.SocketOptions);
            return (true, null);
        }
        catch (OperationCanceledException)
        {
            _logger.LogError("[SMTP TIMEOUT] Timed out connecting/sending email to {Email}.", recipientEmail);
            return (false, "انتهت مهلة الاتصال بخادم البريد الإلكتروني (SMTP). يرجى التحقق من اتصال المنفذ وإعدادات SSL.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[SMTP FAILURE] Could not dispatch email via SMTP ({Message})", ex.Message);
            return (false, $"تعذر إرسال البريد عبر SMTP: {ex.Message}");
        }
    }
}
