using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001528 RID: 5416
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPLocale
	{
		// Token: 0x0600DDD9 RID: 56793 RVA: 0x005747F0 File Offset: 0x005729F0
		internal SPLocale(int lcid, string name)
		{
			this.m_lcid = lcid;
			this.m_strName = name;
		}

		// Token: 0x1700443C RID: 17468
		// (get) Token: 0x0600DDDA RID: 56794 RVA: 0x00574806 File Offset: 0x00572A06
		public int LCID
		{
			get
			{
				return this.m_lcid;
			}
		}

		// Token: 0x1700443D RID: 17469
		// (get) Token: 0x0600DDDB RID: 56795 RVA: 0x0057480E File Offset: 0x00572A0E
		public string DisplayName
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x04008BC5 RID: 35781
		private int m_lcid;

		// Token: 0x04008BC6 RID: 35782
		private string m_strName;
	}
}
