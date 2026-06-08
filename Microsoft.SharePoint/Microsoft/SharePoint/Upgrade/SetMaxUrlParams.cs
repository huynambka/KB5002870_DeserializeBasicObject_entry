using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200321A RID: 12826
	[TargetSchemaVersion("16.0.11.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class SetMaxUrlParams : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA5 RID: 40357
		// (get) Token: 0x0601E852 RID: 125010 RVA: 0x00A82C35 File Offset: 0x00A80E35
		public override string Description
		{
			get
			{
				return "Increase max URL length and max query length in web.config.";
			}
		}

		// Token: 0x0601E853 RID: 125011 RVA: 0x00A82C3C File Offset: 0x00A80E3C
		public override void Upgrade()
		{
			base.Log.InfoTag(19771400U, string.Format(CultureInfo.InvariantCulture, this.Description + " {0}", new object[] { base.AppWebConfigPath }));
			if (SetMaxUrlParams.PerformUpgrade(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E854 RID: 125012 RVA: 0x00A82C98 File Offset: 0x00A80E98
		public static bool PerformUpgrade(XmlDocument webConfig)
		{
			bool flag = false;
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration");
			XmlNodeList xmlNodeList = xmlNode.SelectNodes("location");
			XmlNode xmlNode2 = null;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode3 = (XmlNode)obj;
				if (xmlNode3.Attributes["path"].Value.Equals("_api/v2.0", StringComparison.OrdinalIgnoreCase))
				{
					xmlNode2 = xmlNode3;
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
				flag = true;
			}
			XmlNode xmlNode4 = xmlNode2.SelectSingleNode("system.web");
			if (xmlNode4 == null)
			{
				xmlNode4 = webConfig.CreateElement("system.web");
				xmlNode2.AppendChild(xmlNode4);
				flag = true;
			}
			XmlNode xmlNode5 = xmlNode4.SelectSingleNode("httpRuntime");
			if (xmlNode5 == null)
			{
				xmlNode5 = webConfig.CreateElement("httpRuntime");
				xmlNode4.AppendChild(xmlNode5);
				flag = true;
			}
			XmlAttribute xmlAttribute2 = xmlNode5.Attributes["maxUrlLength"];
			if (xmlAttribute2 == null)
			{
				xmlAttribute2 = webConfig.CreateAttribute("maxUrlLength");
				xmlNode5.Attributes.Append(xmlAttribute2);
				flag = true;
			}
			if (xmlAttribute2.Value != "2048")
			{
				xmlAttribute2.Value = "2048";
				flag = true;
			}
			XmlAttribute xmlAttribute3 = xmlNode5.Attributes["maxQueryStringLength"];
			if (xmlAttribute3 == null)
			{
				xmlAttribute3 = webConfig.CreateAttribute("maxQueryStringLength");
				xmlNode5.Attributes.Append(xmlAttribute3);
				flag = true;
			}
			if (xmlAttribute3.Value != "4096")
			{
				xmlAttribute3.Value = "4096";
				flag = true;
			}
			return flag;
		}
	}
}
