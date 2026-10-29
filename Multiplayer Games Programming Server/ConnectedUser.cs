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
		public Thread t;
		private int m_id;

		public ConnectedUser(Socket socket, ParameterizedThreadStart ClientMethod, int id)
		{
			m_id = id;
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
			writer.WriteLine("Hello");
			writer.Flush();
			string? m = message.ToJson();
			writer.WriteLine(m);
			//Debug.WriteLine("Logged in");
			writer.Flush(); // must flush anytime writer writes line
			
		}

		public void SendToServer()
		{

		}
	}
}
