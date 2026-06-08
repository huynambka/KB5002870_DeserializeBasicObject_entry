using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.17.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class SetMaxUrlParams400 : SPWebConfigIisSiteAction
{
	public override string Description => "Increase max URL length and relax url to file mapping setting in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(22390041u, string.Format(CultureInfo.InvariantCulture, Description + " {0}", new object[1] { base.AppWebConfigPath }));
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web");
		if (xmlNode.SelectSingleNode("httpRuntime") == null)
		{
			xmlNode.InsertAfter(base.AppWebConfig.CreateElement("httpRuntime"), null);
		}
		if (EnsureAttribute(base.AppWebConfig, "configuration/system.web/httpRuntime", "maxUrlLength", 401.ToString(CultureInfo.InvariantCulture)))
		{
			base.AppWebConfigModified = true;
		}
	}

	private bool EnsureAttribute(XmlDocument webConfig, string xPath, string attribName, string attribDefaultValue)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode(xPath);
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes[attribName];
			if (xmlAttribute == null)
			{
				xmlAttribute = webConfig.CreateAttribute(attribName);
				xmlAttribute.Value = attribDefaultValue;
				xmlNode.Attributes.Append(xmlAttribute);
				return true;
			}
		}
		return false;
	}
}
