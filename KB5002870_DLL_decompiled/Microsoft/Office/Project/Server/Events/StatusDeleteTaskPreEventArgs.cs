using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusDeleteTaskPreEventArgs : PreEventArgs
{
	private Guid _projectGuid;

	private Guid _assnGuid;

	private bool _isRejected;

	public Guid ProjectGuid => _projectGuid;

	public Guid AssnGuid => _assnGuid;

	public bool IsRejected => _isRejected;

	protected StatusDeleteTaskPreEventArgs()
	{
	}

	public StatusDeleteTaskPreEventArgs(Guid projectguid, Guid assnguid, bool isrejected)
	{
		_projectGuid = projectguid;
		_assnGuid = assnguid;
		_isRejected = isrejected;
	}
}
