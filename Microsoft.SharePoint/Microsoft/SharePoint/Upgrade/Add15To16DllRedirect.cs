using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003212 RID: 12818
	[TargetSchemaVersion("16.0.3.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class Add15To16DllRedirect : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D9D RID: 40349
		// (get) Token: 0x0601E834 RID: 124980 RVA: 0x00A82446 File Offset: 0x00A80646
		public override string Description
		{
			get
			{
				return "Adds missing 15->16 assembly redirects";
			}
		}

		// Token: 0x0601E835 RID: 124981 RVA: 0x00A82450 File Offset: 0x00A80650
		public override void Upgrade()
		{
			this.namespaceUri = "urn:schemas-microsoft-com:asm.v1";
			this.nsmgr = new XmlNamespaceManager(base.AppWebConfig.NameTable);
			this.nsmgr.AddNamespace("msasm", this.namespaceUri);
			this.xnAssemblyBinding = base.AppWebConfig.SelectSingleNode("//msasm:assemblyBinding", this.nsmgr);
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.AddGallery.Server", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.ApplicationPages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.ApplicationPages.Administration", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.OleDb", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.SoapPT", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.Sts", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Dsp.XmlUrl", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.intl", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.SharePoint.Library", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.Office.Policy.Pages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.Office.Workflow.EastAsianApproval.ApplicationPages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			this.LookupAndCreateDependentAssemblyNode("Microsoft.GroupBoard.EnhancedGroup.ApplicationPages", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			if (SPGlobal.IsSPO)
			{
				this.LookupAndCreateDependentAssemblyNode("Microsoft.Online.SharePoint.IdentityModel", "71e9bce111e9429c", "15.0.0.0", "16.0.0.0");
			}
		}

		// Token: 0x0601E836 RID: 124982 RVA: 0x00A82624 File Offset: 0x00A80824
		private void LookupAndCreateDependentAssemblyNode(string name, string publicKeyToken, string oldVersion, string newVersion)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "//msasm:dependentAssembly[(msasm:assemblyIdentity[@name='{0}' and not(@culture)]) and (msasm:bindingRedirect[@oldVersion='{1}']) ]", new object[] { name, oldVersion });
			XmlNodeList xmlNodeList = this.xnAssemblyBinding.SelectNodes(text, this.nsmgr);
			base.Log.DebugTag(16777237U, string.Format(CultureInfo.InvariantCulture, "Remove {0} Node [name='{1}' and oldVersion='{2}'].", new object[] { xmlNodeList.Count, name, oldVersion }));
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				this.xnAssemblyBinding.RemoveChild(xmlNode);
				bool appWebConfigModified = base.AppWebConfigModified;
				base.AppWebConfigModified = true;
			}
			text = string.Format(CultureInfo.InvariantCulture, "//msasm:dependentAssembly[(msasm:assemblyIdentity[@name='{0}']) and (msasm:bindingRedirect[@oldVersion='{1}']) ]", new object[] { name, oldVersion });
			if (this.xnAssemblyBinding.SelectSingleNode(text, this.nsmgr) == null)
			{
				base.Log.DebugTag(17884310U, string.Format(CultureInfo.InvariantCulture, "Node [name='{0}' and oldVersion='{1}'] does not exist, will create and append.", new object[] { name, oldVersion }));
				this.xnAssemblyBinding.AppendChild(this.CreateDependentAssemblyNode(base.AppWebConfig, name, publicKeyToken, oldVersion, newVersion));
				bool appWebConfigModified2 = base.AppWebConfigModified;
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(16777238U, string.Format(CultureInfo.InvariantCulture, "Node [name='{0}' and oldVersion='{1}'] exists, skip.", new object[] { name, oldVersion }));
		}

		// Token: 0x0601E837 RID: 124983 RVA: 0x00A827D8 File Offset: 0x00A809D8
		private XmlNode CreateDependentAssemblyNode(XmlDocument xd, string name, string publicKeyToken, string oldVersion, string newVersion)
		{
			XmlNode xmlNode = xd.CreateElement("dependentAssembly", this.namespaceUri);
			XmlNode xmlNode2 = xmlNode.AppendChild(xd.CreateElement("assemblyIdentity", this.namespaceUri));
			xmlNode2.Attributes.Append(xd.CreateAttribute("name")).Value = name;
			xmlNode2.Attributes.Append(xd.CreateAttribute("publicKeyToken")).Value = publicKeyToken;
			xmlNode2.Attributes.Append(xd.CreateAttribute("culture")).Value = "neutral";
			XmlNode xmlNode3 = xmlNode.AppendChild(xd.CreateElement("bindingRedirect", this.namespaceUri));
			xmlNode3.Attributes.Append(xd.CreateAttribute("oldVersion")).Value = oldVersion;
			xmlNode3.Attributes.Append(xd.CreateAttribute("newVersion")).Value = newVersion;
			return xmlNode;
		}

		// Token: 0x0401934C RID: 103244
		private string namespaceUri;

		// Token: 0x0401934D RID: 103245
		private XmlNamespaceManager nsmgr;

		// Token: 0x0401934E RID: 103246
		private XmlNode xnAssemblyBinding;
	}
}
