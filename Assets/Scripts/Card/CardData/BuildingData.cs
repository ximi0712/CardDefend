using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Building", menuName = "CardData/Building")]
public class BuildingData : CardData
{
   [field:SerializeField] public int Level {private set; get;}
}
