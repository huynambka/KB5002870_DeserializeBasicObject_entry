using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003218 RID: 12824
	[TargetSchemaVersion("16.0.9.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveExcelWebUIWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA3 RID: 40355
		// (get) Token: 0x0601E84A RID: 125002 RVA: 0x00A82AB6 File Offset: 0x00A80CB6
		public override string Description
		{
			get
			{
				return "Remove Microsoft.Office.Excel.WebUI.Internal reference in web.config.";
			}
		}

		// Token: 0x0601E84B RID: 125003 RVA: 0x00A82AC0 File Offset: 0x00A80CC0
		public override void Upgrade()
		{
			base.Log.InfoTag(19232904U, string.Format(CultureInfo.InvariantCulture, "Remove Microsoft.Office.Excel.WebUI.Internal reference in web.config. {0}", new object[] { base.AppWebConfigPath }));
			if (RemoveExcelWebUIWebConfig.RemoveExcelWebUIEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
			if (RemoveExcelWebUIWebConfig.RemoveExcelWebUIAssemblyBinding(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E84C RID: 125004 RVA: 0x00A82B28 File Offset: 0x00A80D28
		public static bool RemoveExcelWebUIEntries(XmlDocument webConfig)
		{
			bool flag = false;
			string text = "add[@name = 'CrossDomainAjaxOptions' and @type = 'Microsoft.Office.Excel.WebUI.CrossDomainAjax, Microsoft.Office.Excel.WebUI.Internal, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
			if (xmlNode2 != null)
			{
				xmlNode2.Attributes["type"].Value = "Microsoft.Office.Excel.WebUI.CrossDomainAjax, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601E84D RID: 125005 RVA: 0x00A82B74 File Offset: 0x00A80D74
		public static bool RemoveExcelWebUIAssemblyBinding(XmlDocument webConfig)
		{
			bool flag = false;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode = webConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
			string text = "//msasm:dependentAssembly[(msasm:assemblyIdentity[@name='Microsoft.Office.Excel.WebUI.Internal'])]";
			XmlNodeList xmlNodeList = xmlNode.SelectNodes(text, xmlNamespaceManager);
			if (xmlNodeList.Count > 0)
			{
				flag = true;
			}
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				xmlNode.RemoveChild(xmlNode2);
			}
			return flag;
		}
	}
}
