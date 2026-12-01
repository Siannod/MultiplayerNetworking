using System.ComponentModel;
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
        BULLETFIRED,
		TARGETS,
		PLAYING,
		LEAVEGAME,
		GAMEREADY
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

	public class GameReadyPacket : Packet
	{
        [JsonPropertyName("Client ID")]
        public int m_ClientID { get; set; }
        [JsonPropertyName("Opponent ID")]
        public int m_OpponentID { get; set; }

		public GameReadyPacket()
		{
			m_Type = PacketType.GAMEREADY;
		}
		public GameReadyPacket(int clientID, int oppID)
		{
			m_ClientID = clientID;
			m_OpponentID = oppID;
			m_Type = PacketType.GAMEREADY;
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
					
					else if (typeProperty.GetByte() == (byte)PacketType.BULLETFIRED)
					{
                        return JsonSerializer.Deserialize<BulletFired>(root.GetRawText(), options);

                    }
					else if (typeProperty.GetByte() == (byte)PacketType.TARGETS)
					{
						return JsonSerializer.Deserialize<TargetPacket>(root.GetRawText(), options);
					}
                    else if (typeProperty.GetByte() == (byte)PacketType.PLAYING)
                    {
                        return JsonSerializer.Deserialize<PlayingPacket>(root.GetRawText(), options);
                    }
                    else if (typeProperty.GetByte() == (byte)PacketType.LEAVEGAME)
                    {
                        return JsonSerializer.Deserialize<LeaveGamePacket>(root.GetRawText(), options);
                    }
                    else if (typeProperty.GetByte() == (byte)PacketType.GAMEREADY)
                    {
                        return JsonSerializer.Deserialize<GameReadyPacket>(root.GetRawText(), options);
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
        [JsonPropertyName("OpponentID")]
        public int OpponentID;
        public PositionPacket()
		{
			m_Type = PacketType.POSITION;
		}

		public PositionPacket(float x, float y, float rotation, int id, int oppID)
		{
			m_Type = PacketType.POSITION;
			m_X = x;
			m_Y = y;
			m_Rotation = rotation;
			ID = id; OpponentID = oppID;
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
		[JsonPropertyName("NewPlayersID")]
		public int NewPlayersID;
		[JsonPropertyName("OpponentID")]
		public int OpponentID;
        public UserJoinedPacket()
		{
			m_Type = PacketType.USERJOINED;
		}
		public UserJoinedPacket(int joinedID, int oppID)
		{
			m_Type= PacketType.USERJOINED;
            NewPlayersID = joinedID;
			OpponentID = oppID;
		}
	}

	public class LeaveGamePacket : Packet
	{
		[JsonPropertyName("ID")]
		public int m_ID;
		public LeaveGamePacket()
		{
			m_Type = PacketType.LEAVEGAME;
		}
		public LeaveGamePacket(int id)
		{
			m_ID = id;
            m_Type = PacketType.LEAVEGAME;
        }
	}

	public class BulletFired : Packet
	{
		[JsonPropertyName("ID")]
		public int ID;
        [JsonPropertyName("OpponentID")]
        public int OpponentID;
        public BulletFired()
        {
            m_Type = PacketType.BULLETFIRED;
        }
		public BulletFired(int ID, int oppID)
        {
            m_Type = PacketType.BULLETFIRED;
			this.ID = ID;
			OpponentID = oppID;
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
		[JsonPropertyName("ID")]
		public int m_id;
        [JsonPropertyName("OpponentID")]
        public int OpponentID;
        public TargetPacket()
		{
			m_Type = PacketType.TARGETS;
		}

		public TargetPacket(List<float> x, List<float> y, List<int> scale, int id, int oppId)
		{
			m_Type = PacketType.TARGETS;
			m_x = x; m_y = y;
			m_scale = scale;
			m_id = id; OpponentID = oppId;
		}
	}
	public class PlayingPacket : Packet
	{
		[JsonPropertyName("ID")]
		public int m_id;
		[JsonPropertyName("Oppenent ID")]
		public int m_OppID;

		public PlayingPacket()
		{
			m_Type = PacketType.PLAYING;
		}
		public PlayingPacket(int id, int oppID)
		{
            m_Type = PacketType.PLAYING;
			m_id = id; m_OppID = oppID;
        }
    }
}