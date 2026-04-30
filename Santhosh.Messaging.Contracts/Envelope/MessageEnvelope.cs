using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santhosh.Messaging.Contracts.Envelope
{
    /// <summary>
    /// MessageEnvelope is a generic class that serves as a wrapper for messages being sent through the messaging system.
    /// It encapsulates the event data along with metadata such as the event type and correlation ID. 
    /// This allows for a standardized way to package messages, making it easier to route and process them within the system. 
    /// The EventType property helps identify the type of event being sent, while the CorrelationId allows for tracking related messages across different components or services.
    /// The Data property holds the actual event data, which can be of any type specified by the generic parameter T.
    /// </summary>
    /// <typeparam name="T">The type of the event data being encapsulated in the envelope.</typeparam>
    public class MessageEnvelope<T>
    {
        // The type of the event being encapsulated in the envelope. This is typically a string that identifies the specific event type (e.g., "SendEmailEvent", "SendSmsEvent", etc.).
        // It can be used by the messaging system to route the message to the appropriate handler based on the event type.
        public required string EventType { get; set; }

        // Optional version property to indicate the version of the message format or schema being used.
        // This can be useful for backward compatibility and handling different versions of messages in the system.
        public string Version { get; set; } = "1.0"; 

        // A unique identifier for correlating related messages. This is often used in distributed systems to track the flow of a request across multiple services or components.
        // By including a correlation ID, you can easily trace the path of a message through the system and identify any issues that may arise.
        public required Guid CorrelationId { get; set; }

        // The actual event data being encapsulated in the envelope. This is a generic property that allows the envelope to hold any type of event, providing flexibility in the messaging system.
        public required T Data { get; set; }
    }
}
