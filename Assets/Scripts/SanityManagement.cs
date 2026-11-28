using UnityEngine;

public class PlayerSanity : MonoBehaviour
{
    public int Sanity = 100;

    public int PosMult = 0;
    public HealthPos changepos;

    private bool isDead = false;
    public OpacityOfBlack blackOverlay;
    public GameObject gameOverScreen;

    public void TakeDamage(int SanDmg)
    {
        if (isDead) return;
        blackOverlay.RevealAndSetOpacity(SanDmg);
        if (Sanity - SanDmg < 0)
        {
            changepos.ChangePos(-Sanity);
            Sanity = 0;
        }
        else
        {
            Sanity -= SanDmg;
            changepos.ChangePos(-SanDmg);
        }

        Debug.Log("CurrentSanity" + Sanity);

        if (Sanity <= 0)
        {
            Die();
        }
    }

    public void HealDamage(int SanHeal)
    {
        if (isDead) return;
        blackOverlay.RevealAndSetOpacity(-(SanHeal));
        if (Sanity + SanHeal > 100)
        {
            changepos.ChangePos(100 - Sanity);
            Sanity = 100;
        }
        else
        {
            Sanity += SanHeal;
            changepos.ChangePos(SanHeal);
        }

        Debug.Log("CurrentSanity" + Sanity);
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Game over: sanity depleted");
        if (gameOverScreen == null)
        {
            Debug.LogError("Game Over Screen slot is EMPTY on SanityManager!");
        }
        else
        {
            gameOverScreen.SetActive(true);
            gameOverScreen.transform.SetAsLastSibling(); // passe devant tout le reste
        }
        Time.timeScale = 0f; // fige le jeu
    }
}