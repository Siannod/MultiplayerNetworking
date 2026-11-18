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
        public int ClientID
        {
            get { return m_ClientID; }
        }

        public Action<int> OnClientIDUpdate;
        public Action<Vector2, float> onRemoteShipMovement;
        public Action<Vector2, float, Vector2> onBulletFired;
        public Action<int> onNewUserJoined;
        public Action bulletFired;
        public Action<List<float>, List<float>, List<int>> onReceiveTargets;
        TcpClient m_TcpClient;
        NetworkStream m_Stream;
        StreamReader m_Reader;
        StreamWriter m_Writer;

        ShipGameScene shipgame;

        ClientNetworking()
        {
            m_TcpClient = new TcpClient();
        }

        public bool Connect(string ip, int port)
        {
            try
            {
                m_TcpClient.Connect(ip, port);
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
            Thread t = new Thread(new ThreadStart(TcpProcessServerResponse));
            t.Name = "TCP PROCESS SERVER RESPONSE";
            t.Start();
        }

        private void TcpProcessServerResponse()
        {
            try
            {
                Debug.WriteLine("Testing");
                while(m_TcpClient.Connected)
                {
                    
                    string message = m_Reader.ReadLine();
                   // Debug.WriteLine(message);
                   // Debug.WriteLine("Server said " + message);


                    Packet packet = Packet.Deserialise(message);
                    switch (packet.m_Type)
                    {
                        case PacketType.MSG:
                            Message msg = (Message)packet;
                            msg.PrintToConsole();
                            break;
                        case PacketType.POSITION:
                            PositionPacket positionPacket = (PositionPacket)packet;
                            onRemoteShipMovement?.Invoke(new Vector2(positionPacket.m_X, positionPacket.m_Y), positionPacket.m_Rotation);
                            break;
                        case PacketType.LOGIN:
                            LoginPacket loginPacket = (LoginPacket)packet;
                            SetClientID(loginPacket.ID);
                            break;
                        case PacketType.USERJOINED:
                            UserJoinedPacket joinedPack = (UserJoinedPacket)packet;
                            if (joinedPack.NewID != m_ClientID)
                            {
                                onNewUserJoined(joinedPack.NewID);
                            }
                            break;
                        case PacketType.BULLETPOSITION:
                            BulletPositionPacket bulletPacket = (BulletPositionPacket)packet;
                            
                            break;
                        case PacketType.BULLETFIRED:
                            BulletFired bulletFiredPacket = (BulletFired)packet;
                            //bulletFired?.Invoke();
                            //
                            onBulletFired?.Invoke(new Vector2(bulletFiredPacket.m_X, bulletFiredPacket.m_Y), bulletFiredPacket.m_Rotation, new Vector2(bulletFiredPacket.m_upX, bulletFiredPacket.m_upY));
                            break;
                        case PacketType.TARGETS:
                            TargetPacket targetPacket = (TargetPacket)packet;
                            if (m_ClientID != 0)
                            {
                                onReceiveTargets(targetPacket.m_x, targetPacket.m_y, targetPacket.m_scale);
                            }
                            break;
                    }

                }              
            }
            catch(Exception e)
            {
                Debug.WriteLine("Error: " + e);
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
            Message msg = new Message(m_ClientID, "I want to connect");
            string msgJson = msg.ToJson();  
            TCPSendMessage(msgJson);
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
