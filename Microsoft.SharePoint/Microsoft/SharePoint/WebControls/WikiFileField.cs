using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B3 RID: 8883
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WikiFileField : FileField
	{
		// Token: 0x170067C8 RID: 26568
		// (get) Token: 0x06015CFF RID: 89343 RVA: 0x0085BB73 File Offset: 0x00859D73
		protected override bool AllowFirstFocus
		{
			get
			{
				return this.m_AllowFirstFocus;
			}
		}

		// Token: 0x06015D00 RID: 89344 RVA: 0x0085BB7C File Offset: 0x00859D7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			object obj = this.ListItem["BaseName"];
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;", "core", this.Web.Language);
			if (obj != null && SPUtility.StsCompareStrings((string)obj, localizedString))
			{
				TextBox textBox = (TextBox)this.TemplateContainer.FindControl("onetidIOFile");
				if (textBox != null)
				{
					textBox.Enabled = false;
					this.m_AllowFirstFocus = false;
				}
			}
		}

		// Token: 0x0400E061 RID: 57441
		private bool m_AllowFirstFocus = true;
	}
}
