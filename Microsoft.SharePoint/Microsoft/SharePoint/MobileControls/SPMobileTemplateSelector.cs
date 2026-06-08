using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026B0 RID: 9904
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileTemplateSelector : SPMobileComponent
	{
		// Token: 0x17007395 RID: 29589
		// (get) Token: 0x06017E8C RID: 97932 RVA: 0x0090C2A7 File Offset: 0x0090A4A7
		// (set) Token: 0x06017E8D RID: 97933 RVA: 0x0090C2AF File Offset: 0x0090A4AF
		public virtual string ElementSeparator
		{
			get
			{
				return this.m_ElementSeparator;
			}
			set
			{
				this.m_ElementSeparator = value;
			}
		}

		// Token: 0x17007396 RID: 29590
		// (get) Token: 0x06017E8E RID: 97934 RVA: 0x0090C2B8 File Offset: 0x0090A4B8
		public virtual string DefaultPrefix
		{
			get
			{
				return "Mobile";
			}
		}

		// Token: 0x17007397 RID: 29591
		// (get) Token: 0x06017E8F RID: 97935 RVA: 0x0090C2BF File Offset: 0x0090A4BF
		// (set) Token: 0x06017E90 RID: 97936 RVA: 0x0090C2E0 File Offset: 0x0090A4E0
		public virtual string Prefix
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Prefix))
				{
					this.m_Prefix = this.DefaultPrefix;
				}
				return this.m_Prefix;
			}
			set
			{
				this.m_Prefix = value;
			}
		}

		// Token: 0x17007398 RID: 29592
		// (get) Token: 0x06017E91 RID: 97937 RVA: 0x0090C2EC File Offset: 0x0090A4EC
		// (set) Token: 0x06017E92 RID: 97938 RVA: 0x0090C331 File Offset: 0x0090A531
		public virtual string Suffix
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Suffix))
				{
					SPMobileForm spmobileForm = base.Form as SPMobileForm;
					if (spmobileForm != null)
					{
						this.m_Suffix = spmobileForm.PageType.ToString();
					}
				}
				return this.m_Suffix;
			}
			set
			{
				this.m_Suffix = value;
			}
		}

		// Token: 0x17007399 RID: 29593
		// (get) Token: 0x06017E93 RID: 97939 RVA: 0x0090C33C File Offset: 0x0090A53C
		public override string DefaultTemplateName
		{
			get
			{
				return string.Concat(new string[] { this.Prefix, this.ElementSeparator, "Default", this.ElementSeparator, this.Suffix });
			}
		}

		// Token: 0x0400F35A RID: 62298
		private string m_ElementSeparator = "_";

		// Token: 0x0400F35B RID: 62299
		private string m_Prefix = string.Empty;

		// Token: 0x0400F35C RID: 62300
		private string m_Suffix = string.Empty;
	}
}
