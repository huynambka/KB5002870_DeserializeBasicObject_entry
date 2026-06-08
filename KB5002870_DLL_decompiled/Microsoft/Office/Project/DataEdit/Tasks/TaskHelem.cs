using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.DataEdit.Tasks;

[Serializable]
internal class TaskHelem : ProjHelem
{
	public TaskHelem(TaskNode node)
		: base(node)
	{
	}
}
