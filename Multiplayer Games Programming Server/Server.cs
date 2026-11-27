using Packet_Library;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Numerics;
using System.Reflection.PortableExecutable;
using System.Text;


namespace Game_Server
{
	internal class Server
	{
		TcpListener m_TcpListener;
		int m_id;
		int m_playing;
		ConcurrentDictionary<int, ConnectedUser> m_Clients;
        ConcurrentDictionary<int, int> m_Game;

        UdpClient m_UdpListener;

        public Server(string ipAddress, int port)
		{
			m_Clients = new ConcurrentDictionary<int, ConnectedUser>();
			m_Game = new ConcurrentDictionary<int, int>();
			IPAddress ip = IPAddress.Parse(ipAddress);
			m_TcpListener = new TcpListener(ip, port);
			m_UdpListener = new UdpClient(port);
            m_id = 0;
			m_playing = 0;
		}

		public void Start()
		{
			try
			{
				UDPListen();
                m_TcpListener.Start();
                while (true)
				{
					Socket socket = m_TcpListener.AcceptSocket();
					ConnectedUser u = new ConnectedUser(socket, ClientMethod, m_id, -1);

					m_Clients.TryAdd(m_id, u);
					m_Clients[m_id].t.Start(m_id);
					LoginPacket log = new LoginPacket(m_id);
					m_Clients[m_id].Send(log);
					m_id++;

				}

			}
			catch(Exception e)
			{
				Console.WriteLine("Error: " + e.Message);
			}
		}

		async Task UDPListen()
		{
			while(true)
			{
                UdpReceiveResult receiveResult = await m_UdpListener.ReceiveAsync();
                byte[] receivedData = receiveResult.Buffer;

                string message = Encoding.UTF8.GetString(receivedData, 0, receivedData.Length);
				
				try
				{
					Packet? packet = Packet.Deserialise(message);
					switch(packet.m_Type)
					{
                        case PacketType.POSITION:
                            foreach (ConnectedUser user in m_Clients.Values)
                            {
								PositionPacket posPack = (PositionPacket)packet;

                                if (user.GetID() != posPack.ID)
                                {
                                    m_UdpListener.SendAsync(receivedData, receivedData.Length, user.receiveResult.RemoteEndPoint);

                                }
                            }
                            break;
                        case PacketType.LOGIN:
                            LoginPacket loginPacket = (LoginPacket)packet;
                            foreach (ConnectedUser u in m_Clients.Values)
                            {
                                if (u.GetID() == loginPacket.ID)
                                {
									u.receiveResult = receiveResult;
                                }
                            }
                            break;
                        
                    }
                }
                catch (Exception e)
				{
					Console.WriteLine("Error: " + e.Message);
                }
            }
        }

		public void Stop()
		{
			m_TcpListener.Stop();
		}
		private void CheckUsers(Packet packet, int id)
		{
            
            
        }
		private void ClientMethod(object objid)
		{
			string? message;
            int id = (int)objid;
            try
			{
                while ((message = m_Clients[id].Read()) != null)
                {
					Packet? packet = Packet.Deserialise(message);
					switch(packet.m_Type)
					{
						case PacketType.MSG:
							Message msg = (Message)packet;
                            msg.PrintToConsole();

                            break;
						case PacketType.USERJOINED:
                            /*
							UserJoinedPacket p = (UserJoinedPacket)packet;
							foreach(ConnectedUser user in m_Clients.Values)
							{
								if (user.GetID() != p.NewID)
								{
									user.Send(p);
								}
							}
							*/
                            UserJoinedPacket p = (UserJoinedPacket)packet;
                            foreach (int i in m_Clients.Keys)
                            {
                                if (p.OpponentID == i)
                                {
                                    m_Clients[i].Send(p);
                                    break;
                                }
                            }
                            break;
						case PacketType.BULLETFIRED:
							/*foreach (ConnectedUser user in m_Clients.Values)
							{
								if (user.GetID() != id)
								{
									user.Send(packet);
								}
							}*/
							BulletFired bullet = (BulletFired)packet;
							foreach (int i in m_Clients.Keys)
							{
								if (bullet.OpponentID == i)
								{
									m_Clients[i].Send(bullet);
								}
								

							}
							break;
						case PacketType.TARGETS:
							/*foreach (ConnectedUser user in m_Clients.Values)
                            {
                                if (user.GetID() != id)
                                {
                                    user.Send(packet);
                                }
                            }*/
							TargetPacket target = (TargetPacket)packet;
							foreach (int i in m_Clients.Keys)
							{
								if (target.OpponentID == i)
								{
									m_Clients[i].Send(target);
								}
							}
                        break;
						case PacketType.PLAYING:
							PlayingPacket play = (PlayingPacket)packet;
							bool joinedGame = false;
							if (m_Game.IsEmpty) // if no games currently running
							{
								m_Game.TryAdd(play.m_id, -1); // create "lobby" with your id and -1
							}
							else
							{
								foreach(int i in m_Game.Keys)
								{
									if (m_Game[i] == -1) // if opponent in lobby without opponent
									{
										m_Game[i] = play.m_id; // set your id into game
										m_Clients[play.m_id].Send(new PlayingPacket(play.m_id, i)); // 
										m_Clients[i].Send(new PlayingPacket(play.m_id, i));
                                    }
								}
							}


							/*
								if (!joinedGame)
								{
									m_Game.TryAdd(play.m_id, -1);
									m_Clients[play.m_id].Send(new PlayingPacket(play.m_id, m_playing));
									m_playing++;
								}*/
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
