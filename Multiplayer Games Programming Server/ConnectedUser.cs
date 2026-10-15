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

		public ConnectedUser(Socket socket, ParameterizedThreadStart ClientMethod)
		{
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

		public void Send(string message)
		{
			Console.WriteLine("Message Received: " + message);
			writer.WriteLine("Logged in");
			writer.Flush(); // must flush anytime writer writes line
		}
	}
}
