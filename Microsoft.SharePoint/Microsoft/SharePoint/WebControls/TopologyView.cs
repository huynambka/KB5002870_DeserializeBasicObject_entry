using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F76 RID: 3958
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class TopologyView : UserControl
	{
		// Token: 0x0600A13E RID: 41278 RVA: 0x004163D0 File Offset: 0x004145D0
		protected void RemoveLink_Click(object sender, CommandEventArgs e)
		{
			if (SPUtility.StsCompareStrings(e.CommandName, "Remove"))
			{
				this.ExecuteOperationOnServer(e.CommandArgument as string, delegate(SPServer server, string redirectUrl)
				{
					if (server.Id == SPServer.Local.Id)
					{
						using (SPLongOperation splongOperation = new SPLongOperation(this.Page))
						{
							splongOperation.Begin();
							SPFarm.Local.Unjoin();
							splongOperation.End(redirectUrl, SPRedirectFlags.Static, this.Context, null);
							return;
						}
					}
					server.Delete();
				});
			}
		}

		// Token: 0x0600A13F RID: 41279 RVA: 0x00416474 File Offset: 0x00414674
		protected void EnsureServerCompliantWithRoleLink_Click(object sender, CommandEventArgs e)
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
			}
			this.ExecuteOperationOnServer(e.CommandArgument as string, delegate(SPServer server, string redirectUrl)
			{
				using (SPLongOperation splongOperation = new SPLongOperation(this.Page))
				{
					splongOperation.Begin();
					SPServerRoleManager.ConfigureAllServiceInstancesOnServer(server, TimeSpan.FromMinutes(5.0));
					splongOperation.End(redirectUrl, SPRedirectFlags.Static, this.Context, null);
				}
			});
		}

		// Token: 0x0600A140 RID: 41280 RVA: 0x004164A4 File Offset: 0x004146A4
		private void ExecuteOperationOnServer(string serverId, Action<SPServer, string> action)
		{
			string text = SPAlternateUrl.ContextUri.ToString();
			if (!string.IsNullOrEmpty(serverId))
			{
				SPServer spserver = SPFarm.Local.GetObject(new Guid(serverId)) as SPServer;
				if (spserver != null)
				{
					action(spserver, text);
				}
			}
			SPUtility.Redirect(text, SPRedirectFlags.Static, this.Context);
		}

		// Token: 0x17003132 RID: 12594
		// (get) Token: 0x0600A141 RID: 41281 RVA: 0x004164F9 File Offset: 0x004146F9
		// (set) Token: 0x0600A142 RID: 41282 RVA: 0x00416517 File Offset: 0x00414717
		internal bool ShowRemoveLink
		{
			get
			{
				this.EnsureChildControls();
				return this.GvServers.Columns[6].Visible;
			}
			set
			{
				this.EnsureChildControls();
				this.GvServers.Columns[6].Visible = value;
			}
		}

		// Token: 0x04005CC3 RID: 23747
		private const int RemoveColumnIndex = 6;

		// Token: 0x04005CC4 RID: 23748
		protected SPGridView GvServers;
	}
}
