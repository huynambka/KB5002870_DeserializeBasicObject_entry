using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.9.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class RemoveExcelWebUIWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Remove Microsoft.Office.Excel.WebUI.Internal reference in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(19232904u, string.Format(CultureInfo.InvariantCulture, "Remove Microsoft.Office.Excel.WebUI.Internal reference in web.config. {0}", new object[1] { base.AppWebConfigPath }));
		if (RemoveExcelWebUIEntries(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
		if (RemoveExcelWebUIAssemblyBinding(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	public static bool RemoveExcelWebUIEntries(XmlDocument webConfig)
	{
		bool result = false;
		string xpath = "add[@name = 'CrossDomainAjaxOptions' and @type = 'Microsoft.Office.Excel.WebUI.CrossDomainAjax, Microsoft.Office.Excel.WebUI.Internal, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode(xpath);
		if (xmlNode2 != null)
		{
			xmlNode2.Attributes["type"].Value = "Microsoft.Office.Excel.WebUI.CrossDomainAjax, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			result = true;
		}
		return result;
	}

	public static bool RemoveExcelWebUIAssemblyBinding(XmlDocument webConfig)
	{
		bool result = false;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(webConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
		XmlNode xmlNode = webConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
		string xpath = "//msasm:dependentAssembly[(msasm:assemblyIdentity[@name='Microsoft.Office.Excel.WebUI.Internal'])]";
		XmlNodeList xmlNodeList = xmlNode.SelectNodes(xpath, xmlNamespaceManager);
		if (xmlNodeList.Count > 0)
		{
			result = true;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			xmlNode.RemoveChild(item);
		}
		return result;
	}
}
