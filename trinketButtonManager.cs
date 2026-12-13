using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class trinketButtonManager : MonoBehaviour
{

    public List<trinketButton> buttons;

    public List<Trinket> trinketList;

    public List<int> indexes;
    int index;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 3; i++)
        {

            do
            {
                index = Random.Range(0, trinketList.Count);
            } while (indexes.Count != 0 && indexes.Contains(index) || index == 1);

            indexes.Add(index);

            buttons[i].icon.sprite = trinketList[index].image;
            buttons[i].title.text = trinketList[index].name;
            buttons[i].description.text = trinketList[index].description;
            buttons[i].id = trinketList[index].id;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
