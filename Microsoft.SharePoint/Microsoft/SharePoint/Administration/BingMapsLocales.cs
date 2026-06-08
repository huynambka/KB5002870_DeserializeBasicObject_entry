using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200076F RID: 1903
	internal class BingMapsLocales : SPPersistedObject
	{
		// Token: 0x06004A3A RID: 19002 RVA: 0x00244355 File Offset: 0x00242555
		public BingMapsLocales()
		{
			this.BlockBingMapsInAllLocales = false;
		}

		// Token: 0x06004A3B RID: 19003 RVA: 0x00244364 File Offset: 0x00242564
		public BingMapsLocales(string name, SPPersistedObject parent)
			: base(name, parent)
		{
			this.BlockBingMapsInAllLocales = false;
		}

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06004A3C RID: 19004 RVA: 0x00244375 File Offset: 0x00242575
		// (set) Token: 0x06004A3D RID: 19005 RVA: 0x0024437D File Offset: 0x0024257D
		public bool BlockBingMapsInAllLocales
		{
			get
			{
				return this.blockBingMapsInAllLocales;
			}
			set
			{
				this.blockBingMapsInAllLocales = value;
			}
		}

		// Token: 0x04002E27 RID: 11815
		[Persisted]
		private bool blockBingMapsInAllLocales;
	}
}
