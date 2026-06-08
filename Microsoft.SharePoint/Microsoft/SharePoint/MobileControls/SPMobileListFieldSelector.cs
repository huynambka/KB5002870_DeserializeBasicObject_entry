using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026B2 RID: 9906
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListFieldSelector : SPMobileListTemplateSelector
	{
		// Token: 0x170073A5 RID: 29605
		// (get) Token: 0x06017EA2 RID: 97954 RVA: 0x0090C5AB File Offset: 0x0090A7AB
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "MobileCustomListField";
			}
		}

		// Token: 0x170073A6 RID: 29606
		// (get) Token: 0x06017EA3 RID: 97955 RVA: 0x0090C5B2 File Offset: 0x0090A7B2
		public string FieldType
		{
			get
			{
				if (this.Field == null)
				{
					return string.Empty;
				}
				return this.Field.TypeAsString;
			}
		}

		// Token: 0x170073A7 RID: 29607
		// (get) Token: 0x06017EA4 RID: 97956 RVA: 0x0090C5D0 File Offset: 0x0090A7D0
		public string FieldTypeId
		{
			get
			{
				if (this.Field == null)
				{
					return string.Empty;
				}
				int type = (int)this.Field.Type;
				return Convert.ToString(type, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170073A8 RID: 29608
		// (get) Token: 0x06017EA5 RID: 97957 RVA: 0x0090C602 File Offset: 0x0090A802
		public string InternalName
		{
			get
			{
				if (this.Field == null)
				{
					return string.Empty;
				}
				return this.Field.InternalName;
			}
		}

		// Token: 0x170073A9 RID: 29609
		// (get) Token: 0x06017EA6 RID: 97958 RVA: 0x0090C61D File Offset: 0x0090A81D
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileDefaultListField";
			}
		}

		// Token: 0x170073AA RID: 29610
		// (get) Token: 0x06017EA7 RID: 97959 RVA: 0x0090C624 File Offset: 0x0090A824
		public override string TemplateName
		{
			get
			{
				if (!string.IsNullOrEmpty(this.ListType) && !string.IsNullOrEmpty(this.FieldType) && !string.IsNullOrEmpty(this.InternalName))
				{
					string elementSeparator = this.ElementSeparator;
					string text = this.DefaultPrefix + elementSeparator + this.ListType;
					string text2 = this.DefaultPrefix + elementSeparator + this.ListTypeId;
					string text3 = text + elementSeparator + this.FieldType;
					string text4 = text + elementSeparator + this.FieldTypeId;
					string text5 = text2 + elementSeparator + this.FieldType;
					string text6 = text2 + elementSeparator + this.FieldTypeId;
					string text7 = text3 + elementSeparator + this.InternalName;
					string text8 = text4 + elementSeparator + this.InternalName;
					string text9 = text5 + elementSeparator + this.InternalName;
					string text10 = text6 + elementSeparator + this.InternalName;
					string[] array = new string[] { text7, text8, text9, text10, text3, text4, text5, text6, text, text2 };
					foreach (string text11 in array)
					{
						if (SPControlTemplateManager.GetTemplateByName(text11) != null)
						{
							return text11;
						}
					}
					return this.DefaultTemplateName;
				}
				return base.TemplateName;
			}
		}
	}
}
