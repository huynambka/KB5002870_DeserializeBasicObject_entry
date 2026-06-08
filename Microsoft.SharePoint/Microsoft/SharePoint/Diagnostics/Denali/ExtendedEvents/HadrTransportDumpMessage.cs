using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002966 RID: 10598
	internal sealed class HadrTransportDumpMessage : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CEF RID: 31983
		// (get) Token: 0x06019517 RID: 103703 RVA: 0x00934958 File Offset: 0x00932B58
		// (set) Token: 0x06019518 RID: 103704 RVA: 0x00934960 File Offset: 0x00932B60
		public SqlserverHadrLogMessageType Operation { get; set; }

		// Token: 0x17007CF0 RID: 31984
		// (get) Token: 0x06019519 RID: 103705 RVA: 0x00934969 File Offset: 0x00932B69
		// (set) Token: 0x0601951A RID: 103706 RVA: 0x00934971 File Offset: 0x00932B71
		public SqlserverHadrLogMessageReason OperationReason { get; set; }

		// Token: 0x17007CF1 RID: 31985
		// (get) Token: 0x0601951B RID: 103707 RVA: 0x0093497A File Offset: 0x00932B7A
		// (set) Token: 0x0601951C RID: 103708 RVA: 0x00934982 File Offset: 0x00932B82
		public ulong SequenceNumber { get; set; }

		// Token: 0x17007CF2 RID: 31986
		// (get) Token: 0x0601951D RID: 103709 RVA: 0x0093498B File Offset: 0x00932B8B
		// (set) Token: 0x0601951E RID: 103710 RVA: 0x00934993 File Offset: 0x00932B93
		public ulong AcknowledgmentNumber { get; set; }

		// Token: 0x17007CF3 RID: 31987
		// (get) Token: 0x0601951F RID: 103711 RVA: 0x0093499C File Offset: 0x00932B9C
		// (set) Token: 0x06019520 RID: 103712 RVA: 0x009349A4 File Offset: 0x00932BA4
		public SqlserverHadrMessageType MessageType { get; set; }

		// Token: 0x17007CF4 RID: 31988
		// (get) Token: 0x06019521 RID: 103713 RVA: 0x009349AD File Offset: 0x00932BAD
		// (set) Token: 0x06019522 RID: 103714 RVA: 0x009349B5 File Offset: 0x00932BB5
		public Guid MessageLogId { get; set; }

		// Token: 0x17007CF5 RID: 31989
		// (get) Token: 0x06019523 RID: 103715 RVA: 0x009349BE File Offset: 0x00932BBE
		// (set) Token: 0x06019524 RID: 103716 RVA: 0x009349C6 File Offset: 0x00932BC6
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007CF6 RID: 31990
		// (get) Token: 0x06019525 RID: 103717 RVA: 0x009349CF File Offset: 0x00932BCF
		// (set) Token: 0x06019526 RID: 103718 RVA: 0x009349D7 File Offset: 0x00932BD7
		public Guid LocalAvailabilityReplicaId { get; set; }

		// Token: 0x17007CF7 RID: 31991
		// (get) Token: 0x06019527 RID: 103719 RVA: 0x009349E0 File Offset: 0x00932BE0
		// (set) Token: 0x06019528 RID: 103720 RVA: 0x009349E8 File Offset: 0x00932BE8
		public Guid TargetAvailabilityReplicaId { get; set; }

		// Token: 0x17007CF8 RID: 31992
		// (get) Token: 0x06019529 RID: 103721 RVA: 0x009349F1 File Offset: 0x00932BF1
		// (set) Token: 0x0601952A RID: 103722 RVA: 0x009349F9 File Offset: 0x00932BF9
		public Guid ConnectionSessionId { get; set; }

		// Token: 0x17007CF9 RID: 31993
		// (get) Token: 0x0601952B RID: 103723 RVA: 0x00934A02 File Offset: 0x00932C02
		// (set) Token: 0x0601952C RID: 103724 RVA: 0x00934A0A File Offset: 0x00932C0A
		public Guid DatabaseReplicaId { get; set; }

		// Token: 0x17007CFA RID: 31994
		// (get) Token: 0x0601952D RID: 103725 RVA: 0x00934A13 File Offset: 0x00932C13
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_transport_dump_message";
			}
		}

		// Token: 0x0601952E RID: 103726 RVA: 0x00934A1C File Offset: 0x00932C1C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (SqlserverHadrLogMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.OperationReason = (SqlserverHadrLogMessageReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AcknowledgmentNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.MessageLogId = Guid.Parse(value);
				return;
			case 6:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 7:
				this.LocalAvailabilityReplicaId = Guid.Parse(value);
				return;
			case 8:
				this.TargetAvailabilityReplicaId = Guid.Parse(value);
				return;
			case 9:
				this.ConnectionSessionId = Guid.Parse(value);
				return;
			case 10:
				this.DatabaseReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
