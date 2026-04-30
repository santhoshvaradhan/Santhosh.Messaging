using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santhosh.Messaging.Contracts.Interfaces
{
    /// <summary>
    /// IEvent interface represents a basic contract for events in the messaging system.
    /// </summary>
    public interface IEvent
    {
        public Guid Id { get; set; } // A unique identifier for the event, typically used for tracking and correlation purposes. This property is of type Guid, which ensures that each event can be uniquely identified across the system.
        public DateTime CreateAt { get; set; } // The timestamp indicating when the event was created. This property is of type DateTime and is used to track the creation time of the event, which can be useful for logging, auditing, and processing events in a timely manner.
    }
}
