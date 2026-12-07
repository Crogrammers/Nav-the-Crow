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
    [SerializeField] private Image image; // I wanted to make canuck move as he talked but idk if ima do that, I might but later
    [SerializeField] private List<TutorialTextSO> sequences;

    private int currentStep = 0;
    private int currentText = 0;

    void Start()
    {
        distraction.interactable = false;
        exitBuild.interactable = false;
        text.text = "";
        StartCoroutine(WriteDialouge(sequences[currentStep].dialouge[currentText]));
    }

    // Update is called once per frame
    void Update()
    {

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
            return;
        }

        if (text.text.Length >= sequences[currentStep].dialouge[currentText].Length)
        {
            text.text = "";
            currentText++;
            StartCoroutine(WriteDialouge(sequences[currentStep].dialouge[currentText]));
        }
        else
        {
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Proceed(3);
        }
    }
}
