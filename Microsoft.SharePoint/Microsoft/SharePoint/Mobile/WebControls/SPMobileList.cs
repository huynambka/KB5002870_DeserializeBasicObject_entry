using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002571 RID: 9585
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileList : SPMobileComponent
	{
		// Token: 0x170070AC RID: 28844
		// (get) Token: 0x060177BC RID: 96188 RVA: 0x008F2B73 File Offset: 0x008F0D73
		// (set) Token: 0x060177BD RID: 96189 RVA: 0x008F2B94 File Offset: 0x008F0D94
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

		// Token: 0x170070AD RID: 28845
		// (get) Token: 0x060177BE RID: 96190 RVA: 0x008F2B9D File Offset: 0x008F0D9D
		// (set) Token: 0x060177BF RID: 96191 RVA: 0x008F2BBE File Offset: 0x008F0DBE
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

		// Token: 0x0400F1F9 RID: 61945
		private string m_BaseType = string.Empty;

		// Token: 0x0400F1FA RID: 61946
		private string m_TemplateType = string.Empty;
	}
}
