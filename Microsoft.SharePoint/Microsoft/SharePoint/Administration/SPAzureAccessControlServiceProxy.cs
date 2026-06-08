using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A4 RID: 932
	[Guid("BFADB733-764D-49e3-94C9-CC3BFE92B968")]
	internal sealed class SPAzureAccessControlServiceProxy : SPServiceProxy
	{
		// Token: 0x06002CD7 RID: 11479 RVA: 0x001F11A7 File Offset: 0x001EF3A7
		public SPAzureAccessControlServiceProxy()
		{
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x001F11AF File Offset: 0x001EF3AF
		public SPAzureAccessControlServiceProxy(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x001F11B9 File Offset: 0x001EF3B9
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "AzureAccessControlServiceProxyTypeName", new object[0]);
			}
		}
	}
}
