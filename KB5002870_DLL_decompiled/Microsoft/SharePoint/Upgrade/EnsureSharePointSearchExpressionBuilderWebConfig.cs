using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.17.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
internal class EnsureSharePointSearchExpressionBuilderWebConfig : SPWebConfigIisSiteAction
{
	private const string MicrosoftSharePointSearchAssembly = "<add assembly=\"Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";

	private const string MicrosoftSharePointSearchSatelliteResources = "<add expressionPrefix=\"SatelliteResources\" type=\"Microsoft.SharePoint.Search.SPSatelliteResourceExpressionBuilder, Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";

	public override string Description => "Ensure Microsoft.SharePoint.Search.dll related configuration in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467222u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (EnsureEntry(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
		if (EnsureExpressionBuildersEntry(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	private static bool EnsureEntry(XmlDocument webConfig)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.web/compilation/assemblies/add[@assembly='Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']");
		if (xmlNode != null)
		{
			return false;
		}
		Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/assemblies", webConfig, "<add assembly=\"Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />");
		return true;
	}

	private static bool EnsureExpressionBuildersEntry(XmlDocument webConfig)
	{
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.web/compilation/expressionBuilders/add[@expressionPrefix='SatelliteResources']");
		if (xmlNode != null)
		{
			return false;
		}
		Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/expressionBuilders", webConfig, "<add expressionPrefix=\"SatelliteResources\" type=\"Microsoft.SharePoint.Search.SPSatelliteResourceExpressionBuilder, Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />");
		return true;
	}
}
