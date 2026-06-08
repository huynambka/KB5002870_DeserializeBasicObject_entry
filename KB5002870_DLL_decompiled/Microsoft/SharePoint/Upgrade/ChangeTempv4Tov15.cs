using System;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.16.0")]
internal class ChangeTempv4Tov15 : SPWebWssAction
{
	public override string Description => "Update tempv4 to seattle.master.";

	public override void Upgrade()
	{
		SPWeb web = Web;
		string masterUrl = web.MasterUrl;
		string customMasterUrl = web.CustomMasterUrl;
		if (masterUrl.IndexOf("tempv4.master", StringComparison.OrdinalIgnoreCase) != -1)
		{
			masterUrl = Regex.Replace(masterUrl, "old/tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
			masterUrl = Regex.Replace(masterUrl, "tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
			web.MasterUrl = masterUrl;
			base.Log.InfoTag(2458651u, "Setting site: {0} with tempv4.master as MasterUrl to seattle.master.", web.Url);
		}
		if (customMasterUrl.IndexOf("tempv4.master", StringComparison.OrdinalIgnoreCase) != -1)
		{
			customMasterUrl = Regex.Replace(customMasterUrl, "old/tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
			customMasterUrl = Regex.Replace(customMasterUrl, "tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
			web.CustomMasterUrl = customMasterUrl;
			base.Log.InfoTag(2458652u, "Setting site: {0} with tempv4.master as CustomMasterUrl to seattle.master.", web.Url);
		}
		try
		{
			web.Update();
		}
		catch (SPException exception)
		{
			base.Log.InfoTag(2458653u, "Updating the web failed.", exception);
		}
	}
}
