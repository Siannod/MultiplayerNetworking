using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Net;
using Packet_Library;

namespace Game_Server
{
	internal class Server
	{
		TcpListener m_TcpListener;

		ConcurrentDictionary<int, ConnectedUser> m_Clients;

		public Server(string ipAddress, int port)
		{
		}

		public void Start()
		{
		}

		public void Stop()
		{
		}

		private void ClientMethod(int index)
		{
		}
	}
}
