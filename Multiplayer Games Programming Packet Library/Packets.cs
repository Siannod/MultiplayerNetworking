using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Packet_Library
{
	public enum PacketType
	{
		MSG
	}

	public class Packet
	{
		[JsonPropertyName("Type")]
		public PacketType m_Type { get; set; }
		public virtual void PrintToConsole()
		{
			Console.WriteLine("This is the base class");
		}
		public string ToJson()
		{
			var options = new JsonSerializerOptions
            {
                Converters = { new PacketConverter() },
                IncludeFields = true,
            };

            return JsonSerializer.Serialize(this, options);
		}

		public static Packet? Deserialise(string  json)
		{
            var options = new JsonSerializerOptions
            {
                Converters = { new PacketConverter() },
                IncludeFields = true,
            };

            return JsonSerializer.Deserialize<Packet>(json, options);
        }
	}

	public class Message : Packet
	{
		[JsonPropertyName("Sender")]
		public int m_SenderID { get; set; }
		[JsonPropertyName("Message")]
		public string m_Message { get; set; }


		public Message()
		{
			m_Type = PacketType.MSG;
		}

		public Message(int id, string msg)
		{
			m_Type = PacketType.MSG;
			m_SenderID = id;
			m_Message = msg;
		}

		public override void PrintToConsole()
		{
			Console.WriteLine("{0}: {1}", m_SenderID, m_Message);
		}
	}

    class PacketConverter : JsonConverter<Packet>
    {
        public override Packet? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
            {
                var root = doc.RootElement;
                if (root.TryGetProperty("Type", out var typeProperty))
                {
                    if (typeProperty.GetByte() == (byte)PacketType.MSG)
                    {
                        return JsonSerializer.Deserialize<Message>(root.GetRawText(), options);
                    }

                    
                    // Add more types here
                }
            }

            throw new JsonException("Unknown type");
        }

        public override void Write(Utf8JsonWriter writer, Packet value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}