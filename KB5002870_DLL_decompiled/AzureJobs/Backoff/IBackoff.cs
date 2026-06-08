using System;

namespace AzureJobs.Backoff;

public interface IBackoff
{
	TimeSpan Cooldown { get; }

	void RecordWork(bool status);
}
