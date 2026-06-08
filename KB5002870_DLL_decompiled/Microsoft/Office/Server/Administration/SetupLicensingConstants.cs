using System;

namespace Microsoft.Office.Server.Administration;

internal class SetupLicensingConstants
{
	internal enum Products
	{
		OfficeServer,
		ProjectServer,
		FormsServer,
		WacServer,
		Unknown
	}

	internal static class Acid
	{
		internal static Guid Wss = ServerLicenseStates.WSS_Bypass.Acid;

		internal static Guid OfficeServerStandard = ServerLicenseStates.MOSS_Bypass.Acid;

		internal static Guid OfficeServerStandardTrial = ServerLicenseStates.MOSS_BypassTrial180.Acid;

		internal static Guid OfficeServerPremium = ServerLicenseStates.MOSSPremium_Bypass.Acid;

		internal static Guid OfficeServerPremiumTrial = ServerLicenseStates.MOSSPremium_BypassTrial180.Acid;

		internal static Guid OfficeServerFisStandard = ServerLicenseStates.MOSSFISStd_Bypass.Acid;

		internal static Guid OfficeServerFisStandardTrial = ServerLicenseStates.MOSSFISStd_BypassTrial180.Acid;

		internal static Guid OfficeServerFisEnterprise = ServerLicenseStates.MOSSFISEnt_Bypass.Acid;

		internal static Guid OfficeServerFisEnterpriseTrial = ServerLicenseStates.MOSSFISEnt_BypassTrial180.Acid;

		internal static Guid ProjectServer = ServerLicenseStates.ProjectServer_Bypass.Acid;

		internal static Guid ProjectServerTrial = ServerLicenseStates.ProjectServer_BypassTrial180.Acid;
	}

	internal const string OfficeServersPidKeyTemplate = "82503<````=````=````=````=`````>@@@@@";

	internal const int PidKeyLength = 25;

	internal const string PKeyConfigFileName = "pkeyconfig-office.xrm-ms";

	internal const int FreeLicenseType = 0;
}
