using UnityEngine;
using TMPro;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class HandleClicks : MonoBehaviour
{
    [SerializeField] public TMP_Text scoreText;
    [SerializeField] public TMP_Text upgrade1Text;
    [SerializeField] public TMP_Text upgrade2Text;
    [SerializeField] public TMP_Text upgrade3Text;
    private int score = 0;
    private int value = 1;
    private int autoValue = 1;
    private int Upgrade1Price = 10;
    private int Upgrade2Price = 100;
    private int Upgrade3Price = 1000;
    private bool hasAuto = false;
    private bool autoRunning = false;
    [SerializeField] private float waitSeconds = 5000f;
    private Coroutine repeatRoutine;

    public void QuitGame()
    {
        Debug.Log("Quitting game...");

        #if UNITY_EDITOR
                EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }

    private void OnEnable()
    {
        if(hasAuto && !autoRunning)
        {
            autoRunning = true;
            repeatRoutine = StartCoroutine(RepeatAction());
        }
    }
    private IEnumerator RepeatAction()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitSeconds/1000f);
            OnAuto();
        }
    }

    private void OnAuto()
    {
        score += autoValue;
        Debug.Log($"Added {autoValue} to score(auto). Now score is {score}.");
        scoreText.text = $"Score: {score}";
    }

    public void OnMainButtonClick()
    {
        score += value;
        Debug.Log($"Added {value} to score. Now score is {score}.");
        scoreText.text = $"Score: {score}";
    }

    public void OnUpgradeOneClick()
    {
        if(score >= Upgrade1Price)
        {
            if(value < 10) {
                value += 1;
            }
            else {
                value = (int)(value*1.1);
            }
            score -= Upgrade1Price;
            Upgrade1Price = (int)(Upgrade1Price * 1.5);
            Debug.Log($"up1 clicked Next price is {Upgrade1Price}");
            scoreText.text = $"Score: {score}";
            upgrade1Text.text = $"{Upgrade1Price}: {value}";
        }
    }

    public void OnUpgradeTwoClick()
    {
        if (score >= Upgrade2Price)
        {
            if (!hasAuto) { hasAuto = true; OnEnable(); }
            else waitSeconds *= 0.9f;
            score -= Upgrade2Price;
            Upgrade2Price = (int)(Upgrade2Price * 1.5);
            Debug.Log($"up2 clicked Next price is {Upgrade2Price}");
            scoreText.text = $"Score: {score}";
            upgrade2Text.text = $"{Upgrade2Price}";
        }
    }

    public void OnUpgradeThreeClick()
    {
        if (score >= Upgrade3Price && hasAuto)
        {
            if (autoValue < 10)
            {
                autoValue += 1;
            }
            else
            {
                autoValue = (int)(autoValue * 1.1);
            }
            score -= Upgrade3Price;
            Upgrade3Price = (int)(Upgrade3Price * 1.5);
            Debug.Log($"up3 clicked Next price is {Upgrade3Price}");
            scoreText.text = $"Score: {score}";
            upgrade3Text.text = $"{Upgrade3Price}: {autoValue}";
        }
    }
}