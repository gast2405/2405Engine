using _2405EngineLibrary;
using _2405EngineLibrary.Editor.Windows;
using _2405EngineLibrary.GameNodes;
using _2405EngineLibrary.Graphics;
using _2405EngineLibrary.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Diagnostics;


namespace _2405Engine;
public class Engine : Core
{
    GameNode2D player;
    Sprite playerSpr;

    GameNode2D player2;

    public Engine() : base("_2405Engine", 1920, 1080, false)
    {
        
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        player = new GameNode2D("Player");
        RootGameNode.AddChild(player);

        TextureRegion textureRegion = new TextureRegion(Content.Load<Texture2D>("images/logo"), 0, 0, 128, 128);
        playerSpr = new Sprite(textureRegion);
        playerSpr.Name = "player sprite node";
        player.AddChild(playerSpr);
        player.Transform.Scale = new Vector2(10, 10);

        CreateEditorWindow(new HierarchyWindow(player, CreateEditorWindow));


        player2 = new GameNode2D();

        Core.RootGameNode.AddChild(player2);

    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        if (Input.Keyboard.WasKeyJustPressed(Keys.OemTilde))
        {
            IsEditorGuiVisible = !IsEditorGuiVisible;
        }

        player.Transform.Position = new Vector2(player.Transform.Position.X+1, player.Transform.Position.Y+1);
    }

}
