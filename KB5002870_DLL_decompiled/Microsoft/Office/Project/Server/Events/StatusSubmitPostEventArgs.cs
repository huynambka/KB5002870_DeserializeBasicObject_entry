using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusSubmitPostEventArgs : PostEventArgs
{
	private Guid[] _updateguids;

	private string _comment;

	public Guid[] UpdateGuids => _updateguids;

	public string Comment => _comment;

	protected StatusSubmitPostEventArgs()
	{
	}

	public StatusSubmitPostEventArgs(Guid[] updateguids, string comment)
	{
		_updateguids = updateguids;
		_comment = comment;
	}
}
