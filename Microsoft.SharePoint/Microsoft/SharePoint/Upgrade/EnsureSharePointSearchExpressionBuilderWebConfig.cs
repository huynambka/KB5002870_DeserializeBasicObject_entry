using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003200 RID: 12800
	[TargetSchemaVersion("4.0.17.0", FromBuild = "12.0.0.4518", ToBuild = "15.0.0.0")]
	internal class EnsureSharePointSearchExpressionBuilderWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D89 RID: 40329
		// (get) Token: 0x0601E7F0 RID: 124912 RVA: 0x00A81409 File Offset: 0x00A7F609
		public override string Description
		{
			get
			{
				return "Ensure Microsoft.SharePoint.Search.dll related configuration in web.config.";
			}
		}

		// Token: 0x0601E7F1 RID: 124913 RVA: 0x00A81410 File Offset: 0x00A7F610
		public override void Upgrade()
		{
			base.Log.InfoTag(2467222U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (EnsureSharePointSearchExpressionBuilderWebConfig.EnsureEntry(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
			if (EnsureSharePointSearchExpressionBuilderWebConfig.EnsureExpressionBuildersEntry(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7F2 RID: 124914 RVA: 0x00A81478 File Offset: 0x00A7F678
		private static bool EnsureEntry(XmlDocument webConfig)
		{
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.web/compilation/assemblies/add[@assembly='Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']");
			if (xmlNode != null)
			{
				return false;
			}
			SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/assemblies", webConfig, "<add assembly=\"Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />");
			return true;
		}

		// Token: 0x0601E7F3 RID: 124915 RVA: 0x00A814A8 File Offset: 0x00A7F6A8
		private static bool EnsureExpressionBuildersEntry(XmlDocument webConfig)
		{
			XmlNode xmlNode = webConfig.SelectSingleNode("configuration/system.web/compilation/expressionBuilders/add[@expressionPrefix='SatelliteResources']");
			if (xmlNode != null)
			{
				return false;
			}
			SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/expressionBuilders", webConfig, "<add expressionPrefix=\"SatelliteResources\" type=\"Microsoft.SharePoint.Search.SPSatelliteResourceExpressionBuilder, Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />");
			return true;
		}

		// Token: 0x04019339 RID: 103225
		private const string MicrosoftSharePointSearchAssembly = "<add assembly=\"Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";

		// Token: 0x0401933A RID: 103226
		private const string MicrosoftSharePointSearchSatelliteResources = "<add expressionPrefix=\"SatelliteResources\" type=\"Microsoft.SharePoint.Search.SPSatelliteResourceExpressionBuilder, Microsoft.SharePoint.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";
	}
}
