using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceCheckOutPreEventArgs : PreEventArgs
{
	private Guid[] _resourceGuids;

	public Guid[] Resources => _resourceGuids;

	protected ResourceCheckOutPreEventArgs()
	{
	}

	public ResourceCheckOutPreEventArgs(Guid[] resources)
	{
		_resourceGuids = resources;
	}
}
