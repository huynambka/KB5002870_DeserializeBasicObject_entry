using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportsPreResponseUpdateEventArgs : PreEventArgs
{
	private StatusReportsDataSet _srds;

	public StatusReportsDataSet statusReportsDataSet
	{
		get
		{
			return _srds;
		}
		set
		{
			_srds = value;
		}
	}

	protected StatusReportsPreResponseUpdateEventArgs()
	{
	}

	public StatusReportsPreResponseUpdateEventArgs(StatusReportsDataSet srds)
	{
		statusReportsDataSet = srds;
	}
}
