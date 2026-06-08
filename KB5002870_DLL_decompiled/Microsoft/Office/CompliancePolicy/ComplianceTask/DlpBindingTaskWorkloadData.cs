using System;
using Microsoft.Office.CompliancePolicy.Dar;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

[Serializable]
internal sealed class DlpBindingTaskWorkloadData
{
	internal const int TaskFinalCompleteCount = 4;

	internal int TaskSuccessCount { get; set; }

	public DlpBindingTaskWorkloadData(string strData)
	{
		if (!string.IsNullOrWhiteSpace(strData))
		{
			try
			{
				TaskSuccessCount = JsonUtils.Deserialize<DlpBindingTaskWorkloadData>(strData).TaskSuccessCount;
			}
			catch (Exception)
			{
				TaskSuccessCount = 0;
			}
		}
	}

	public string GetUpdatedWorkloadData(ref DarTaskExecutionResult taskResult)
	{
		if (taskResult == DarTaskExecutionResult.Completed)
		{
			TaskSuccessCount++;
			if (TaskSuccessCount < 4)
			{
				taskResult = DarTaskExecutionResult.Yielded;
			}
		}
		return JsonUtils.Serialize(this);
	}

	public bool IsBindingTaskRetriable()
	{
		return TaskSuccessCount + 1 < 4;
	}
}
