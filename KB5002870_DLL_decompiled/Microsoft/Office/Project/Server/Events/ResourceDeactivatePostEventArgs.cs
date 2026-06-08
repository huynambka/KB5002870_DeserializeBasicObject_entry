using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceDeactivatePostEventArgs : PostEventArgs
{
	private Guid[] _resourceGuids;

	public Guid[] Resource => _resourceGuids;

	protected ResourceDeactivatePostEventArgs()
	{
	}

	public ResourceDeactivatePostEventArgs(Guid[] resources)
	{
		_resourceGuids = resources;
	}
}
