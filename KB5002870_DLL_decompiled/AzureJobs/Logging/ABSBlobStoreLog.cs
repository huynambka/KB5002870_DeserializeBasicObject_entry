using System;
using AbsBlobStore;

namespace AzureJobs.Logging;

public class ABSBlobStoreLog : IAzureJobsLog
{
	public void LogInformational(string message)
	{
		Log.WriteTag(24143635u, Log.Tag.GAPI, Log.Level.Verbose, message);
	}

	public void LogWarning(string message)
	{
		Log.WriteTag(24143636u, Log.Tag.GAPI, Log.Level.Warning, message);
	}

	public void LogCritical(string message)
	{
		Log.WriteTag(24143637u, Log.Tag.GAPI, Log.Level.Critical, message);
	}

	public void LogException(Exception exception)
	{
		Log.WriteTag(24143638u, Log.Tag.GAPI, Log.Level.Error, exception.ToString());
	}
}
