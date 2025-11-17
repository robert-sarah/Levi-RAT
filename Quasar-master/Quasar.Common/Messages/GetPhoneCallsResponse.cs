using ProtoBuf;
using Quasar.Common.Models;
using System.Collections.Generic;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class GetPhoneCallsResponse : IMessage
    {
        [ProtoMember(1)]
        public List<PhoneCall> Calls { get; set; }
    }
}

