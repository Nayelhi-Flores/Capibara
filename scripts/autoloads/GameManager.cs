using Godot;
using System;
using System.Collections.Generic; // Permite gestionar grupos de objetos de forma segura y eficiente
using System.Threading.Tasks; // Necesario para Task

public partial class GameManager : Node
{
	// Patrón Singleton para acceder desde cualquier script: GameManager.Instance
    public static GameManager Instance { get; private set; }

	[ExportGroup("Configuración de Niveles")]
	[Export] public int TotalLevels = 3;

    [ExportGroup("Estadisticas de Jugador")]
	[Export] public int MaxLives = 3;
    public int Lives = 3;
    public int FruitCollected = 0; // Frutas en el nivel actual
    public int TotalFruitCollected = 0; // Total acumulado en la partida
    
    // Diccionario para persistir qué niveles están desbloqueados
    public Dictionary<string, bool> LevelStatus = new Dictionary<string, bool>();

    
	public override void _Ready()
	{
		Instance = this;
		Lives = MaxLives;
		InitializeLevels();
	}

	private void InitializeLevels()
	{
		LevelStatus.Clear();
		for (int i = 1; i <= TotalLevels; i++)
		{
			// Por defecto, solo el Nivel 1 está desbloqueado
            LevelStatus[$"Nivel{i}"] = (i == 1);
		}
	}

	// --- LÓGICA DE NAVEGACIÓN ---

    public void ChangeToNextLevel()
    {
        string currentName = GetTree().CurrentScene.Name;
        
        try 
        {
            // Extraemos el número del nombre (ej: "Nivel1" -> 1)
            int currentNum = int.Parse(currentName.Replace("Nivel", ""));
            int nextNum = currentNum + 1;

            if (nextNum <= TotalLevels)
            {
                string nextLevelPath = $"res://scenes/levels/Nivel{nextNum}.tscn";
                
                // Desbloqueamos el siguiente nivel en nuestro diccionario
                LevelStatus[$"Nivel{nextNum}"] = true;
                
                ResetLevelStats();
                GetTree().ChangeSceneToFile(nextLevelPath);
            }
            else
            {
                GD.Print("¡Felicidades! Has terminado todos los niveles.");
                // GetTree().ChangeSceneToFile("res://scenes/menus/VictoryScreen.tscn");
            }
        }
        catch 
        {
            GD.PrintErr("Error: La escena actual no sigue el formato 'NivelX'");
        }
    }

    // --- GESTIÓN DE ESTADO ---

    public void AddFruit(int amount)
    {
        FruitCollected += amount;
        TotalFruitCollected += amount;
    }

    public async void RemoveLives(int amount)
    {
        Lives -= amount;
        if (Lives <= 0)
        {
			Lives = 0; // Evitar mostrar vidas negativas
			GD.Print("Game Over - Esperando interacción en GUI");
            await PlayGameOverSequence();
        }
    }

    public void AddLife()
    {
        Lives ++;
    }

    public void ResetLevelStats()
    {
        FruitCollected = 0;
    }

    private async Task PlayGameOverSequence()
    {
        AudioStreamPlayer audioPlayer = new AudioStreamPlayer();
        AddChild(audioPlayer);
        audioPlayer.Stream = GD.Load<AudioStream>("res://assets/sounds/GameOver.mp3");
        audioPlayer.Play();

        await ToSignal(GetTree().CreateTimer(2.0f), SceneTreeTimer.SignalName.Timeout);
        audioPlayer.QueueFree();
    }
}
