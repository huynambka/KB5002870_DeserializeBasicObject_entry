using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002545 RID: 9541
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileMultiTextBox : SPMobileTextBox
	{
		// Token: 0x06017699 RID: 95897 RVA: 0x008EE58E File Offset: 0x008EC78E
		public SPMobileMultiTextBox()
		{
			this.TextMode = TextBoxMode.MultiLine;
		}
	}
}
