using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusCreateTaskPostEventArgs : PostEventArgs
{
	private string _taskname;

	private Guid _projectGuid;

	private Guid _sumTaskGuid;

	private Guid _taskGuid;

	private Guid _assnGuid;

	private DateTime _startDate;

	private DateTime _finishDate;

	private string _comment;

	public string TaskName => _taskname;

	public Guid ProjectGuid => _projectGuid;

	public Guid SumTaskGuid => _sumTaskGuid;

	public Guid TaskGuid => _taskGuid;

	public Guid AssnGuid => _assnGuid;

	public DateTime StartDate => _startDate;

	public DateTime FinishDate => _finishDate;

	public string Comment => _comment;

	protected StatusCreateTaskPostEventArgs()
	{
	}

	public StatusCreateTaskPostEventArgs(string taskname, Guid projectguid, Guid sumtaskguid, Guid taskguid, Guid assnguid, DateTime startdate, DateTime finishdate, string comment)
	{
		_taskname = taskname;
		_projectGuid = projectguid;
		_sumTaskGuid = sumtaskguid;
		_taskGuid = taskguid;
		_assnGuid = assnguid;
		_startDate = startdate;
		_finishDate = finishdate;
		_comment = comment;
	}
}
