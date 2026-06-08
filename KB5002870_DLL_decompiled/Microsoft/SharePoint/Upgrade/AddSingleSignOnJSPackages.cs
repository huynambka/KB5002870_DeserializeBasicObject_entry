using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.20.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddSingleSignOnJSPackages : SPWebConfigIisSiteAction
{
	public override string Description => "Add SingleSignOn js files for Addin SSO feature ";

	public override void Upgrade()
	{
		base.Log.InfoTag(22853601u, string.Format(CultureInfo.InvariantCulture, Description + " {0}", new object[1] { base.AppWebConfigPath }));
		EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/15/singlesignon.debug.js");
		EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/15/singlesignon.js");
		EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/singlesignon.debug.js");
		EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/singlesignon.js");
	}

	private void EnsureLocationNodeAdded(XmlDocument webConfig, string jsPath)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("location[@path='" + jsPath + "']");
		if (xmlNode2 == null)
		{
			XmlAttribute xmlAttribute = webConfig.CreateAttribute("path");
			xmlAttribute.Value = jsPath;
			xmlNode2 = webConfig.CreateElement("location");
			xmlNode2.Attributes.Append(xmlAttribute);
			xmlNode.AppendChild(xmlNode2);
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode3 = xmlNode2.SelectSingleNode("system.webServer");
		if (xmlNode3 == null)
		{
			xmlNode3 = webConfig.CreateElement("system.webServer");
			xmlNode2.AppendChild(xmlNode3);
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode4 = xmlNode3.SelectSingleNode("security");
		if (xmlNode4 == null)
		{
			xmlNode4 = webConfig.CreateElement("security");
			xmlNode3.AppendChild(xmlNode4);
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode5 = xmlNode4.SelectSingleNode("authentication");
		if (xmlNode5 == null)
		{
			xmlNode5 = webConfig.CreateElement("authentication");
			xmlNode4.AppendChild(xmlNode5);
			base.AppWebConfigModified = true;
		}
		EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "windowsAuthentication", "false");
		EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "clientCertificateMappingAuthentication", "false");
		EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "anonymousAuthentication", "true");
		EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "iisClientCertificateMappingAuthentication", "false");
		EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "digestAuthentication", "false");
		EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "basicAuthentication", "false");
	}

	private void EnsureAuthenticationNodeAdded(XmlDocument webConfig, XmlNode parentNode, string nodeName, string nodeAttributeValue)
	{
		XmlNode xmlNode = parentNode.SelectSingleNode(nodeName + "[@enabled='" + nodeAttributeValue + "']");
		if (xmlNode == null)
		{
			XmlAttribute xmlAttribute = webConfig.CreateAttribute("enabled");
			xmlAttribute.Value = nodeAttributeValue;
			xmlNode = webConfig.CreateElement(nodeName);
			xmlNode.Attributes.Append(xmlAttribute);
			parentNode.AppendChild(xmlNode);
			base.AppWebConfigModified = true;
		}
	}
}
