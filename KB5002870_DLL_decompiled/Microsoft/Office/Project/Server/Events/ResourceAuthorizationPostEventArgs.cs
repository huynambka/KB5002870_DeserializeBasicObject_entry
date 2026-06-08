using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ResourceAuthorizationPostEventArgs : PostEventArgs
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

	protected ResourceAuthorizationPostEventArgs()
	{
	}

	public ResourceAuthorizationPostEventArgs(ResourceAuthorizationDataSet ds)
	{
		_ds = ds;
	}
}
