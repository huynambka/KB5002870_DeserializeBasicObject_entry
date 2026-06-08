using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.ProjectServer;

internal interface IDraftProject
{
	DateTime DefaultStartTime { get; }

	DateTime DefaultFinishTime { get; }

	DraftAssignmentCollection Assignments { get; }

	DraftTaskLinkCollection TaskLinks { get; }

	Guid Id { get; }

	string Name { get; }

	Microsoft.Office.Project.Server.Library.Project.ProjectType ProjectType { get; }

	void Snapshot(DraftProject.SnapshotType type);

	QueueJob Update();

	void ChangeEnterpriseProjectType(Guid enterpriseProjectTypeUid);
}
