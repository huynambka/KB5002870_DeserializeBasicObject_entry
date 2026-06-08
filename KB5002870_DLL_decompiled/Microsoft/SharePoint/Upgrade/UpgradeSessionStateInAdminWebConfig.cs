using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.6.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.1916.1000")]
internal class UpgradeSessionStateInAdminWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Add the SessionState (InProc Mode) element in the admin web config and ensure session state is enabled";

	public override void Upgrade()
	{
		if (base.WebApplication is SPAdministrationWebApplication)
		{
			base.Log.InfoTag(2467162u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
			if (EnsureSessionStateIsEnabled(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}
	}

	private bool EnsureSessionStateIsEnabled(XmlDocument xmlDoc)
	{
		bool result = false;
		XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/system.web");
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("pages");
			if (xmlNode2 != null)
			{
				XmlAttribute xmlAttribute = xmlNode2.Attributes["enableSessionState"];
				if (xmlAttribute == null)
				{
					xmlAttribute = xmlDoc.CreateAttribute("enableSessionState");
					xmlAttribute.Value = "true";
					xmlNode2.Attributes.Append(xmlAttribute);
					result = true;
				}
				else if (!"true".Equals(xmlAttribute.Value))
				{
					xmlAttribute.Value = "true";
					result = true;
				}
			}
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "Session"))
			{
				base.Log.InfoTag(2467163u, "Added the entry to remove the Session module.");
				base.AppWebConfigModified = true;
			}
			XmlNode xmlNode3 = xmlDoc.SelectSingleNode("configuration/system.webServer/modules/add[@name=\"Session\"]");
			if (xmlNode3 == null)
			{
				XmlNode xmlNode4 = xmlDoc.SelectSingleNode("configuration/system.webServer/modules");
				if (xmlNode4 != null)
				{
					xmlNode3 = xmlDoc.CreateNode(XmlNodeType.Element, "add", null);
					XmlAttribute xmlAttribute2 = xmlDoc.CreateAttribute("name");
					xmlAttribute2.Value = "Session";
					xmlNode3.Attributes.Append(xmlAttribute2);
					XmlAttribute xmlAttribute3 = xmlDoc.CreateAttribute("type");
					xmlAttribute3.Value = "System.Web.SessionState.SessionStateModule";
					xmlNode3.Attributes.Append(xmlAttribute3);
					xmlNode4.AppendChild(xmlNode3);
					result = true;
				}
			}
			XmlNode xmlNode5 = xmlNode.SelectSingleNode("sessionState");
			if (xmlNode5 == null)
			{
				xmlNode5 = xmlDoc.CreateNode(XmlNodeType.Element, "sessionState", null);
				XmlAttribute xmlAttribute4 = xmlDoc.CreateAttribute("mode");
				xmlAttribute4.Value = "InProc";
				xmlNode5.Attributes.Append(xmlAttribute4);
				XmlAttribute xmlAttribute5 = xmlDoc.CreateAttribute("timeout");
				xmlAttribute5.Value = "20";
				xmlNode5.Attributes.Append(xmlAttribute5);
				XmlAttribute xmlAttribute6 = xmlDoc.CreateAttribute("cookieless");
				xmlAttribute6.Value = "UseCookies";
				xmlNode5.Attributes.Append(xmlAttribute6);
				xmlNode.AppendChild(xmlNode5);
				result = true;
			}
		}
		return result;
	}
}
