using System;
using System.Threading;
using Cil;
using Cil.Events.Internal;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021B6 RID: 8630
	internal static class SequenceMetricEmitter
	{
		// Token: 0x0601534B RID: 86859 RVA: 0x00828B80 File Offset: 0x00826D80
		internal static void EmitSequenceNumberMonitoredEvent(long sequenceNumber, AuditPipelineCheckpoint checkpoint)
		{
			if (sequenceNumber > 0L)
			{
				SPLogger.LogEvent(new SequenceMetricEmitter.SPSequenceNumberEvent(checkpoint, sequenceNumber, SequenceNumberErrorValue.Success), SPLogLevel.Information, "EmitSequenceNumberMonitoredEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 36);
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EmitSPLossySequenceNumberEvents))
				{
					SequenceMetricEmitter.EmitEventLossModelingEvents(checkpoint, sequenceNumber, SequenceNumberErrorValue.Success);
					return;
				}
			}
			else
			{
				SPLogger.LogEvent(new SequenceMetricEmitter.SPSequenceNumberEvent(checkpoint, sequenceNumber, (SequenceNumberErrorValue)sequenceNumber), SPLogLevel.Information, "EmitSequenceNumberMonitoredEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 45);
			}
		}

		// Token: 0x0601534C RID: 86860 RVA: 0x00828BDC File Offset: 0x00826DDC
		private static void EmitEventLossModelingEvents(AuditPipelineCheckpoint checkpoint, long sequenceNumber, SequenceNumberErrorValue error)
		{
			ulong num = 1UL;
			ulong num2 = 1UL;
			int minute = DateTime.UtcNow.Minute;
			bool flag = minute < 15;
			bool flag2 = minute >= 30 && minute < 45;
			string text;
			switch (text = SequenceMetricEmitter.lossySequenceBucket)
			{
			case "0":
				num = 10000UL;
				num2 = 9999UL;
				break;
			case "1":
				num = 1000UL;
				num2 = 999UL;
				break;
			case "2":
				num = 100UL;
				num2 = 99UL;
				break;
			case "3":
			case "4":
			case "5":
				num = 100UL;
				num2 = 95UL;
				break;
			case "6":
			case "7":
			case "8":
				num = 100UL;
				num2 = 50UL;
				break;
			}
			bool flag3 = Interlocked.Increment(ref SequenceMetricEmitter.lossyEventsEmitted) % (long)num < (long)num2;
			if (!flag || flag3)
			{
				SPLogger.LogEvent(new SequenceMetricEmitter.SPLossySequenceNumberEvent(checkpoint, sequenceNumber, error), SPLogLevel.Information, "EmitEventLossModelingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 110);
			}
			if (flag2 && !flag3)
			{
				SPLogger.LogEvent(new SequenceMetricEmitter.SPLossySequenceNumberEvent(checkpoint, sequenceNumber, error), SPLogLevel.Information, "EmitEventLossModelingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SequenceNumbers\\SequenceMetricEmitter.cs", 115);
			}
		}

		// Token: 0x0400DC46 RID: 56390
		private static readonly string lossySequenceBucket = Environment.MachineName.Substring(Environment.MachineName.Length - 1, 1);

		// Token: 0x0400DC47 RID: 56391
		private static long lossyEventsEmitted = 0L;

		// Token: 0x020021B7 RID: 8631
		private class SPSequenceNumberEvent : IMetricEvent
		{
			// Token: 0x0601534E RID: 86862 RVA: 0x00828DAB File Offset: 0x00826FAB
			public SPSequenceNumberEvent(AuditPipelineCheckpoint checkpoint, long sequenceNumber, SequenceNumberErrorValue error)
			{
				this.Checkpoint = checkpoint;
				this.ProcessAuditingIdentity = SPSecurity.ProcessSequenceNumberPoolIdentifier;
				this.SequenceNumber = sequenceNumber;
				this.Error = error;
			}

			// Token: 0x170064EA RID: 25834
			// (get) Token: 0x0601534F RID: 86863 RVA: 0x00828DD3 File Offset: 0x00826FD3
			// (set) Token: 0x06015350 RID: 86864 RVA: 0x00828DDB File Offset: 0x00826FDB
			[LoggingField(FieldType = FieldType.Dimension)]
			public AuditPipelineCheckpoint Checkpoint { get; set; }

			// Token: 0x170064EB RID: 25835
			// (get) Token: 0x06015351 RID: 86865 RVA: 0x00828DE4 File Offset: 0x00826FE4
			// (set) Token: 0x06015352 RID: 86866 RVA: 0x00828DEC File Offset: 0x00826FEC
			[LoggingField(FieldType = FieldType.Dimension)]
			public SequenceNumberErrorValue Error { get; set; }

			// Token: 0x170064EC RID: 25836
			// (get) Token: 0x06015353 RID: 86867 RVA: 0x00828DF5 File Offset: 0x00826FF5
			// (set) Token: 0x06015354 RID: 86868 RVA: 0x00828DFD File Offset: 0x00826FFD
			[LoggingField(FieldType = FieldType.Dimension)]
			public string ProcessAuditingIdentity { get; set; }

			// Token: 0x170064ED RID: 25837
			// (get) Token: 0x06015355 RID: 86869 RVA: 0x00828E06 File Offset: 0x00827006
			// (set) Token: 0x06015356 RID: 86870 RVA: 0x00828E0E File Offset: 0x0082700E
			[LoggingField(FieldType = FieldType.Metric)]
			public long SequenceNumber { get; set; }
		}

		// Token: 0x020021B8 RID: 8632
		private class SPLossySequenceNumberEvent : SequenceMetricEmitter.SPSequenceNumberEvent
		{
			// Token: 0x06015357 RID: 86871 RVA: 0x00828E17 File Offset: 0x00827017
			public SPLossySequenceNumberEvent(AuditPipelineCheckpoint checkpoint, long sequenceNumber, SequenceNumberErrorValue error)
				: base(checkpoint, sequenceNumber, error)
			{
			}
		}
	}
}
