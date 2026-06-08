using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class GroupCreatePostEventArgs : AdminPostEventArgs
{
	protected GroupCreatePostEventArgs()
	{
	}

	public GroupCreatePostEventArgs(Guid[] createdItems)
		: base(createdItems)
	{
	}
}
