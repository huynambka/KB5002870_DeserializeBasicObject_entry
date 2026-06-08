using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class Add15To16DllRedirect : SPWebConfigIisSiteAction
{
	private string namespaceUri;

	private XmlNamespaceManager nsmgr;

	private XmlNode xnAssemblyBinding;

	public override string Description => "Adds missing 15->16 assembly redirects";

	public override void Upgrade()
	{
		namespaceUri = "urn:schemas-microsoft-com:asm.v1";
		nsmgr = new XmlNamespaceManager(base.AppWebConfig.NameTable);
		nsmgr.AddNamespace("msasm", namespaceUri);
		xnAssemblyBinding = base.AppWebConfig.SelectSingleNode("//msasm:assemblyBinding", nsmgr);
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.AddGallery.Server", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.ApplicationPages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.ApplicationPages.Administration", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.OleDb", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.SoapPT", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.Sts", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.XmlUrl", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.intl", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Library", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.Office.Policy.Pages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.Office.Workflow.EastAsianApproval.ApplicationPages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		LookupAndCreateDependentAssemblyNode("Microsoft.GroupBoard.EnhancedGroup.ApplicationPages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		if (SPGlobal.IsSPO)
		{
			LookupAndCreateDependentAssemblyNode("Microsoft.Online.SharePoint.IdentityModel", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
		}
	}

	private void LookupAndCreateDependentAssemblyNode(string name, string publicKeyToken, string oldVersion, string newVersion)
	{
		string xpath = string.Format(CultureInfo.InvariantCulture, "//msasm:dependentAssembly[(msasm:assemblyIdentity[@name='{0}' and not(@culture)]) and (msasm:bindingRedirect[@oldVersion='{1}']) ]", new object[2] { name, oldVersion });
		XmlNodeList xmlNodeList = xnAssemblyBinding.SelectNodes(xpath, nsmgr);
		base.Log.DebugTag(16777237u, string.Format(CultureInfo.InvariantCulture, "Remove {0} Node [name='{1}' and oldVersion='{2}'].", new object[3] { xmlNodeList.Count, name, oldVersion }));
		foreach (XmlNode item in xmlNodeList)
		{
			xnAssemblyBinding.RemoveChild(item);
			_ = base.AppWebConfigModified;
			base.AppWebConfigModified = true;
		}
		xpath = string.Format(CultureInfo.InvariantCulture, "//msasm:dependentAssembly[(msasm:assemblyIdentity[@name='{0}']) and (msasm:bindingRedirect[@oldVersion='{1}']) ]", new object[2] { name, oldVersion });
		XmlNode xmlNode = xnAssemblyBinding.SelectSingleNode(xpath, nsmgr);
		if (xmlNode == null)
		{
			base.Log.DebugTag(17884310u, string.Format(CultureInfo.InvariantCulture, "Node [name='{0}' and oldVersion='{1}'] does not exist, will create and append.", new object[2] { name, oldVersion }));
			xnAssemblyBinding.AppendChild(CreateDependentAssemblyNode(base.AppWebConfig, name, publicKeyToken, oldVersion, newVersion));
			_ = base.AppWebConfigModified;
			base.AppWebConfigModified = true;
		}
		else
		{
			base.Log.DebugTag(16777238u, string.Format(CultureInfo.InvariantCulture, "Node [name='{0}' and oldVersion='{1}'] exists, skip.", new object[2] { name, oldVersion }));
		}
	}

	private XmlNode CreateDependentAssemblyNode(XmlDocument xd, string name, string publicKeyToken, string oldVersion, string newVersion)
	{
		XmlNode xmlNode = xd.CreateElement("dependentAssembly", namespaceUri);
		XmlNode xmlNode2 = xmlNode.AppendChild(xd.CreateElement("assemblyIdentity", namespaceUri));
		xmlNode2.Attributes.Append(xd.CreateAttribute("name")).Value = name;
		xmlNode2.Attributes.Append(xd.CreateAttribute("publicKeyToken")).Value = publicKeyToken;
		xmlNode2.Attributes.Append(xd.CreateAttribute("culture")).Value = "neutral";
		XmlNode xmlNode3 = xmlNode.AppendChild(xd.CreateElement("bindingRedirect", namespaceUri));
		xmlNode3.Attributes.Append(xd.CreateAttribute("oldVersion")).Value = oldVersion;
		xmlNode3.Attributes.Append(xd.CreateAttribute("newVersion")).Value = newVersion;
		return xmlNode;
	}
}
