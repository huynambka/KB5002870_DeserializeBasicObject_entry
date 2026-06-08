using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003214 RID: 12820
	[TargetSchemaVersion("16.0.5.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveAppDataWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D9F RID: 40351
		// (get) Token: 0x0601E83D RID: 124989 RVA: 0x00A8295F File Offset: 0x00A80B5F
		public override string Description
		{
			get
			{
				return "Ensure AppData reference removal in web.config.";
			}
		}

		// Token: 0x0601E83E RID: 124990 RVA: 0x00A82968 File Offset: 0x00A80B68
		public override void Upgrade()
		{
			base.Log.InfoTag(17318917U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (RemoveAppDataWebConfig.RemoveAppDataEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E83F RID: 124991 RVA: 0x00A829BC File Offset: 0x00A80BBC
		public static bool RemoveAppDataEntries(XmlDocument webConfig)
		{
			bool flag = false;
			string text = "add[@key='MS.AppData.ServiceHostType' and @value='Microsoft.Online.AppData.Access.AccessServiceHost, Microsoft.Online.AppData.Access, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
			string text2 = "add[@key='MS.AppData.AccessAppHostType' and @value='Microsoft.Online.AppData.Access.SharePointAppHost.AppHost, Microsoft.Online.AppData.Access.SharePointAppHost, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/appSettings");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
			XmlNode xmlNode3 = xmlNode.SelectSingleNode(text2);
			if (xmlNode2 != null && xmlNode3 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
				xmlNode.RemoveChild(xmlNode3);
				flag = true;
			}
			return flag;
		}
	}
}
