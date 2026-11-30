using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectSwitchManager : MonoBehaviour
{
    [SerializeField] Transform objectListContainer;
    private List<Transform> objectList;
    public GameObject objectToThrow { get; private set; }
    private int index = 0;
    private int scrollSign = 0;
    private int currentActiveObjectIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Mouse.current == null || objectListContainer.childCount == 0) return;
        objectList = new List<Transform>();

        foreach (Transform obj in objectListContainer)
        {
            objectList.Add(obj);
        }
        objectToThrow = objectList[0].gameObject;
        objectToThrow.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        float rawScroll = Mouse.current.scroll.ReadValue().y;
        scrollSign = rawScroll == 0 ? 0 : (int)Mathf.Sign(rawScroll);
        
        index += scrollSign;
        index = Mathf.Abs(index % objectList.Count);

        if (rawScroll != 0)
        {
            if (currentActiveObjectIndex != index)
            {
                objectList[currentActiveObjectIndex].gameObject.SetActive(false);
                currentActiveObjectIndex = index;
            }
            objectList[index].gameObject.SetActive(true);
            objectToThrow = objectList[index].gameObject;
        }
    }
}
