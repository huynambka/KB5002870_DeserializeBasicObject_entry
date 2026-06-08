using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200321C RID: 12828
	[TargetSchemaVersion("16.0.13.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveJsonHandlerForVroom : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA7 RID: 40359
		// (get) Token: 0x0601E859 RID: 125017 RVA: 0x00A82EE2 File Offset: 0x00A810E2
		public override string Description
		{
			get
			{
				return "Disable JSONHandlerFactory for Vroom scenarios";
			}
		}

		// Token: 0x0601E85A RID: 125018 RVA: 0x00A82EEC File Offset: 0x00A810EC
		public override void Upgrade()
		{
			base.Log.InfoTag(21528668U, string.Format(CultureInfo.InvariantCulture, this.Description + " {0}", new object[] { base.AppWebConfigPath }));
			if (RemoveJsonHandlerForVroom.PerformUpgrade(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E85B RID: 125019 RVA: 0x00A82F48 File Offset: 0x00A81148
		public static bool PerformUpgrade(XmlDocument webConfig)
		{
			bool flag = false;
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("location[@path='_vti_bin/client.svc/v2.0']");
			if (xmlNode2 == null)
			{
				XmlAttribute xmlAttribute = webConfig.CreateAttribute("path");
				xmlAttribute.Value = "_vti_bin/client.svc/v2.0";
				xmlNode2 = webConfig.CreateElement("location");
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlNode.AppendChild(xmlNode2);
				flag = true;
			}
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("system.webServer");
			if (xmlNode3 == null)
			{
				xmlNode3 = webConfig.CreateElement("system.webServer");
				xmlNode2.AppendChild(xmlNode3);
				flag = true;
			}
			XmlNode xmlNode4 = xmlNode3.SelectSingleNode("handlers");
			if (xmlNode4 == null)
			{
				xmlNode4 = webConfig.CreateElement("handlers");
				xmlNode3.AppendChild(xmlNode4);
				flag = true;
			}
			if (xmlNode4.SelectSingleNode("remove[@name='JSONHandlerFactory']") == null)
			{
				XmlAttribute xmlAttribute2 = webConfig.CreateAttribute("name");
				xmlAttribute2.Value = "JSONHandlerFactory";
				XmlNode xmlNode5 = webConfig.CreateElement("remove");
				xmlNode5.Attributes.Append(xmlAttribute2);
				xmlNode4.AppendChild(xmlNode5);
				flag = true;
			}
			return flag;
		}
	}
}
