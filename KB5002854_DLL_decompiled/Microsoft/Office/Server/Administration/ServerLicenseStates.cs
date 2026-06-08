using System;

namespace Microsoft.Office.Server.Administration;

internal static class ServerLicenseStates
{
	internal static class MOSS_Bypass
	{
		public static Guid Acid => new Guid("68CBDF33-A8E4-4E51-B27D-1E777922395E");
	}

	internal static class MOSS_BypassTrial180
	{
		public static Guid Acid => new Guid("61E77797-5801-4361-9AC4-40DD2B07F60A");
	}

	internal static class MOSSFISEnt_Bypass
	{
		public static Guid Acid => new Guid("E4083CC2-9C14-4444-9428-99F4E1828C85");
	}

	internal static class MOSSFISEnt_BypassTrial180
	{
		public static Guid Acid => new Guid("45E65598-7AE9-4943-8C4D-DE6D9A508108");
	}

	internal static class MOSSFISStd_Bypass
	{
		public static Guid Acid => new Guid("0B7586A3-C196-43B2-8195-A010CCF9A612");
	}

	internal static class MOSSFISStd_BypassTrial180
	{
		public static Guid Acid => new Guid("BBFEDDD0-412D-49D5-BDA4-3F427736DE94");
	}

	internal static class MOSSPremium_Bypass
	{
		public static Guid Acid => new Guid("8662EA53-55DB-4A44-B72A-5E10822F9AAB");
	}

	internal static class MOSSPremium_BypassTrial180
	{
		public static Guid Acid => new Guid("AE423093-CA28-4C04-A566-631C39C5D186");
	}

	internal static class ProjectServer_Bypass
	{
		public static Guid Acid => new Guid("AEF27390-E282-44EF-B18A-649AF2928DA9");
	}

	internal static class ProjectServer_BypassTrial180
	{
		public static Guid Acid => new Guid("19C742D3-FAAE-4A79-89B2-4F4E5C0F5B7C");
	}

	internal static class ServerLPK_Bypass
	{
		public static Guid Acid => new Guid("CD3F389B-747E-4730-A9BF-87349D3F737D");
	}

	internal static class WCServer_Bypass
	{
		public static Guid Acid => new Guid("85A235B4-B6EC-4DAE-A3B3-AE6AF54F0040");
	}

	internal static class WSS_Bypass
	{
		public static Guid Acid => new Guid("A35DF3E6-6069-4D46-9E39-05ED7E8E2D7B");
	}

	internal static class WSSLPK_Bypass
	{
		public static Guid Acid => new Guid("0594E026-263F-4C86-B364-F94AF2AB6874");
	}
}
