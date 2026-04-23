using UnityEngine;
using UnityEngine.UI;

public class BlinkEffect : MonoBehaviour
{
    public Image img;          // assign your BlinkImg here
    public float speed = 1f;   // blink speed

    private void Reset()
    {
        img = GetComponent<Image>();
    }

    void Update()
    {
        if (img == null) return;

        // Alpha oscillates between 0 and 1
        float alpha = Mathf.PingPong(Time.time * speed, 1f);

        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    public void ResetData()
    {
        Color c = img.color;
        c.a = 0f ;
        img.color = c;

        this.GetComponent<BlinkEffect>().enabled = false;
    }
}
