using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.SequenceNumbers;

namespace Microsoft.SharePoint.Utilities;

internal class SPAuditSequenceNumberAgent : SPSequenceNumberAgent
{
	private const string AgentName = "SPAudit";

	private const string SequencePersistenceIntervalConfigFileSuffix = "_persistenceInterval";

	private static readonly TimeSpan ConfigRefreshInterval;

	private DateTime lastConfigRefreshTime;

	internal static readonly SPAuditSequenceNumberAgent LocalAgent;

	protected override TimeSpan SequencePersistenceInterval
	{
		get
		{
			if (DateTime.UtcNow.Subtract(lastConfigRefreshTime) > ConfigRefreshInterval)
			{
				sequencePersistenceInterval = GetPersistenceIntervalFromDisk();
			}
			if (!(sequencePersistenceInterval == TimeSpan.Zero))
			{
				return sequencePersistenceInterval;
			}
			return base.SequencePersistenceInterval;
		}
	}

	static SPAuditSequenceNumberAgent()
	{
		ConfigRefreshInterval = new TimeSpan(0, 1, 0);
		LocalAgent = new SPAuditSequenceNumberAgent();
	}

	private SPAuditSequenceNumberAgent()
		: base("SPAudit")
	{
		sequencePersistenceInterval = GetPersistenceIntervalFromDisk();
	}

	internal override int GetNextSequenceNumber(DateTime eventTimestamp)
	{
		int nextSequenceNumber = base.GetNextSequenceNumber(eventTimestamp);
		SequenceMetricEmitter.EmitSequenceNumberMonitoredEvent(nextSequenceNumber, AuditPipelineCheckpoint.Generate);
		return nextSequenceNumber;
	}

	private TimeSpan GetPersistenceIntervalFromDisk()
	{
		string path = Path.Combine(SPUsageManager.GetLogFileDir(), SPSecurity.ProcessSequenceNumberPoolIdentifier + "__persistenceInterval");
		if (!File.Exists(path))
		{
			lastConfigRefreshTime = DateTime.UtcNow;
			return TimeSpan.Zero;
		}
		try
		{
			string s = File.ReadAllText(path);
			if (double.TryParse(s, out var result))
			{
				return TimeSpan.FromMilliseconds(result);
			}
			return TimeSpan.Zero;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21608090u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to read/parse SPAuditSequenceNumberAgent persistence configuration file with exception {0}", ex.ToString());
			return TimeSpan.Zero;
		}
		finally
		{
			lastConfigRefreshTime = DateTime.UtcNow;
		}
	}
}
