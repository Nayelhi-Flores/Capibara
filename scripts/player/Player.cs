using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
    [ExportGroup("Movimiento")]
    [Export] public float Speed = 250.0f;
    [Export] public float JumpVelocity = -450.0f;
    
    // La gravedad se obtiene de los ajustes del proyecto para que sea consistente
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    [ExportGroup("Componentes")]
    private AnimatedSprite2D _sprite;
    // private AudioStreamPlayer2D _audioJump;
    
    // Lista para manejar el orden de los globos
    //private List<string> _activeBalloons = new List<string>();
    //private Dictionary<string, Sprite2D> _balloonSprites = new Dictionary<string, Sprite2D>();

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("MainSprite");
        //_audioJump = GetNode<AudioStreamPlayer2D>("Sounds/Jump");

        // Inicializamos los globos (asumiendo que tienes nodos llamados "BalloonRed", etc)
        //_balloonSprites["red"] = GetNode<Sprite2D>("Balloons/Red");
        //_balloonSprites["orange"] = GetNode<Sprite2D>("Balloons/Orange");

        // Aseguramos que empiecen ocultos
        //foreach (var b in _balloonSprites.Values) b.Visible = false;
        
        AddToGroup("Player"); // Importante para los Triggers
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // 1. Gravedad y Animaciones de Aire
        if (!IsOnFloor())
        {
            velocity.Y += gravity * (float)delta;
            
            // Lógica de Aire: Si sube es jump, si baja es fall
            if (velocity.Y < 0)
                _sprite.Play("jump");
            else
                _sprite.Play("fall");
        }

        // 2. Manejar Salto
        if (Input.IsActionJustPressed("saltar") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
            //_audioJump.Play();
            _sprite.Play("jump"); // Forzamos el inicio del salto
        }

        // 3. Movimiento Horizontal y FlipH
        float directionX = Input.GetAxis("izquierda", "derecha");

        if (directionX != 0)
        {
            velocity.X = directionX * Speed;
            
            if (IsOnFloor()) _sprite.Play("run");

            bool mirandoIzquierda = directionX < 0;
            _sprite.FlipH = mirandoIzquierda;
            //UpdateBalloonsFlip(mirandoIzquierda);
        }
        else
        {
            // Frenado suave (Lerp) hacia 0
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            
            if (IsOnFloor()) _sprite.Play("idle");
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    // Método que llamará el BaseTrigger cuando recolectes un globo
    /*public void CollectBalloon(string color)
    {
        if (!_activeBalloons.Contains(color))
        {
            _activeBalloons.Add(color);
            _balloonSprites[color].Visible = true;
            OrganizeBalloons();
        }
    }

    private void OrganizeBalloons()
    {
        // Lógica simple: el último recolectado tiene un Z-Index mayor o una posición más alta
        for (int i = 0; i < _activeBalloons.Count; i++)
        {
            var sprite = _balloonSprites[_activeBalloons[i]];
            // Ajustamos la posición local para que no se solapen
            sprite.Position = new Vector2(0, -20 - (i * 15)); 
            sprite.ZIndex = i + 1; 
        }
    }

    private void UpdateBalloonsFlip(bool isFlipped)
    {
        // Hacemos que los globos también sigan la dirección del personaje
        foreach (var sprite in _balloonSprites.Values)
        {
            sprite.FlipH = isFlipped;
            // Opcional: mover el offset del globo para que se vea natural al girar
            sprite.Position = new Vector2(isFlipped ? 5 : -5, sprite.Position.Y);
        }
    }*/
}
