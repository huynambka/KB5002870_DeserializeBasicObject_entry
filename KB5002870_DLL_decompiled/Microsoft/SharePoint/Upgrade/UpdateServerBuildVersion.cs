using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.2.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class UpdateServerBuildVersion : SPServerAction
{
	public override string Description => "Updates the server build version and ensures local resources each time upgrade is run.";

	public override void Upgrade()
	{
		try
		{
			SPServer.StaticProvision(SPConfigurationDatabase.Local);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2458435u, string.Format(CultureInfo.InvariantCulture, "Could not ensure local resources for this SPServer. {0}", new object[1] { ex }));
		}
	}
}
