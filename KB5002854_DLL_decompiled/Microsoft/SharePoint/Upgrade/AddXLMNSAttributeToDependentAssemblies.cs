using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.7", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddXLMNSAttributeToDependentAssemblies : SPWebConfigIisSiteAction
{
	public override string Description => "Adding xlmns attribute to dependent Assemblies in web.config";

	public override void Upgrade()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/runtime");
		if (xmlNode == null)
		{
			return;
		}
		string xpath = "//msasm:dependentAssembly";
		string text = "urn:schemas-microsoft-com:asm.v1";
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(base.AppWebConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", text);
		XmlNodeList xmlNodeList = xmlNode.SelectNodes(xpath, xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["xmlns"];
			if (xmlAttribute == null)
			{
				xmlAttribute = base.AppWebConfig.CreateAttribute("xmlns");
				xmlAttribute.Value = text;
				item.Attributes.Append(xmlAttribute);
			}
		}
	}
}
