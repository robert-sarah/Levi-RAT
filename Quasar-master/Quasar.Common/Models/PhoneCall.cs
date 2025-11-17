using ProtoBuf;
using System;

namespace Quasar.Common.Models
{
    [ProtoContract]
    public class PhoneCall
    {
        [ProtoMember(1)]
        public string Id { get; set; }

        [ProtoMember(2)]
        public string Number { get; set; }

        [ProtoMember(3)]
        public string Name { get; set; }

        [ProtoMember(4)]
        public DateTime Date { get; set; }

        [ProtoMember(5)]
        public int Duration { get; set; } // en secondes

        [ProtoMember(6)]
        public int Type { get; set; } // 1 = Incoming, 2 = Outgoing, 3 = Missed
    }
}

