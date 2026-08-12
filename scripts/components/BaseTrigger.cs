using Godot;
using System;

public partial class BaseTrigger : Area2D
{
    // Señal para el modo Custom
    [Signal] public delegate void CustomTriggerActivatedEventHandler(Node2D body);

    public enum TriggerType { AddFruit, AddLife, RemoveLife, PlaySoundOnly, Custom }

    [ExportGroup("Configuración")]
    [Export] public TriggerType Type = TriggerType.AddFruit;
    [Export] public int Value = 1;
    [Export] public AudioStream SoundEffect; 
    [Export] public bool DestroyOnUse = true;
    
    [ExportGroup("Filtros")]
    [Export] public string TargetGroup = "Player";

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup(TargetGroup))
        {
            ExecuteTrigger(body);
        }
    }

    private void ExecuteTrigger(Node2D body)
    {
        // 1. Sonido Independiente: Se crea en el nivel, no en la moneda
        if (SoundEffect != null)
        {
            AudioStreamPlayer audio = new AudioStreamPlayer();
            GetTree().CurrentScene.AddChild(audio); // Se añade al nivel actual
            audio.Stream = SoundEffect;
            audio.Play();
            // Se autodestruye al terminar el sonido sin importar si la moneda existe
            audio.Finished += () => audio.QueueFree();
        }

        // 2. Lógica de Efectos
        switch (Type)
        {
            case TriggerType.AddFruit:
                GameManager.Instance.AddFruit(Value);
                break;
            case TriggerType.AddLife:
                GameManager.Instance.AddLife();
                break;
            case TriggerType.RemoveLife:
                GameManager.Instance.RemoveLives(Value);
                break;
            case TriggerType.Custom:
                EmitSignal(SignalName.CustomTriggerActivated, body);
                break;
        }

        if (DestroyOnUse) QueueFree();
    }
}