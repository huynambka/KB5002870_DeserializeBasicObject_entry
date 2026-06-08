using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceUpdatePostEventArgs : PostEventArgs
{
	private Guid[] _updatedResources;

	private bool _redactRequest;

	public Guid[] UpdatedResources => _updatedResources;

	public bool RedactRequest => _redactRequest;

	protected ResourceUpdatePostEventArgs()
	{
	}

	public ResourceUpdatePostEventArgs(Guid[] updatedResources)
	{
		_updatedResources = updatedResources;
		_redactRequest = false;
	}

	public ResourceUpdatePostEventArgs(Guid[] updatedResources, bool redactRequest)
	{
		_updatedResources = updatedResources;
		_redactRequest = redactRequest;
	}
}
