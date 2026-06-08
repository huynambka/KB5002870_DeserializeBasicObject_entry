using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003230 RID: 12848
	[TargetSchemaVersion("16.0.26.7", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddXLMNSAttributeToDependentAssemblies : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DBB RID: 40379
		// (get) Token: 0x0601E8A3 RID: 125091 RVA: 0x00A84449 File Offset: 0x00A82649
		public override string Description
		{
			get
			{
				return "Adding xlmns attribute to dependent Assemblies in web.config";
			}
		}

		// Token: 0x0601E8A4 RID: 125092 RVA: 0x00A84450 File Offset: 0x00A82650
		public override void Upgrade()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/runtime");
			if (xmlNode == null)
			{
				return;
			}
			string text = "//msasm:dependentAssembly";
			string text2 = "urn:schemas-microsoft-com:asm.v1";
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(base.AppWebConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", text2);
			XmlNodeList xmlNodeList = xmlNode.SelectNodes(text, xmlNamespaceManager);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				if (xmlNode2.Attributes["xmlns"] == null)
				{
					XmlAttribute xmlAttribute = base.AppWebConfig.CreateAttribute("xmlns");
					xmlAttribute.Value = text2;
					xmlNode2.Attributes.Append(xmlAttribute);
				}
			}
		}
	}
}
