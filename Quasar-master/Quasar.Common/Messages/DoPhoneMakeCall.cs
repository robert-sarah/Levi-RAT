using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneMakeCall : IMessage
    {
        [ProtoMember(1)]
        public string PhoneNumber { get; set; }
    }
}

