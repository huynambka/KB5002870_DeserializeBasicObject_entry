using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02002724 RID: 10020
	internal class SPScaleOutDatabaseMapEntry
	{
		// Token: 0x06018284 RID: 98948 RVA: 0x0091F313 File Offset: 0x0091D513
		public SPScaleOutDatabaseMapEntry(Guid serviceApplicationId, byte[] compositeKeyStart, byte[] compositeKeyEnd, SPScaleOutDatabaseConnectionInformation databaseConnectionInformation)
		{
			this.ServiceApplicationId = serviceApplicationId;
			this.CompositeKeyStart = compositeKeyStart;
			this.CompositeKeyEnd = compositeKeyEnd;
			this.DatabaseConnectionInformation = databaseConnectionInformation;
		}

		// Token: 0x1700746E RID: 29806
		// (get) Token: 0x06018285 RID: 98949 RVA: 0x0091F338 File Offset: 0x0091D538
		// (set) Token: 0x06018286 RID: 98950 RVA: 0x0091F340 File Offset: 0x0091D540
		public Guid ServiceApplicationId { get; private set; }

		// Token: 0x1700746F RID: 29807
		// (get) Token: 0x06018287 RID: 98951 RVA: 0x0091F349 File Offset: 0x0091D549
		// (set) Token: 0x06018288 RID: 98952 RVA: 0x0091F351 File Offset: 0x0091D551
		public byte[] CompositeKeyStart { get; private set; }

		// Token: 0x17007470 RID: 29808
		// (get) Token: 0x06018289 RID: 98953 RVA: 0x0091F35A File Offset: 0x0091D55A
		// (set) Token: 0x0601828A RID: 98954 RVA: 0x0091F362 File Offset: 0x0091D562
		public byte[] CompositeKeyEnd { get; private set; }

		// Token: 0x17007471 RID: 29809
		// (get) Token: 0x0601828B RID: 98955 RVA: 0x0091F36B File Offset: 0x0091D56B
		// (set) Token: 0x0601828C RID: 98956 RVA: 0x0091F373 File Offset: 0x0091D573
		public SPScaleOutDatabaseConnectionInformation DatabaseConnectionInformation { get; private set; }
	}
}
