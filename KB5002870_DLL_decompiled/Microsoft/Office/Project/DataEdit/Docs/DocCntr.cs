using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Docs;

[Serializable]
internal class DocCntr : ProjCntr
{
	public DocCntr(SvrDoc doc, SvrDoc global)
		: base(doc, global, DocConst.s_rg_docprops, 58, 33554432u)
	{
	}
}
