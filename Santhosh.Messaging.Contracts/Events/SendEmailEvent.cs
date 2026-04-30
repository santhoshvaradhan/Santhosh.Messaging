using Santhosh.Messaging.Contracts.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santhosh.Messaging.Contracts.Events
{
    /// <summary>
    /// Sends an email based on a specified template and recipient information. 
    /// This event is used to trigger the process of sending an email, where the email content is generated from a predefined template and populated with dynamic data provided in the event. 
    /// The event includes properties for the email template identifier, recipient's email address, and a dictionary of data that can be used to fill in placeholders within the email template. 
    /// This allows for flexible and dynamic email generation based on different templates and data inputs.
    /// </summary>
    public class SendEmailEvent : IEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Automatically generate a new unique identifier for each event instance
        public DateTime CreateAt { get; set; } = DateTime.Now; // Set the creation time to the current time when the event is instantiated
        public required string TemplateId { get; set; } // The identifier for the email template to be used when sending the email. This should correspond to a template defined in your system (e.g., "WelcomeEmail", "PasswordResetEmail", etc.)
        public required string To { get; set; } // The recipient's email address. This is where the email will be sent.
        public required Dictionary<string, object> Data { get; set; } // A dictionary to hold any additional data that may be needed to populate the email template. The keys in this dictionary should correspond to placeholders in the email template, and the values will be used to replace those placeholders when the email is generated.

        // Parameterless constructor for deserialization
        // This is required for some serialization frameworks that need to create an instance of the class before setting properties
        public SendEmailEvent( string templateId, string to, Dictionary<string, object> data)
        {
            TemplateId = templateId;
            To = to;
            Data = data;
        }

        // Constructor with all parameters, including Id and CreateAt, for cases where you want to specify these values explicitly (e.g., when reconstructing an event from a database or message queue)
        // This constructor allows you to set all properties, including Id and CreateAt, which can be useful for testing or when you want to maintain the original event metadata
        public SendEmailEvent(Guid id, DateTime createAt, string templateId, string to, Dictionary<string, object> data)
        {
            Id = id;
            CreateAt = createAt;
            TemplateId = templateId;
            To = to;
            Data = data;
        }

    }
}
