using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Engagements;

[Serializable]
internal class EngagementHelem : ProjHelem
{
	public EngagementHelem(EngagementNode node)
		: base(node)
	{
	}
}
