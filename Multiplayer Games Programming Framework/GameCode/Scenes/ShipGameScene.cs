using Game_Client.Core.Utilities;
using Game_Client.GameCode;
using Game_Client.GameCode.Components;
using Game_Client.GameCode.Prefabs;
using Microsoft.Xna.Framework;
using Myra.Graphics2D.UI;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.PhysicsLogic;
using nkast.Aether.Physics2D.Dynamics;
using Packet_Library;
using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace Game_Client
{
    internal class ShipGameScene : Scene
	{
		ShipGO m_Player;
		GameObject m_RemoteShip;

		int m_playerCount;
        ShipGameModeUI m_UI;
		List<Target> m_Targets; 
		Random m_Random = new Random();
		
		GameModeState m_GameModeState;

		public Action<int> test;
		static float m_GameTimerStart = 100000.0f;
        float m_GameTimerCurrent = m_GameTimerStart;
        int m_Score;
		int m_EnemyScore;
		bool m_Loaded = false;
        List<GameObject> m_Bullets;

        public ShipGameScene(SceneManager manager) : base(manager)
		{
			m_GameModeState = GameModeState.AWAKE;
			m_Score = 0; m_EnemyScore = 0; m_playerCount = 0;
			m_Targets = new List<Target>();
			m_Bullets = new List<GameObject>();
            ClientNetworking.m_Instance.onNewUserJoined += LoadNewUser;
			ClientNetworking.m_Instance.onBulletFired += NewBullet;
			ClientNetworking.m_Instance.onReceiveTargets += LoadTargets;
			ClientNetworking.m_Instance.LoadGameScene += SetTimer;
        }

		public void SetTimer()
		{
			ClientNetworking.m_Instance.LoadGameScene -= SetTimer;
            m_GameTimerCurrent = m_GameTimerStart;
		}
		
		public void LoadTargets()
		{
            Random rnd = new Random();

            // generate the list of targets

            for (int i = 0; i < 5; i++)
            {
                int scale = m_Random.Next(3, 6);
                TargetGO target = GameObject.Instantiate<TargetGO>(this, new Transform(new Vector2(m_Random.Next(-400, 400), m_Random.Next(-15, 150)),
                                                                                            new Vector2(scale, scale),
                                                                                            0));

                Target targetComponent = target.GetComponent<Target>();
                targetComponent.Init((i + 1) * 100, i); //set the point allocation and ID of the target object
                targetComponent.onDestroy += TargetDestroyed; //subscribe to the on Destroy Event. 

                m_Targets.Add(targetComponent); //add the target to the list of targets
            }
        
        }
		public void LoadTargets(List<float> x, List<float> y, List<int> scale)
		{
            for (int i = 0; i < x.Count; i++)
            {
                TargetGO target = GameObject.Instantiate<TargetGO>(this, new Transform(new Vector2(x[i], y[i]),
                                                                                            new Vector2(scale[i], scale[i]),
                 0));
                Target targetComponent = target.GetComponent<Target>();
                targetComponent.Init((i + 1) * 100, i); //set the point allocation and ID of the target object
                targetComponent.onDestroy += TargetDestroyed; //subscribe to the on Destroy Event. 
                m_Targets.Remove(targetComponent);
				m_Targets[i].m_GameObject.Destroy();
                m_Targets[i] = (targetComponent); //add the target to the list of targets
            }
        }
        
		public override void LoadContent()
		{
			if (m_Loaded)
				return;
			base.LoadContent();
            GameObject canvas = GameObject.Instantiate<GameObject>(this, new Transform());
            m_UI = canvas.AddComponent(new ShipGameModeUI(canvas));
            LoadTargets();

			//if first user in
			if (ClientNetworking.m_Instance.m_OpponentID == -1)
			{
				// creates new ship object and attatches local movement
				LoadLocalPlayer();
				m_Loaded = true;
			}
			else // all subsequent users
			{
				// send out packet saying a new user has joined				
				ClientNetworking.m_Instance.TCPSendMessage(new UserJoinedPacket(ClientNetworking.m_Instance.ClientID, ClientNetworking.m_Instance.m_OpponentID).ToJson()); // send out a packet saying a new user has joined

				// create the new players local ship object
				LoadLocalPlayer();

				// creates a copy of the other players ships
				LoadRemotePlayer();
				// sends packet saying game loaded players can join
                ClientNetworking.m_Instance.TCPSendMessage(new GameReadyPacket(ClientNetworking.m_Instance.ClientID, ClientNetworking.m_Instance.m_OpponentID).ToJson());
				m_Loaded = true;
            }


            CreateBorder();
		}
		public void LoadRemotePlayer()
		{
            m_RemoteShip = GameObject.Instantiate<GameObject>(this, new Transform(new Vector2(-450f, 0), new Vector2(0.5f, 0.5f), 0));
            m_RemoteShip.AddComponent(new SpriteRenderer(m_RemoteShip, "Ship"));
			SpriteRenderer sr = m_RemoteShip.GetComponent<SpriteRenderer>();
			
            Rigidbody rb = m_RemoteShip.AddComponent(new Rigidbody(m_RemoteShip, BodyType.Kinematic, 1, m_RemoteShip.GetComponent<SpriteRenderer>().m_TextureSize / 2));
            rb.CreateRectangle(sr.m_TextureSize.X, sr.m_TextureSize.Y, 0.0f, 1.0f, false, Vector2.Zero, Physics.GetCategoryByName("Player"), Physics.GetCategoryByName("All"));
            ClientNetworking.m_Instance.onRemoteShipMovement += MoveRemotePlayer;
        }
		public void LoadLocalPlayer()
		{
            m_Player = GameObject.Instantiate<ShipGO>(this, new Transform(new Vector2(-450f, 0), new Vector2(0.5f, 0.5f), 0)); //create the player object
            m_Player.AddComponent(new LocalMovement(m_Player, 100)); //add local movement (does not contain any networking logic)

        }
        public void LoadNewUser(int NewID)
		{
			
            TargetPacket targets = new TargetPacket
            {
                m_x = new List<float>(),
                m_y = new List<float>(),
                m_scale = new List<int>(),
                m_id = ClientNetworking.m_Instance.ClientID,
				OpponentID = ClientNetworking.m_Instance.m_OpponentID
            };

            for (int i = 0; i < m_Targets.Count; i++)
			{
				Target t = m_Targets[i];

				targets.m_x.Add(t.m_Transform.Position.X);
				targets.m_y.Add(t.m_Transform.Position.Y);
				targets.m_scale.Add((int)t.m_Transform.Scale.X);
			}

			ClientNetworking.m_Instance.TCPSendMessage(targets.ToJson());
			// Load new player
			LoadRemotePlayer();
        }
		protected override string SceneName()
		{
			return "GameScene";
		}
		public void MoveRemotePlayer(Vector2 position, float rotation)
		{
			
            m_RemoteShip.GetComponent<Rigidbody>().UpdatePosition(position);
            m_RemoteShip.GetComponent<Rigidbody>().UpdateRotation(MathHelper.ToRadians(rotation));
        }
		protected override World CreateWorld()
		{
			return new World(Vector2.Zero); // no gravity
		}

        protected override Camera CreateCamera()
        {
			return new Camera(Vector2.Zero);
        }
		protected void NewBullet()
		{
			if (m_RemoteShip == null)
				return;

            Vector2 firePoint = m_RemoteShip.m_Transform.Position + (-m_RemoteShip.m_Transform.Up * m_RemoteShip.GetComponent<SpriteRenderer>().m_ScaledSize);
            
            GameObject go = GameObject.Instantiate<GameObject>(this, new Transform(firePoint, Vector2.One * 0.5f, m_RemoteShip.m_Transform.Rotation));
            go.m_Name = "ReplicatedBullet";

            SpriteRenderer sr = go.AddComponent(new SpriteRenderer(go, "Laser"));
            sr.m_DepthLayer = 1;
            sr.m_Color = Color.Red;

            Rigidbody rb = go.AddComponent(new Rigidbody(go, BodyType.Dynamic, 1, sr.m_TextureSize / 2));
            rb.m_Body.IgnoreGravity = true;
            rb.CreateRectangle(sr.m_TextureSize.X, sr.m_TextureSize.Y, 0.0f, 1.0f, false, Vector2.Zero, Physics.GetCategoryByName("Projectile"), Physics.GetCategoryByName("All"));
            rb.m_Body.LinearVelocity = -m_RemoteShip.m_Transform.Up * 20;
            DestoryInTime DiT = go.AddComponent(new DestoryInTime(go, 1.0f));

        }

        public override void Update(float deltaTime)
		{
			base.Update(deltaTime);
            

			switch (m_GameModeState)
			{
				case GameModeState.AWAKE:
					m_GameModeState = GameModeState.STARTING;
					break;

				case GameModeState.STARTING:
					
					
					m_GameModeState = GameModeState.PLAYING;
					break;

				case GameModeState.PLAYING:
					
                    m_GameTimerCurrent -= deltaTime;

                    m_UI.SetTime(m_GameTimerCurrent);
					if(m_Targets.Count == 0 || m_GameTimerCurrent <= 0.0f)
					{
						if (m_Player == null)
						{
							break;
						}
						else
						{
							m_Player.Destroy();
							m_GameModeState = GameModeState.ENDING;
						}
					}
					break;

				case GameModeState.ENDING:
					Debug.WriteLine("Game Over");
					// delete all events so scene will be deleted
                    ClientNetworking.m_Instance.onNewUserJoined -= LoadNewUser;
                    ClientNetworking.m_Instance.onBulletFired -= NewBullet;
                    ClientNetworking.m_Instance.onReceiveTargets -= LoadTargets;
					if (m_Score < m_EnemyScore) //if enemy scored higher
					{ 
						m_Score = m_EnemyScore; // set the enemy score to score
						if (ClientNetworking.m_Instance.ClientID == 0) //if first user
							m_EnemyScore = 1; // set enemy score, now storing winning player ID
							// to 1
                        else // else set it to 0
							m_EnemyScore = 0;
					}
					else // if local player won
					{
						// set enemyscore to local ID
						m_EnemyScore = ClientNetworking.m_Instance.ClientID;
					}
                    m_Manager.LoadScene(new EndScene(m_Manager, m_Score, m_EnemyScore));
					break;
				default:
					break;
			}
		}
		void TargetDestroyed(int id, int score, int enemyScore)
		{
			
			try
			{
                m_Score += score;
                m_EnemyScore += enemyScore;
                Target target = m_Targets.Find(x => x.m_ID == id);
                m_Targets.Remove(target);
                target.m_GameObject.Destroy(); 
			}
			catch (Exception e)
			{

			}

			m_UI.SetScore(m_Score);
		}

		/// <summary>
		/// this function creates a border around the edge of the screen. 
		/// </summary>
		void CreateBorder()
		{
            //Border
            Vector2[] wallPos = new Vector2[]
            {
                new Vector2(0, -276), //top
				new Vector2(495, 0), //right
				new Vector2(0, 276), //bottom
				new Vector2(-495, 0) //left
			};

            Vector2[] wallScales = new Vector2[]
            {
                new Vector2(100, 1), //top
				new Vector2(1, 56.25f), //right
				new Vector2(100, 1), //bottom
				new Vector2(1, 56.25f) //left
			};

            for (int i = 0; i < 4; i++)
            {
                GameObject go = GameObject.Instantiate<GameObject>(this, new Transform(wallPos[i], wallScales[i], 0));
                SpriteRenderer sr = go.AddComponent(new SpriteRenderer(go, "Square(10x10)"));
                Rigidbody rb = go.AddComponent(new Rigidbody(go, BodyType.Static, 10, sr.m_TextureSize / 2));
                rb.CreateRectangle(sr.m_TextureSize.X, sr.m_TextureSize.Y, 0.0f, 1.0f, false, Vector2.Zero, Physics.GetCategoryByName("Wall"), Physics.GetCategoryByName("All"));
                sr.m_Color = new Color(0, 0.2f * i, 1);
                go.AddComponent(new ChangeColourOnCollision(go, Color.Red));
            }
        }
	}
}