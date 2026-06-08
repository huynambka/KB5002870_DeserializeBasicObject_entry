using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class UpdateProjectImpactValuesMessage
{
	private Guid _projectUid;

	private ProjectImpactDataSet _projectImpactDataSet;

	public Guid ProjectUid => _projectUid;

	public ProjectImpactDataSet ProjImpactDS => _projectImpactDataSet;

	public UpdateProjectImpactValuesMessage(Guid projectUid, ProjectImpactDataSet projectImpactDataSet)
	{
		_projectUid = projectUid;
		_projectImpactDataSet = projectImpactDataSet;
	}
}
