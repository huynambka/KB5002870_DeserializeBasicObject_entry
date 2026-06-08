using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D8 RID: 10712
	internal sealed class PerfobjectSystem : SqlDenaliExtendedEvent
	{
		// Token: 0x1700807F RID: 32895
		// (get) Token: 0x06019CA9 RID: 105641 RVA: 0x0093CE7D File Offset: 0x0093B07D
		// (set) Token: 0x06019CAA RID: 105642 RVA: 0x0093CE85 File Offset: 0x0093B085
		public ulong PercentRegistryQuotaInUse { get; set; }

		// Token: 0x17008080 RID: 32896
		// (get) Token: 0x06019CAB RID: 105643 RVA: 0x0093CE8E File Offset: 0x0093B08E
		// (set) Token: 0x06019CAC RID: 105644 RVA: 0x0093CE96 File Offset: 0x0093B096
		public ulong AlignmentFixupsPerSecond { get; set; }

		// Token: 0x17008081 RID: 32897
		// (get) Token: 0x06019CAD RID: 105645 RVA: 0x0093CE9F File Offset: 0x0093B09F
		// (set) Token: 0x06019CAE RID: 105646 RVA: 0x0093CEA7 File Offset: 0x0093B0A7
		public ulong ContextSwitchesPerSecond { get; set; }

		// Token: 0x17008082 RID: 32898
		// (get) Token: 0x06019CAF RID: 105647 RVA: 0x0093CEB0 File Offset: 0x0093B0B0
		// (set) Token: 0x06019CB0 RID: 105648 RVA: 0x0093CEB8 File Offset: 0x0093B0B8
		public ulong ExceptionDispatchesPerSecond { get; set; }

		// Token: 0x17008083 RID: 32899
		// (get) Token: 0x06019CB1 RID: 105649 RVA: 0x0093CEC1 File Offset: 0x0093B0C1
		// (set) Token: 0x06019CB2 RID: 105650 RVA: 0x0093CEC9 File Offset: 0x0093B0C9
		public ulong FileControlBytesPerSecond { get; set; }

		// Token: 0x17008084 RID: 32900
		// (get) Token: 0x06019CB3 RID: 105651 RVA: 0x0093CED2 File Offset: 0x0093B0D2
		// (set) Token: 0x06019CB4 RID: 105652 RVA: 0x0093CEDA File Offset: 0x0093B0DA
		public ulong FileControlOperationsPerSecond { get; set; }

		// Token: 0x17008085 RID: 32901
		// (get) Token: 0x06019CB5 RID: 105653 RVA: 0x0093CEE3 File Offset: 0x0093B0E3
		// (set) Token: 0x06019CB6 RID: 105654 RVA: 0x0093CEEB File Offset: 0x0093B0EB
		public ulong FileDataOperationsPerSecond { get; set; }

		// Token: 0x17008086 RID: 32902
		// (get) Token: 0x06019CB7 RID: 105655 RVA: 0x0093CEF4 File Offset: 0x0093B0F4
		// (set) Token: 0x06019CB8 RID: 105656 RVA: 0x0093CEFC File Offset: 0x0093B0FC
		public ulong FileReadBytesPerSecond { get; set; }

		// Token: 0x17008087 RID: 32903
		// (get) Token: 0x06019CB9 RID: 105657 RVA: 0x0093CF05 File Offset: 0x0093B105
		// (set) Token: 0x06019CBA RID: 105658 RVA: 0x0093CF0D File Offset: 0x0093B10D
		public ulong FileReadOperationsPerSecond { get; set; }

		// Token: 0x17008088 RID: 32904
		// (get) Token: 0x06019CBB RID: 105659 RVA: 0x0093CF16 File Offset: 0x0093B116
		// (set) Token: 0x06019CBC RID: 105660 RVA: 0x0093CF1E File Offset: 0x0093B11E
		public ulong FileWriteBytesPerSecond { get; set; }

		// Token: 0x17008089 RID: 32905
		// (get) Token: 0x06019CBD RID: 105661 RVA: 0x0093CF27 File Offset: 0x0093B127
		// (set) Token: 0x06019CBE RID: 105662 RVA: 0x0093CF2F File Offset: 0x0093B12F
		public ulong FileWriteOperationsPerSecond { get; set; }

		// Token: 0x1700808A RID: 32906
		// (get) Token: 0x06019CBF RID: 105663 RVA: 0x0093CF38 File Offset: 0x0093B138
		// (set) Token: 0x06019CC0 RID: 105664 RVA: 0x0093CF40 File Offset: 0x0093B140
		public ulong FloatingEmulationsPerSecond { get; set; }

		// Token: 0x1700808B RID: 32907
		// (get) Token: 0x06019CC1 RID: 105665 RVA: 0x0093CF49 File Offset: 0x0093B149
		// (set) Token: 0x06019CC2 RID: 105666 RVA: 0x0093CF51 File Offset: 0x0093B151
		public ulong Processes { get; set; }

		// Token: 0x1700808C RID: 32908
		// (get) Token: 0x06019CC3 RID: 105667 RVA: 0x0093CF5A File Offset: 0x0093B15A
		// (set) Token: 0x06019CC4 RID: 105668 RVA: 0x0093CF62 File Offset: 0x0093B162
		public ulong ProcessorQueueLength { get; set; }

		// Token: 0x1700808D RID: 32909
		// (get) Token: 0x06019CC5 RID: 105669 RVA: 0x0093CF6B File Offset: 0x0093B16B
		// (set) Token: 0x06019CC6 RID: 105670 RVA: 0x0093CF73 File Offset: 0x0093B173
		public ulong SystemCallsPerSecond { get; set; }

		// Token: 0x1700808E RID: 32910
		// (get) Token: 0x06019CC7 RID: 105671 RVA: 0x0093CF7C File Offset: 0x0093B17C
		// (set) Token: 0x06019CC8 RID: 105672 RVA: 0x0093CF84 File Offset: 0x0093B184
		public ulong SystemUpTime { get; set; }

		// Token: 0x1700808F RID: 32911
		// (get) Token: 0x06019CC9 RID: 105673 RVA: 0x0093CF8D File Offset: 0x0093B18D
		// (set) Token: 0x06019CCA RID: 105674 RVA: 0x0093CF95 File Offset: 0x0093B195
		public ulong Threads { get; set; }

		// Token: 0x17008090 RID: 32912
		// (get) Token: 0x06019CCB RID: 105675 RVA: 0x0093CF9E File Offset: 0x0093B19E
		public override string EventName
		{
			get
			{
				return "sqlserver.perfobject_system";
			}
		}

		// Token: 0x06019CCC RID: 105676 RVA: 0x0093CFA8 File Offset: 0x0093B1A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PercentRegistryQuotaInUse = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AlignmentFixupsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ContextSwitchesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ExceptionDispatchesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FileControlBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileControlOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.FileDataOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.FileReadBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.FileReadOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.FileWriteBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.FileWriteOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.FloatingEmulationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.Processes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.ProcessorQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.SystemCallsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.SystemUpTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.Threads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
