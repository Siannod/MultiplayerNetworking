using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Packet_Library
{
	public enum PacketType
	{
		MSG,
		POSITION,
		LOGIN,
		USERJOINED,
		BULLETPOSITION,
        BULLETFIRED,
		TARGETS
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

					else if (typeProperty.GetByte() == (byte)PacketType.POSITION)
					{
                        return JsonSerializer.Deserialize<PositionPacket>(root.GetRawText(), options);
                    }

					else if(typeProperty.GetByte() == (byte)PacketType.LOGIN)
					{
                        return JsonSerializer.Deserialize<LoginPacket>(root.GetRawText(), options);

                    }
                    else if (typeProperty.GetByte() == (byte)PacketType.USERJOINED)
                    {
                        return JsonSerializer.Deserialize<UserJoinedPacket>(root.GetRawText(), options);

                    }
					else if (typeProperty.GetByte() == (byte)PacketType.BULLETPOSITION)
                    {
                        return JsonSerializer.Deserialize<BulletPositionPacket>(root.GetRawText(), options);
                    }
					else if (typeProperty.GetByte() == (byte)PacketType.BULLETFIRED)
					{
                        return JsonSerializer.Deserialize<BulletFired>(root.GetRawText(), options);

                    }
					else if (typeProperty.GetByte() == (byte)PacketType.TARGETS)
					{
						return JsonSerializer.Deserialize<TargetPacket>(root.GetRawText(), options);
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

	public class PositionPacket : Packet
	{
		[JsonPropertyName("Pos - x")]
		public float m_X;
		[JsonPropertyName("Pos - y")]
		public float m_Y;

		[JsonPropertyName("Rotation")]
		public float m_Rotation;
		[JsonPropertyName("ID")]
		public int ID;
        public PositionPacket()
		{
			m_Type = PacketType.POSITION;
		}

		public PositionPacket(float x, float y, float rotation, int id)
		{
			m_Type = PacketType.POSITION;
			m_X = x;
			m_Y = y;
			m_Rotation = rotation;
			ID = id;
		}
	}

	public class LoginPacket : Packet
	{
		[JsonPropertyName("ID")]
		public int ID;

		public LoginPacket()
		{
			m_Type = PacketType.LOGIN;
		}

		public LoginPacket(int id)
		{
			m_Type = PacketType.LOGIN;
			ID = id;
		}
	}

	public class UserJoinedPacket : Packet
	{
		[JsonPropertyName("NewID")]
		public int NewID;

		public UserJoinedPacket()
		{
			m_Type = PacketType.USERJOINED;
		}
		public UserJoinedPacket(int joinedID)
		{
			m_Type= PacketType.USERJOINED;
			NewID = joinedID;
		}
	}
    public class BulletPositionPacket : Packet
    {
        [JsonPropertyName("Pos - x")]
        public float m_X;
        [JsonPropertyName("Pos - y")]
        public float m_Y;

        [JsonPropertyName("Rotation")]
        public float m_Rotation;

        public BulletPositionPacket()
        {
            m_Type = PacketType.BULLETPOSITION;
        }

        public BulletPositionPacket(float x, float y, float rotation)
        {
            m_Type = PacketType.BULLETPOSITION;
            m_X = x;
            m_Y = y;
            m_Rotation = rotation;
        }
    }

	public class BulletFired : Packet
	{
        [JsonPropertyName("Pos - x")]
        public float m_X;
        [JsonPropertyName("Pos - y")]
        public float m_Y;
		[JsonPropertyName("Up - x")]
		public float m_upX;
        [JsonPropertyName("Up - y")]
        public float m_upY;
        [JsonPropertyName("Rotation")]
		public float m_Rotation;
		[JsonPropertyName("ID")]
		public int ID;

        public BulletFired()
        {
            m_Type = PacketType.BULLETFIRED;
        }
		public BulletFired(float x, float y, float rotation, float upX, float upY, int ID)
        {
            m_Type = PacketType.BULLETFIRED;
            m_X = x;
            m_Y = y;
            m_Rotation = rotation;
            m_upX = upX;
            m_upY = upY;
            this.ID = ID;
        }
    }

	public class TargetPacket : Packet
	{
		[JsonPropertyName("Pos - x")]
		public List<float>? m_x;
		[JsonPropertyName("Pos - y")]
		public List<float>? m_y;
		[JsonPropertyName("Scale")]
		public List<int>? m_scale;
		
		public TargetPacket()
		{
			m_Type = PacketType.TARGETS;
		}


		public TargetPacket(List<float> x, List<float> y, List<int> scale)
		{
			m_Type = PacketType.TARGETS;
			m_x = x; m_y = y;
			m_scale = scale;
		}
	}
}