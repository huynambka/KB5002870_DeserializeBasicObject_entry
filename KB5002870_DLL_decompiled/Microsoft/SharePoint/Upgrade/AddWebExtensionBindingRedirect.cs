using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.22.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class AddWebExtensionBindingRedirect : SPWebConfigIisSiteAction
{
	public override string Description => "Adds the a binding redirect for the System.Web.Extensions v3.5 dll.";

	public override void Upgrade()
	{
		string text = "urn:schemas-microsoft-com:asm.v1";
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(base.AppWebConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", text);
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("//msasm:dependentAssembly/msasm:assemblyIdentity[@name='System.Web.Extensions']", xmlNamespaceManager);
		if (xmlNode2 == null)
		{
			xmlNode.AppendChild(CreateDependentAssemblyNode(base.AppWebConfig, text, "System.Web.Extensions", "31bf3856ad364e35", "1.0.0.0-1.1.0.0", "4.0.0.0"));
			base.AppWebConfigModified = true;
		}
	}

	private static XmlNode CreateDependentAssemblyNode(XmlDocument xd, string namespaceUri, string name, string publicKeyToken, string oldVersion, string newVersion)
	{
		XmlNode xmlNode = xd.CreateElement("dependentAssembly", namespaceUri);
		XmlNode xmlNode2 = xmlNode.AppendChild(xd.CreateElement("assemblyIdentity", namespaceUri));
		xmlNode2.Attributes.Append(xd.CreateAttribute("name")).Value = name;
		xmlNode2.Attributes.Append(xd.CreateAttribute("publicKeyToken")).Value = publicKeyToken;
		XmlNode xmlNode3 = xmlNode.AppendChild(xd.CreateElement("bindingRedirect", namespaceUri));
		xmlNode3.Attributes.Append(xd.CreateAttribute("oldVersion")).Value = oldVersion;
		xmlNode3.Attributes.Append(xd.CreateAttribute("newVersion")).Value = newVersion;
		return xmlNode;
	}
}
