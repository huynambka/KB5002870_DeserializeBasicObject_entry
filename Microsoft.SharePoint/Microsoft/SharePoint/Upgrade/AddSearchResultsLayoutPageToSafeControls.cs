using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200322C RID: 12844
	[TargetSchemaVersion("16.0.26.3", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddSearchResultsLayoutPageToSafeControls : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB7 RID: 40375
		// (get) Token: 0x0601E896 RID: 125078 RVA: 0x00A84130 File Offset: 0x00A82330
		public override string Description
		{
			get
			{
				return "Adding Microsoft.Office.Server.Search.Internal.UI.SearchResultsLayoutPage, Microsoft.Office.Server.Search.Internal.UI.SearchAdministration to SafeControls in web.config";
			}
		}

		// Token: 0x0601E897 RID: 125079 RVA: 0x00A84138 File Offset: 0x00A82338
		public override void Upgrade()
		{
			string text = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"True\" AllowRemoteDesigner=\"False\" />", "Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.Search.Internal.UI", "SearchResultsLayoutPage");
			string text2 = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"True\" AllowRemoteDesigner=\"False\" />", "Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.Search.Internal.UI", "SearchAdministration");
			string text3 = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"True\" AllowRemoteDesigner=\"False\" />", "Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.Search.Internal.UI", "SearchFarmDashboard");
			XmlDocument appWebConfig = base.AppWebConfig;
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.Search.Internal.UI", "SearchResultsLayoutPage")) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text);
				base.AppWebConfigModified = true;
			}
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.Search.Internal.UI", text2)) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text2);
				base.AppWebConfigModified = true;
			}
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.Search.Internal.UI", text3)) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text3);
				base.AppWebConfigModified = true;
			}
		}
	}
}
