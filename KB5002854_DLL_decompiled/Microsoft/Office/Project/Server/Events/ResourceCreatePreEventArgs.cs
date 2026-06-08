using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceCreatePreEventArgs : PreEventArgs
{
	private ResourceDataSet _ds;

	public ResourceDataSet ResourceInformation => _ds;

	protected ResourceCreatePreEventArgs()
	{
	}

	public ResourceCreatePreEventArgs(ResourceDataSet ds)
	{
		_ds = ds;
	}
}
