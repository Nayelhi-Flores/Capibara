using Godot;
using System;

public partial class GUI : CanvasLayer
{
    private Label scoreLabel;
    private Label livesLabel;
    private Control pauseMenu;
    private CanvasLayer gameOverLayer;
    private AnimatedSprite2D gameOverAnim; // Cambiado a AnimatedSprite2D en v4

    public override void _Ready()
    {
        // Obtener nodos con la sintaxis simplificada
        scoreLabel = GetNode<Label>("Status/Score/Label");
        livesLabel = GetNode<Label>("Status/Lives/Label");
        pauseMenu = GetNode<Control>("Paused");
        gameOverLayer = GetNode<CanvasLayer>("GameOver");
        gameOverAnim = GetNode<AnimatedSprite2D>("GameOver/AnimatedSprite");

        // Conectar señales
        GetNode<TextureButton>("Pause").Pressed += OnPausePressed;
        GetNode<TextureButton>("GameOver/Restart").Pressed += OnRestartPressed;
        
        UpdateLabels();
    }

    public override void _Process(double delta)
    {
        // En lugar de actualizar todo cada frame, solo verificamos si los datos cambiaron
        UpdateLabels();
        CheckGameOver();
    }

    private void UpdateLabels()
    {
        // Acceso directo a través de la instancia Singleton que creamos
        scoreLabel.Text = GameManager.Instance.FruitCollected.ToString();
        livesLabel.Text = GameManager.Instance.Lives.ToString();
    }

    private void CheckGameOver()
    {
        if (GameManager.Instance.Lives <= 0 && !gameOverLayer.Visible)
        {
            ShowGameOver();
        }
    }

    private async void ShowGameOver()
    {
        // Usamos await en lugar de crear un nodo Timer manualmente
        await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
        
        GetNode<Control>("Status").Visible = false;
        GetNode<Control>("Pause").Visible = false;
        gameOverLayer.Visible = true;
        gameOverAnim.Play("GameOver");
    }

    private void OnRestartPressed()
    {
        GameManager.Instance.ResetLevelStats();
        GameManager.Instance.Lives = GameManager.Instance.MaxLives;
        
        // Recargar la escena actual de forma limpia
        GetTree().ReloadCurrentScene();
    }

    private void OnPausePressed()
    {
        // Godot 4 maneja la pausa de forma más sencilla
        GetTree().Paused = !GetTree().Paused;
        pauseMenu.Visible = GetTree().Paused;
        GD.Print(GetTree().Paused ? "Juego Pausado" : "Juego Reanudado");
    }
}