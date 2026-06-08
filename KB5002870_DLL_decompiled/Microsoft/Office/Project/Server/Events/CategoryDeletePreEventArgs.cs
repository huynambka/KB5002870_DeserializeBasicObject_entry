using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CategoryDeletePreEventArgs : AdminDeletePreEventArgs
{
	protected CategoryDeletePreEventArgs()
	{
	}

	public CategoryDeletePreEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems, deletionComments)
	{
	}
}
