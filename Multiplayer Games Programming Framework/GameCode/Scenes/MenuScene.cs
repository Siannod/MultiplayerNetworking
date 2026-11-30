using Myra;
using Myra.Graphics2D.UI;
using nkast.Aether.Physics2D.Dynamics;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Game_Client.Core.Utilities;
using Game_Client.GameCode;
using Packet_Library;
using Game_Client.GameCode.Scenes;

namespace Game_Client
{
    internal class MenuScene : Scene
	{
		private Desktop m_Desktop;
		public MenuScene(SceneManager manager) : base(manager)
		{
			manager.m_Game.IsMouseVisible = true;
            ClientNetworking.m_Instance.LoadGameScene += LoadGame;

        }

        public void LoadGame()
		{
            ClientNetworking.m_Instance.LoadGameScene -= LoadGame;
            m_Manager.LoadScene(new ShipGameScene(m_Manager));
        }
        protected override World CreateWorld()
		{
			return null;
		}

        protected override Camera CreateCamera()
        {
            return new Camera(Vector2.Zero);
        }

        protected override string SceneName()
		{
			return "Main Menu";
		}

		public override void LoadContent()
		{
			MyraEnvironment.Game = m_Manager.m_Game;

			var grid = new Grid
			{
				ShowGridLines = false,
				RowSpacing = 8,
				ColumnSpacing = 8
			};

			int cols = 4;
			for(int i = 0; i < cols; ++i)
			{
				grid.ColumnsProportions.Add(new Proportion(ProportionType.Part));
			}

			int rows = 5;
			for (int i = 0; i < rows; ++i)
			{
				grid.RowsProportions.Add(new Proportion(ProportionType.Part));
			}

			m_Desktop = new Desktop();
			m_Desktop.Root = grid;

            Label LoginLabel = new Label();
            LoginLabel.Text = "Login";
            LoginLabel.HorizontalAlignment = HorizontalAlignment.Center;
            LoginLabel.VerticalAlignment = VerticalAlignment.Center;

            Button LoginButton = new Button();
            Grid.SetColumn(LoginButton, 1);
            Grid.SetRow(LoginButton, 2);
            Grid.SetColumnSpan(LoginButton, 2);
            LoginButton.HorizontalAlignment = HorizontalAlignment.Center;
            LoginButton.VerticalAlignment = VerticalAlignment.Center;
            LoginButton.Width = (Graphics.Viewport.Width / cols) * Grid.GetColumnSpan(LoginButton);
            LoginButton.Height = (Graphics.Viewport.Height / rows) * Grid.GetRowSpan(LoginButton);
            LoginButton.Content = LoginLabel;
            grid.Widgets.Add(LoginButton);

            Label PlayLabel = new Label();
            PlayLabel.Text = "Play";
            PlayLabel.HorizontalAlignment = HorizontalAlignment.Center;
            PlayLabel.VerticalAlignment = VerticalAlignment.Center;

            Button PlayButton = new Button();
            Grid.SetColumn(PlayButton, 1);
            Grid.SetRow(PlayButton, 3);
            Grid.SetColumnSpan(PlayButton, 2);
            PlayButton.HorizontalAlignment = HorizontalAlignment.Center;
            PlayButton.VerticalAlignment = VerticalAlignment.Center;
            PlayButton.Width = (Graphics.Viewport.Width / cols) * Grid.GetColumnSpan(PlayButton);
            PlayButton.Height = (Graphics.Viewport.Height / rows) * Grid.GetRowSpan(PlayButton);
            PlayButton.Content = PlayLabel;
            if (ClientNetworking.m_Instance.ClientID > -1)
			{
                PlayButton.Enabled = true;
            }
			else
			{
                PlayButton.Enabled = false;
            }
            grid.Widgets.Add(PlayButton);

            PlayButton.Click += (s, a) =>
			{
				//ClientNetworking.m_Instance.TCPSendMessage(new PlayingPacket(ClientNetworking.m_Instance.ClientID, -1).ToJson());
                ClientNetworking.m_Instance.UdpSendMessage(new PlayingPacket(ClientNetworking.m_Instance.ClientID, -1).ToJson());
                //m_Manager.LoadScene(new WaitingScene(m_Manager));

            };

			var childPanel = new Panel();
			Grid.SetColumn(childPanel, 0);
			Grid.SetRow(childPanel, 0);
			
			grid.Widgets.Add(childPanel);

			LoginButton.Click += (s, a) =>
			{
				if (ClientNetworking.m_Instance.Connect("127.0.0.1", 4444))
				{
					PlayButton.Enabled = true;
					ClientNetworking.m_Instance.Login();
				}
				else
				{
					Debug.WriteLine("Failed to connect");
				}
			};
		}

		public override void UIDraw(float deltaTime)
		{
			base.UIDraw(deltaTime);
			m_Desktop.Render();
		}
	}
}
