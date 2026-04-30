using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santhosh.Messaging.Contracts.Constants
{
    /// TemplateNames class defines constant strings that represent the names of email and SMS templates used in the messaging system.
    public static class EmailTemplateNames
    {
        // Define constants for email template names
        // These can be used throughout the application to refer to specific email templates
        // Example template names
        public const string GeneralNotificationEmail = "GeneralEmail";
        public const string WelcomeEmail = "WelcomeEmail";
        public const string OtpEmail = "OtpEmail";
        public const string PasswordResetEmail = "PasswordResetEmail";

    }

    public static class SmsTemplateNames
    {
        // Define constants for SMS template names
        // These can be used throughout the application to refer to specific SMS templates
        // Example template names
        public const string GeneralNotificationSms = "GeneralSms";
        public const string OtpSms = "OtpSms";
        public const string AccountVerificationSms = "AccountVerificationSms";
    }
}
