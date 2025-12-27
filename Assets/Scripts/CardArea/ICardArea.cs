using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICardArea :ICardDropArea
{
    public ICardDropArea fatherArea { get; set; }//父放置区
}
