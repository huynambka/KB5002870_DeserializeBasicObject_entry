using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003213 RID: 12819
	[TargetSchemaVersion("16.0.4.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RemoveAlchemyWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D9E RID: 40350
		// (get) Token: 0x0601E839 RID: 124985 RVA: 0x00A828C2 File Offset: 0x00A80AC2
		public override string Description
		{
			get
			{
				return "Ensure Alchemy reference removal in web.config.";
			}
		}

		// Token: 0x0601E83A RID: 124986 RVA: 0x00A828CC File Offset: 0x00A80ACC
		public override void Upgrade()
		{
			base.Log.InfoTag(17318916U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (RemoveAlchemyWebConfig.RemoveAlchemyEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E83B RID: 124987 RVA: 0x00A82920 File Offset: 0x00A80B20
		public static bool RemoveAlchemyEntries(XmlDocument webConfig)
		{
			bool flag = false;
			string text = "SafeControl[@Assembly='Microsoft.Office.Access.Services.Moss, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c' and @Namespace='Microsoft.Office.Access.Services.MossHost.UI' and @TypeName='MossAlchemyBootstrap']";
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/SharePoint/SafeControls");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
			if (xmlNode2 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
				flag = true;
			}
			return flag;
		}
	}
}
