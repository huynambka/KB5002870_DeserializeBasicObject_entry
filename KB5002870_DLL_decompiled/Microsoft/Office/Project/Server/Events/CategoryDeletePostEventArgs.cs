using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CategoryDeletePostEventArgs : AdminDeletePostEventArgs
{
	protected CategoryDeletePostEventArgs()
	{
	}

	public CategoryDeletePostEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
