using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003206 RID: 12806
	[TargetSchemaVersion("4.0.23.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.4730.1000")]
	internal class UpgradeWebConfigToClr40 : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D8F RID: 40335
		// (get) Token: 0x0601E807 RID: 124935 RVA: 0x00A8186B File Offset: 0x00A7FA6B
		public override string Description
		{
			get
			{
				return "WebConfig Modifications for WebApplication to run in .net 4.0";
			}
		}

		// Token: 0x0601E808 RID: 124936 RVA: 0x00A81874 File Offset: 0x00A7FA74
		public override void Upgrade()
		{
			base.Log.InfoTag(2467226U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0} to .net 4.0", new object[] { base.AppWebConfigPath }));
			if (this.EnsureNodeRemoved(base.AppWebConfig, "configuration/configSections/sectionGroup[@name='system.web.extensions']"))
			{
				base.AppWebConfigModified = true;
			}
			if (this.EnsureNodeRemoved(base.AppWebConfig, "configuration/system.webServer/handlers/remove[@name='svc-Integrated']"))
			{
				base.AppWebConfigModified = true;
			}
			if (this.EnsureNodeRemoved(base.AppWebConfig, "configuration/system.webServer/handlers/add[@name='svc-Integrated']"))
			{
				base.AppWebConfigModified = true;
			}
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web");
			if (xmlNode.SelectSingleNode("httpRuntime") == null)
			{
				xmlNode.InsertAfter(base.AppWebConfig.CreateElement("httpRuntime"), null);
			}
			if (this.EnsureAttribute(base.AppWebConfig, "configuration/system.web/httpRuntime", "requestValidationMode", "2.0"))
			{
				base.AppWebConfigModified = true;
			}
			if (this.EnsureAttribute(base.AppWebConfig, "configuration/system.web/pages", "clientIDMode", "AutoID"))
			{
				base.AppWebConfigModified = true;
			}
			if (this.EnsureAttribute(base.AppWebConfig, "configuration/system.web/trust", "legacyCasModel", "true"))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E809 RID: 124937 RVA: 0x00A819A4 File Offset: 0x00A7FBA4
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

		// Token: 0x0601E80A RID: 124938 RVA: 0x00A819CC File Offset: 0x00A7FBCC
		private bool EnsureAttribute(XmlDocument webConfig, string xPath, string attribName, string attribDefaultValue)
		{
			XmlNode xmlNode = webConfig.SelectSingleNode(xPath);
			if (xmlNode != null && xmlNode.Attributes[attribName] == null)
			{
				XmlAttribute xmlAttribute = webConfig.CreateAttribute(attribName);
				xmlAttribute.Value = attribDefaultValue;
				xmlNode.Attributes.Append(xmlAttribute);
				return true;
			}
			return false;
		}
	}
}
