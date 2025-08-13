using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confluent.Kafka;

namespace Strxr.Trader.Common
{
    public class ApiConfig
    {
        public string BaseUrl { get; set; }
        public string IbClientBaseUrl { get; set; }
        public KafkaConfig KafkaConfig { get; set; }
        public string? DefaultTwsHost { get; set; }
        public double TimerFrequency { get; set; } = 1000;
    }

    public class KafkaConfig
    {
        public AutoOffsetReset AutoOffsetReset { get; set; } = AutoOffsetReset.Earliest;
        public SecurityProtocol SecurityProtocol { get; set; } = Confluent.Kafka.SecurityProtocol.SaslSsl;
        public SaslMechanism SaslMechanism { get; set; } = SaslMechanism.ScramSha512;
    }
}
