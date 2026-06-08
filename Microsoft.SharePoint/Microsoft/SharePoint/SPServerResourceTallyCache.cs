using System;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DFE RID: 7678
	internal static class SPServerResourceTallyCache
	{
		// Token: 0x06012F2D RID: 77613 RVA: 0x007494F4 File Offset: 0x007476F4
		internal static string GetIdentityFromConnectionString(SafeSqlConnectionStringBuilder connectionStringBuilder)
		{
			string text = null;
			if (HttpContext.Current != null && connectionStringBuilder != null)
			{
				text = connectionStringBuilder.DataSource + ';' + connectionStringBuilder.FailoverPartner;
			}
			return text;
		}

		// Token: 0x06012F2E RID: 77614 RVA: 0x00749527 File Offset: 0x00747727
		internal static SPResourceTally GetTally(string name, SPResourceKind kind)
		{
			return null;
		}
	}
}
