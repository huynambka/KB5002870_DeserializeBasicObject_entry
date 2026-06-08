using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Links;

[Serializable]
internal class LinkHelem : ProjHelem
{
	public LinkHelem(LinkNode node)
		: base(node)
	{
	}
}
