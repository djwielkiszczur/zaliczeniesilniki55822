using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMotor : MonoBehaviour
{
public float acceleration = 10.0f;
public float jumpForce = 10.0f;
public float stoppingPoint = 0.1f;
public float stoppingForce = 10;
public int maxJump = 1;
public float maxSpeedX = 10;
private Vector2 _direction;
private Rigidbody2D _rigidbody2D;
private int _currentJump;
// Boost z lodu: 1 = brak boostu
private float _speedMultiplier = 1f;
private float _jumpMultiplier = 1f;
// Na starcie pobiera Rigidbody2D gracza
void Start()
{
_rigidbody2D = GetComponent<Rigidbody2D>();
}
private void FixedUpdate()
{
MovePlayer();
LimitMaxSpeed();
}
// Co klatkę fizyki: porusza graczem i ogranicza jego prędkość
// Ogranicza prędkość poziomą do maxSpeedX (z boostem lodu większą)
private void LimitMaxSpeed()
{
        float maxSpeed = maxSpeedX * _speedMultiplier;
        _rigidbody2D.linearVelocityX = Mathf.Clamp(_rigidbody2D.linearVelocityX, -maxSpeed, 
maxSpeed);
    }
    // Przyspiesza gracza, gdy trzymany jest klawisz (z boostem lodu mocniej), a hamuje, gdy nie
    private void MovePlayer()
    {
        if (_direction.x != 0)
        {
            _rigidbody2D.AddForce(new Vector2(_direction.x * acceleration * _speedMultiplier, 0));
        }
        else if (_rigidbody2D.linearVelocityX != 0)
        {
            if (Mathf.Abs(_rigidbody2D.linearVelocityX) < stoppingPoint)
            {
                // Prawie stoi: zatrzymaj
                _rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocityY);
            }
            else
            {
                // Hamowanie siłą przeciwną do ruchu
                _rigidbody2D.AddForce(new Vector2(-_rigidbody2D.linearVelocityX * stoppingForce, 
0));
            }
        }
    }
    // Wywoływana przez Player Input przy zmianie kierunku ruchu: zapamiętuje wciśnięty kierunek
    void OnMove(InputValue value)
    {
        _direction = value.Get<Vector2>();
    }
    // Wywoływana przez Player Input po naciśnięciu skoku: skacze (z lodu wyżej)
    void OnJump()
    {
        if (_currentJump < maxJump)
        {
            _rigidbody2D.AddForce(Vector2.up * jumpForce * _jumpMultiplier, ForceMode2D.Impulse);
            ++_currentJump;
        }
    }
    // Po dotknięciu czegokolwiek odnawia skoki i włącza boost, jeśli to lód, albo wyłącza, jeśli 

    private void OnCollisionEnter2D(Collision2D other)
    {
_currentJump = 0;
if (other.gameObject.TryGetComponent(out IcePlatform ice))
{
_speedMultiplier = ice.speedMultiplier;
_jumpMultiplier = ice.jumpMultiplier;
}
else
{
_speedMultiplier = 1f;
_jumpMultiplier = 1f;
}
}
}