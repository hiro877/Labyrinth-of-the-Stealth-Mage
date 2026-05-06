using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExcelAsset]
public class DialogData : ScriptableObject
{
	public List<DialogDataEntity> TrialInstruction; // Replace 'EntityType' to an actual type that is serializable.
}
