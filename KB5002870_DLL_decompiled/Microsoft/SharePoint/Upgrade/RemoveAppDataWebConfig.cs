using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveAppDataWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Ensure AppData reference removal in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(17318917u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (RemoveAppDataEntries(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool RemoveAppDataEntries(XmlDocument webConfig)
	{
		bool result = false;
		string xpath = "add[@key='MS.AppData.ServiceHostType' and @value='Microsoft.Online.AppData.Access.AccessServiceHost, Microsoft.Online.AppData.Access, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
		string xpath2 = "add[@key='MS.AppData.AccessAppHostType' and @value='Microsoft.Online.AppData.Access.SharePointAppHost.AppHost, Microsoft.Online.AppData.Access.SharePointAppHost, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/appSettings");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(xpath);
		XmlNode xmlNode3 = xmlNode.SelectSingleNode(xpath2);
		if (xmlNode2 != null && xmlNode3 != null)
		{
			xmlNode.RemoveChild(xmlNode2);
			xmlNode.RemoveChild(xmlNode3);
			result = true;
		}
		return result;
	}
}
