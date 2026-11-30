using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Packet_Library;
using Game_Client.Core.Utilities;
using Game_Client.Core;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using System.Threading.Tasks;
using System.Reflection.Metadata.Ecma335;

namespace Game_Client.GameCode
{
    internal class ClientNetworking
    {
        private static ClientNetworking Instance;

        public static ClientNetworking m_Instance
        {
            get
            {
                if (Instance == null)
                {
                    return Instance = new ClientNetworking();
                }

                return Instance;
            }
        }

        /// <summary>
        /// only update this from the SetClientID Function
        /// </summary>
        int m_ClientID = -1;
        public int m_OpponentID = -1;
        
        public int ClientID
        {
            get { return m_ClientID; }
        }

        public Action<int> OnClientIDUpdate;
        public Action<Vector2, float> onRemoteShipMovement;
        public Action onBulletFired;
        public Action<int> onNewUserJoined;
        public Action onPlayerLeave;
        public Action LoadWaitingScene;
        public Action LoadGameScene;
        
        public Action<List<float>, List<float>, List<int>> onReceiveTargets;
        TcpClient m_TcpClient;
        UdpClient m_UdpClient;

        NetworkStream m_Stream;
        StreamReader m_Reader;
        StreamWriter m_Writer;

        

        ClientNetworking()
        {
            m_TcpClient = new TcpClient();
            m_UdpClient = new UdpClient();

        }
        public void PlayerLeaveGame()
        {
            m_OpponentID = -1;
            TCPSendMessage(new LoginPacket(ClientNetworking.m_Instance.ClientID).ToJson());
        }
        public bool Connect(string ip, int port)
        {
            try
            {
                m_TcpClient.Connect(ip, port);
                m_UdpClient.Connect(ip, port);
                onPlayerLeave += PlayerLeaveGame;
                m_Stream = m_TcpClient.GetStream();
                m_Reader = new StreamReader(m_Stream, Encoding.UTF8);
                m_Writer = new StreamWriter(m_Stream, Encoding.UTF8);
                Run();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine("Error received: " + e);
            }
            return false;
        }

        public void Run()
        {
            Thread tTCP = new Thread(new ThreadStart(TcpProcessServerResponse));
            tTCP.Name = "TCP PROCESS SERVER RESPONSE";
            
            tTCP.Start();
            
            UdpProcessServerResponse();
        }
        async Task UdpProcessServerResponse()
        {
            try
            {
                while(m_TcpClient.Connected)
                {
                    UdpReceiveResult receiveResult = await m_UdpClient.ReceiveAsync();
                    byte[] receivedData = receiveResult.Buffer;

                    string message = Encoding.UTF8.GetString(receivedData, 0, receivedData.Length);
                    //Console.WriteLine("UDP Message Received: " + message);
                    Packet packet = Packet.Deserialise(message);
                    switch(packet.m_Type)
                    {
                        case PacketType.POSITION:
                            PositionPacket positionPacket = (PositionPacket)packet;
                            if(positionPacket.ID != m_ClientID)
                                onRemoteShipMovement?.Invoke(new Vector2(positionPacket.m_X, positionPacket.m_Y), positionPacket.m_Rotation);
                            break;
                    }
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine("Client UDP Read Method exception: " + e.Message);
            }
        }
        public void UdpSendMessage(string message)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(message);
            m_UdpClient.Send(bytes, bytes.Length);
        }
        private void TcpProcessServerResponse()
        {
            string message = "";
            try
            {
                
                while(m_TcpClient.Connected)
                {
                    message = m_Reader.ReadLine();
                    Packet packet = Packet.Deserialise(message);
                    switch (packet.m_Type)
                    {
                        case PacketType.MSG:
                            Message msg = (Message)packet;
                            msg.PrintToConsole();
                            break;
                        case PacketType.LOGIN:
                            LoginPacket loginPacket = (LoginPacket)packet;
                            SetClientID(loginPacket.ID);
                            UdpSendMessage(loginPacket.ToJson());
                            break;
                        case PacketType.USERJOINED:
                            UserJoinedPacket joinedPack = (UserJoinedPacket)packet;
                            if (joinedPack.NewPlayersID == m_OpponentID)
                            {
                                onNewUserJoined(joinedPack.NewPlayersID);
                            }
                            break;
                        case PacketType.BULLETFIRED:
                            BulletFired bulletFiredPacket = (BulletFired)packet;
                            onBulletFired?.Invoke();
                            break;
                        case PacketType.TARGETS:
                            TargetPacket targetPacket = (TargetPacket)packet;
                            if (m_OpponentID == targetPacket.m_id) 
                            {
                                onReceiveTargets(targetPacket.m_x, targetPacket.m_y, targetPacket.m_scale);
                            }
                            break;
                        case PacketType.PLAYING:
                            PlayingPacket play = (PlayingPacket)packet;

                            if (play.m_id == ClientID) // if client is joining game
                            {
                                m_OpponentID = play.m_OppID;
                                LoadWaitingScene?.Invoke();

                            }
                            else if (play.m_OppID == ClientID) // if client being joined
                            {
                                m_OpponentID = play.m_id;
                                LoadWaitingScene?.Invoke();
                            }
                            break;
                        case PacketType.GAMEREADY:
                            GameReadyPacket game = (GameReadyPacket)packet;
                            if (ClientID == game.m_ClientID || ClientID == game.m_OpponentID)
                                LoadGameScene?.Invoke();
                            break;
                    }

                }              
            }
            catch(Exception e)
            {
                Debug.WriteLine("Error: " + e);
                Debug.WriteLine(message);
            }
        }

        public void TCPSendMessage(string message)
        {
            m_Writer.WriteLine(message);
            m_Writer.Flush();
        }

        public void Login()
        {
            SetClientID(0);

            UdpSendMessage(new Message(m_ClientID, "Establishing Connection").ToJson());
        }

        /// <summary>
        /// This function will set the network ID and update the windows title. Use this to help with debugging.
        /// </summary>
        /// <param name="networkID"></param>
        public void SetClientID(int networkID)
        {
            m_ClientID = networkID;
            
            OnClientIDUpdate(networkID);
            
        }

    }
}
