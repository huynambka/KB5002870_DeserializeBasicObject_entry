using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C4 RID: 10692
	internal sealed class ModuleStart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FC9 RID: 32713
		// (get) Token: 0x06019B29 RID: 105257 RVA: 0x0093B42F File Offset: 0x0093962F
		// (set) Token: 0x06019B2A RID: 105258 RVA: 0x0093B437 File Offset: 0x00939637
		public uint SourceDatabaseId { get; set; }

		// Token: 0x17007FCA RID: 32714
		// (get) Token: 0x06019B2B RID: 105259 RVA: 0x0093B440 File Offset: 0x00939640
		// (set) Token: 0x06019B2C RID: 105260 RVA: 0x0093B448 File Offset: 0x00939648
		public int ObjectId { get; set; }

		// Token: 0x17007FCB RID: 32715
		// (get) Token: 0x06019B2D RID: 105261 RVA: 0x0093B451 File Offset: 0x00939651
		// (set) Token: 0x06019B2E RID: 105262 RVA: 0x0093B459 File Offset: 0x00939659
		public int LineNumber { get; set; }

		// Token: 0x17007FCC RID: 32716
		// (get) Token: 0x06019B2F RID: 105263 RVA: 0x0093B462 File Offset: 0x00939662
		// (set) Token: 0x06019B30 RID: 105264 RVA: 0x0093B46A File Offset: 0x0093966A
		public int Offset { get; set; }

		// Token: 0x17007FCD RID: 32717
		// (get) Token: 0x06019B31 RID: 105265 RVA: 0x0093B473 File Offset: 0x00939673
		// (set) Token: 0x06019B32 RID: 105266 RVA: 0x0093B47B File Offset: 0x0093967B
		public int OffsetEnd { get; set; }

		// Token: 0x17007FCE RID: 32718
		// (get) Token: 0x06019B33 RID: 105267 RVA: 0x0093B484 File Offset: 0x00939684
		// (set) Token: 0x06019B34 RID: 105268 RVA: 0x0093B48C File Offset: 0x0093968C
		public string ObjectType { get; set; }

		// Token: 0x17007FCF RID: 32719
		// (get) Token: 0x06019B35 RID: 105269 RVA: 0x0093B495 File Offset: 0x00939695
		// (set) Token: 0x06019B36 RID: 105270 RVA: 0x0093B49D File Offset: 0x0093969D
		public string ObjectName { get; set; }

		// Token: 0x17007FD0 RID: 32720
		// (get) Token: 0x06019B37 RID: 105271 RVA: 0x0093B4A6 File Offset: 0x009396A6
		// (set) Token: 0x06019B38 RID: 105272 RVA: 0x0093B4AE File Offset: 0x009396AE
		public string Statement { get; set; }

		// Token: 0x17007FD1 RID: 32721
		// (get) Token: 0x06019B39 RID: 105273 RVA: 0x0093B4B7 File Offset: 0x009396B7
		public override string EventName
		{
			get
			{
				return "sqlserver.module_start";
			}
		}

		// Token: 0x06019B3A RID: 105274 RVA: 0x0093B4C0 File Offset: 0x009396C0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ObjectType = value;
				return;
			case 6:
				this.ObjectName = value;
				return;
			case 7:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
