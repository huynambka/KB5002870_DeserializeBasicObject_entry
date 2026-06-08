using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200298B RID: 10635
	internal sealed class LatchSuspendWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x17007E07 RID: 32263
		// (get) Token: 0x0601976C RID: 104300 RVA: 0x00937293 File Offset: 0x00935493
		// (set) Token: 0x0601976D RID: 104301 RVA: 0x0093729B File Offset: 0x0093549B
		public string Address { get; set; }

		// Token: 0x17007E08 RID: 32264
		// (get) Token: 0x0601976E RID: 104302 RVA: 0x009372A4 File Offset: 0x009354A4
		// (set) Token: 0x0601976F RID: 104303 RVA: 0x009372AC File Offset: 0x009354AC
		public SqlserverLatchMode Mode { get; set; }

		// Token: 0x17007E09 RID: 32265
		// (get) Token: 0x06019770 RID: 104304 RVA: 0x009372B5 File Offset: 0x009354B5
		// (set) Token: 0x06019771 RID: 104305 RVA: 0x009372BD File Offset: 0x009354BD
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x17007E0A RID: 32266
		// (get) Token: 0x06019772 RID: 104306 RVA: 0x009372C6 File Offset: 0x009354C6
		// (set) Token: 0x06019773 RID: 104307 RVA: 0x009372CE File Offset: 0x009354CE
		public uint KeepCount { get; set; }

		// Token: 0x17007E0B RID: 32267
		// (get) Token: 0x06019774 RID: 104308 RVA: 0x009372D7 File Offset: 0x009354D7
		// (set) Token: 0x06019775 RID: 104309 RVA: 0x009372DF File Offset: 0x009354DF
		public uint SharedCount { get; set; }

		// Token: 0x17007E0C RID: 32268
		// (get) Token: 0x06019776 RID: 104310 RVA: 0x009372E8 File Offset: 0x009354E8
		// (set) Token: 0x06019777 RID: 104311 RVA: 0x009372F0 File Offset: 0x009354F0
		public uint UpdateCount { get; set; }

		// Token: 0x17007E0D RID: 32269
		// (get) Token: 0x06019778 RID: 104312 RVA: 0x009372F9 File Offset: 0x009354F9
		// (set) Token: 0x06019779 RID: 104313 RVA: 0x00937301 File Offset: 0x00935501
		public uint ExclusiveCount { get; set; }

		// Token: 0x17007E0E RID: 32270
		// (get) Token: 0x0601977A RID: 104314 RVA: 0x0093730A File Offset: 0x0093550A
		// (set) Token: 0x0601977B RID: 104315 RVA: 0x00937312 File Offset: 0x00935512
		public uint DestroyCount { get; set; }

		// Token: 0x17007E0F RID: 32271
		// (get) Token: 0x0601977C RID: 104316 RVA: 0x0093731B File Offset: 0x0093551B
		// (set) Token: 0x0601977D RID: 104317 RVA: 0x00937323 File Offset: 0x00935523
		public bool HasWaiters { get; set; }

		// Token: 0x17007E10 RID: 32272
		// (get) Token: 0x0601977E RID: 104318 RVA: 0x0093732C File Offset: 0x0093552C
		// (set) Token: 0x0601977F RID: 104319 RVA: 0x00937334 File Offset: 0x00935534
		public bool IsSuperlatch { get; set; }

		// Token: 0x17007E11 RID: 32273
		// (get) Token: 0x06019780 RID: 104320 RVA: 0x0093733D File Offset: 0x0093553D
		// (set) Token: 0x06019781 RID: 104321 RVA: 0x00937345 File Offset: 0x00935545
		public bool IsPoisoned { get; set; }

		// Token: 0x17007E12 RID: 32274
		// (get) Token: 0x06019782 RID: 104322 RVA: 0x0093734E File Offset: 0x0093554E
		// (set) Token: 0x06019783 RID: 104323 RVA: 0x00937356 File Offset: 0x00935556
		public ulong Duration { get; set; }

		// Token: 0x17007E13 RID: 32275
		// (get) Token: 0x06019784 RID: 104324 RVA: 0x0093735F File Offset: 0x0093555F
		// (set) Token: 0x06019785 RID: 104325 RVA: 0x00937367 File Offset: 0x00935567
		public uint DatabaseId { get; set; }

		// Token: 0x17007E14 RID: 32276
		// (get) Token: 0x06019786 RID: 104326 RVA: 0x00937370 File Offset: 0x00935570
		// (set) Token: 0x06019787 RID: 104327 RVA: 0x00937378 File Offset: 0x00935578
		public ushort FileId { get; set; }

		// Token: 0x17007E15 RID: 32277
		// (get) Token: 0x06019788 RID: 104328 RVA: 0x00937381 File Offset: 0x00935581
		// (set) Token: 0x06019789 RID: 104329 RVA: 0x00937389 File Offset: 0x00935589
		public uint PageId { get; set; }

		// Token: 0x17007E16 RID: 32278
		// (get) Token: 0x0601978A RID: 104330 RVA: 0x00937392 File Offset: 0x00935592
		// (set) Token: 0x0601978B RID: 104331 RVA: 0x0093739A File Offset: 0x0093559A
		public string TaskOwner { get; set; }

		// Token: 0x17007E17 RID: 32279
		// (get) Token: 0x0601978C RID: 104332 RVA: 0x009373A3 File Offset: 0x009355A3
		// (set) Token: 0x0601978D RID: 104333 RVA: 0x009373AB File Offset: 0x009355AB
		public bool ContinueWait { get; set; }

		// Token: 0x17007E18 RID: 32280
		// (get) Token: 0x0601978E RID: 104334 RVA: 0x009373B4 File Offset: 0x009355B4
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_suspend_warning";
			}
		}

		// Token: 0x0601978F RID: 104335 RVA: 0x009373BC File Offset: 0x009355BC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.Mode = (SqlserverLatchMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.TaskOwner = value;
				return;
			case 16:
				this.ContinueWait = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
