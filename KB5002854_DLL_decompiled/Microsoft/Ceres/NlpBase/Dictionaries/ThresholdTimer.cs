using System;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class ThresholdTimer : IThresholdTimer
{
	private DateTime startTime;

	public bool IsWithinThreshold => SystemTime.UtcNow() - startTime <= ThresholdTimeSpan;

	public TimeSpan ThresholdTimeSpan { get; set; }

	public ThresholdTimer(TimeSpan thresholdTimeSpan)
	{
		ThresholdTimeSpan = thresholdTimeSpan;
	}

	public void StartTimer()
	{
		startTime = SystemTime.UtcNow();
	}
}
