using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000718 RID: 1816
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAdministrationLink
	{
		// Token: 0x060046AA RID: 18090 RVA: 0x0022E88D File Offset: 0x0022CA8D
		public SPAdministrationLink(string url)
		{
			this.m_Url = url;
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x060046AB RID: 18091 RVA: 0x0022E89C File Offset: 0x0022CA9C
		public string Url
		{
			get
			{
				return this.m_Url;
			}
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x0022E8A4 File Offset: 0x0022CAA4
		internal static string GetUrl(SPAdministrationLink link)
		{
			if (link == null)
			{
				return null;
			}
			return link.m_Url;
		}

		// Token: 0x04002CAB RID: 11435
		private string m_Url;
	}
}
