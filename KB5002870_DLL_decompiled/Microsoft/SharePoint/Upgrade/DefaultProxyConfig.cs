using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.16.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3816.1000")]
internal class DefaultProxyConfig : SPWebConfigIisSiteAction
{
	private const string DefaultProxy = "<system.net>\r\n        <defaultProxy/>\r\n    </system.net>";

	public override string Description => "Ensure defaultproxy configuration in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467221u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0} for DefaultProxy", new object[1] { base.AppWebConfigPath }));
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.net");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration", base.AppWebConfig, "<system.net>\r\n        <defaultProxy/>\r\n    </system.net>");
			base.AppWebConfigModified = true;
		}
	}
}
