using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Tutorial Text", menuName = "Scriptable Objects/Tutorial Text")]
public class TutorialTextSO : ScriptableObject
{
    [TextArea(3, 5)]
    public List<string> dialouge;
}
