using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.4.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveAlchemyWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Ensure Alchemy reference removal in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(17318916u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (RemoveAlchemyEntries(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool RemoveAlchemyEntries(XmlDocument webConfig)
	{
		bool result = false;
		string xpath = "SafeControl[@Assembly='Microsoft.Office.Access.Services.Moss, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c' and @Namespace='Microsoft.Office.Access.Services.MossHost.UI' and @TypeName='MossAlchemyBootstrap']";
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/SharePoint/SafeControls");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(xpath);
		if (xmlNode2 != null)
		{
			xmlNode.RemoveChild(xmlNode2);
			result = true;
		}
		return result;
	}
}
