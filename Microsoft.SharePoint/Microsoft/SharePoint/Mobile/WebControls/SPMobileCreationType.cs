using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A2 RID: 9634
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileCreationType : SPMobileComponent
	{
		// Token: 0x060178AF RID: 96431 RVA: 0x008F6F34 File Offset: 0x008F5134
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			string text = SPUtility.EmailSender(this.ListItem);
			if (!string.IsNullOrEmpty(text))
			{
				Label label = new Label();
				label.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "CreationTypeEmailed", new object[0]);
				this.Controls.Add(label);
			}
		}
	}
}
