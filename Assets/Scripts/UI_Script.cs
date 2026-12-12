using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Script : MonoBehaviour
{
    [SerializeField] Canvas menu = null;

    [SerializeField] TMP_Text health;
    [SerializeField] TMP_Text combo;
    [SerializeField] TMP_Text timer;
    public float elapsedTime = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        UpdateTimer(elapsedTime);
    }

    public void UpdateHP(int num)
    {
        health.text = num.ToString();
    }

    public void UpdateCombo(int num)
    {
        combo.text = num.ToString(); ;
    }
    public void UpdateTimer(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        timer.text = string.Format(
            "{0:00}:{1:00}<size=70%>.{2:000}</size>",
            minutes, seconds, milliseconds
        );
    }
    public float GetTime()
    {
        return elapsedTime;
    }
}
