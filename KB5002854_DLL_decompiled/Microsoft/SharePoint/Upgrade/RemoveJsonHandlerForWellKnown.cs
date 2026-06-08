using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.21.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveJsonHandlerForWellKnown : SPWebConfigIisSiteAction
{
	public override string Description => "Disable JSONHandlerFactory for /.well-known/ resources";

	public override void Upgrade()
	{
		base.Log.InfoTag(23627085u, string.Format(CultureInfo.InvariantCulture, Description + " {0}", new object[1] { base.AppWebConfigPath }));
		if (PerformUpgrade(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool PerformUpgrade(XmlDocument webConfig)
	{
		bool result = false;
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("location[@path='_layouts/15/wellknown.ashx']");
		if (xmlNode2 == null)
		{
			XmlAttribute xmlAttribute = webConfig.CreateAttribute("path");
			xmlAttribute.Value = "_layouts/15/wellknown.ashx";
			xmlNode2 = webConfig.CreateElement("location");
			xmlNode2.Attributes.Append(xmlAttribute);
			xmlNode.AppendChild(xmlNode2);
			result = true;
		}
		XmlNode xmlNode3 = xmlNode2.SelectSingleNode("system.webServer");
		if (xmlNode3 == null)
		{
			xmlNode3 = webConfig.CreateElement("system.webServer");
			xmlNode2.AppendChild(xmlNode3);
			result = true;
		}
		XmlNode xmlNode4 = xmlNode3.SelectSingleNode("handlers");
		if (xmlNode4 == null)
		{
			xmlNode4 = webConfig.CreateElement("handlers");
			xmlNode3.AppendChild(xmlNode4);
			result = true;
		}
		XmlNode xmlNode5 = xmlNode4.SelectSingleNode("remove[@name='JSONHandlerFactory']");
		if (xmlNode5 == null)
		{
			XmlAttribute xmlAttribute2 = webConfig.CreateAttribute("name");
			xmlAttribute2.Value = "JSONHandlerFactory";
			xmlNode5 = webConfig.CreateElement("remove");
			xmlNode5.Attributes.Append(xmlAttribute2);
			xmlNode4.AppendChild(xmlNode5);
			result = true;
		}
		return result;
	}
}
