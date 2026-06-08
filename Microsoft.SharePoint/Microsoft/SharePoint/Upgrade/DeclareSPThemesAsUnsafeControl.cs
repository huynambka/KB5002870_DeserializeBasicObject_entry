using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003235 RID: 12853
	[TargetSchemaVersion("16.0.26.12", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class DeclareSPThemesAsUnsafeControl : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DC0 RID: 40384
		// (get) Token: 0x0601E8B7 RID: 125111 RVA: 0x00A84DD4 File Offset: 0x00A82FD4
		public override string Description
		{
			get
			{
				return "Declare Microsoft.SharePoint.ApplicationPages.SPThemes as unsafe control in SafeControls in web.config";
			}
		}

		// Token: 0x0601E8B8 RID: 125112 RVA: 0x00A84DDC File Offset: 0x00A82FDC
		public override void Upgrade()
		{
			base.Log.InfoTag(2115022U, string.Format(CultureInfo.InvariantCulture, "Declare Microsoft.SharePoint.ApplicationPages.SPThemes as unsafe control in SafeControls in web.config. {0}", new object[] { base.AppWebConfigPath }));
			string text = "SafeControl[@TypeName = 'SPThemes' and @Namespace = 'Microsoft.SharePoint.ApplicationPages' and @Assembly = 'Microsoft.SharePoint.ApplicationPages, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']";
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/SharePoint/SafeControls");
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(text);
			if (xmlNode2 != null && xmlNode2.Attributes != null && xmlNode2.Attributes["Safe"] != null)
			{
				xmlNode2.Attributes["Safe"].Value = "False";
				base.AppWebConfigModified = true;
			}
		}
	}
}
