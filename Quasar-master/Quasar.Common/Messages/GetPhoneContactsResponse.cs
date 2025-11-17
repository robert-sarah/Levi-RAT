using ProtoBuf;
using Quasar.Common.Models;
using System.Collections.Generic;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class GetPhoneContactsResponse : IMessage
    {
        [ProtoMember(1)]
        public List<PhoneContact> Contacts { get; set; }
    }
}

