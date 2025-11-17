using ProtoBuf;

namespace Quasar.Common.Models
{
    [ProtoContract]
    public class PhoneLocation
    {
        [ProtoMember(1)]
        public double Latitude { get; set; }

        [ProtoMember(2)]
        public double Longitude { get; set; }

        [ProtoMember(3)]
        public double Accuracy { get; set; }

        [ProtoMember(4)]
        public string Address { get; set; }
    }
}

