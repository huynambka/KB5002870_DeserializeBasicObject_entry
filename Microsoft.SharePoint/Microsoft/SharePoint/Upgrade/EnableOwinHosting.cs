using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200321D RID: 12829
	[TargetSchemaVersion("16.0.14.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnableOwinHosting : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA8 RID: 40360
		// (get) Token: 0x0601E85D RID: 125021 RVA: 0x00A8305C File Offset: 0x00A8125C
		public override string Description
		{
			get
			{
				return "Enable Owin-based service hosting on the WSS site.";
			}
		}

		// Token: 0x0601E85E RID: 125022 RVA: 0x00A83064 File Offset: 0x00A81264
		public override void Upgrade()
		{
			base.Log.InfoTag(21587105U, this.Description + " {0}", new object[] { base.AppWebConfigPath });
			this.CreateOwinCompilationAssemblyIfNecessary();
			this.CreateOwinAppStartupSettingIfNecessary();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(base.AppWebConfig.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
			this.CreateDependentAssemblyNodeIfNecessary(xmlNode, xmlNamespaceManager, "System.Web.Http", "31bf3856ad364e35", "0.0.0.0-5.2.3.0", "5.2.3.0");
			this.CreateDependentAssemblyNodeIfNecessary(xmlNode, xmlNamespaceManager, "System.Net.Http.Formatting", "31bf3856ad364e35", "0.0.0.0-5.2.3.0", "5.2.3.0");
			this.CreateDependentAssemblyNodeIfNecessary(xmlNode, xmlNamespaceManager, "Microsoft.Owin", "31bf3856ad364e35", "0.0.0.0-3.0.1.0", "3.0.1.0");
		}

		// Token: 0x0601E85F RID: 125023 RVA: 0x00A83138 File Offset: 0x00A81338
		private void CreateOwinCompilationAssemblyIfNecessary()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web/compilation/assemblies");
			if (xmlNode.SelectSingleNode("//add[@assembly='Microsoft.Owin.Host.SystemWeb, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35']") == null)
			{
				base.Log.DebugTag(21587106U, "Compilation assembly for Microsoft.Owin.Host.SystemWeb does not exist, will create and append.");
				XmlNode xmlNode2 = base.AppWebConfig.CreateElement("add");
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("assembly")).Value = "Microsoft.Owin.Host.SystemWeb, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
				xmlNode.AppendChild(xmlNode2);
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(21587107U, "Compilation assembly for Microsoft.Owin.Host.SystemWeb already exists. Skipping.");
		}

		// Token: 0x0601E860 RID: 125024 RVA: 0x00A831D8 File Offset: 0x00A813D8
		private void CreateOwinAppStartupSettingIfNecessary()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings");
			if (xmlNode.SelectSingleNode("//add[@key='owin:AppStartup']") == null)
			{
				base.Log.DebugTag(21587136U, "appSettings entry for owin:AppStartup does not exist, will create and append.");
				XmlNode xmlNode2 = base.AppWebConfig.CreateElement("add");
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("key")).Value = "owin:AppStartup";
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("value")).Value = "Microsoft.OneDrive.Owin.Startup, Microsoft.OneDrive.Owin, Version=2.0.0.0, Culture=neutral, PublicKeyToken=6826d94a3ff89317";
				xmlNode.AppendChild(xmlNode2);
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(21587137U, "appSettings entry for owin:AppStartup already exists. Skipping.");
		}

		// Token: 0x0601E861 RID: 125025 RVA: 0x00A832A0 File Offset: 0x00A814A0
		private void CreateDependentAssemblyNodeIfNecessary(XmlNode xnAssemblyBinding, XmlNamespaceManager namespaceManager, string name, string publicKeyToken, string oldVersion, string newVersion)
		{
			string text = string.Format("//msasm:dependentAssembly/msasm:assemblyIdentity[@name='{0}']", name);
			if (xnAssemblyBinding.SelectSingleNode(text, namespaceManager) == null)
			{
				base.Log.DebugTag(21587138U, "Assembly binding [name='{0}'] does not exist, will create and append.", new object[] { name });
				XmlNode xmlNode = base.AppWebConfig.CreateElement("dependentAssembly", "urn:schemas-microsoft-com:asm.v1");
				XmlNode xmlNode2 = xmlNode.AppendChild(base.AppWebConfig.CreateElement("assemblyIdentity", "urn:schemas-microsoft-com:asm.v1"));
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("name")).Value = name;
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("publicKeyToken")).Value = publicKeyToken;
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("culture")).Value = "neutral";
				XmlNode xmlNode3 = xmlNode.AppendChild(base.AppWebConfig.CreateElement("bindingRedirect", "urn:schemas-microsoft-com:asm.v1"));
				xmlNode3.Attributes.Append(base.AppWebConfig.CreateAttribute("oldVersion")).Value = oldVersion;
				xmlNode3.Attributes.Append(base.AppWebConfig.CreateAttribute("newVersion")).Value = newVersion;
				xnAssemblyBinding.AppendChild(xmlNode);
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(21587139U, "Assembly binding [name='{0}'] already exists. Skipping.", new object[] { name });
		}

		// Token: 0x0401934F RID: 103247
		private const string NamespaceUri = "urn:schemas-microsoft-com:asm.v1";
	}
}
