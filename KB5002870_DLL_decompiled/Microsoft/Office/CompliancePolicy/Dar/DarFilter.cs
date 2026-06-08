using System;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.Dar;

[DataContract]
public class DarFilter
{
	[DataMember]
	public string TaskId { get; set; }

	[DataMember]
	public string TenantId { get; set; }

	[DataMember]
	public string TaskType { get; set; }

	[DataMember]
	public DarTaskState[] TaskStates { get; set; }

	[DataMember]
	public DateTime MinQueuedTime { get; set; }

	[DataMember]
	public DateTime MaxQueuedTime { get; set; }

	[DataMember]
	public DateTime MinCompletionTime { get; set; }

	[DataMember]
	public DateTime MaxCompletionTime { get; set; }

	[DataMember]
	public bool ActiveInRuntime { get; set; }

	[DataMember]
	public int Priority { get; set; }

	[DataMember]
	public bool IsEnabled { get; set; }

	[DataMember]
	public DarTaskCategory Category { get; set; }

	[DataMember]
	public TaskSynchronizationOption TaskSynchronizationOption { get; set; }

	[DataMember]
	public string TaskSynchronizationKey { get; set; }

	public bool Match(DarTask task)
	{
		if ((string.IsNullOrEmpty(TaskId) || TaskId == task.Id) && (string.IsNullOrEmpty(TenantId) || TenantId == task.TenantId) && (string.IsNullOrEmpty(TaskType) || TaskType == task.TaskType) && (TaskStates == null || TaskStates.Contains(task.TaskState)) && (MinQueuedTime == default(DateTime) || MinQueuedTime <= task.TaskQueuedTime) && (MaxQueuedTime == default(DateTime) || MaxQueuedTime >= task.TaskQueuedTime) && (MinCompletionTime == default(DateTime) || MinCompletionTime <= task.TaskCompletionTime))
		{
			if (!(MaxCompletionTime == default(DateTime)))
			{
				return MaxCompletionTime >= task.TaskCompletionTime;
			}
			return true;
		}
		return false;
	}
}
