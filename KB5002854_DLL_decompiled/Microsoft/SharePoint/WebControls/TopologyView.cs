using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TopologyView : UserControl
{
	private const int RemoveColumnIndex = 6;

	protected SPGridView GvServers;

	internal bool ShowRemoveLink
	{
		get
		{
			EnsureChildControls();
			return GvServers.Columns[6].Visible;
		}
		set
		{
			EnsureChildControls();
			GvServers.Columns[6].Visible = value;
		}
	}

	protected void RemoveLink_Click(object sender, CommandEventArgs e)
	{
		if (!SPUtility.StsCompareStrings(e.CommandName, "Remove"))
		{
			return;
		}
		ExecuteOperationOnServer(e.CommandArgument as string, delegate(SPServer server, string redirectUrl)
		{
			if (server.Id == SPServer.Local.Id)
			{
				using (SPLongOperation sPLongOperation = new SPLongOperation(Page))
				{
					sPLongOperation.Begin();
					SPFarm.Local.Unjoin();
					sPLongOperation.End(redirectUrl, SPRedirectFlags.Static, Context, null);
					return;
				}
			}
			server.Delete();
		});
	}

	protected void EnsureServerCompliantWithRoleLink_Click(object sender, CommandEventArgs e)
	{
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
		}
		ExecuteOperationOnServer(e.CommandArgument as string, delegate(SPServer server, string redirectUrl)
		{
			using SPLongOperation sPLongOperation = new SPLongOperation(Page);
			sPLongOperation.Begin();
			SPServerRoleManager.ConfigureAllServiceInstancesOnServer(server, TimeSpan.FromMinutes(5.0));
			sPLongOperation.End(redirectUrl, SPRedirectFlags.Static, Context, null);
		});
	}

	private void ExecuteOperationOnServer(string serverId, Action<SPServer, string> action)
	{
		string text = SPAlternateUrl.ContextUri.ToString();
		if (!string.IsNullOrEmpty(serverId))
		{
			SPServer sPServer = SPFarm.Local.GetObject(new Guid(serverId)) as SPServer;
			if (sPServer != null)
			{
				action(sPServer, text);
			}
		}
		SPUtility.Redirect(text, SPRedirectFlags.Static, Context);
	}
}
