using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceDeletePreEventArgs : PreEventArgs
{
	private Guid[] _deletedResources;

	private string _deletionComment;

	public Guid[] DeletedResources => _deletedResources;

	public string DeletionComment => _deletionComment;

	protected ResourceDeletePreEventArgs()
	{
	}

	public ResourceDeletePreEventArgs(Guid[] deletedResources, string deletionComment)
	{
		_deletedResources = deletedResources;
		_deletionComment = deletionComment;
	}
}
