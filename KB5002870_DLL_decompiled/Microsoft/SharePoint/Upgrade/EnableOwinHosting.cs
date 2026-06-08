using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.14.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class EnableOwinHosting : SPWebConfigIisSiteAction
{
	private const string NamespaceUri = "urn:schemas-microsoft-com:asm.v1";

	public override string Description => "Enable Owin-based service hosting on the WSS site.";

	public override void Upgrade()
	{
		base.Log.InfoTag(21587105u, Description + " {0}", base.AppWebConfigPath);
		CreateOwinCompilationAssemblyIfNecessary();
		CreateOwinAppStartupSettingIfNecessary();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(base.AppWebConfig.NameTable);
		xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
		XmlNode xnAssemblyBinding = base.AppWebConfig.SelectSingleNode("//msasm:assemblyBinding", xmlNamespaceManager);
		CreateDependentAssemblyNodeIfNecessary(xnAssemblyBinding, xmlNamespaceManager, "System.Web.Http", "31bf3856ad364e35", "0.0.0.0-5.2.3.0", "5.2.3.0");
		CreateDependentAssemblyNodeIfNecessary(xnAssemblyBinding, xmlNamespaceManager, "System.Net.Http.Formatting", "31bf3856ad364e35", "0.0.0.0-5.2.3.0", "5.2.3.0");
		CreateDependentAssemblyNodeIfNecessary(xnAssemblyBinding, xmlNamespaceManager, "Microsoft.Owin", "31bf3856ad364e35", "0.0.0.0-3.0.1.0", "3.0.1.0");
	}

	private void CreateOwinCompilationAssemblyIfNecessary()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.web/compilation/assemblies");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("//add[@assembly='Microsoft.Owin.Host.SystemWeb, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35']");
		if (xmlNode2 == null)
		{
			base.Log.DebugTag(21587106u, "Compilation assembly for Microsoft.Owin.Host.SystemWeb does not exist, will create and append.");
			xmlNode2 = base.AppWebConfig.CreateElement("add");
			xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("assembly")).Value = "Microsoft.Owin.Host.SystemWeb, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";
			xmlNode.AppendChild(xmlNode2);
			base.AppWebConfigModified = true;
		}
		else
		{
			base.Log.DebugTag(21587107u, "Compilation assembly for Microsoft.Owin.Host.SystemWeb already exists. Skipping.");
		}
	}

	private void CreateOwinAppStartupSettingIfNecessary()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("//add[@key='owin:AppStartup']");
		if (xmlNode2 == null)
		{
			base.Log.DebugTag(21587136u, "appSettings entry for owin:AppStartup does not exist, will create and append.");
			xmlNode2 = base.AppWebConfig.CreateElement("add");
			xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("key")).Value = "owin:AppStartup";
			xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("value")).Value = "Microsoft.OneDrive.Owin.Startup, Microsoft.OneDrive.Owin, Version=2.0.0.0, Culture=neutral, PublicKeyToken=6826d94a3ff89317";
			xmlNode.AppendChild(xmlNode2);
			base.AppWebConfigModified = true;
		}
		else
		{
			base.Log.DebugTag(21587137u, "appSettings entry for owin:AppStartup already exists. Skipping.");
		}
	}

	private void CreateDependentAssemblyNodeIfNecessary(XmlNode xnAssemblyBinding, XmlNamespaceManager namespaceManager, string name, string publicKeyToken, string oldVersion, string newVersion)
	{
		string xpath = $"//msasm:dependentAssembly/msasm:assemblyIdentity[@name='{name}']";
		XmlNode xmlNode = xnAssemblyBinding.SelectSingleNode(xpath, namespaceManager);
		if (xmlNode == null)
		{
			base.Log.DebugTag(21587138u, "Assembly binding [name='{0}'] does not exist, will create and append.", name);
			XmlNode xmlNode2 = base.AppWebConfig.CreateElement("dependentAssembly", "urn:schemas-microsoft-com:asm.v1");
			XmlNode xmlNode3 = xmlNode2.AppendChild(base.AppWebConfig.CreateElement("assemblyIdentity", "urn:schemas-microsoft-com:asm.v1"));
			xmlNode3.Attributes.Append(base.AppWebConfig.CreateAttribute("name")).Value = name;
			xmlNode3.Attributes.Append(base.AppWebConfig.CreateAttribute("publicKeyToken")).Value = publicKeyToken;
			xmlNode3.Attributes.Append(base.AppWebConfig.CreateAttribute("culture")).Value = "neutral";
			XmlNode xmlNode4 = xmlNode2.AppendChild(base.AppWebConfig.CreateElement("bindingRedirect", "urn:schemas-microsoft-com:asm.v1"));
			xmlNode4.Attributes.Append(base.AppWebConfig.CreateAttribute("oldVersion")).Value = oldVersion;
			xmlNode4.Attributes.Append(base.AppWebConfig.CreateAttribute("newVersion")).Value = newVersion;
			xnAssemblyBinding.AppendChild(xmlNode2);
			base.AppWebConfigModified = true;
		}
		else
		{
			base.Log.DebugTag(21587139u, "Assembly binding [name='{0}'] already exists. Skipping.", name);
		}
	}
}
