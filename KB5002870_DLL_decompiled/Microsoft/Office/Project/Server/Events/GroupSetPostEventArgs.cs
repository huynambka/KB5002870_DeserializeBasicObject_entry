using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class GroupSetPostEventArgs : AdminPostEventArgs
{
	protected GroupSetPostEventArgs()
	{
	}

	public GroupSetPostEventArgs(Guid[] updatedItems)
		: base(updatedItems)
	{
	}
}
