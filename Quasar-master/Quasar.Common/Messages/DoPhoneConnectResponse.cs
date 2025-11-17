using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneConnectResponse : IMessage
    {
        [ProtoMember(1)]
        public bool Success { get; set; }

        [ProtoMember(2)]
        public string Message { get; set; }
    }
}

