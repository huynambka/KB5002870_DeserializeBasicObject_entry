using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003279 RID: 12921
	[TargetSchemaVersion("4.0.3.0")]
	internal class AddOfficialFileHostCollection : SPWebApplicationAction
	{
		// Token: 0x17009E0E RID: 40462
		// (get) Token: 0x0601E99B RID: 125339 RVA: 0x00A87D64 File Offset: 0x00A85F64
		public override string Description
		{
			get
			{
				return "Add default client callable proxy libraries.";
			}
		}

		// Token: 0x0601E99C RID: 125340 RVA: 0x00A87D6C File Offset: 0x00A85F6C
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			SPWebApplication local = SPAdministrationWebApplication.Local;
			Uri officialFileUrl = local.OfficialFileUrl;
			if (null == officialFileUrl)
			{
				base.Log.DebugTag(2458717U, string.Format(CultureInfo.InvariantCulture, "No Record center connections were configured for web application {0}", new object[] { wssWebApplication.Name }));
				return;
			}
			SPOfficialFileHost spofficialFileHost = new SPOfficialFileHost(true);
			spofficialFileHost.OfficialFileName = local.OfficialFileName;
			spofficialFileHost.OfficialFileUrl = officialFileUrl;
			spofficialFileHost.Action = SPOfficialFileAction.Copy;
			spofficialFileHost.ShowOnSendToMenu = true;
			spofficialFileHost.Explanation = string.Empty;
			wssWebApplication.OfficialFileHosts.Add(spofficialFileHost);
			wssWebApplication.Update();
			base.Log.DebugTag(2458718U, string.Format(CultureInfo.InvariantCulture, "Added Record Center Connection {0} to list of connections for {1}", new object[] { officialFileUrl.AbsoluteUri, wssWebApplication.Name }));
		}
	}
}
