using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003223 RID: 12835
	[TargetSchemaVersion("16.0.20.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddSingleSignOnJSPackages : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DAE RID: 40366
		// (get) Token: 0x0601E875 RID: 125045 RVA: 0x00A837B4 File Offset: 0x00A819B4
		public override string Description
		{
			get
			{
				return "Add SingleSignOn js files for Addin SSO feature ";
			}
		}

		// Token: 0x0601E876 RID: 125046 RVA: 0x00A837BC File Offset: 0x00A819BC
		public override void Upgrade()
		{
			base.Log.InfoTag(22853601U, string.Format(CultureInfo.InvariantCulture, this.Description + " {0}", new object[] { base.AppWebConfigPath }));
			this.EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/15/singlesignon.debug.js");
			this.EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/15/singlesignon.js");
			this.EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/singlesignon.debug.js");
			this.EnsureLocationNodeAdded(base.AppWebConfig, "WebApp01/_layouts/singlesignon.js");
		}

		// Token: 0x0601E877 RID: 125047 RVA: 0x00A83848 File Offset: 0x00A81A48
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
			this.EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "windowsAuthentication", "false");
			this.EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "clientCertificateMappingAuthentication", "false");
			this.EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "anonymousAuthentication", "true");
			this.EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "iisClientCertificateMappingAuthentication", "false");
			this.EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "digestAuthentication", "false");
			this.EnsureAuthenticationNodeAdded(webConfig, xmlNode5, "basicAuthentication", "false");
		}

		// Token: 0x0601E878 RID: 125048 RVA: 0x00A839B0 File Offset: 0x00A81BB0
		private void EnsureAuthenticationNodeAdded(XmlDocument webConfig, XmlNode parentNode, string nodeName, string nodeAttributeValue)
		{
			if (parentNode.SelectSingleNode(nodeName + "[@enabled='" + nodeAttributeValue + "']") == null)
			{
				XmlAttribute xmlAttribute = webConfig.CreateAttribute("enabled");
				xmlAttribute.Value = nodeAttributeValue;
				XmlNode xmlNode = webConfig.CreateElement(nodeName);
				xmlNode.Attributes.Append(xmlAttribute);
				parentNode.AppendChild(xmlNode);
				base.AppWebConfigModified = true;
			}
		}
	}
}
