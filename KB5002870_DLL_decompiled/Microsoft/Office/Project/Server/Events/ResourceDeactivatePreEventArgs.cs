using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceDeactivatePreEventArgs : PreEventArgs
{
	private Guid[] _resourceGuids;

	public Guid[] Resource => _resourceGuids;

	protected ResourceDeactivatePreEventArgs()
	{
	}

	public ResourceDeactivatePreEventArgs(Guid[] resources)
	{
		_resourceGuids = resources;
	}
}
