using UnityEngine;
using System Collections;
using System Collections Generic;
using TMPro;

public class TooltipManager : MonoBehaviour
{
    public static tooltipManager Instance;

    public TextMeshProUGUI textComponent;
    
    private void Awake()
    {
       if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    // Update is called once per frame

      private void Start()
      {}

    void Update()
    {
        
    }
}
