using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class UpdatingScheduledProjectEventArgs : PreEventArgs
{
	private Guid _projectUid;

	private ProjectUpdatesDataSet[] _projectUpdates;

	public Guid ProjectUid => _projectUid;

	public ProjectUpdatesDataSet[] ProjectUpdates => _projectUpdates;

	protected UpdatingScheduledProjectEventArgs()
	{
	}

	public UpdatingScheduledProjectEventArgs(Guid projectUid, ProjectUpdatesDataSet[] projectUpdates)
	{
		_projectUid = projectUid;
		_projectUpdates = projectUpdates;
	}
}
