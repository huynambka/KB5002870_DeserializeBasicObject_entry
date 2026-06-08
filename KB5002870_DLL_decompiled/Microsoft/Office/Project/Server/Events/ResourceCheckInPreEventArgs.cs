using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceCheckInPreEventArgs : PreEventArgs
{
	private Guid[] _resourceGuids;

	private bool _force;

	public Guid[] Resources => _resourceGuids;

	public bool Force => _force;

	protected ResourceCheckInPreEventArgs()
	{
	}

	public ResourceCheckInPreEventArgs(Guid[] resources, bool force)
	{
		_resourceGuids = resources;
		_force = force;
	}
}
