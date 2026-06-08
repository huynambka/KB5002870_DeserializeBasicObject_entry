using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceCheckOutPostEventArgs : PostEventArgs
{
	private Guid[] _resourceGuids;

	public Guid[] Resources => _resourceGuids;

	protected ResourceCheckOutPostEventArgs()
	{
	}

	public ResourceCheckOutPostEventArgs(Guid[] resources)
	{
		_resourceGuids = resources;
	}
}
