using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000993 RID: 2451
	[Guid("4F0D8E06-2C46-49f6-83E2-94B9925ACBDA")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPQuotaTemplate : SPQuota
	{
		// Token: 0x17001CC7 RID: 7367
		// (get) Token: 0x0600657A RID: 25978 RVA: 0x002FCCB1 File Offset: 0x002FAEB1
		// (set) Token: 0x0600657B RID: 25979 RVA: 0x002FCCB9 File Offset: 0x002FAEB9
		public string Name
		{
			get
			{
				return this.m_NameQuota;
			}
			set
			{
				this.m_NameQuota = value;
			}
		}

		// Token: 0x17001CC8 RID: 7368
		// (get) Token: 0x0600657C RID: 25980 RVA: 0x002FCCC4 File Offset: 0x002FAEC4
		public string Value
		{
			get
			{
				return base.QuotaID.ToString();
			}
		}

		// Token: 0x0600657D RID: 25981 RVA: 0x002FCCDF File Offset: 0x002FAEDF
		public SPQuotaTemplate()
		{
			this.m_NameQuota = string.Empty;
		}

		// Token: 0x04003C83 RID: 15491
		[Persisted]
		private string m_NameQuota;
	}
}
