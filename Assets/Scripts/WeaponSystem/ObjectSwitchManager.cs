using System.Data;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectSwitchManager : MonoBehaviour
{
    [SerializeField] Transform[] objectList;
    public GameObject objectToThrow { get; private set; }
    private int index = 0;
    private int scrollSign = 0;
    private int currentActiveObjectIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Mouse.current == null || objectList.Length == 0) return;
        objectToThrow = objectList[0].gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        float rawScroll = Mouse.current.scroll.ReadValue().y;
        scrollSign = rawScroll == 0 ? 0 : (int)Mathf.Sign(rawScroll);
        
        index += scrollSign;
        index = Mathf.Abs(index % 2);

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
