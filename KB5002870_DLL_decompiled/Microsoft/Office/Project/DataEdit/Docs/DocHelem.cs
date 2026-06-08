using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Docs;

[Serializable]
internal class DocHelem : ProjHelem
{
	public DocHelem(DocNode node)
		: base(node)
	{
	}
}
