using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneSendSms : IMessage
    {
        [ProtoMember(1)]
        public string PhoneNumber { get; set; }

        [ProtoMember(2)]
        public string Message { get; set; }
    }
}

