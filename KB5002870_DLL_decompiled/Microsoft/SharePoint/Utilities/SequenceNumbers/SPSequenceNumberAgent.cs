using System;
using System.Collections.Concurrent;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal abstract class SPSequenceNumberAgent : SequenceNumberAgent
{
	private static readonly TimeSpan AutoStartRetryInterval = new TimeSpan(0, 0, 60);

	private static readonly TimeSpan StartTimeout = new TimeSpan(0, 0, 0, 0, 100);

	private static readonly TimeSpan StopTimeout = new TimeSpan(0, 0, 0, 0, 100);

	private static ConcurrentDictionary<string, byte> activeAgents = new ConcurrentDictionary<string, byte>();

	protected TimeSpan sequencePersistenceInterval;

	protected override TimeSpan SequencePersistenceInterval
	{
		get
		{
			if (!(sequencePersistenceInterval == TimeSpan.Zero))
			{
				return sequencePersistenceInterval;
			}
			return base.SequencePersistenceInterval;
		}
	}

	protected SPSequenceNumberAgent(string agentName)
		: base(GetSequenceDataReaderWriter(agentName), ShouldPersistSynchronously())
	{
		if (!activeAgents.TryAdd(agentName, 0))
		{
			string text = $"Cannot create Sequence Number Agent {agentName} because it already exists.";
			ULS.SendTraceTag(23131036u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, text);
			throw new InvalidOperationException(text);
		}
	}

	internal void AutoRetryStart()
	{
		AutoRetryStart(AutoStartRetryInterval);
	}

	internal bool Start()
	{
		return StartAndWaitForInitialization(StartTimeout);
	}

	internal bool Stop()
	{
		return StopAndWait(StopTimeout);
	}

	private static string GetSequencePersistenceFilePath(string agentName)
	{
		string path = agentName + "_" + SPSecurity.ProcessSequenceNumberPoolIdentifier;
		return Path.Combine(SPUsageManager.GetLogFileDir(), path);
	}

	private static ISequenceDataReaderWriter GetSequenceDataReaderWriter(string agentName)
	{
		string sequencePersistenceFilePath = GetSequencePersistenceFilePath(agentName);
		return new SequenceDataReaderWriter(sequencePersistenceFilePath);
	}

	private static bool ShouldPersistSynchronously()
	{
		if (!SPSecurity.CurrentProcessIsWebServer())
		{
			return !SPSecurity.CurrentProcessIsTimerService();
		}
		return false;
	}
}
