using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class KillSwitchControl
{
	private static readonly Guid SubstrateSearchAuthLatencyKillSwitchGuid = new Guid("9189B9CB-EDFF-4C28-999F-26A61285D208");

	private static readonly Guid SubstrateSearchBypassEdgeKillSwitchGuid = new Guid("7F9A0DB7-754F-4452-A6E6-9C2E6D568CAA");

	private static readonly Guid SubstrateSearchClientFunctionDetailKillSwitchGuid = new Guid("68F3A935-6A26-4A8F-A537-AC1AADF17975");

	private static readonly Guid SubstrateSearchDisableCustomEndpointsInputKillSwitchGuid = new Guid("6A3D77BE-3919-4DDA-BA5C-38417CC31EA8");

	private static readonly Guid SubstrateSearchMdsLoggingKillSwitchGuid = new Guid("6A253ED5-B2AC-44F0-9407-80DFA09DEF6D");

	private static readonly Guid SubstrateSearchDiagnosticsExtractionGuid = new Guid("290C61EF-7A47-42A9-AD1E-1723054E082D");

	private static readonly Guid SubstrateSearchDisableExtendedOneDriveEchoingKillSwitchGuid = new Guid("1150E033-E1C9-4CB4-852E-FB59B1552637");

	private static readonly Guid SubstrateSearchDisableFieldsParameterKillSwitchGuid = new Guid("7A319201-DB2E-4671-80DD-ED55E665F386");

	private static readonly Guid SubstrateSearchDisablePreviewUrlPropertiesKillSwitchGuid = new Guid("A807C29B-A5B9-46CE-ACD3-C730E78B40CC");

	private static readonly Guid SubstrateSearchDisableScenarioKillSwitchGuid = new Guid("49DEA58D-04C2-4AF8-BBAF-33D6BFE2DE52");

	private static readonly Guid SubstrateSearchDisableSkipAppOnlyKillSwitchGuid = new Guid("4DA32AF0-FDA1-486D-A3EA-4D9F89E13A58");

	private static readonly Guid SubstrateSearchDisableSPHomeEchoingKillSwitchGuid = new Guid("84B1BDAF-ED3C-4269-BEBF-BE013980734D");

	private static readonly Guid SubstrateSearchExtraVariantConfigurationSnapshotContextKillSwitchGuid = new Guid("579DA4DB-82FD-4DA1-8471-B9B1A1624FB5");

	private static readonly Guid SubstrateSearchFixTotalRowsKillSwitchGuid = new Guid("A7F75AAA-EFEF-4C53-BBEC-3B7107BDE3FF");

	private static readonly Guid SubstrateSearchOdbWarmUpKillSwitchGuid = new Guid("D20A2DE1-5CAC-4166-9E51-1D19312E7844");

	private static readonly Guid SubstrateSearchPersonalRelevanceContextKillSwitchGuid = new Guid("85662AB8-3F87-4DE3-881E-413FB8A0213E");

	private static readonly Guid SubstrateSearchPersonalRelevancePartialHandlingKillSwitchGuid = new Guid("AC885F31-454B-4DCE-A1B5-788928E641B0");

	private static readonly Guid SubstrateSearchPropertyMapperErrorHandlingKillSwitchGuid = new Guid("60EBCBA3-E453-42B4-816C-9201AD501CAB");

	private static readonly Guid SubstrateSearchPropertyUpdateKillSwitchGuid = new Guid("5994DED9-EA7A-4A57-8E2A-9387E075C869");

	private static readonly Guid SubstrateSearchRefererKillswitchGuid = new Guid("41FBC7C1-E752-4C75-9B40-628A35589266");

	private static readonly Guid SubstrateSearchReliabilityMonitorKillSwitchGuid = new Guid("00F458B5-CA60-4C06-8D81-BF1CFDD9FDB4");

	private static readonly Guid SubstrateSearchSetTcpKeepAlivesKillSwitchGuid = new Guid("1195B0B8-CDEC-4FC9-BAA1-66F90F03D5B7");

	private static readonly Guid SubstrateSearchDisableSetDefaultSortPropertyKillSwitchGuid = new Guid("E394115B-71D2-4C43-B916-B17126D7EDF6");

	private static readonly Guid SubstrateSearchValidateRankingModelKillSwitchGuid = new Guid("85717F1C-FD70-4485-BAF8-5C57489F6831");

	private static readonly Guid SubstrateSearchXAnchorMailboxKillSwitchGuid = new Guid("416922CE-E67C-4B0E-814C-4EBAE335C89D");

	private static readonly Guid SubstrateSearchUserModeDetectionKillSwitchGuid = new Guid("BB9B9BDB-2045-4A10-B685-D2D4EBF13F6D");

	internal static bool SubstrateSearchDiagnosticsExtraction => IsActivated(SubstrateSearchDiagnosticsExtractionGuid, "11/8/2017", "SubstrateSearchDiagnosticsExtraction");

	internal static bool SubstrateSearchReliabilityMonitorKillSwitch => IsActivated(SubstrateSearchReliabilityMonitorKillSwitchGuid, "10/4/2017", "SubstrateSearchReliabilityMonitorKillSwitch");

	internal static bool SubstrateSearchSetTcpKeepAlives => IsActivated(SubstrateSearchSetTcpKeepAlivesKillSwitchGuid, "20/11/2017", "SubstrateSearchSetTcpKeepAlives");

	internal static bool SubstrateSearchValidateRankingModel => IsActivated(SubstrateSearchValidateRankingModelKillSwitchGuid, "10/16/2017", "SubstrateSearchValidateRankingModel");

	internal static bool SubstrateSearchDisableSkipAppOnly => IsActivated(SubstrateSearchDisableSkipAppOnlyKillSwitchGuid, "23/10/2017", "SubstrateSearchDisableSkipAppOnly");

	internal static bool SubstrateSearchBypassEdge => IsActivated(SubstrateSearchBypassEdgeKillSwitchGuid, "23/10/2017", "SubstrateSearchBypassEdge");

	internal static bool SubstrateSearchXAnchorMailbox => IsActivated(SubstrateSearchXAnchorMailboxKillSwitchGuid, "23/10/2017", "SubstrateSearchXAnchorMailbox");

	internal static bool SubstrateSearchExtraVariantConfigurationSnapshotContext => IsActivated(SubstrateSearchExtraVariantConfigurationSnapshotContextKillSwitchGuid, "26/10/2017", "SubstrateSearchExtraVariantConfigurationSnapshotContext");

	internal static bool SubstrateSearchOdbWarmUp => IsActivated(SubstrateSearchOdbWarmUpKillSwitchGuid, "27/10/2017", "SubstrateSearchOdbWarmUp");

	internal static bool SubstrateSearchPersonalRelevanceContext => IsActivated(SubstrateSearchPersonalRelevanceContextKillSwitchGuid, "9/1/2018", "SubstrateSearchPersonalRelevanceContext");

	internal static bool SubstrateSearchReferer => IsActivated(SubstrateSearchRefererKillswitchGuid, "27/10/2017", "SubstrateSearchReferer");

	internal static bool SubstrateSearchAuthLatency => IsActivated(SubstrateSearchAuthLatencyKillSwitchGuid, "7/11/2017", "SubstrateSearchAuthLatency");

	internal static bool SubstrateSearchMdsLogging => IsActivated(SubstrateSearchMdsLoggingKillSwitchGuid, "7/11/2017", "SubstrateSearchMdsLogging");

	internal static bool SubstrateSearchDisableFieldsParameter => IsActivated(SubstrateSearchDisableFieldsParameterKillSwitchGuid, "15/11/2017", "SubstrateSearchDisableFieldsParameter");

	internal static bool SubstrateSearchDisablePreviewUrlProperties => IsActivated(SubstrateSearchDisablePreviewUrlPropertiesKillSwitchGuid, "15/11/2017", "SubstrateSearchDisablePreviewUrlProperties");

	internal static bool SubstrateSearchDisableExtendedOneDriveEchoing => IsActivated(SubstrateSearchDisableExtendedOneDriveEchoingKillSwitchGuid, "22/11/2017", "SubstrateSearchDisableExtendedOneDriveEchoing");

	internal static bool SubstrateSearchDisableSPHomeEchoing => IsActivated(SubstrateSearchDisableSPHomeEchoingKillSwitchGuid, "22/11/2017", "SubstrateSearchDisableSPHomeEchoing");

	internal static bool SubstrateSearchClientFunctionDetail => IsActivated(SubstrateSearchClientFunctionDetailKillSwitchGuid, "1/12/2017", "SubstrateSearchClientFunctionDetail");

	internal static bool SubstrateSearchDisableScenario => IsActivated(SubstrateSearchDisableScenarioKillSwitchGuid, "1/12/2017", "SubstrateSearchDisableScenario");

	internal static bool SubstrateSearchDisableCustomEndpointsInput => IsActivated(SubstrateSearchDisableCustomEndpointsInputKillSwitchGuid, "8/12/2017", "SubstrateSearchDisableCustomEndpointsInput");

	internal static bool SubstrateSearchDisableSetDefaultSortProperty => IsActivated(SubstrateSearchDisableSetDefaultSortPropertyKillSwitchGuid, "16/1/2018", "SubstrateSearchDisableSetDefaultSortProperty");

	internal static bool SubstrateSearchPropertyMapperErrorHandling => IsActivated(SubstrateSearchPropertyMapperErrorHandlingKillSwitchGuid, "28/1/2018", "SubstrateSearchPropertyMapperErrorHandling");

	internal static bool SubstrateSearchPropertyUpdate => IsActivated(SubstrateSearchPropertyUpdateKillSwitchGuid, "1/2/2018", "SubstrateSearchPropertyUpdate");

	internal static bool SubstrateSearchFixTotalRows => IsActivated(SubstrateSearchFixTotalRowsKillSwitchGuid, "2/7/2018", "SubstrateSearchFixTotalRows");

	internal static bool SubstrateSearchPersonalRelevancePartialHandling => IsActivated(SubstrateSearchPersonalRelevancePartialHandlingKillSwitchGuid, "2/17/2018", "SubstrateSearchPersonalRelevancePartialHandling");

	internal static bool SubstrateSearchUserModeDetection => IsActivated(SubstrateSearchUserModeDetectionKillSwitchGuid, "2/23/2018", "SubstrateSearchUserModeDetection");

	private static bool IsActivated(Guid killswitchGuid, string lastModified, string switchName)
	{
		bool flag = SPKillSwitch.IsActivated(killswitchGuid, lastModified, switchName);
		if (flag)
		{
			ULS.SendTraceTag(25041104u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "KillswitchControl : {0} - {1} Active.", switchName, killswitchGuid.ToString());
		}
		return flag;
	}
}
