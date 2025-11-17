using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneRecordCall : IMessage
    {
        [ProtoMember(1)]
        public bool StartRecording { get; set; }
    }
}

