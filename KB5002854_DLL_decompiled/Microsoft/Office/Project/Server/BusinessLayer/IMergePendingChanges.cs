using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IMergePendingChanges
{
	void MergeChanges(ProjectCenterDataSet projectDataSet);

	void MergeChanges(ProjectCenterDataSet projectDataSet, Guid pendingJobUid);
}
