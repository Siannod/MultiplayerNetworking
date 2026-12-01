using Myra;
using Myra.Graphics2D.UI;
using nkast.Aether.Physics2D.Dynamics;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Game_Client.Core.Utilities;
using Game_Client.GameCode;
using Game_Client.Core;
using Packet_Library;

namespace Game_Client
{
    

    internal class EndScene : Scene
    {
        private Desktop m_Desktop;

        private int m_Score;
        private int m_Winner;
        public EndScene(SceneManager manager, int score, int winner ) : base(manager)
        {
            manager.m_Game.IsMouseVisible = true;
            m_Score = score;
            m_Winner = winner;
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
            return "End Scene";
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
            for (int i = 0; i < cols; ++i)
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


            Label WinnerText = new Label();
            WinnerText.Text = "Winner: " + m_Winner.ToString();
            WinnerText.HorizontalAlignment = HorizontalAlignment.Center;
            WinnerText.VerticalAlignment = VerticalAlignment.Center;

            Button WinnerButton = new Button();
            Grid.SetColumn(WinnerButton, 1);
            Grid.SetRow(WinnerButton, 2);
            Grid.SetColumnSpan(WinnerButton, 2);
            WinnerButton.HorizontalAlignment = HorizontalAlignment.Center;
            WinnerButton.VerticalAlignment = VerticalAlignment.Center;
            WinnerButton.Width = (Graphics.Viewport.Width / cols) * Grid.GetColumnSpan(WinnerButton);
            WinnerButton.Height = (Graphics.Viewport.Height / rows) * Grid.GetRowSpan(WinnerButton);
            WinnerButton.Content = WinnerText;
            grid.Widgets.Add(WinnerButton);

            Label ScoreLabel = new Label();
            ScoreLabel.Text = m_Score.ToString();
            ScoreLabel.HorizontalAlignment = HorizontalAlignment.Center;
            ScoreLabel.VerticalAlignment = VerticalAlignment.Center;

            Button ScoreButton = new Button();
            Grid.SetColumn(ScoreButton, 1);
            Grid.SetRow(ScoreButton, 3);
            Grid.SetColumnSpan(ScoreButton, 2);
            ScoreButton.HorizontalAlignment = HorizontalAlignment.Center;
            ScoreButton.VerticalAlignment = VerticalAlignment.Center;
            ScoreButton.Width = (Graphics.Viewport.Width / cols) * Grid.GetColumnSpan(ScoreButton);
            ScoreButton.Height = (Graphics.Viewport.Height / rows) * Grid.GetRowSpan(ScoreButton);
            ScoreButton.Content = ScoreLabel;
            //MenuButton.Enabled = true;
            grid.Widgets.Add(ScoreButton);
            
            var childPanel = new Panel();
            Grid.SetColumn(childPanel, 0);
            Grid.SetRow(childPanel, 0);

            grid.Widgets.Add(childPanel);

            ScoreButton.Click += (s, a) =>
            {
                GoToMenu();
            };
            WinnerButton.Click += (s, a) =>
            {
                GoToMenu();
            };
        }

        public void GoToMenu()
        {
            //ClientNetworking.m_Instance.onPlayerLeave?.Invoke();
            ClientNetworking.m_Instance.m_OpponentID = -1;
            ClientNetworking.m_Instance.TCPSendMessage(new LeaveGamePacket(ClientNetworking.m_Instance.ClientID).ToJson());
            //ClientNetworking.m_Instance.TCPSendMessage(new LeaveGamePacket(ClientNetworking.m_Instance.ClientID).ToJson());
            m_Manager.LoadScene(new MenuScene(m_Manager));
        }

        public override void UIDraw(float deltaTime)
        {
            base.UIDraw(deltaTime);
            m_Desktop.Render();
        }

        
    }
}
