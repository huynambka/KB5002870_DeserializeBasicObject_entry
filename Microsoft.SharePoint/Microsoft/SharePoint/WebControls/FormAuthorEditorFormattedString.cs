using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E1 RID: 8929
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class FormAuthorEditorFormattedString : FormComponent
	{
		// Token: 0x17006840 RID: 26688
		// (get) Token: 0x06015E23 RID: 89635 RVA: 0x0086120F File Offset: 0x0085F40F
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006841 RID: 26689
		// (get) Token: 0x06015E24 RID: 89636 RVA: 0x00861212 File Offset: 0x0085F412
		// (set) Token: 0x06015E25 RID: 89637 RVA: 0x0086121A File Offset: 0x0085F41A
		public bool IsAuthorField { get; set; }

		// Token: 0x17006842 RID: 26690
		// (get) Token: 0x06015E26 RID: 89638 RVA: 0x00861223 File Offset: 0x0085F423
		// (set) Token: 0x06015E27 RID: 89639 RVA: 0x0086122B File Offset: 0x0085F42B
		public string UserOnlyFormatText { get; set; }

		// Token: 0x17006843 RID: 26691
		// (get) Token: 0x06015E28 RID: 89640 RVA: 0x00861234 File Offset: 0x0085F434
		// (set) Token: 0x06015E29 RID: 89641 RVA: 0x0086123C File Offset: 0x0085F43C
		public string AppOnlyFormatText { get; set; }

		// Token: 0x17006844 RID: 26692
		// (get) Token: 0x06015E2A RID: 89642 RVA: 0x00861245 File Offset: 0x0085F445
		// (set) Token: 0x06015E2B RID: 89643 RVA: 0x0086124D File Offset: 0x0085F44D
		public string UserAppFormatText { get; set; }

		// Token: 0x06015E2C RID: 89644 RVA: 0x00861258 File Offset: 0x0085F458
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPListItem splistItem = base.Item as SPListItem;
			if (splistItem != null)
			{
				string text = (this.IsAuthorField ? "Author" : "Editor");
				string text2 = (this.IsAuthorField ? "AppAuthor" : "AppEditor");
				SPField fieldByInternalName = splistItem.Fields.GetFieldByInternalName(text2, false);
				string text3 = this.UserOnlyFormatText;
				if (fieldByInternalName != null)
				{
					object obj = splistItem.GetFieldValue(text2);
					SPFieldLookupValue spfieldLookupValue = obj as SPFieldLookupValue;
					if (spfieldLookupValue != null)
					{
						text3 = this.UserAppFormatText;
						obj = splistItem.GetFieldValue(text);
						SPFieldLookupValue spfieldLookupValue2 = obj as SPFieldLookupValue;
						if (spfieldLookupValue2 != null && spfieldLookupValue2.LookupId == 1073741822)
						{
							text3 = this.AppOnlyFormatText;
						}
					}
				}
				FormattedString.RenderFormattedString(output, this.ClientID, text3, SPEncodeMethod.HtmlEncode, this.Controls);
			}
		}
	}
}
