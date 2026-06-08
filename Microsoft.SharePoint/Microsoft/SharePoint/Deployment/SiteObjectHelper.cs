using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017FA RID: 6138
	internal class SiteObjectHelper : ObjectHelper
	{
		// Token: 0x0600FD88 RID: 64904 RVA: 0x0063CDE4 File Offset: 0x0063AFE4
		public override void RetrieveData(ExportObject exportObject)
		{
			exportObject.Type = typeof(SPSite);
		}

		// Token: 0x0600FD89 RID: 64905 RVA: 0x0063CDF6 File Offset: 0x0063AFF6
		protected override SqlCommand GetNextBatchQuery()
		{
			throw new NotImplementedException();
		}
	}
}
