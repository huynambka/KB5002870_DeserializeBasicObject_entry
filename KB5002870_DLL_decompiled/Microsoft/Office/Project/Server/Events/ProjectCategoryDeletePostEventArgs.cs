using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectCategoryDeletePostEventArgs : AdminDeletePostEventArgs
{
	protected ProjectCategoryDeletePostEventArgs()
	{
	}

	public ProjectCategoryDeletePostEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
