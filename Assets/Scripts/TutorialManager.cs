using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private float textSpeed;
    [SerializeField] private Canvas tutorialUI;
    [SerializeField] private Button wood, glass, distraction, exitBuild;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Image image;
    [SerializeField] private List<TutorialTextSO> sequences;

    private int currentStep = 0;
    private int currentText = 0;
    private bool isTalking;
    private Vector2 defaultSize;


    void Start()
    {
        defaultSize = image.rectTransform.sizeDelta;

        distraction.interactable = false;
        exitBuild.interactable = false;
        text.text = "";
        isTalking = true;
        StartCoroutine(WriteDialouge(sequences[currentStep].dialouge[currentText]));
    }

    // Update is called once per frame
    void Update()
    {
        if (text.text.Length >= sequences[currentStep].dialouge[currentText].Length)
            isTalking = false;

        if (isTalking)
            TalkMov();
        else if (defaultSize != image.rectTransform.sizeDelta)
            image.rectTransform.sizeDelta = Vector2.Lerp(image.rectTransform.sizeDelta, defaultSize, 10 * Time.deltaTime);
    }

    public void Proceed(int order)
    {
        if (order == currentStep)
        {
            currentStep += 1;
            currentText = 0;
            tutorialUI.gameObject.SetActive(true);
            text.text = "";

            if (currentStep == 1)
            {
                distraction.interactable = true;
                wood.interactable = false;
                glass.interactable = false;
            }
            else if (currentStep == 2)
            {
                wood.interactable = true;
                glass.interactable = true;
                exitBuild.interactable = true;
            }

            isTalking = true;

            StartCoroutine(WriteDialouge(sequences[currentStep].dialouge[currentText]));
        }
    }

    public void NextText()
    {
        if (text.text == sequences[currentStep].dialouge[currentText] && currentStep == sequences.Count - 1 && currentText == sequences[currentStep].dialouge.Count - 1)
        {
            SceneManager.LoadScene("LevelSelect");
            return;
        }

        if (currentText >= sequences[currentStep].dialouge.Count - 1 && text.text == sequences[currentStep].dialouge[currentText])
        {
            tutorialUI.gameObject.SetActive(false);
            isTalking = false;
            return;
        }

        if (text.text.Length >= sequences[currentStep].dialouge[currentText].Length)
        {
            text.text = "";
            currentText++;
            isTalking = true;
            StartCoroutine(WriteDialouge(sequences[currentStep].dialouge[currentText]));
        }
        else
        {
            isTalking = false;
            StopAllCoroutines();
            text.text = sequences[currentStep].dialouge[currentText];
        }
    }

    IEnumerator WriteDialouge(string dialouge)
    {
        foreach (char c in dialouge)
        {
            text.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    private void TalkMov()
    {
        int randX = Random.Range(-50, 75);
        int randY = Random.Range(-75, 100);
        image.rectTransform.sizeDelta = Vector2.Lerp(image.rectTransform.sizeDelta, new Vector2(defaultSize.x + randX, defaultSize.y + randY), 10 * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Proceed(3);
        }
    }
}
