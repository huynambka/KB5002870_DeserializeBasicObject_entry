using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public abstract class AdminDeletePostEventArgs : AdminPostEventArgs
{
	private string _deletionComments;

	public string DeletionComments => _deletionComments;

	protected AdminDeletePostEventArgs()
	{
	}

	public AdminDeletePostEventArgs(Guid[] deletedItems, string deletionComments)
		: base(deletedItems)
	{
		_deletionComments = deletionComments;
	}
}
