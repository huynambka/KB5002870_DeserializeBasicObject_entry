using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceDeletePostEventArgs : PostEventArgs
{
	private Guid[] _deletedResources;

	private string _deletionComment;

	public Guid[] DeletedResources => _deletedResources;

	public string DeletionComment => _deletionComment;

	protected ResourceDeletePostEventArgs()
	{
	}

	public ResourceDeletePostEventArgs(Guid[] deletedResources, string deletionComment)
	{
		_deletedResources = deletedResources;
		_deletionComment = deletionComment;
	}
}
