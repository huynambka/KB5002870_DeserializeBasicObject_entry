using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009EE RID: 2542
	public sealed class SPWebQuery
	{
		// Token: 0x06006A4F RID: 27215 RVA: 0x00321D78 File Offset: 0x0031FF78
		public SPWebQuery(SPContentDatabase db)
		{
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			this.ContentDatabase = db;
		}

		// Token: 0x17001E28 RID: 7720
		// (get) Token: 0x06006A50 RID: 27216 RVA: 0x00321D9B File Offset: 0x0031FF9B
		// (set) Token: 0x06006A51 RID: 27217 RVA: 0x00321DA3 File Offset: 0x0031FFA3
		public Guid SiteIdStart { get; set; }

		// Token: 0x17001E29 RID: 7721
		// (get) Token: 0x06006A52 RID: 27218 RVA: 0x00321DAC File Offset: 0x0031FFAC
		// (set) Token: 0x06006A53 RID: 27219 RVA: 0x00321DB4 File Offset: 0x0031FFB4
		public Guid WebIdStart { get; set; }

		// Token: 0x06006A54 RID: 27220 RVA: 0x00321DBD File Offset: 0x0031FFBD
		public SPWebInfoCollection Execute()
		{
			return new SPWebInfoCollection(this);
		}

		// Token: 0x17001E2A RID: 7722
		// (get) Token: 0x06006A55 RID: 27221 RVA: 0x00321DC5 File Offset: 0x0031FFC5
		// (set) Token: 0x06006A56 RID: 27222 RVA: 0x00321DCD File Offset: 0x0031FFCD
		internal SPContentDatabase ContentDatabase { get; set; }
	}
}
