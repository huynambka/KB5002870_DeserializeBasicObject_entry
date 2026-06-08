using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003220 RID: 12832
	[TargetSchemaVersion("16.0.17.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class SetMaxUrlParams400 : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DAB RID: 40363
		// (get) Token: 0x0601E869 RID: 125033 RVA: 0x00A834AF File Offset: 0x00A816AF
		public override string Description
		{
			get
			{
				return "Increase max URL length and relax url to file mapping setting in web.config.";
			}
		}

		// Token: 0x0601E86A RID: 125034 RVA: 0x00A834B8 File Offset: 0x00A816B8
		public override void Upgrade()
		{
			base.Log.InfoTag(22390041U, string.Format(CultureInfo.InvariantCulture, this.Description + " {0}", new object[] { base.AppWebConfigPath }));
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web");
			if (xmlNode.SelectSingleNode("httpRuntime") == null)
			{
				xmlNode.InsertAfter(base.AppWebConfig.CreateElement("httpRuntime"), null);
			}
			if (this.EnsureAttribute(base.AppWebConfig, "configuration/system.web/httpRuntime", "maxUrlLength", 401.ToString(CultureInfo.InvariantCulture)))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E86B RID: 125035 RVA: 0x00A83568 File Offset: 0x00A81768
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
