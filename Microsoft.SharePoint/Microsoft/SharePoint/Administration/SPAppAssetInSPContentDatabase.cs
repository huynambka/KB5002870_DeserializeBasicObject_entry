using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200066F RID: 1647
	internal abstract class SPAppAssetInSPContentDatabase
	{
		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x060040F5 RID: 16629 RVA: 0x0020833C File Offset: 0x0020653C
		// (set) Token: 0x060040F6 RID: 16630 RVA: 0x00208344 File Offset: 0x00206544
		protected SPContentDatabase ContentDatabase { get; set; }

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x060040F7 RID: 16631 RVA: 0x0020834D File Offset: 0x0020654D
		// (set) Token: 0x060040F8 RID: 16632 RVA: 0x00208355 File Offset: 0x00206555
		protected bool IsFetchComplete { get; set; }

		// Token: 0x170011DA RID: 4570
		// (get) Token: 0x060040F9 RID: 16633 RVA: 0x0020835E File Offset: 0x0020655E
		// (set) Token: 0x060040FA RID: 16634 RVA: 0x00208366 File Offset: 0x00206566
		protected internal bool IsErrorObserved { get; set; }

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x060040FB RID: 16635 RVA: 0x0020836F File Offset: 0x0020656F
		// (set) Token: 0x060040FC RID: 16636 RVA: 0x00208377 File Offset: 0x00206577
		protected int RowLimit { get; set; }

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x060040FD RID: 16637
		protected abstract int BufferedItemCount { get; }

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x060040FE RID: 16638
		protected abstract IAppAsset First { get; }

		// Token: 0x060040FF RID: 16639 RVA: 0x00208380 File Offset: 0x00206580
		public SPAppAssetInSPContentDatabase(SPContentDatabase database, int rowLimit)
		{
			this.ContentDatabase = database;
			this.RowLimit = rowLimit;
			this.IsFetchComplete = false;
			this.IsErrorObserved = false;
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x002083A4 File Offset: 0x002065A4
		public IAppAsset GetMinAsset()
		{
			if (this.IsErrorObserved || this.IsFetchComplete)
			{
				return null;
			}
			if (this.BufferedItemCount == 0)
			{
				this.FetchMoreItemsFromDatabase();
			}
			if (this.BufferedItemCount == 0)
			{
				this.IsFetchComplete = true;
				return null;
			}
			return this.First;
		}

		// Token: 0x06004101 RID: 16641
		public abstract void DeleteMinAssetIdValue(IAppAsset value);

		// Token: 0x06004102 RID: 16642
		protected abstract void FetchMoreItemsFromDatabase();
	}
}
