using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003239 RID: 12857
	[TargetSchemaVersion("16.0.26.16", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddExcelDataSetToSafeControls : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DC4 RID: 40388
		// (get) Token: 0x0601E8C3 RID: 125123 RVA: 0x00A8519C File Offset: 0x00A8339C
		public override string Description
		{
			get
			{
				return "Adding Microsoft.PerformancePoint.Scorecards.ExcelDataSet to SafeControls in web.config as unsafe.";
			}
		}

		// Token: 0x0601E8C4 RID: 125124 RVA: 0x00A851A4 File Offset: 0x00A833A4
		public override void Upgrade()
		{
			string text = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "Microsoft.PerformancePoint.Scorecards.Client, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet");
			string text2 = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "Microsoft.PerformancePoint.Scorecards.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet");
			XmlDocument appWebConfig = base.AppWebConfig;
			XmlNode xmlNode = appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.PerformancePoint.Scorecards.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet"));
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.PerformancePoint.Scorecards.Client, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet")) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text);
				base.AppWebConfigModified = true;
			}
			if (xmlNode == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text2);
				base.AppWebConfigModified = true;
			}
		}
	}
}
