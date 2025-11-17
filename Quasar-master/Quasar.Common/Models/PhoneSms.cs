using ProtoBuf;
using System;

namespace Quasar.Common.Models
{
    [ProtoContract]
    public class PhoneSms
    {
        [ProtoMember(1)]
        public string Id { get; set; }

        [ProtoMember(2)]
        public string Address { get; set; }

        [ProtoMember(3)]
        public string Body { get; set; }

        [ProtoMember(4)]
        public DateTime Date { get; set; }

        [ProtoMember(5)]
        public int Type { get; set; } // 1 = Received, 2 = Sent
    }
}

