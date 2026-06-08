using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectCategoryDeletePreEventArgs : AdminDeletePreEventArgs
{
	protected ProjectCategoryDeletePreEventArgs()
	{
	}

	public ProjectCategoryDeletePreEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
