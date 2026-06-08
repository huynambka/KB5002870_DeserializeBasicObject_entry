using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.23.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
internal class UpgradeWebConfigToClr40 : SPWebConfigIisSiteAction
{
	public override string Description => "WebConfig Modifications for WebApplication to run in .net 4.0";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467226u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0} to .net 4.0", new object[1] { base.AppWebConfigPath }));
		if (EnsureNodeRemoved(base.AppWebConfig, "configuration/configSections/sectionGroup[@name='system.web.extensions']"))
		{
			base.AppWebConfigModified = true;
		}
		if (EnsureNodeRemoved(base.AppWebConfig, "configuration/system.webServer/handlers/remove[@name='svc-Integrated']"))
		{
			base.AppWebConfigModified = true;
		}
		if (EnsureNodeRemoved(base.AppWebConfig, "configuration/system.webServer/handlers/add[@name='svc-Integrated']"))
		{
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web");
		if (xmlNode.SelectSingleNode("httpRuntime") == null)
		{
			xmlNode.InsertAfter(base.AppWebConfig.CreateElement("httpRuntime"), null);
		}
		if (EnsureAttribute(base.AppWebConfig, "configuration/system.web/httpRuntime", "requestValidationMode", "2.0"))
		{
			base.AppWebConfigModified = true;
		}
		if (EnsureAttribute(base.AppWebConfig, "configuration/system.web/pages", "clientIDMode", "AutoID"))
		{
			base.AppWebConfigModified = true;
		}
		if (EnsureAttribute(base.AppWebConfig, "configuration/system.web/trust", "legacyCasModel", "true"))
		{
			base.AppWebConfigModified = true;
		}
	}

	private bool EnsureNodeRemoved(XmlDocument webConfig, string xPath)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode(xPath);
		if (xmlNode != null)
		{
			xmlNode.ParentNode.RemoveChild(xmlNode);
			return true;
		}
		return false;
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
