using _2405EngineLibrary;
using _2405EngineLibrary.Audio;
using _2405EngineLibrary.Editor.Windows;
using _2405EngineLibrary.Input;
using Gum.Forms;
using Gum.Forms.Controls;
using Gum.GueDeriving;
//using Gum.Themes.Editor;
using ImGuiNET;
using ImGuiNET.SampleProgram.XNA;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;


public class Core : Game
{
    internal static Core s_instance;

    public static Core Instance => s_instance;

    public static GraphicsDeviceManager Graphics { get; private set; }

    public static new GraphicsDevice GraphicsDevice { get; private set; }

    public static SpriteBatch SpriteBatch { get; private set; }

    public static new ContentManager Content { get; private set; }

    public static InputManager Input { get; private set; }

    public static AudioController Audio { get; private set; }

    public static SpriteFont DefaultFont { get; private set; }
    public static SpriteFont DefaultFont5X { get; private set; }

    public static GameNode RootGameNode { get; private set; }

    public static ImGuiRenderer ImGuiRenderer { get; private set; }

    public static bool IsEditorGuiVisible { get; set; }

    public static List<EditorWindow> EditorWindows { get; set; } = new();

    public static Action<EditorWindow> OnCreateWindow { get; set; }

    public Core(string title, int width, int height, bool fullScreen)
    {
        if (s_instance != null)
        {
            throw new InvalidOperationException($"Only a single Core instance can be created");
        }

        s_instance = this;

        Graphics = new GraphicsDeviceManager(this);
        Graphics.PreferredBackBufferWidth = width;
        Graphics.PreferredBackBufferHeight = height;
        Graphics.IsFullScreen = fullScreen;
        Graphics.ApplyChanges();
        Window.Title = title;
        Content = base.Content;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        
        GraphicsDevice = base.GraphicsDevice;
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        Input = new InputManager();
        Audio = new AudioController();
        RootGameNode = new GameNode("Root");
        InitializeGum();
        InitializeImGui();
        InitializeEditorGUI();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        DefaultFont = Content.Load<SpriteFont>("fonts/default");
        DefaultFont5X = Content.Load<SpriteFont>("fonts/default_5x");

        base.LoadContent();
    }

    protected override void UnloadContent()
    {
        Audio.Dispose();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update(gameTime);
        Audio.Update();
        RootGameNode.Update(gameTime);
        Gum.GumService.Default.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // SCREEN CLEAR
        GraphicsDevice.Clear(Color.Black);

        // SPRITEBATCH
        RootGameNode.Draw(SpriteBatch, gameTime);
        
        // GUM
        Gum.GumService.Default.Draw();

        // IMGUI
        Core.ImGuiRenderer.BeforeLayout(gameTime);
        if (IsEditorGuiVisible) DrawEditorGUI();
        Core.ImGuiRenderer.AfterLayout();



        base.Draw(gameTime);
    }

    private void InitializeGum()
    {
        Gum.GumService.Default.Initialize(this, DefaultVisualsVersion.V3);

        //EditorTheme.Apply();

        Gum.GumService.Default.ContentLoader.XnaContentManager = Core.Content;

        FrameworkElement.KeyboardsForUiControl.Add(Gum.GumService.Default.Keyboard);
        FrameworkElement.GamePadsForUiControl.AddRange(Gum.GumService.Default.Gamepads);
        FrameworkElement.TabReverseKeyCombos.Add(
           new KeyCombo() { PushedKey = Gum.Forms.Input.Keys.Up });

        FrameworkElement.TabKeyCombos.Add(
           new KeyCombo() { PushedKey = Gum.Forms.Input.Keys.Down });

        Gum.GumService.Default.CanvasWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;

        Gum.GumService.Default.CanvasHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

        Gum.GumService.Default.Renderer.Camera.Zoom = 1.0f;
    }

    private void InitializeImGui()
    {
        ImGuiRenderer = new ImGuiRenderer(this);
        ImGuiRenderer.RebuildFontAtlas();
    }

    //private void InitializeEditorGUI()
    //{
    //    EditorGui = new Panel();
    //    EditorGui.Dock(Gum.Wireframe.Dock.Fill);
    //    EditorGui.AddToRoot();
    //    CurrentEditorLayout = new DefaultLayout(); // might add different layouts in the future
    //}

    
    private void InitializeEditorGUI()
    {
        EditorWindows.Add(new HierarchyWindow("Main hierarchy", RootGameNode, CreateEditorWindow));
    }
    
    private void DrawEditorGUI()
    {
        for (int i = EditorWindows.Count -1; i >= 0; i--)
        {
            EditorWindows[i].draw();
        }
    }

    public void CreateEditorWindow(EditorWindow editorWindow)
    {
        EditorWindows.Add(editorWindow);
    }

}
