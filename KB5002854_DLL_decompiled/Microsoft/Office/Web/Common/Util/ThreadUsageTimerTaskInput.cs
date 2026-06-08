namespace Microsoft.Office.Web.Common.Util;

public class ThreadUsageTimerTaskInput
{
	public int MinWorkerThreadsPerProcessor;

	public string FeatureName;

	public LogCategory LogCategory;

	public bool TryUpdateThreadPoolLimits;

	public ThreadUsageTimerTaskInput(int minWorkerThreadsPerProcessor, string featureName, LogCategory logCategory, bool tryUpdateThreadPoolLimits)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		MinWorkerThreadsPerProcessor = minWorkerThreadsPerProcessor;
		FeatureName = featureName;
		LogCategory = logCategory;
		TryUpdateThreadPoolLimits = tryUpdateThreadPoolLimits;
	}
}
