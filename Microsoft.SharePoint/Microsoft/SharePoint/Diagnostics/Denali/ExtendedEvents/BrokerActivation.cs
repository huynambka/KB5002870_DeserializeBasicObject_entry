using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002883 RID: 10371
	internal sealed class BrokerActivation : SqlDenaliExtendedEvent
	{
		// Token: 0x170077C8 RID: 30664
		// (get) Token: 0x060189E6 RID: 100838 RVA: 0x00928CF3 File Offset: 0x00926EF3
		// (set) Token: 0x060189E7 RID: 100839 RVA: 0x00928CFB File Offset: 0x00926EFB
		public SqlserverBrokerActivationState ActivationState { get; set; }

		// Token: 0x170077C9 RID: 30665
		// (get) Token: 0x060189E8 RID: 100840 RVA: 0x00928D04 File Offset: 0x00926F04
		// (set) Token: 0x060189E9 RID: 100841 RVA: 0x00928D0C File Offset: 0x00926F0C
		public int ActiveTaskCount { get; set; }

		// Token: 0x170077CA RID: 30666
		// (get) Token: 0x060189EA RID: 100842 RVA: 0x00928D15 File Offset: 0x00926F15
		// (set) Token: 0x060189EB RID: 100843 RVA: 0x00928D1D File Offset: 0x00926F1D
		public ulong CpuTime { get; set; }

		// Token: 0x170077CB RID: 30667
		// (get) Token: 0x060189EC RID: 100844 RVA: 0x00928D26 File Offset: 0x00926F26
		// (set) Token: 0x060189ED RID: 100845 RVA: 0x00928D2E File Offset: 0x00926F2E
		public ulong Duration { get; set; }

		// Token: 0x170077CC RID: 30668
		// (get) Token: 0x060189EE RID: 100846 RVA: 0x00928D37 File Offset: 0x00926F37
		// (set) Token: 0x060189EF RID: 100847 RVA: 0x00928D3F File Offset: 0x00926F3F
		public int QueueId { get; set; }

		// Token: 0x170077CD RID: 30669
		// (get) Token: 0x060189F0 RID: 100848 RVA: 0x00928D48 File Offset: 0x00926F48
		// (set) Token: 0x060189F1 RID: 100849 RVA: 0x00928D50 File Offset: 0x00926F50
		public ulong PhysicalReads { get; set; }

		// Token: 0x170077CE RID: 30670
		// (get) Token: 0x060189F2 RID: 100850 RVA: 0x00928D59 File Offset: 0x00926F59
		// (set) Token: 0x060189F3 RID: 100851 RVA: 0x00928D61 File Offset: 0x00926F61
		public ulong LogicalReads { get; set; }

		// Token: 0x170077CF RID: 30671
		// (get) Token: 0x060189F4 RID: 100852 RVA: 0x00928D6A File Offset: 0x00926F6A
		// (set) Token: 0x060189F5 RID: 100853 RVA: 0x00928D72 File Offset: 0x00926F72
		public ulong Writes { get; set; }

		// Token: 0x170077D0 RID: 30672
		// (get) Token: 0x060189F6 RID: 100854 RVA: 0x00928D7B File Offset: 0x00926F7B
		// (set) Token: 0x060189F7 RID: 100855 RVA: 0x00928D83 File Offset: 0x00926F83
		public string ActivationMessage { get; set; }

		// Token: 0x170077D1 RID: 30673
		// (get) Token: 0x060189F8 RID: 100856 RVA: 0x00928D8C File Offset: 0x00926F8C
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation";
			}
		}

		// Token: 0x060189F9 RID: 100857 RVA: 0x00928D94 File Offset: 0x00926F94
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ActivationState = (SqlserverBrokerActivationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ActiveTaskCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.QueueId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ActivationMessage = value;
				return;
			default:
				return;
			}
		}
	}
}
