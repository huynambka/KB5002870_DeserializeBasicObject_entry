using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceActivatePreEventArgs : PreEventArgs
{
	private Guid[] _resourceGuids;

	public Guid[] Resource => _resourceGuids;

	protected ResourceActivatePreEventArgs()
	{
	}

	public ResourceActivatePreEventArgs(Guid[] resources)
	{
		_resourceGuids = resources;
	}
}
