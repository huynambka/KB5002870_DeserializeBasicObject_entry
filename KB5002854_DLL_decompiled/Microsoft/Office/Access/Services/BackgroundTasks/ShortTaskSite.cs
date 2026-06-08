namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal class ShortTaskSite : TaskSite
{
	private const int TotalOccurences = 10;

	private const int CriticalFailureOccurences = 2;

	private CyclicCounter m_overtimeCounter = new CyclicCounter(10);

	internal override TaskHealth Health
	{
		get
		{
			int trueCount = OvertimeCounter.TrueCount;
			TaskHealth result = TaskHealth.Healthy;
			if (trueCount >= 2)
			{
				result = TaskHealth.Critical;
			}
			else if (trueCount > 0)
			{
				result = TaskHealth.Suspected;
			}
			return result;
		}
	}

	internal CyclicCounter OvertimeCounter => m_overtimeCounter;

	internal ShortTaskSite(IBackgroundTask task, string name)
		: base(task, name)
	{
	}
}
