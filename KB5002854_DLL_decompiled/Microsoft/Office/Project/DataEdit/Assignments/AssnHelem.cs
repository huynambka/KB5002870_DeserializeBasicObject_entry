using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Assignments;

[Serializable]
internal class AssnHelem : ProjHelem
{
	public AssnHelem(AssnNode node)
		: base(node)
	{
	}
}
