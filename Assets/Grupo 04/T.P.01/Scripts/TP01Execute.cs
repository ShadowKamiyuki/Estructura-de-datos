using UnityEngine;

public class TP01Execute : MonoBehaviour
{
    SimpleList<int> list = new SimpleList<int>(10);

    private void Start()
    {
        list.Add(3);
    }

    public override string ToString()
    {
        return string.Join(", ", list); 
    }
}