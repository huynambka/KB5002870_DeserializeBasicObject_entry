using System;

namespace Microsoft.Office.Project.Server.Database.Shared;

internal static class Constant
{
	internal const string SqlScriptSubPath = "Project Server\\CORE";

	internal const string OfficeServerRegistryRootName = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	internal const string OfficeServerSqlScriptPathRegistryValueName = "SqlPath";

	internal const string LocalizedXmlScriptName = "LocalizedUpgrade.xml";

	internal const int DefaultSqlCommandTimeout = 1800;

	internal const string Office15RtmBuild = "15.0.4420.1017";

	private const string QueueServiceShortNameBase = "ProjectQueueService";

	internal const string QueueServiceShortNameInPreviousVersion = "ProjectQueueService";

	private const string EventServiceShortNameBase = "ProjectEventService";

	internal const string EventServiceShortNameInPreviousVersion = "ProjectEventService";

	private const string CalcServiceShortNameBase = "ProjectCalcService";

	internal const string CalcServiceShortNameInPreviousVersion = "";

	internal const string PsiServiceShortNameInCurrentVersion = "";

	internal const string PsiServiceShortNameInPreviousVersion = "ProjectApplicationService";

	internal const int PWA_SITE_TEMPLATE_ID = 6221;

	internal static readonly Version Office15RtmVersion = new Version("15.0.4420.1017");

	internal static readonly Version CurrentStartBuildVersion = new Version(16, 0, 0, 0);

	internal static readonly Version PreviousStartBuildVersion = new Version(CurrentStartBuildVersion.Major - 1, 0, 0, 0);

	internal static readonly Version Office12Version = new Version(12, 0, 0, 0);

	internal static readonly Version Office14Version = new Version(14, 0, 0, 0);

	internal static readonly string PublicKeyToken = "71e9bce111e9429c";

	internal static readonly string QueueServiceShortNameInCurrentVersion = "ProjectQueueService" + 16;

	internal static readonly string EventServiceShortNameInCurrentVersion = "ProjectEventService" + 16;

	internal static readonly string CalcServiceShortNameInCurrentVersion = "ProjectCalcService" + 16;
}
