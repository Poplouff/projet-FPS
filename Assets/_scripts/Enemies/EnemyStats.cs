using System.Collections;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private float _health;
    [SerializeField] private int _damage;
    [SerializeField] private Material _basicColor;
    [SerializeField] private Material _hurtColor;
    [SerializeField] private AudioClip _damageSoundClip;
    private Animator _animator;

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }
    public void TakeDamage(float damage)
    {
        if (damage <= 0) return;
        if (damage > _health) damage = _health;

        PlayManager.Instance.PlaySound(_damageSoundClip, transform, 1.0f);
        _health -= damage;

        ColorHurt();


        if (_health <= 0)
        {
            GameManager.Instance.ReduceEnemy();
            GameManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
    }

    public int GetDamage() { return _damage; } 

    private void ColorHurt()
    {
        _animator.SetTrigger("GetHurt");
    }
}
