using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct PSSecurityFeature
{
	[SecurityFeature(SecurityFeatureEnum.Views, "PSLS_PERMNAME_Views")]
	internal static readonly Guid Views = new Guid("6E0A750D-034D-40F3-AD17-3E92A316BCFC");

	[SecurityFeature(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_Admin")]
	internal static readonly Guid Admin = new Guid("72E6A92E-4ED5-4106-9A6C-4C9AEAB02E8B");

	[SecurityFeature(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_FeatureTimeAndTaskManagement")]
	internal static readonly Guid TimeAndTaskManagement = new Guid("00007526-2310-466E-AD87-C2C36316F5C4");

	[SecurityFeature(SecurityFeatureEnum.StatusReports, "PSLS_PERMNAME_StatusReports")]
	internal static readonly Guid StatusReports = new Guid("3ABE6FFC-EADD-4AC4-8199-C9700D063D0A");

	[SecurityFeature(SecurityFeatureEnum.PortfolioStrategy, "PSLS_PERMNAME_FeaturePortfolioStrategy")]
	internal static readonly Guid PortfolioStrategy = new Guid("06B1877F-551A-4D6A-9B60-CB99B6F1C274");

	[SecurityFeature(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_FeatureResource")]
	internal static readonly Guid Resource = new Guid("0000B708-D985-43B2-BDBF-E822EBB86C6A");

	[SecurityFeature(SecurityFeatureEnum.Project, "PSLS_PERMNAME_FeatureProject")]
	internal static readonly Guid Project = new Guid("0000B7E3-566E-49E7-B73D-E8623F41E6DA");

	[SecurityFeature(SecurityFeatureEnum.General, "PSLS_PERMNAME_General")]
	internal static readonly Guid General = new Guid("3AEB94A1-1F19-4440-B82D-EABD5B7CEDF6");
}
