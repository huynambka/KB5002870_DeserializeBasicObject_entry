using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.11.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class SetMaxUrlParams : SPWebConfigIisSiteAction
{
	public override string Description => "Increase max URL length and max query length in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(19771400u, string.Format(CultureInfo.InvariantCulture, Description + " {0}", new object[1] { base.AppWebConfigPath }));
		if (PerformUpgrade(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool PerformUpgrade(XmlDocument webConfig)
	{
		bool result = false;
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration");
		XmlNodeList xmlNodeList = xmlNode.SelectNodes("location");
		XmlNode xmlNode2 = null;
		foreach (XmlNode item in xmlNodeList)
		{
			if (item.Attributes["path"].Value.Equals("_api/v2.0", StringComparison.OrdinalIgnoreCase))
			{
				xmlNode2 = item;
				break;
			}
		}
		if (xmlNode2 == null)
		{
			xmlNode2 = webConfig.CreateElement("location");
			XmlAttribute xmlAttribute = webConfig.CreateAttribute("path");
			xmlAttribute.Value = "_api/v2.0";
			xmlNode2.Attributes.Append(xmlAttribute);
			if (xmlNodeList.Count > 0)
			{
				xmlNode.InsertBefore(xmlNode2, xmlNodeList[0]);
			}
			else
			{
				xmlNode.AppendChild(xmlNode2);
			}
			result = true;
		}
		XmlNode xmlNode4 = xmlNode2.SelectSingleNode("system.web");
		if (xmlNode4 == null)
		{
			xmlNode4 = webConfig.CreateElement("system.web");
			xmlNode2.AppendChild(xmlNode4);
			result = true;
		}
		XmlNode xmlNode5 = xmlNode4.SelectSingleNode("httpRuntime");
		if (xmlNode5 == null)
		{
			xmlNode5 = webConfig.CreateElement("httpRuntime");
			xmlNode4.AppendChild(xmlNode5);
			result = true;
		}
		XmlAttribute xmlAttribute2 = xmlNode5.Attributes["maxUrlLength"];
		if (xmlAttribute2 == null)
		{
			xmlAttribute2 = webConfig.CreateAttribute("maxUrlLength");
			xmlNode5.Attributes.Append(xmlAttribute2);
			result = true;
		}
		if (xmlAttribute2.Value != "2048")
		{
			xmlAttribute2.Value = "2048";
			result = true;
		}
		XmlAttribute xmlAttribute3 = xmlNode5.Attributes["maxQueryStringLength"];
		if (xmlAttribute3 == null)
		{
			xmlAttribute3 = webConfig.CreateAttribute("maxQueryStringLength");
			xmlNode5.Attributes.Append(xmlAttribute3);
			result = true;
		}
		if (xmlAttribute3.Value != "4096")
		{
			xmlAttribute3.Value = "4096";
			result = true;
		}
		return result;
	}
}
