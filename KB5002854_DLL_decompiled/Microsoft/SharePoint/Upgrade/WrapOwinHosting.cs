using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.19.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class WrapOwinHosting : SPWebConfigIisSiteAction
{
	private const string StartupClass = "Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public override string Description => "Wrap the Owin startup class on the WSS site.";

	public override void Upgrade()
	{
		base.Log.InfoTag(22814731u, Description + " {0}", base.AppWebConfigPath);
		UpdateOwinAppStartupSettingIfNecessary();
	}

	private void UpdateOwinAppStartupSettingIfNecessary()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings");
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("add[@key='owin:AppStartup']");
		if (xmlNode2 == null)
		{
			base.Log.DebugTag(22814732u, "appSettings entry for owin:AppStartup does not exist, will create and append.");
			xmlNode2 = base.AppWebConfig.CreateElement("add");
			xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("key")).Value = "owin:AppStartup";
			xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("value")).Value = "Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			xmlNode.AppendChild(xmlNode2);
			base.AppWebConfigModified = true;
		}
		else
		{
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("@value");
			if (!xmlNode3.Value.Equals("Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", StringComparison.Ordinal))
			{
				base.Log.DebugTag(22814733u, "appSettings entry for owin:AppStartup exists with old value, updating with proper value.");
				xmlNode3.Value = "Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				base.AppWebConfigModified = true;
			}
			else
			{
				base.Log.DebugTag(22814734u, "appSettings entry for owin:AppStartup already exists with proper value. Skipping.");
			}
		}
	}
}
