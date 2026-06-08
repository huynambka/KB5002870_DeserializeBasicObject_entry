using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
public sealed class TaskDetailsData
{
	public StatusingTaskContactDataSet TaskContacts { get; set; }

	public StatusingAssignmentDependenciesDataSet AssignmentDepencies { get; set; }

	public AssnHistoryDataSet AssignmentTransactionHistory { get; set; }
}
