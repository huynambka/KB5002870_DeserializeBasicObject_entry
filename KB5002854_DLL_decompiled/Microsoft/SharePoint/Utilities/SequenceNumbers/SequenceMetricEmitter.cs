using System;
using System.Threading;
using Cil;
using Cil.Events.Internal;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal static class SequenceMetricEmitter
{
	private class SPSequenceNumberEvent : IMetricEvent
	{
		[LoggingField(/*Could not decode attribute arguments.*/)]
		public AuditPipelineCheckpoint Checkpoint { get; set; }

		[LoggingField(/*Could not decode attribute arguments.*/)]
		public SequenceNumberErrorValue Error { get; set; }

		[LoggingField(/*Could not decode attribute arguments.*/)]
		public string ProcessAuditingIdentity { get; set; }

		[LoggingField(/*Could not decode attribute arguments.*/)]
		public long SequenceNumber { get; set; }

		public SPSequenceNumberEvent(AuditPipelineCheckpoint checkpoint, long sequenceNumber, SequenceNumberErrorValue error)
		{
			Checkpoint = checkpoint;
			ProcessAuditingIdentity = SPSecurity.ProcessSequenceNumberPoolIdentifier;
			SequenceNumber = sequenceNumber;
			Error = error;
		}
	}

	private class SPLossySequenceNumberEvent : SPSequenceNumberEvent
	{
		public SPLossySequenceNumberEvent(AuditPipelineCheckpoint checkpoint, long sequenceNumber, SequenceNumberErrorValue error)
			: base(checkpoint, sequenceNumber, error)
		{
		}
	}

	private static readonly string lossySequenceBucket = Environment.MachineName.Substring(Environment.MachineName.Length - 1, 1);

	private static long lossyEventsEmitted = 0L;

	internal static void EmitSequenceNumberMonitoredEvent(long sequenceNumber, AuditPipelineCheckpoint checkpoint)
	{
		if (sequenceNumber > 0)
		{
			SPLogger.LogEvent(new SPSequenceNumberEvent(checkpoint, sequenceNumber, SequenceNumberErrorValue.Success), SPLogLevel.Information, "EmitSequenceNumberMonitoredEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 36);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EmitSPLossySequenceNumberEvents))
			{
				EmitEventLossModelingEvents(checkpoint, sequenceNumber, SequenceNumberErrorValue.Success);
			}
		}
		else
		{
			SPLogger.LogEvent(new SPSequenceNumberEvent(checkpoint, sequenceNumber, (SequenceNumberErrorValue)sequenceNumber), SPLogLevel.Information, "EmitSequenceNumberMonitoredEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 45);
		}
	}

	private static void EmitEventLossModelingEvents(AuditPipelineCheckpoint checkpoint, long sequenceNumber, SequenceNumberErrorValue error)
	{
		ulong num = 1uL;
		ulong num2 = 1uL;
		int minute = DateTime.UtcNow.Minute;
		bool flag = minute < 15;
		bool flag2 = minute >= 30 && minute < 45;
		switch (lossySequenceBucket)
		{
		case "0":
			num = 10000uL;
			num2 = 9999uL;
			break;
		case "1":
			num = 1000uL;
			num2 = 999uL;
			break;
		case "2":
			num = 100uL;
			num2 = 99uL;
			break;
		case "3":
		case "4":
		case "5":
			num = 100uL;
			num2 = 95uL;
			break;
		case "6":
		case "7":
		case "8":
			num = 100uL;
			num2 = 50uL;
			break;
		}
		bool flag3 = (ulong)Interlocked.Increment(ref lossyEventsEmitted) % num < num2;
		if (!flag || flag3)
		{
			SPLogger.LogEvent(new SPLossySequenceNumberEvent(checkpoint, sequenceNumber, error), SPLogLevel.Information, "EmitEventLossModelingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 110);
		}
		if (flag2 && !flag3)
		{
			SPLogger.LogEvent(new SPLossySequenceNumberEvent(checkpoint, sequenceNumber, error), SPLogLevel.Information, "EmitEventLossModelingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 115);
		}
	}
}
