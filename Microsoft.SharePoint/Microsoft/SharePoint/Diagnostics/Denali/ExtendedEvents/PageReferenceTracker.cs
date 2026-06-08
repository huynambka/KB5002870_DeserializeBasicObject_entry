using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D3 RID: 10707
	internal sealed class PageReferenceTracker : SqlDenaliExtendedEvent
	{
		// Token: 0x17008033 RID: 32819
		// (get) Token: 0x06019C0C RID: 105484 RVA: 0x0093C30D File Offset: 0x0093A50D
		// (set) Token: 0x06019C0D RID: 105485 RVA: 0x0093C315 File Offset: 0x0093A515
		public uint PartitionId { get; set; }

		// Token: 0x17008034 RID: 32820
		// (get) Token: 0x06019C0E RID: 105486 RVA: 0x0093C31E File Offset: 0x0093A51E
		// (set) Token: 0x06019C0F RID: 105487 RVA: 0x0093C326 File Offset: 0x0093A526
		public uint CallerPartitionId { get; set; }

		// Token: 0x17008035 RID: 32821
		// (get) Token: 0x06019C10 RID: 105488 RVA: 0x0093C32F File Offset: 0x0093A52F
		// (set) Token: 0x06019C11 RID: 105489 RVA: 0x0093C337 File Offset: 0x0093A537
		public ushort FileId { get; set; }

		// Token: 0x17008036 RID: 32822
		// (get) Token: 0x06019C12 RID: 105490 RVA: 0x0093C340 File Offset: 0x0093A540
		// (set) Token: 0x06019C13 RID: 105491 RVA: 0x0093C348 File Offset: 0x0093A548
		public uint PageId { get; set; }

		// Token: 0x17008037 RID: 32823
		// (get) Token: 0x06019C14 RID: 105492 RVA: 0x0093C351 File Offset: 0x0093A551
		// (set) Token: 0x06019C15 RID: 105493 RVA: 0x0093C359 File Offset: 0x0093A559
		public ulong AllocationUnitId { get; set; }

		// Token: 0x17008038 RID: 32824
		// (get) Token: 0x06019C16 RID: 105494 RVA: 0x0093C362 File Offset: 0x0093A562
		// (set) Token: 0x06019C17 RID: 105495 RVA: 0x0093C36A File Offset: 0x0093A56A
		public ulong BufferId { get; set; }

		// Token: 0x17008039 RID: 32825
		// (get) Token: 0x06019C18 RID: 105496 RVA: 0x0093C373 File Offset: 0x0093A573
		// (set) Token: 0x06019C19 RID: 105497 RVA: 0x0093C37B File Offset: 0x0093A57B
		public SqlserverBstatsBits Status { get; set; }

		// Token: 0x1700803A RID: 32826
		// (get) Token: 0x06019C1A RID: 105498 RVA: 0x0093C384 File Offset: 0x0093A584
		// (set) Token: 0x06019C1B RID: 105499 RVA: 0x0093C38C File Offset: 0x0093A58C
		public SqlserverReadWriteMode AccessMode { get; set; }

		// Token: 0x1700803B RID: 32827
		// (get) Token: 0x06019C1C RID: 105500 RVA: 0x0093C395 File Offset: 0x0093A595
		// (set) Token: 0x06019C1D RID: 105501 RVA: 0x0093C39D File Offset: 0x0093A59D
		public SqlserverPageClass Class { get; set; }

		// Token: 0x1700803C RID: 32828
		// (get) Token: 0x06019C1E RID: 105502 RVA: 0x0093C3A6 File Offset: 0x0093A5A6
		// (set) Token: 0x06019C1F RID: 105503 RVA: 0x0093C3AE File Offset: 0x0093A5AE
		public SqlserverPageLocation Location { get; set; }

		// Token: 0x1700803D RID: 32829
		// (get) Token: 0x06019C20 RID: 105504 RVA: 0x0093C3B7 File Offset: 0x0093A5B7
		public override string EventName
		{
			get
			{
				return "sqlserver.page_reference_tracker";
			}
		}

		// Token: 0x06019C21 RID: 105505 RVA: 0x0093C3C0 File Offset: 0x0093A5C0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CallerPartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.BufferId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Status = (SqlserverBstatsBits)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.AccessMode = (SqlserverReadWriteMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Class = (SqlserverPageClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Location = (SqlserverPageLocation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
