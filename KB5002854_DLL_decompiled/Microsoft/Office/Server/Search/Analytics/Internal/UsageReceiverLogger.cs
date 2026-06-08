using System;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics.Internal;

internal sealed class UsageReceiverLogger
{
	private readonly string usageReceiverName;

	private readonly Stopwatch stopwatch;

	private int maxEventLatencySeconds;

	private int numberOfEntries;

	private int numberOfEntriesFilteredOut;

	private int numberOfEntriesToSend;

	private int numberOfAnonEntries;

	private string exceptionType = "none";

	internal int MaxEventLatencySeconds
	{
		get
		{
			return maxEventLatencySeconds;
		}
		set
		{
			maxEventLatencySeconds = value;
		}
	}

	internal int NumberOfEntries
	{
		get
		{
			return numberOfEntries;
		}
		set
		{
			numberOfEntries = value;
		}
	}

	internal int NumberOfEntriesFilteredOut
	{
		get
		{
			return numberOfEntriesFilteredOut;
		}
		set
		{
			numberOfEntriesFilteredOut = value;
		}
	}

	internal int NumberOfEntriesToSend
	{
		get
		{
			return numberOfEntriesToSend;
		}
		set
		{
			numberOfEntriesToSend = value;
		}
	}

	internal int NumberOfAnonEntries
	{
		get
		{
			return numberOfAnonEntries;
		}
		set
		{
			numberOfAnonEntries = value;
		}
	}

	internal string ExceptionType => exceptionType;

	internal UsageReceiverLogger(string usageReceiverName)
	{
		this.usageReceiverName = usageReceiverName;
		stopwatch = Stopwatch.StartNew();
	}

	internal void SetExceptionType(Exception exception)
	{
		if (exception is FaultException<ExceptionDetail> { Detail: not null } ex && ex.Detail.Type != null)
		{
			exceptionType = ex.Detail.Type;
		}
		else
		{
			exceptionType = exception.GetBaseException().GetType().ToString();
		}
	}

	internal void Log()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		stopwatch.Stop();
		EventPipelineUsage val = new EventPipelineUsage(usageReceiverName, numberOfEntries, numberOfEntriesFilteredOut, numberOfEntriesToSend, numberOfAnonEntries, exceptionType, (long)stopwatch.Elapsed.TotalMilliseconds, maxEventLatencySeconds);
		SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
	}
}
