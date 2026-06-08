using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A2B RID: 10795
	internal sealed class RecoveryCatchCheckpoint : SqlDenaliExtendedEvent
	{
		// Token: 0x17008208 RID: 33288
		// (get) Token: 0x0601A00E RID: 106510 RVA: 0x009406D0 File Offset: 0x0093E8D0
		// (set) Token: 0x0601A00F RID: 106511 RVA: 0x009406D8 File Offset: 0x0093E8D8
		public uint DatabaseId { get; set; }

		// Token: 0x17008209 RID: 33289
		// (get) Token: 0x0601A010 RID: 106512 RVA: 0x009406E1 File Offset: 0x0093E8E1
		// (set) Token: 0x0601A011 RID: 106513 RVA: 0x009406E9 File Offset: 0x0093E8E9
		public ushort FileId { get; set; }

		// Token: 0x1700820A RID: 33290
		// (get) Token: 0x0601A012 RID: 106514 RVA: 0x009406F2 File Offset: 0x0093E8F2
		// (set) Token: 0x0601A013 RID: 106515 RVA: 0x009406FA File Offset: 0x0093E8FA
		public uint PageId { get; set; }

		// Token: 0x1700820B RID: 33291
		// (get) Token: 0x0601A014 RID: 106516 RVA: 0x00940703 File Offset: 0x0093E903
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_catch_checkpoint";
			}
		}

		// Token: 0x0601A015 RID: 106517 RVA: 0x0094070C File Offset: 0x0093E90C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
