using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D5 RID: 10709
	internal sealed class PerfobjectLogicaldisk : SqlDenaliExtendedEvent
	{
		// Token: 0x17008046 RID: 32838
		// (get) Token: 0x06019C34 RID: 105524 RVA: 0x0093C5EF File Offset: 0x0093A7EF
		// (set) Token: 0x06019C35 RID: 105525 RVA: 0x0093C5F7 File Offset: 0x0093A7F7
		public ulong PercentDiskReadTime { get; set; }

		// Token: 0x17008047 RID: 32839
		// (get) Token: 0x06019C36 RID: 105526 RVA: 0x0093C600 File Offset: 0x0093A800
		// (set) Token: 0x06019C37 RID: 105527 RVA: 0x0093C608 File Offset: 0x0093A808
		public ulong PercentDiskTime { get; set; }

		// Token: 0x17008048 RID: 32840
		// (get) Token: 0x06019C38 RID: 105528 RVA: 0x0093C611 File Offset: 0x0093A811
		// (set) Token: 0x06019C39 RID: 105529 RVA: 0x0093C619 File Offset: 0x0093A819
		public ulong PercentDiskWriteTime { get; set; }

		// Token: 0x17008049 RID: 32841
		// (get) Token: 0x06019C3A RID: 105530 RVA: 0x0093C622 File Offset: 0x0093A822
		// (set) Token: 0x06019C3B RID: 105531 RVA: 0x0093C62A File Offset: 0x0093A82A
		public ulong PercentFreeSpace { get; set; }

		// Token: 0x1700804A RID: 32842
		// (get) Token: 0x06019C3C RID: 105532 RVA: 0x0093C633 File Offset: 0x0093A833
		// (set) Token: 0x06019C3D RID: 105533 RVA: 0x0093C63B File Offset: 0x0093A83B
		public ulong PercentIdleTime { get; set; }

		// Token: 0x1700804B RID: 32843
		// (get) Token: 0x06019C3E RID: 105534 RVA: 0x0093C644 File Offset: 0x0093A844
		// (set) Token: 0x06019C3F RID: 105535 RVA: 0x0093C64C File Offset: 0x0093A84C
		public ulong AverageDiskBytesPerRead { get; set; }

		// Token: 0x1700804C RID: 32844
		// (get) Token: 0x06019C40 RID: 105536 RVA: 0x0093C655 File Offset: 0x0093A855
		// (set) Token: 0x06019C41 RID: 105537 RVA: 0x0093C65D File Offset: 0x0093A85D
		public ulong AverageDiskBytesPerTransfer { get; set; }

		// Token: 0x1700804D RID: 32845
		// (get) Token: 0x06019C42 RID: 105538 RVA: 0x0093C666 File Offset: 0x0093A866
		// (set) Token: 0x06019C43 RID: 105539 RVA: 0x0093C66E File Offset: 0x0093A86E
		public ulong AverageDiskBytesPerWrite { get; set; }

		// Token: 0x1700804E RID: 32846
		// (get) Token: 0x06019C44 RID: 105540 RVA: 0x0093C677 File Offset: 0x0093A877
		// (set) Token: 0x06019C45 RID: 105541 RVA: 0x0093C67F File Offset: 0x0093A87F
		public ulong AverageDiskQueueLength { get; set; }

		// Token: 0x1700804F RID: 32847
		// (get) Token: 0x06019C46 RID: 105542 RVA: 0x0093C688 File Offset: 0x0093A888
		// (set) Token: 0x06019C47 RID: 105543 RVA: 0x0093C690 File Offset: 0x0093A890
		public ulong AverageDiskReadQueueLength { get; set; }

		// Token: 0x17008050 RID: 32848
		// (get) Token: 0x06019C48 RID: 105544 RVA: 0x0093C699 File Offset: 0x0093A899
		// (set) Token: 0x06019C49 RID: 105545 RVA: 0x0093C6A1 File Offset: 0x0093A8A1
		public ulong AverageDiskSecondsPerRead { get; set; }

		// Token: 0x17008051 RID: 32849
		// (get) Token: 0x06019C4A RID: 105546 RVA: 0x0093C6AA File Offset: 0x0093A8AA
		// (set) Token: 0x06019C4B RID: 105547 RVA: 0x0093C6B2 File Offset: 0x0093A8B2
		public ulong AverageDiskSecondsPerTransfer { get; set; }

		// Token: 0x17008052 RID: 32850
		// (get) Token: 0x06019C4C RID: 105548 RVA: 0x0093C6BB File Offset: 0x0093A8BB
		// (set) Token: 0x06019C4D RID: 105549 RVA: 0x0093C6C3 File Offset: 0x0093A8C3
		public ulong AverageDiskSecondsPerWrite { get; set; }

		// Token: 0x17008053 RID: 32851
		// (get) Token: 0x06019C4E RID: 105550 RVA: 0x0093C6CC File Offset: 0x0093A8CC
		// (set) Token: 0x06019C4F RID: 105551 RVA: 0x0093C6D4 File Offset: 0x0093A8D4
		public ulong AverageDiskWriteQueueLength { get; set; }

		// Token: 0x17008054 RID: 32852
		// (get) Token: 0x06019C50 RID: 105552 RVA: 0x0093C6DD File Offset: 0x0093A8DD
		// (set) Token: 0x06019C51 RID: 105553 RVA: 0x0093C6E5 File Offset: 0x0093A8E5
		public ulong CurrentDiskQueueLength { get; set; }

		// Token: 0x17008055 RID: 32853
		// (get) Token: 0x06019C52 RID: 105554 RVA: 0x0093C6EE File Offset: 0x0093A8EE
		// (set) Token: 0x06019C53 RID: 105555 RVA: 0x0093C6F6 File Offset: 0x0093A8F6
		public ulong DiskBytesPerSecond { get; set; }

		// Token: 0x17008056 RID: 32854
		// (get) Token: 0x06019C54 RID: 105556 RVA: 0x0093C6FF File Offset: 0x0093A8FF
		// (set) Token: 0x06019C55 RID: 105557 RVA: 0x0093C707 File Offset: 0x0093A907
		public ulong DiskReadBytesPerSecond { get; set; }

		// Token: 0x17008057 RID: 32855
		// (get) Token: 0x06019C56 RID: 105558 RVA: 0x0093C710 File Offset: 0x0093A910
		// (set) Token: 0x06019C57 RID: 105559 RVA: 0x0093C718 File Offset: 0x0093A918
		public ulong DiskReadsPerSecond { get; set; }

		// Token: 0x17008058 RID: 32856
		// (get) Token: 0x06019C58 RID: 105560 RVA: 0x0093C721 File Offset: 0x0093A921
		// (set) Token: 0x06019C59 RID: 105561 RVA: 0x0093C729 File Offset: 0x0093A929
		public ulong DiskTransfersPerSecond { get; set; }

		// Token: 0x17008059 RID: 32857
		// (get) Token: 0x06019C5A RID: 105562 RVA: 0x0093C732 File Offset: 0x0093A932
		// (set) Token: 0x06019C5B RID: 105563 RVA: 0x0093C73A File Offset: 0x0093A93A
		public ulong DiskWriteBytesPerSecond { get; set; }

		// Token: 0x1700805A RID: 32858
		// (get) Token: 0x06019C5C RID: 105564 RVA: 0x0093C743 File Offset: 0x0093A943
		// (set) Token: 0x06019C5D RID: 105565 RVA: 0x0093C74B File Offset: 0x0093A94B
		public ulong DiskWritesPerSecond { get; set; }

		// Token: 0x1700805B RID: 32859
		// (get) Token: 0x06019C5E RID: 105566 RVA: 0x0093C754 File Offset: 0x0093A954
		// (set) Token: 0x06019C5F RID: 105567 RVA: 0x0093C75C File Offset: 0x0093A95C
		public ulong FreeMegabytes { get; set; }

		// Token: 0x1700805C RID: 32860
		// (get) Token: 0x06019C60 RID: 105568 RVA: 0x0093C765 File Offset: 0x0093A965
		// (set) Token: 0x06019C61 RID: 105569 RVA: 0x0093C76D File Offset: 0x0093A96D
		public ulong SplitIoPerSecond { get; set; }

		// Token: 0x1700805D RID: 32861
		// (get) Token: 0x06019C62 RID: 105570 RVA: 0x0093C776 File Offset: 0x0093A976
		// (set) Token: 0x06019C63 RID: 105571 RVA: 0x0093C77E File Offset: 0x0093A97E
		public string InstanceName { get; set; }

		// Token: 0x1700805E RID: 32862
		// (get) Token: 0x06019C64 RID: 105572 RVA: 0x0093C787 File Offset: 0x0093A987
		public override string EventName
		{
			get
			{
				return "sqlserver.perfobject_logicaldisk";
			}
		}

		// Token: 0x06019C65 RID: 105573 RVA: 0x0093C790 File Offset: 0x0093A990
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PercentDiskReadTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PercentDiskTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PercentDiskWriteTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PercentFreeSpace = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PercentIdleTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.AverageDiskBytesPerRead = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AverageDiskBytesPerTransfer = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.AverageDiskBytesPerWrite = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AverageDiskQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.AverageDiskReadQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.AverageDiskSecondsPerRead = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.AverageDiskSecondsPerTransfer = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.AverageDiskSecondsPerWrite = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.AverageDiskWriteQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.CurrentDiskQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.DiskBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.DiskReadBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.DiskReadsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.DiskTransfersPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.DiskWriteBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.DiskWritesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.FreeMegabytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 22:
				this.SplitIoPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 23:
				this.InstanceName = value;
				return;
			default:
				return;
			}
		}
	}
}
