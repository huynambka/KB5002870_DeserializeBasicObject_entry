using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectRenameMessage
{
	private ProjectDataSet _projectDataSet;

	private Guid _sessionUid;

	private Guid _projectUid;

	public ProjectDataSet ProjectDataSet => _projectDataSet;

	public Guid sessionUid => _sessionUid;

	public Guid projectUid => _projectUid;

	public ProjectRenameMessage(ProjectDataSet projectDataSet, Guid sessionUid, Guid projectUid)
	{
		_projectDataSet = projectDataSet;
		_sessionUid = sessionUid;
		_projectUid = projectUid;
	}
}
