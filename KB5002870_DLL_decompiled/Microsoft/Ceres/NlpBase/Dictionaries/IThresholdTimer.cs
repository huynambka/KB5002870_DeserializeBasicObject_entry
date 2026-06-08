using System;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public interface IThresholdTimer
{
	bool IsWithinThreshold { get; }

	TimeSpan ThresholdTimeSpan { get; set; }

	void StartTimer();
}
