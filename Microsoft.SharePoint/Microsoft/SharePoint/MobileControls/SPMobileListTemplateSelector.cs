using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026B1 RID: 9905
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileListTemplateSelector : SPMobileTemplateSelector
	{
		// Token: 0x1700739A RID: 29594
		// (get) Token: 0x06017E95 RID: 97941 RVA: 0x0090C3AB File Offset: 0x0090A5AB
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

		// Token: 0x1700739B RID: 29595
		// (get) Token: 0x06017E96 RID: 97942 RVA: 0x0090C3D0 File Offset: 0x0090A5D0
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

		// Token: 0x1700739C RID: 29596
		// (get) Token: 0x06017E97 RID: 97943 RVA: 0x0090C402 File Offset: 0x0090A602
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

		// Token: 0x1700739D RID: 29597
		// (get) Token: 0x06017E98 RID: 97944 RVA: 0x0090C428 File Offset: 0x0090A628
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

		// Token: 0x1700739E RID: 29598
		// (get) Token: 0x06017E99 RID: 97945 RVA: 0x0090C45A File Offset: 0x0090A65A
		// (set) Token: 0x06017E9A RID: 97946 RVA: 0x0090C462 File Offset: 0x0090A662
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

		// Token: 0x1700739F RID: 29599
		// (get) Token: 0x06017E9B RID: 97947 RVA: 0x0090C46C File Offset: 0x0090A66C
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

		// Token: 0x170073A0 RID: 29600
		// (get) Token: 0x06017E9C RID: 97948 RVA: 0x0090C498 File Offset: 0x0090A698
		public virtual string ListTypeTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.ListType);
			}
		}

		// Token: 0x170073A1 RID: 29601
		// (get) Token: 0x06017E9D RID: 97949 RVA: 0x0090C4C0 File Offset: 0x0090A6C0
		public virtual string ListTypeIdTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.ListTypeId);
			}
		}

		// Token: 0x170073A2 RID: 29602
		// (get) Token: 0x06017E9E RID: 97950 RVA: 0x0090C4E8 File Offset: 0x0090A6E8
		public virtual string BaseTypeTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.BaseType);
			}
		}

		// Token: 0x170073A3 RID: 29603
		// (get) Token: 0x06017E9F RID: 97951 RVA: 0x0090C510 File Offset: 0x0090A710
		public virtual string BaseTypeIdTemplate
		{
			get
			{
				string text = "Default";
				return this.DefaultTemplateName.Replace(text, this.BaseTypeId);
			}
		}

		// Token: 0x170073A4 RID: 29604
		// (get) Token: 0x06017EA0 RID: 97952 RVA: 0x0090C538 File Offset: 0x0090A738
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

		// Token: 0x0400F35D RID: 62301
		private bool m_WithFolder;
	}
}
