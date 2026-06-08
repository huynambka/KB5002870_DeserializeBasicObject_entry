using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public abstract class AdminDeletePreEventArgs : PreEventArgs
{
	private Guid[] _deletedItems;

	private string _deletionComments;

	public Guid[] DeletedItems => _deletedItems;

	public string DeletionComments => _deletionComments;

	protected AdminDeletePreEventArgs()
	{
	}

	public AdminDeletePreEventArgs(Guid[] deletedItems, string deletionComments)
	{
		_deletedItems = deletedItems;
		_deletionComments = deletionComments;
	}
}
