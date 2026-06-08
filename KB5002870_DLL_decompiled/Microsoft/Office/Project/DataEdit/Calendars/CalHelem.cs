using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Calendars;

[Serializable]
internal class CalHelem : ProjHelem
{
	public CalHelem(CalNode node)
		: base(node)
	{
	}
}
