using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Net;
using Packet_Library;
using System.Text;
using System.Net.WebSockets;

namespace Game_Server
{
	internal class Server
	{
		TcpListener m_TcpListener;

		ConcurrentDictionary<int, ConnectedUser> m_Clients;

		public Server(string ipAddress, int port)
		{
			IPAddress ip = IPAddress.Parse(ipAddress);
			m_TcpListener = new TcpListener(ip, port);
		}

		public void Start()
		{
			try
			{
				m_TcpListener.Start();
				Socket socket = m_TcpListener.AcceptSocket();
				ClientMethod(socket);
			}
			catch(Exception e)
			{
				Console.WriteLine("Error: " + e.Message);
			}
		}

		public void Stop()
		{
			m_TcpListener.Stop();
		}

		private void ClientMethod(Socket socket)
		{
			try
			{
				string? message;
				NetworkStream stream = new NetworkStream(socket, false);
				StreamReader reader = new StreamReader(stream, Encoding.UTF8);
				StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);

				
				while ((message = reader.ReadLine()) != null)
				{
					Console.WriteLine("Message Receieved; " + message);
					writer.WriteLine("Logged In");
					writer.Flush(); // must flush anytime the writer writes line
				}
			}
			catch ( Exception e)
			{
				Console.WriteLine("Error: " + e);
			}

			socket?.Close(); // The only piece of persistent data
		}
	}
}
