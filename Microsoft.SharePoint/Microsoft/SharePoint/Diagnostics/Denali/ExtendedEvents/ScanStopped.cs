using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A41 RID: 10817
	internal sealed class ScanStopped : SqlDenaliExtendedEvent
	{
		// Token: 0x17008270 RID: 33392
		// (get) Token: 0x0601A0F4 RID: 106740 RVA: 0x009415E1 File Offset: 0x0093F7E1
		// (set) Token: 0x0601A0F5 RID: 106741 RVA: 0x009415E9 File Offset: 0x0093F7E9
		public uint DatabaseId { get; set; }

		// Token: 0x17008271 RID: 33393
		// (get) Token: 0x0601A0F6 RID: 106742 RVA: 0x009415F2 File Offset: 0x0093F7F2
		// (set) Token: 0x0601A0F7 RID: 106743 RVA: 0x009415FA File Offset: 0x0093F7FA
		public int ObjectId { get; set; }

		// Token: 0x17008272 RID: 33394
		// (get) Token: 0x0601A0F8 RID: 106744 RVA: 0x00941603 File Offset: 0x0093F803
		// (set) Token: 0x0601A0F9 RID: 106745 RVA: 0x0094160B File Offset: 0x0093F80B
		public uint IndexId { get; set; }

		// Token: 0x17008273 RID: 33395
		// (get) Token: 0x0601A0FA RID: 106746 RVA: 0x00941614 File Offset: 0x0093F814
		// (set) Token: 0x0601A0FB RID: 106747 RVA: 0x0094161C File Offset: 0x0093F81C
		public ulong HobtId { get; set; }

		// Token: 0x17008274 RID: 33396
		// (get) Token: 0x0601A0FC RID: 106748 RVA: 0x00941625 File Offset: 0x0093F825
		// (set) Token: 0x0601A0FD RID: 106749 RVA: 0x0094162D File Offset: 0x0093F82D
		public ulong LogicalReads { get; set; }

		// Token: 0x17008275 RID: 33397
		// (get) Token: 0x0601A0FE RID: 106750 RVA: 0x00941636 File Offset: 0x0093F836
		// (set) Token: 0x0601A0FF RID: 106751 RVA: 0x0094163E File Offset: 0x0093F83E
		public ulong PhysicalReads { get; set; }

		// Token: 0x17008276 RID: 33398
		// (get) Token: 0x0601A100 RID: 106752 RVA: 0x00941647 File Offset: 0x0093F847
		// (set) Token: 0x0601A101 RID: 106753 RVA: 0x0094164F File Offset: 0x0093F84F
		public string DatabaseName { get; set; }

		// Token: 0x17008277 RID: 33399
		// (get) Token: 0x0601A102 RID: 106754 RVA: 0x00941658 File Offset: 0x0093F858
		public override string EventName
		{
			get
			{
				return "sqlserver.scan_stopped";
			}
		}

		// Token: 0x0601A103 RID: 106755 RVA: 0x00941660 File Offset: 0x0093F860
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
