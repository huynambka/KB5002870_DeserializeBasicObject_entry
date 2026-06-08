using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class GroupDeletePostEventArgs : AdminDeletePostEventArgs
{
	protected GroupDeletePostEventArgs()
	{
	}

	public GroupDeletePostEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
