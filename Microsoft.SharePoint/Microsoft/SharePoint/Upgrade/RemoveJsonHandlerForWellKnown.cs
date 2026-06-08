using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003224 RID: 12836
	[TargetSchemaVersion("16.0.21.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveJsonHandlerForWellKnown : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DAF RID: 40367
		// (get) Token: 0x0601E87A RID: 125050 RVA: 0x00A83A19 File Offset: 0x00A81C19
		public override string Description
		{
			get
			{
				return "Disable JSONHandlerFactory for /.well-known/ resources";
			}
		}

		// Token: 0x0601E87B RID: 125051 RVA: 0x00A83A20 File Offset: 0x00A81C20
		public override void Upgrade()
		{
			base.Log.InfoTag(23627085U, string.Format(CultureInfo.InvariantCulture, this.Description + " {0}", new object[] { base.AppWebConfigPath }));
			if (RemoveJsonHandlerForWellKnown.PerformUpgrade(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E87C RID: 125052 RVA: 0x00A83A7C File Offset: 0x00A81C7C
		public static bool PerformUpgrade(XmlDocument webConfig)
		{
			bool flag = false;
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("location[@path='_layouts/15/wellknown.ashx']");
			if (xmlNode2 == null)
			{
				XmlAttribute xmlAttribute = webConfig.CreateAttribute("path");
				xmlAttribute.Value = "_layouts/15/wellknown.ashx";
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
