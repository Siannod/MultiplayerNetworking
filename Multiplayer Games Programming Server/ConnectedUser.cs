using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using Packet_Library;

namespace Game_Server
{
	internal class ConnectedUser
	{
		NetworkStream stream;
		StreamReader reader;
		StreamWriter writer;
		Socket socket;
		public UdpReceiveResult receiveResult;
        public Thread t;
		private int m_id;
		private int m_playingID;

		public ConnectedUser(Socket socket, ParameterizedThreadStart ClientMethod, int id, int playing)
		{
			m_id = id;
			m_playingID = playing;
			t = new Thread(ClientMethod);
			this.socket = socket;
			stream = new NetworkStream(socket, false);
			writer = new StreamWriter(stream, Encoding.UTF8);
			reader = new StreamReader(stream, Encoding.UTF8);
			
        }

		public void Close()
		{
			socket?.Close();
		}

		public string? Read()
		{
			return reader.ReadLine();
		}
		public int GetID()
		{
			return m_id;
		}
		public void Send(Packet message)
		{
			
			string? m = message.ToJson();
			writer.WriteLine(m);
			writer.Flush(); // must flush anytime writer writes line
			
		}

		

		public void SendToServer()
		{

		}
	}
}
