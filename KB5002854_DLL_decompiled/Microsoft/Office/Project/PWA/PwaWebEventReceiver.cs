using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PwaWebEventReceiver : SPWebEventReceiver
{
	public override void WebMoved(SPWebEventProperties properties)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(((SPEventPropertiesBase)properties).SiteId, (SPUrlZone)0);
			Admin admin = new Admin(context);
			admin.UpdateSitemapVersion();
		});
	}
}
