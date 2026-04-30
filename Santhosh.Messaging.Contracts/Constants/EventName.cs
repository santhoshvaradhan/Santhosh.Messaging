using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santhosh.Messaging.Contracts.Constants
{
    /// <summary>
    /// Events class defines constant strings that represent the different types of events that can occur in the messaging system.
    /// </summary>
    public static class EventName
    {
        /// <summary>
        /// Email class contains constants related to email events, such as sending an email.
        /// It also includes nested classes for different versions of the email event, allowing for versioning and backward compatibility in the messaging system.
        /// </summary>
        public static class Email
        {
            /// <summary>
            /// Type constant represents the event type for sending an email message.
            /// This string can be used throughout the application to identify when an email send event is being triggered, allowing for consistent handling of this type of event across different components or services in the messaging system.
            /// </summary>
            public const string Type = "email.send";

            /// Versions class contains constants for different versions of the email event. This allows for maintaining backward compatibility as the system evolves and new versions of the email event are introduced.
            public static class Versions
            {
                public const string V1 = "v1";
                public const string V2 = "v2";
            }
        }

        /// <summary>
        /// Sms class contains constants related to SMS events, such as sending an SMS.
        /// Versioning is also included for SMS events, allowing for different versions of the SMS event to coexist in the system, which can be useful for maintaining backward compatibility as the system evolves.
        /// </summary>
        public static class Sms
        {
            /// <summary>
            /// The Type constant represents the event type for sending an SMS message. 
            /// This string can be used throughout the application to identify when an SMS send event is being triggered, allowing for consistent handling of this type of event across different components or services in the messaging system.
            /// </summary>
            public const string Type = "sms.send";

            /// <summary>
            /// Versions class contains constants for different versions of the SMS event. This allows for maintaining backward compatibility as the system evolves and new versions of the SMS event are introduced.
            /// </summary>
            public static class Versions
            {
                public const string V1 = "v1";
            }
        }
    }
}
