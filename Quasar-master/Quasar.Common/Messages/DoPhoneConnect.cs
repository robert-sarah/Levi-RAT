using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneConnect : IMessage
    {
        [ProtoMember(1)]
        public string PhoneIpAddress { get; set; }

        [ProtoMember(2)]
        public int PhonePort { get; set; }

        [ProtoMember(3)]
        public string PhoneType { get; set; } // "Android" ou "iOS"
    }
}

