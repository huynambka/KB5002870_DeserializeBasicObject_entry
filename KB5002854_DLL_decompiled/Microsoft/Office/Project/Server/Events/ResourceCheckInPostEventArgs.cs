using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceCheckInPostEventArgs : PostEventArgs
{
	private Guid[] _resourceGuids;

	private bool _force;

	public Guid[] Resources => _resourceGuids;

	public bool Force => _force;

	protected ResourceCheckInPostEventArgs()
	{
	}

	public ResourceCheckInPostEventArgs(Guid[] resources, bool force)
	{
		_resourceGuids = resources;
		_force = force;
	}
}
