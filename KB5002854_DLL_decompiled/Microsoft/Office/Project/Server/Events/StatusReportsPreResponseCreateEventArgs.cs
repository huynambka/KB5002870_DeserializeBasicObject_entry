using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusReportsPreResponseCreateEventArgs : PreEventArgs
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

	protected StatusReportsPreResponseCreateEventArgs()
	{
	}

	public StatusReportsPreResponseCreateEventArgs(StatusReportsDataSet srds)
	{
		statusReportsDataSet = srds;
	}
}
