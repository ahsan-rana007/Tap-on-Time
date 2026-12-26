using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class Controller : MonoBehaviour
{
    public GameObject TurnHolder;
    public GameObject plane;
    public Vector3 TurnHolderrotation;
    public Vector3 planerotation;
    public List<GameObject> Turns;
    public bool hitting;
    public Slider slider;
    public int presentturn;
    public GameObject gamegoalturn;
    public bool Goal;
    public Plane planee;
    public bool play;
    public List<Color> colorsfornewlook;
    public GameObject innercircle;
    public GameObject mainacameracolor;
    void Start()
    {
        int i = Random.Range(0, colorsfornewlook.Count);
        innercircle.GetComponent<SpriteRenderer>().color = colorsfornewlook[i];
        mainacameracolor.GetComponent<Camera>().backgroundColor = colorsfornewlook[i];
        planee=GetComponentInParent<Plane>();
        turnthem();
        presentturn = -1;
        gamegoalturn.SetActive(false);
        play = true;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && play)
        {
            if (hitting)
            {
                turnthem();
            }
            else
            {
                if (AudioManager.instance)
                {
                    AudioManager.instance.Play("flop");
                }
                play = false;
                planee.speed = 0;
                StartCoroutine(UiManager.Instance.openfailpanel());
            }
        }
        if (play)
        {
            SpeedRushControl();
        }
    }
    public void turnthem()
    {
        if(AudioManager.instance)
        {
            AudioManager.instance.Play("Tap");
        }
        for (int i = 0; i < Turns.Count; i++)
        {
            Turns[i].gameObject.SetActive(false);
        }
        TurnHolder.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        getint();
        planee.speed += 40;
        UiManager.Instance.AddScore();
        slider.value = planee.speed;
    }
    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Turn")
        {
            hitting = true;
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Turn")
        {
            hitting = false;
        }
    }
    public void getint()
    {
        int j = Random.Range(0, Turns.Count);
        if (presentturn == j)
        {
            getint();
        }
        else
        {

            presentturn = j;
            Turns[j].SetActive(true);
        }
    }
    public void SpeedRushControl()
    {
        slider.value -= Time.deltaTime*15f;
        planee.speed = slider.value;
    }
}
