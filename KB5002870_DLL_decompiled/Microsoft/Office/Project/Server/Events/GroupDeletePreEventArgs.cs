using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class GroupDeletePreEventArgs : AdminDeletePreEventArgs
{
	protected GroupDeletePreEventArgs()
	{
	}

	public GroupDeletePreEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
