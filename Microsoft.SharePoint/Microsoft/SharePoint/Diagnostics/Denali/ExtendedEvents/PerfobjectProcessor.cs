using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D7 RID: 10711
	internal sealed class PerfobjectProcessor : SqlDenaliExtendedEvent
	{
		// Token: 0x17008069 RID: 32873
		// (get) Token: 0x06019C7C RID: 105596 RVA: 0x0093CB2D File Offset: 0x0093AD2D
		// (set) Token: 0x06019C7D RID: 105597 RVA: 0x0093CB35 File Offset: 0x0093AD35
		public ulong PercentC1Time { get; set; }

		// Token: 0x1700806A RID: 32874
		// (get) Token: 0x06019C7E RID: 105598 RVA: 0x0093CB3E File Offset: 0x0093AD3E
		// (set) Token: 0x06019C7F RID: 105599 RVA: 0x0093CB46 File Offset: 0x0093AD46
		public ulong PercentC2Time { get; set; }

		// Token: 0x1700806B RID: 32875
		// (get) Token: 0x06019C80 RID: 105600 RVA: 0x0093CB4F File Offset: 0x0093AD4F
		// (set) Token: 0x06019C81 RID: 105601 RVA: 0x0093CB57 File Offset: 0x0093AD57
		public ulong PercentC3Time { get; set; }

		// Token: 0x1700806C RID: 32876
		// (get) Token: 0x06019C82 RID: 105602 RVA: 0x0093CB60 File Offset: 0x0093AD60
		// (set) Token: 0x06019C83 RID: 105603 RVA: 0x0093CB68 File Offset: 0x0093AD68
		public ulong PercentDpcTime { get; set; }

		// Token: 0x1700806D RID: 32877
		// (get) Token: 0x06019C84 RID: 105604 RVA: 0x0093CB71 File Offset: 0x0093AD71
		// (set) Token: 0x06019C85 RID: 105605 RVA: 0x0093CB79 File Offset: 0x0093AD79
		public ulong PercentIdleTime { get; set; }

		// Token: 0x1700806E RID: 32878
		// (get) Token: 0x06019C86 RID: 105606 RVA: 0x0093CB82 File Offset: 0x0093AD82
		// (set) Token: 0x06019C87 RID: 105607 RVA: 0x0093CB8A File Offset: 0x0093AD8A
		public ulong PercentInterruptTime { get; set; }

		// Token: 0x1700806F RID: 32879
		// (get) Token: 0x06019C88 RID: 105608 RVA: 0x0093CB93 File Offset: 0x0093AD93
		// (set) Token: 0x06019C89 RID: 105609 RVA: 0x0093CB9B File Offset: 0x0093AD9B
		public ulong PercentMaximumFrequency { get; set; }

		// Token: 0x17008070 RID: 32880
		// (get) Token: 0x06019C8A RID: 105610 RVA: 0x0093CBA4 File Offset: 0x0093ADA4
		// (set) Token: 0x06019C8B RID: 105611 RVA: 0x0093CBAC File Offset: 0x0093ADAC
		public ulong PercentPriorityTime { get; set; }

		// Token: 0x17008071 RID: 32881
		// (get) Token: 0x06019C8C RID: 105612 RVA: 0x0093CBB5 File Offset: 0x0093ADB5
		// (set) Token: 0x06019C8D RID: 105613 RVA: 0x0093CBBD File Offset: 0x0093ADBD
		public ulong PercentPrivilegedTime { get; set; }

		// Token: 0x17008072 RID: 32882
		// (get) Token: 0x06019C8E RID: 105614 RVA: 0x0093CBC6 File Offset: 0x0093ADC6
		// (set) Token: 0x06019C8F RID: 105615 RVA: 0x0093CBCE File Offset: 0x0093ADCE
		public ulong PercentProcessorTime { get; set; }

		// Token: 0x17008073 RID: 32883
		// (get) Token: 0x06019C90 RID: 105616 RVA: 0x0093CBD7 File Offset: 0x0093ADD7
		// (set) Token: 0x06019C91 RID: 105617 RVA: 0x0093CBDF File Offset: 0x0093ADDF
		public ulong PercentUserTime { get; set; }

		// Token: 0x17008074 RID: 32884
		// (get) Token: 0x06019C92 RID: 105618 RVA: 0x0093CBE8 File Offset: 0x0093ADE8
		// (set) Token: 0x06019C93 RID: 105619 RVA: 0x0093CBF0 File Offset: 0x0093ADF0
		public ulong C1TransitionsPerSecond { get; set; }

		// Token: 0x17008075 RID: 32885
		// (get) Token: 0x06019C94 RID: 105620 RVA: 0x0093CBF9 File Offset: 0x0093ADF9
		// (set) Token: 0x06019C95 RID: 105621 RVA: 0x0093CC01 File Offset: 0x0093AE01
		public ulong C2TransitionsPerSecond { get; set; }

		// Token: 0x17008076 RID: 32886
		// (get) Token: 0x06019C96 RID: 105622 RVA: 0x0093CC0A File Offset: 0x0093AE0A
		// (set) Token: 0x06019C97 RID: 105623 RVA: 0x0093CC12 File Offset: 0x0093AE12
		public ulong C3TransitionsPerSecond { get; set; }

		// Token: 0x17008077 RID: 32887
		// (get) Token: 0x06019C98 RID: 105624 RVA: 0x0093CC1B File Offset: 0x0093AE1B
		// (set) Token: 0x06019C99 RID: 105625 RVA: 0x0093CC23 File Offset: 0x0093AE23
		public ulong DpcRate { get; set; }

		// Token: 0x17008078 RID: 32888
		// (get) Token: 0x06019C9A RID: 105626 RVA: 0x0093CC2C File Offset: 0x0093AE2C
		// (set) Token: 0x06019C9B RID: 105627 RVA: 0x0093CC34 File Offset: 0x0093AE34
		public ulong DpcsQueuedPerSecond { get; set; }

		// Token: 0x17008079 RID: 32889
		// (get) Token: 0x06019C9C RID: 105628 RVA: 0x0093CC3D File Offset: 0x0093AE3D
		// (set) Token: 0x06019C9D RID: 105629 RVA: 0x0093CC45 File Offset: 0x0093AE45
		public ulong InterruptsPerSecond { get; set; }

		// Token: 0x1700807A RID: 32890
		// (get) Token: 0x06019C9E RID: 105630 RVA: 0x0093CC4E File Offset: 0x0093AE4E
		// (set) Token: 0x06019C9F RID: 105631 RVA: 0x0093CC56 File Offset: 0x0093AE56
		public ulong ParkingStatus { get; set; }

		// Token: 0x1700807B RID: 32891
		// (get) Token: 0x06019CA0 RID: 105632 RVA: 0x0093CC5F File Offset: 0x0093AE5F
		// (set) Token: 0x06019CA1 RID: 105633 RVA: 0x0093CC67 File Offset: 0x0093AE67
		public ulong ProcessorFrequency { get; set; }

		// Token: 0x1700807C RID: 32892
		// (get) Token: 0x06019CA2 RID: 105634 RVA: 0x0093CC70 File Offset: 0x0093AE70
		// (set) Token: 0x06019CA3 RID: 105635 RVA: 0x0093CC78 File Offset: 0x0093AE78
		public ulong ProcessorStateFlags { get; set; }

		// Token: 0x1700807D RID: 32893
		// (get) Token: 0x06019CA4 RID: 105636 RVA: 0x0093CC81 File Offset: 0x0093AE81
		// (set) Token: 0x06019CA5 RID: 105637 RVA: 0x0093CC89 File Offset: 0x0093AE89
		public string InstanceName { get; set; }

		// Token: 0x1700807E RID: 32894
		// (get) Token: 0x06019CA6 RID: 105638 RVA: 0x0093CC92 File Offset: 0x0093AE92
		public override string EventName
		{
			get
			{
				return "sqlserver.perfobject_processor";
			}
		}

		// Token: 0x06019CA7 RID: 105639 RVA: 0x0093CC9C File Offset: 0x0093AE9C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PercentC1Time = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PercentC2Time = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PercentC3Time = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PercentDpcTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PercentIdleTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PercentInterruptTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PercentMaximumFrequency = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.PercentPriorityTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.PercentPrivilegedTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.PercentProcessorTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.PercentUserTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.C1TransitionsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.C2TransitionsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.C3TransitionsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.DpcRate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.DpcsQueuedPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.InterruptsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.ParkingStatus = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.ProcessorFrequency = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.ProcessorStateFlags = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.InstanceName = value;
				return;
			default:
				return;
			}
		}
	}
}
