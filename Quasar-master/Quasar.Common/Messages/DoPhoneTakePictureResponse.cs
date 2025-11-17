using ProtoBuf;

namespace Quasar.Common.Messages
{
    [ProtoContract]
    public class DoPhoneTakePictureResponse : IMessage
    {
        [ProtoMember(1)]
        public byte[] ImageData { get; set; }
    }
}

