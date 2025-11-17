using ProtoBuf;
using Quasar.Common.Models;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class GetPhoneLocationResponse : IMessage
    {
        [ProtoMember(1)]
        public PhoneLocation Location { get; set; }
    }
}

