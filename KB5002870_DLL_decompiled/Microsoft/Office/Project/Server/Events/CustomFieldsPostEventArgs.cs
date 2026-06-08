using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CustomFieldsPostEventArgs : PostEventArgs
{
	private CustomFieldDataSet _ds;

	public CustomFieldDataSet CustomFieldInformation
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

	protected CustomFieldsPostEventArgs()
	{
	}

	public CustomFieldsPostEventArgs(CustomFieldDataSet ds)
	{
		_ds = ds;
	}
}
