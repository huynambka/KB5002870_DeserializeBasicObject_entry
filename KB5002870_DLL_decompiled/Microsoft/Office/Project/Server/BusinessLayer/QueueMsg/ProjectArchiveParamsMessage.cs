using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectArchiveParamsMessage
{
	private Guid _projectUID;

	private Guid _archiveUID;

	private int _retentionPolicy;

	public Guid ProjectUID => _projectUID;

	public Guid ArchiveUID => _archiveUID;

	public int RetentionPolicy => _retentionPolicy;

	public ProjectArchiveParamsMessage(Guid projectUID, Guid archiveUID, int retentionPolicy)
	{
		_projectUID = projectUID;
		_archiveUID = archiveUID;
		_retentionPolicy = retentionPolicy;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
