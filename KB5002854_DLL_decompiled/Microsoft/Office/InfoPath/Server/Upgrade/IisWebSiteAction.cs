using Microsoft.Office.Server.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

internal abstract class IisWebSiteAction : WebConfigurationSettings
{
	protected static string IpfsWebConfigSourceFile => SPUtility.GetCurrentGenericSetupPath("config\\webconfig.ipfs.xml");
}
