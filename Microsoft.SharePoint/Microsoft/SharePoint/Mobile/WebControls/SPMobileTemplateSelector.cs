using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025CD RID: 9677
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileTemplateSelector : SPMobileComponent
	{
		// Token: 0x1700714C RID: 29004
		// (get) Token: 0x06017992 RID: 96658 RVA: 0x008FAD0E File Offset: 0x008F8F0E
		// (set) Token: 0x06017993 RID: 96659 RVA: 0x008FAD16 File Offset: 0x008F8F16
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

		// Token: 0x1700714D RID: 29005
		// (get) Token: 0x06017994 RID: 96660 RVA: 0x008FAD1F File Offset: 0x008F8F1F
		public virtual string DefaultPrefix
		{
			get
			{
				return "Adv_Mobile";
			}
		}

		// Token: 0x1700714E RID: 29006
		// (get) Token: 0x06017995 RID: 96661 RVA: 0x008FAD26 File Offset: 0x008F8F26
		// (set) Token: 0x06017996 RID: 96662 RVA: 0x008FAD47 File Offset: 0x008F8F47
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

		// Token: 0x1700714F RID: 29007
		// (get) Token: 0x06017997 RID: 96663 RVA: 0x008FAD50 File Offset: 0x008F8F50
		// (set) Token: 0x06017998 RID: 96664 RVA: 0x008FAD9A File Offset: 0x008F8F9A
		public virtual string Suffix
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Suffix))
				{
					SPMobileForm spmobileForm = this.Page.Form as SPMobileForm;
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

		// Token: 0x17007150 RID: 29008
		// (get) Token: 0x06017999 RID: 96665 RVA: 0x008FADA4 File Offset: 0x008F8FA4
		public override string DefaultTemplateName
		{
			get
			{
				return string.Concat(new string[] { this.Prefix, this.ElementSeparator, "Default", this.ElementSeparator, this.Suffix });
			}
		}

		// Token: 0x0400F26D RID: 62061
		private string m_ElementSeparator = "_";

		// Token: 0x0400F26E RID: 62062
		private string m_Prefix = string.Empty;

		// Token: 0x0400F26F RID: 62063
		private string m_Suffix = string.Empty;
	}
}
