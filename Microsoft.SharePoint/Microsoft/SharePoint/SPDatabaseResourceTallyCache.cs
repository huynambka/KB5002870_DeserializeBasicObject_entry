using System;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DEE RID: 7662
	internal static class SPDatabaseResourceTallyCache
	{
		// Token: 0x06012EBF RID: 77503 RVA: 0x00747B98 File Offset: 0x00745D98
		internal static string GetIdentityFromConnectionString(SafeSqlConnectionStringBuilder connectionStringBuilder)
		{
			string text = null;
			if (HttpContext.Current != null && connectionStringBuilder != null)
			{
				text = string.Concat(new object[] { connectionStringBuilder.DataSource, ';', connectionStringBuilder.FailoverPartner, ':', connectionStringBuilder.InitialCatalog });
			}
			return text;
		}

		// Token: 0x06012EC0 RID: 77504 RVA: 0x00747BEF File Offset: 0x00745DEF
		internal static SPResourceTally GetTally(string name, SPResourceKind kind)
		{
			return null;
		}
	}
}
