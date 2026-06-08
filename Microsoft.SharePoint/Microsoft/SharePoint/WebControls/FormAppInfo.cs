using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E0 RID: 8928
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class FormAppInfo : FormComponent
	{
		// Token: 0x1700683E RID: 26686
		// (get) Token: 0x06015E1E RID: 89630 RVA: 0x00861160 File Offset: 0x0085F360
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700683F RID: 26687
		// (get) Token: 0x06015E1F RID: 89631 RVA: 0x00861163 File Offset: 0x0085F363
		// (set) Token: 0x06015E20 RID: 89632 RVA: 0x0086116B File Offset: 0x0085F36B
		public string FieldName
		{
			get
			{
				return this.m_fieldName;
			}
			set
			{
				if (value != "AppAuthor" && value != "AppEditor")
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_fieldName = value;
			}
		}

		// Token: 0x06015E21 RID: 89633 RVA: 0x0086119C File Offset: 0x0085F39C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPListItem splistItem = base.Item as SPListItem;
			if (splistItem != null && !string.IsNullOrEmpty(this.FieldName))
			{
				SPField fieldByInternalName = splistItem.Fields.GetFieldByInternalName(this.FieldName, false);
				if (fieldByInternalName != null)
				{
					object fieldValue = splistItem.GetFieldValue(this.FieldName);
					SPFieldLookupValue spfieldLookupValue = fieldValue as SPFieldLookupValue;
					if (spfieldLookupValue != null)
					{
						string lookupValue = spfieldLookupValue.LookupValue;
						output.Write(SPHttpUtility.HtmlEncode(lookupValue));
					}
				}
			}
		}

		// Token: 0x0400E0B1 RID: 57521
		private string m_fieldName;
	}
}
