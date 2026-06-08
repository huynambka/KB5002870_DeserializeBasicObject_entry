using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.16", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class AddExcelDataSetToSafeControls : SPWebConfigIisSiteAction
{
	public override string Description => "Adding Microsoft.PerformancePoint.Scorecards.ExcelDataSet to SafeControls in web.config as unsafe.";

	public override void Upgrade()
	{
		string xml = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "Microsoft.PerformancePoint.Scorecards.Client, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet");
		string xml2 = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "Microsoft.PerformancePoint.Scorecards.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet");
		XmlDocument appWebConfig = base.AppWebConfig;
		XmlNode xmlNode = appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.PerformancePoint.Scorecards.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet"));
		XmlNode xmlNode2 = appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "Microsoft.PerformancePoint.Scorecards.Client, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.PerformancePoint.Scorecards", "ExcelDataSet"));
		if (xmlNode2 == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, xml);
			base.AppWebConfigModified = true;
		}
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, xml2);
			base.AppWebConfigModified = true;
		}
	}
}
