using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F4 RID: 12788
	[TargetSchemaVersion("4.0.6.0", FromBuild = "12.0.0.4518", ToBuild = "13.0.1916.1000")]
	internal class UpgradeSessionStateInAdminWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D76 RID: 40310
		// (get) Token: 0x0601E7BA RID: 124858 RVA: 0x00A7FD70 File Offset: 0x00A7DF70
		public override string Description
		{
			get
			{
				return "Add the SessionState (InProc Mode) element in the admin web config and ensure session state is enabled";
			}
		}

		// Token: 0x0601E7BB RID: 124859 RVA: 0x00A7FD78 File Offset: 0x00A7DF78
		public override void Upgrade()
		{
			if (base.WebApplication is SPAdministrationWebApplication)
			{
				base.Log.InfoTag(2467162U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
				if (this.EnsureSessionStateIsEnabled(base.AppWebConfig))
				{
					base.AppWebConfigModified = true;
				}
			}
		}

		// Token: 0x0601E7BC RID: 124860 RVA: 0x00A7FDD8 File Offset: 0x00A7DFD8
		private bool EnsureSessionStateIsEnabled(XmlDocument xmlDoc)
		{
			bool flag = false;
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
						flag = true;
					}
					else if (!"true".Equals(xmlAttribute.Value))
					{
						xmlAttribute.Value = "true";
						flag = true;
					}
				}
				if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "Session"))
				{
					base.Log.InfoTag(2467163U, "Added the entry to remove the Session module.");
					base.AppWebConfigModified = true;
				}
				if (xmlDoc.SelectSingleNode("configuration/system.webServer/modules/add[@name=\"Session\"]") == null)
				{
					XmlNode xmlNode3 = xmlDoc.SelectSingleNode("configuration/system.webServer/modules");
					if (xmlNode3 != null)
					{
						XmlNode xmlNode4 = xmlDoc.CreateNode(XmlNodeType.Element, "add", null);
						XmlAttribute xmlAttribute2 = xmlDoc.CreateAttribute("name");
						xmlAttribute2.Value = "Session";
						xmlNode4.Attributes.Append(xmlAttribute2);
						XmlAttribute xmlAttribute3 = xmlDoc.CreateAttribute("type");
						xmlAttribute3.Value = "System.Web.SessionState.SessionStateModule";
						xmlNode4.Attributes.Append(xmlAttribute3);
						xmlNode3.AppendChild(xmlNode4);
						flag = true;
					}
				}
				if (xmlNode.SelectSingleNode("sessionState") == null)
				{
					XmlNode xmlNode5 = xmlDoc.CreateNode(XmlNodeType.Element, "sessionState", null);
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
					flag = true;
				}
			}
			return flag;
		}
	}
}
