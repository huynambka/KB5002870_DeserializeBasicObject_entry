using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x02002FD7 RID: 12247
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class WhatsNewToolPartControl : TemplateBasedControl
	{
		// Token: 0x17009864 RID: 39012
		// (get) Token: 0x0601DA42 RID: 121410 RVA: 0x00A37BB8 File Offset: 0x00A35DB8
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardWhatsNewToolPart";
			}
		}
	}
}
