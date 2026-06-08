using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025CF RID: 9679
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListFieldSelector : SPMobileListTemplateSelector
	{
		// Token: 0x1700715C RID: 29020
		// (get) Token: 0x060179A8 RID: 96680 RVA: 0x008FB013 File Offset: 0x008F9213
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "Adv_MobileCustomListField";
			}
		}

		// Token: 0x1700715D RID: 29021
		// (get) Token: 0x060179A9 RID: 96681 RVA: 0x008FB01A File Offset: 0x008F921A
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

		// Token: 0x1700715E RID: 29022
		// (get) Token: 0x060179AA RID: 96682 RVA: 0x008FB038 File Offset: 0x008F9238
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

		// Token: 0x1700715F RID: 29023
		// (get) Token: 0x060179AB RID: 96683 RVA: 0x008FB06A File Offset: 0x008F926A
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

		// Token: 0x17007160 RID: 29024
		// (get) Token: 0x060179AC RID: 96684 RVA: 0x008FB085 File Offset: 0x008F9285
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileDefaultListField";
			}
		}

		// Token: 0x17007161 RID: 29025
		// (get) Token: 0x060179AD RID: 96685 RVA: 0x008FB08C File Offset: 0x008F928C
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
