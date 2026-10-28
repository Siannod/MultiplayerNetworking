using Packet_Library;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Game_Server
{
	internal class Server
	{
		TcpListener m_TcpListener;
		int m_id;
		ConcurrentDictionary<int, ConnectedUser> m_Clients;

		public Server(string ipAddress, int port)
		{
			m_Clients = new ConcurrentDictionary<int, ConnectedUser>();
			IPAddress ip = IPAddress.Parse(ipAddress);
			m_TcpListener = new TcpListener(ip, port);
			m_id = 0;
		}

		public void Start()
		{
			try
			{
                m_TcpListener.Start();
                while (true)
				{

				Socket socket = m_TcpListener.AcceptSocket();

				ConnectedUser u = new ConnectedUser(socket, ClientMethod, m_id);

				m_Clients.TryAdd(m_id, u);
                m_Clients[m_id].t.Start(m_id);

					m_id++;
				}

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

		private void ClientMethod(object objid)
		{
			string? message;
            int id = (int)objid;
            try
			{
                while ((message = m_Clients[id].Read()) != null)
                {
					Packet? msgJson = Packet.Deserialise(message);
					switch(msgJson.m_Type)
					{
						case PacketType.MSG:
							msgJson.PrintToConsole();
							
                            break;
					}
                    
                }

            }
			catch ( Exception e)
			{
				Console.WriteLine("Error: " + e);
			}

			m_Clients[id].Close(); // The only piece of persistent data
		}
	}
}
