using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Packet_Library;
using Game_Client.Core.Utilities;
using Game_Client.Core;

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



        ClientNetworking()
        {
        }

        public bool Connect(string ip, int port)
        {
            return false;
        }

        public void Run()
        {
        }

        private void TcpProcessServerResponse()
        {
        }

        public void TCPSendMessage(string message)
        {
        }

        public void Login()
        {
            SetClientID(0);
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
