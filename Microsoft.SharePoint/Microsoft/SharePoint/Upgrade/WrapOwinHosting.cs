using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003222 RID: 12834
	[TargetSchemaVersion("16.0.19.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class WrapOwinHosting : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DAD RID: 40365
		// (get) Token: 0x0601E871 RID: 125041 RVA: 0x00A83655 File Offset: 0x00A81855
		public override string Description
		{
			get
			{
				return "Wrap the Owin startup class on the WSS site.";
			}
		}

		// Token: 0x0601E872 RID: 125042 RVA: 0x00A8365C File Offset: 0x00A8185C
		public override void Upgrade()
		{
			base.Log.InfoTag(22814731U, this.Description + " {0}", new object[] { base.AppWebConfigPath });
			this.UpdateOwinAppStartupSettingIfNecessary();
		}

		// Token: 0x0601E873 RID: 125043 RVA: 0x00A836A0 File Offset: 0x00A818A0
		private void UpdateOwinAppStartupSettingIfNecessary()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("add[@key='owin:AppStartup']");
			if (xmlNode2 == null)
			{
				base.Log.DebugTag(22814732U, "appSettings entry for owin:AppStartup does not exist, will create and append.");
				xmlNode2 = base.AppWebConfig.CreateElement("add");
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("key")).Value = "owin:AppStartup";
				xmlNode2.Attributes.Append(base.AppWebConfig.CreateAttribute("value")).Value = "Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				xmlNode.AppendChild(xmlNode2);
				base.AppWebConfigModified = true;
				return;
			}
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("@value");
			if (!xmlNode3.Value.Equals("Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", StringComparison.Ordinal))
			{
				base.Log.DebugTag(22814733U, "appSettings entry for owin:AppStartup exists with old value, updating with proper value.");
				xmlNode3.Value = "Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(22814734U, "appSettings entry for owin:AppStartup already exists with proper value. Skipping.");
		}

		// Token: 0x04019354 RID: 103252
		private const string StartupClass = "Microsoft.SharePoint.Owin.Hosting.Startup, Microsoft.SharePoint.Owin.Hosting, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
	}
}
