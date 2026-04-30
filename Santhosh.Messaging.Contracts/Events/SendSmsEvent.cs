using Santhosh.Messaging.Contracts.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santhosh.Messaging.Contracts.Events
{
    /// <summary>
    /// Represents an event for sending an SMS message.
    /// This event is used to trigger the process of sending an SMS, where the SMS content is generated from a predefined template and populated with dynamic data provided in the event.
    /// </summary>
    public class SendSmsEvent : IEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Automatically generate a new unique identifier for each event instance
        public DateTime CreateAt{ get; set; } = DateTime.Now; // Set the creation time to the current time when the event is instantiated
        public required string TemplateId { get; set; } // The identifier for the SMS template to be used when sending the SMS. This should correspond to a template defined in your system (e.g., "OtpSms", "PromotionSms", etc.)
        public required string PhoneNumber { get; set; } // The recipient's phone number. This is where the SMS will be sent.
        public required Dictionary<string, string> Data { get; set; } // A dictionary to hold any additional data that may be needed to populate the SMS template. The keys in this dictionary should correspond to placeholders in the SMS template, and the values will be used to replace those placeholders when the SMS is generated.

        // Parameterless constructor for deserialization
        public SendSmsEvent (string templateId, string phoneNumber, Dictionary<string, string> data)
        {
                TemplateId = templateId;
                PhoneNumber = phoneNumber;
                Data = data;
        }
        // Constructor with all parameters, including Id and CreateAt, for cases where you want to specify these values explicitly (e.g., when reconstructing an event from a database or message queue)
        public SendSmsEvent(Guid id, DateTime createAt, string templateId, string phoneNumber, Dictionary<string, string> data)
        {
            Id = id;
            CreateAt = createAt;
            TemplateId = templateId;
            PhoneNumber = phoneNumber;
            Data = data;
        }
    }
}
