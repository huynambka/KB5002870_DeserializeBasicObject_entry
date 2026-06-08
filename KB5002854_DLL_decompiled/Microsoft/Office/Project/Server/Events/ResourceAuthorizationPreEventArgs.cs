using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceAuthorizationPreEventArgs : PreEventArgs
{
	private ResourceAuthorizationDataSet _ds;

	public ResourceAuthorizationDataSet ResourceAuthorizationInformation
	{
		get
		{
			return _ds;
		}
		set
		{
			_ds = value;
		}
	}

	protected ResourceAuthorizationPreEventArgs()
	{
	}

	public ResourceAuthorizationPreEventArgs(ResourceAuthorizationDataSet ds)
	{
		_ds = ds;
	}
}
