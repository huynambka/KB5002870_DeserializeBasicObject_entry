using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003205 RID: 12805
	[TargetSchemaVersion("4.0.22.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class AddWebExtensionBindingRedirect : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D8E RID: 40334
		// (get) Token: 0x0601E803 RID: 124931 RVA: 0x00A81726 File Offset: 0x00A7F926
		public override string Description
		{
			get
			{
				return "Adds the a binding redirect for the System.Web.Extensions v3.5 dll.";
			}
		}

		// Token: 0x0601E804 RID: 124932 RVA: 0x00A81730 File Offset: 0x00A7F930
		public override void Upgrade()
		{
			string text = "urn:schemas-microsoft-com:asm.v1";
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(base.AppWebConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", text);
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
			if (xmlNode.SelectSingleNode("//msasm:dependentAssembly/msasm:assemblyIdentity[@name='System.Web.Extensions']", xmlNamespaceManager) == null)
			{
				xmlNode.AppendChild(AddWebExtensionBindingRedirect.CreateDependentAssemblyNode(base.AppWebConfig, text, "System.Web.Extensions", "31bf3856ad364e35", "1.0.0.0-1.1.0.0", "4.0.0.0"));
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E805 RID: 124933 RVA: 0x00A817B0 File Offset: 0x00A7F9B0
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
}
