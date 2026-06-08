using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200322E RID: 12846
	[TargetSchemaVersion("16.0.26.5", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddSPThemesToSafeControls : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB9 RID: 40377
		// (get) Token: 0x0601E89C RID: 125084 RVA: 0x00A842B8 File Offset: 0x00A824B8
		public override string Description
		{
			get
			{
				return "Adding Microsoft.SharePoint.ApplicationPages.SPThemes to SafeControls in web.config as a disallowed RemoteDesigner and SafeAgainstScript Control.";
			}
		}

		// Token: 0x0601E89D RID: 125085 RVA: 0x00A842C0 File Offset: 0x00A824C0
		public override void Upgrade()
		{
			string text = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"True\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "Microsoft.SharePoint.ApplicationPages, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.SharePoint.ApplicationPages", "SPThemes");
			XmlDocument appWebConfig = base.AppWebConfig;
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.SharePoint.ApplicationPages, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.SharePoint.ApplicationPages", "SPThemes")) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text);
				base.AppWebConfigModified = true;
			}
		}
	}
}
