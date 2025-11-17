using ProtoBuf;

namespace Quasar.Common.Models
{
    [ProtoContract]
    public class PhoneContact
    {
        [ProtoMember(1)]
        public string Id { get; set; }

        [ProtoMember(2)]
        public string Name { get; set; }

        [ProtoMember(3)]
        public string PhoneNumber { get; set; }

        [ProtoMember(4)]
        public string Email { get; set; }
    }
}

