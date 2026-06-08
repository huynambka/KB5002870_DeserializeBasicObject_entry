using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CalendarPostEventArgs : PostEventArgs
{
	private DataSet _ds;

	public DataSet CalendarInformation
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

	protected CalendarPostEventArgs()
	{
	}

	public CalendarPostEventArgs(DataSet ds)
	{
		_ds = ds;
	}
}
