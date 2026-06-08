using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceUpdatePreEventArgs : PreEventArgs
{
	private ResourceDataSet _ds;

	private bool _redactRequest;

	public ResourceDataSet ResourceInformation => _ds;

	public bool RedactRequest => _redactRequest;

	protected ResourceUpdatePreEventArgs()
	{
	}

	public ResourceUpdatePreEventArgs(ResourceDataSet ds)
	{
		_ds = ds;
		_redactRequest = false;
	}

	public ResourceUpdatePreEventArgs(ResourceDataSet ds, bool redactRequest)
	{
		_ds = ds;
		_redactRequest = redactRequest;
	}
}
