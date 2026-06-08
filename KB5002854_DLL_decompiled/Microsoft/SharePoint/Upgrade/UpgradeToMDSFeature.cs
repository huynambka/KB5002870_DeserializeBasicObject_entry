using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.24.0")]
internal class UpgradeToMDSFeature : SPWebWssAction
{
	public override string Description => "Activate MDS Feature if MDS is enabled for this web.";

	public override void Upgrade()
	{
		try
		{
			base.Log.InfoTag(2458692u, "Activating MDS Feature for for web: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
			if (Web.EnableMinimalDownload)
			{
				Guid guid = new Guid("87294C72-F260-42f3-A41B-981A2FFCE37A");
				if (Web.Features.GetFeature(guid) == null)
				{
					Web.Features.Add(guid);
				}
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(2458693u, "Error when upgrading MDS to use Feature implementation on Web: {0}\r\nSite Url: {1}\r\nErrorMessage: {2}", Web.Name, Web.Url, ex.Message);
		}
	}
}
