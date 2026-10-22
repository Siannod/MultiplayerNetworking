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

		public string ToJson()
		{
			var options = new JsonSerializerOptions
			{
				Converters = {new PacketConverter() },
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
		[JsonPropertyName("")]
		string x;
	}

	class PacketConverter : JsonConverter<Packet>
	{
        public override Packet? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
			{
				var root = doc.RootElement;
				if(root.TryGetProperty("Type", out var typeProperty))
				{
					if (typeProperty.GetByte() == (byte)PacketType.MSG)
					{
						return JsonSerializer.Deserialize<Message>(root.GetRawText(), options);
					}
				}
			}
			throw new JsonException("Uknown Type");
        }
        public override void Write(Utf8JsonWriter writer, Packet value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}