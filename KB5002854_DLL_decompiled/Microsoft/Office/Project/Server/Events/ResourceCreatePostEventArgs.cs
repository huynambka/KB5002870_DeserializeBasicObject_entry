using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceCreatePostEventArgs : PostEventArgs
{
	private Guid[] _createdResources;

	public Guid[] CreatedResources => _createdResources;

	protected ResourceCreatePostEventArgs()
	{
	}

	public ResourceCreatePostEventArgs(Guid[] createdResources)
	{
		_createdResources = createdResources;
	}
}
