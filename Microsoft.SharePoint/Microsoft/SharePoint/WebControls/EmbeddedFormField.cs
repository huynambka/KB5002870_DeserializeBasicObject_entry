using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002270 RID: 8816
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EmbeddedFormField : FormField
	{
		// Token: 0x170066B2 RID: 26290
		// (get) Token: 0x060159D5 RID: 88533 RVA: 0x0084BA30 File Offset: 0x00849C30
		// (set) Token: 0x060159D6 RID: 88534 RVA: 0x0084BA70 File Offset: 0x00849C70
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public string Content
		{
			get
			{
				SPFieldMultiLineText spfieldMultiLineText = this.Field as SPFieldMultiLineText;
				if (spfieldMultiLineText != null)
				{
					return spfieldMultiLineText.GetFieldValueAsHtml(this.ItemFieldValue, this.ListItem);
				}
				return this.Field.GetFieldValueAsHtml(this.ItemFieldValue);
			}
			set
			{
				this.ItemFieldValue = value;
			}
		}

		// Token: 0x060159D7 RID: 88535 RVA: 0x0084BA79 File Offset: 0x00849C79
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			base.Render(output);
			output.RenderEndTag();
		}
	}
}
