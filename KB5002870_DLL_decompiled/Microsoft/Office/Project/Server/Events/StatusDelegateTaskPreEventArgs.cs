using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusDelegateTaskPreEventArgs : PreEventArgs
{
	private DelegationDataSet _assignmentDataSet;

	private DateTime _startdate;

	private string _comment;

	public DelegationDataSet AssignmentDataSet => _assignmentDataSet;

	public DateTime StartDate => _startdate;

	public string Comment => _comment;

	protected StatusDelegateTaskPreEventArgs()
	{
	}

	public StatusDelegateTaskPreEventArgs(DelegationDataSet assignmentDataSet, DateTime startdate, string comment)
	{
		_assignmentDataSet = assignmentDataSet;
		_startdate = startdate;
		_comment = comment;
	}
}
