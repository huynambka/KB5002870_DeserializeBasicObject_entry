using System;

namespace AzureJobs.Logging;

public interface IAzureJobsLog
{
	void LogInformational(string message);

	void LogWarning(string message);

	void LogCritical(string message);

	void LogException(Exception exception);
}
