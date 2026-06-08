using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceActivatePostEventArgs : PostEventArgs
{
	private Guid[] _resourceGuids;

	public Guid[] Resource => _resourceGuids;

	protected ResourceActivatePostEventArgs()
	{
	}

	public ResourceActivatePostEventArgs(Guid[] resources)
	{
		_resourceGuids = resources;
	}
}
