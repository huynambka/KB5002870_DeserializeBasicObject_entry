using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.ExchangeSync;

internal interface ITaskProperty
{
	uint pid { get; }

	int Mask { get; }

	bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util);

	void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row);

	object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util);

	void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task);

	bool IsConflictingProperty(int propertyMask);
}
