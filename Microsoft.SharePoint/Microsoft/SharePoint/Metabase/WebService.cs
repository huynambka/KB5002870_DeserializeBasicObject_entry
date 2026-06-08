using System;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C32 RID: 11314
	internal sealed class WebService : MetabaseObject
	{
		// Token: 0x0601B455 RID: 111701 RVA: 0x0095F114 File Offset: 0x0095D314
		public WebService()
		{
		}

		// Token: 0x0601B456 RID: 111702 RVA: 0x0095F11C File Offset: 0x0095D31C
		public WebService(string serverName)
			: base(serverName)
		{
		}

		// Token: 0x17008A78 RID: 35448
		// (get) Token: 0x0601B457 RID: 111703 RVA: 0x0095F125 File Offset: 0x0095D325
		public ApplicationPoolCollection ApplicationPools
		{
			get
			{
				return new ApplicationPoolCollection(base.InternalServerManager);
			}
		}

		// Token: 0x17008A79 RID: 35449
		// (get) Token: 0x0601B458 RID: 111704 RVA: 0x0095F132 File Offset: 0x0095D332
		public WebSiteCollection WebSites
		{
			get
			{
				return new WebSiteCollection(base.InternalServerManager);
			}
		}
	}
}
