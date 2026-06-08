using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025CE RID: 9678
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileListTemplateSelector : SPMobileTemplateSelector
	{
		// Token: 0x17007151 RID: 29009
		// (get) Token: 0x0601799B RID: 96667 RVA: 0x008FAE13 File Offset: 0x008F9013
		public virtual string ListType
		{
			get
			{
				if (this.List == null)
				{
					return string.Empty;
				}
				return this.List.BaseTemplate.ToString();
			}
		}

		// Token: 0x17007152 RID: 29010
		// (get) Token: 0x0601799C RID: 96668 RVA: 0x008FAE38 File Offset: 0x008F9038
		public virtual string ListTypeId
		{
			get
			{
				if (this.List == null)
				{
					return string.Empty;
				}
				int baseTemplate = (int)this.List.BaseTemplate;
				return Convert.ToString(baseTemplate, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17007153 RID: 29011
		// (get) Token: 0x0601799D RID: 96669 RVA: 0x008FAE6A File Offset: 0x008F906A
		public virtual string BaseType
		{
			get
			{
				if (this.List == null)
				{
					return string.Empty;
				}
				return this.List.BaseType.ToString();
			}
		}

		// Token: 0x17007154 RID: 29012
		// (get) Token: 0x0601799E RID: 96670 RVA: 0x008FAE90 File Offset: 0x008F9090
		public virtual string BaseTypeId
		{
			get
			{
				if (this.List == null)
				{
					return string.Empty;
				}
				int baseType = (int)this.List.BaseType;
				return Convert.ToString(baseType, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17007155 RID: 29013
		// (get) Token: 0x0601799F RID: 96671 RVA: 0x008FAEC2 File Offset: 0x008F90C2
		// (set) Token: 0x060179A0 RID: 96672 RVA: 0x008FAECA File Offset: 0x008F90CA
		public bool WithFolder
		{
			get
			{
				return this.m_WithFolder;
			}
			set
			{
				this.m_WithFolder = value;
			}
		}

		// Token: 0x17007156 RID: 29014
		// (get) Token: 0x060179A1 RID: 96673 RVA: 0x008FAED4 File Offset: 0x008F90D4
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = base.DefaultPrefix;
				if (this.WithFolder)
				{
					text += "Folder";
				}
				return text;
			}
		}

		// Token: 0x17007157 RID: 29015
		// (get) Token: 0x060179A2 RID: 96674 RVA: 0x008FAF00 File Offset: 0x008F9100
		public virtual string ListTypeTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.ListType);
			}
		}

		// Token: 0x17007158 RID: 29016
		// (get) Token: 0x060179A3 RID: 96675 RVA: 0x008FAF28 File Offset: 0x008F9128
		public virtual string ListTypeIdTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.ListTypeId);
			}
		}

		// Token: 0x17007159 RID: 29017
		// (get) Token: 0x060179A4 RID: 96676 RVA: 0x008FAF50 File Offset: 0x008F9150
		public virtual string BaseTypeTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.BaseType);
			}
		}

		// Token: 0x1700715A RID: 29018
		// (get) Token: 0x060179A5 RID: 96677 RVA: 0x008FAF78 File Offset: 0x008F9178
		public virtual string BaseTypeIdTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.BaseTypeId);
			}
		}

		// Token: 0x1700715B RID: 29019
		// (get) Token: 0x060179A6 RID: 96678 RVA: 0x008FAFA0 File Offset: 0x008F91A0
		public override string TemplateName
		{
			get
			{
				string text = this.DefaultTemplateName;
				if (SPMobileUtility.IsValidTemplateName(this.ListTypeTemplate))
				{
					text = this.ListTypeTemplate;
				}
				else if (SPMobileUtility.IsValidTemplateName(this.ListTypeIdTemplate))
				{
					text = this.ListTypeIdTemplate;
				}
				else if (SPMobileUtility.IsValidTemplateName(this.BaseTypeTemplate))
				{
					text = this.BaseTypeTemplate;
				}
				else if (SPMobileUtility.IsValidTemplateName(this.BaseTypeIdTemplate))
				{
					text = this.BaseTypeIdTemplate;
				}
				return text;
			}
		}

		// Token: 0x0400F270 RID: 62064
		private bool m_WithFolder;
	}
}
