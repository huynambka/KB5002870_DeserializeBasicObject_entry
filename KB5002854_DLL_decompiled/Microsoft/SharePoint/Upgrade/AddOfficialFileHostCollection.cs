using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.3.0")]
internal class AddOfficialFileHostCollection : SPWebApplicationAction
{
	public override string Description => "Add default client callable proxy libraries.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		SPWebApplication local = SPAdministrationWebApplication.Local;
		Uri officialFileUrl = local.OfficialFileUrl;
		if (null == officialFileUrl)
		{
			base.Log.DebugTag(2458717u, string.Format(CultureInfo.InvariantCulture, "No Record center connections were configured for web application {0}", new object[1] { wssWebApplication.Name }));
			return;
		}
		SPOfficialFileHost sPOfficialFileHost = new SPOfficialFileHost(bCreateUniqueId: true);
		sPOfficialFileHost.OfficialFileName = local.OfficialFileName;
		sPOfficialFileHost.OfficialFileUrl = officialFileUrl;
		sPOfficialFileHost.Action = SPOfficialFileAction.Copy;
		sPOfficialFileHost.ShowOnSendToMenu = true;
		sPOfficialFileHost.Explanation = string.Empty;
		wssWebApplication.OfficialFileHosts.Add(sPOfficialFileHost);
		wssWebApplication.Update();
		base.Log.DebugTag(2458718u, string.Format(CultureInfo.InvariantCulture, "Added Record Center Connection {0} to list of connections for {1}", new object[2] { officialFileUrl.AbsoluteUri, wssWebApplication.Name }));
	}
}
