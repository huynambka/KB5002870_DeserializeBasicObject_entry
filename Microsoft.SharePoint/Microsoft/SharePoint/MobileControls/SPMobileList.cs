using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200261B RID: 9755
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileList : SPMobileComponent
	{
		// Token: 0x1700727B RID: 29307
		// (get) Token: 0x06017BDC RID: 97244 RVA: 0x00902E3E File Offset: 0x0090103E
		// (set) Token: 0x06017BDD RID: 97245 RVA: 0x00902E5F File Offset: 0x0090105F
		public string BaseType
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_BaseType))
				{
					return SPBaseType.UnspecifiedBaseType.ToString();
				}
				return this.m_BaseType;
			}
			set
			{
				this.m_BaseType = value;
			}
		}

		// Token: 0x1700727C RID: 29308
		// (get) Token: 0x06017BDE RID: 97246 RVA: 0x00902E68 File Offset: 0x00901068
		// (set) Token: 0x06017BDF RID: 97247 RVA: 0x00902E89 File Offset: 0x00901089
		public string TemplateType
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_TemplateType))
				{
					return SPListTemplateType.InvalidType.ToString();
				}
				return this.m_TemplateType;
			}
			set
			{
				this.m_TemplateType = value;
			}
		}

		// Token: 0x0400F2D5 RID: 62165
		private string m_BaseType = string.Empty;

		// Token: 0x0400F2D6 RID: 62166
		private string m_TemplateType = string.Empty;
	}
}
