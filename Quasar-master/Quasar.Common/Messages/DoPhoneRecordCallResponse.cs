using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneRecordCallResponse : IMessage
    {
        [ProtoMember(1)]
        public byte[] AudioData { get; set; }
    }
}

