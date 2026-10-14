using Game_Client.Core.Utilities;
using nkast.Aether.Physics2D.Dynamics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Game_Client.GameCode.Components;
using Game_Client.GameCode.Prefabs;

namespace Game_Client.GameCode.Scenes
{
    internal class EmptyGameSceneExample : Scene
    {
        GameModeState m_GameModeState;

        public EmptyGameSceneExample(SceneManager manager) : base(manager)
        {
        }

        public override void LoadContent()
        {
            base.LoadContent();
        }

        protected override string SceneName()
        {
            return "ExampleGameScene";
        }

        protected override World CreateWorld()
        {
            return new World(Physics.m_Gravity);
        }
        protected override Camera CreateCamera()
        {
            return new Camera(Vector2.Zero);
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

                    if (true) //game end check
                    {
                        m_GameModeState = GameModeState.ENDING;
                    }
                    break;

                case GameModeState.ENDING:

                    Debug.WriteLine("Game Over");
                    break;
                default:
                    break;
            }
        }


    }
}
