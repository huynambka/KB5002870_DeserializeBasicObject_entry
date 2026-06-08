using System;

namespace Microsoft.Office.Project.Server.Library;

public class WSS
{
	public const int MAX_WORKSPACE_NAME = 128;

	public const int MAX_WORKSPACE_SERVER_RELATIVE_URL = 260;

	public const int MAX_WORKSPACE_SERVER_RELATIVE_DIR_NAME = 256;

	public const int ValidationNoError = 0;

	public const int ValidationURIInvalid = 1;

	public const int ValidationHierarchyNotValid = 2;

	public const int ValidationWorkspaceNameIsBlank = 3;

	public const int ValidationWorkspaceAlreadyExists = 4;

	public const int ValidationWorkspaceContainsIllegalChars = 5;

	public const int ValidationWorkspaceNameCannotStartOrEndWithPeriod = 6;

	public const int ValidationWorkspaceUrlOrPartsTooLong = 7;

	public const int WssPWSTemplateNumericIdMinLimit = 6000;

	public const int WssPWSDefaultTemplateNumericId = 6115;

	public const int WssPWSTemplateNumericIdMaxLimit = 6220;

	public const int WssPWADefaultTemplateNumericId = 6221;

	public const string WssPWSDefaultTemplateName = "ProjectSite#0";

	public const string ReportCenterLink = "ProjectReportCenterName";

	public const string WSSProjectWorkspaceProjectUidPropertyName = "MSPWAPROJUID";

	public const string WSSProjectWorkspaceProjectPublishJobIdPropertyName = "MSPWAPROJPUBJOBID";

	public const string WssProjectWorkspacePwaUrlPropertyName = "PWAURL";

	public const string WssProjectServerSPSiteIdPropertyName = "MSPWASITEUID";

	public const string WssProjectWorkspaceDistinguishedTaskListUidPropertyName = "DistinguishedListUid";

	internal const int WssHResultMiscError = -2147217873;

	internal const int DuplicateRoleGroupName = -2130575293;

	internal const int RoleCannotBeFound = -2146232832;

	internal const int WebDoesNotExist = -2147024894;

	internal const int UrlContainsIllegalChars = -2146232832;

	internal const int UrlPathTooLong = -2130245272;

	public const int UserOrGroupUnknown = -2146232832;

	public const int UserDoesNotExistsOrNotUnique = -2130575276;

	internal const int CannotObtainWebTemplateInfo = -2130247159;

	internal const int GroupAlreadyExists = -2146232060;

	internal const string PWATemplateName = "PWA";

	internal const string PWSTemplateName = "PWS";

	internal const string ProjectSiteTemplateName = "PROJECTSITE";

	internal const string SharepointWorkerProcessGroupName = "WSS_WPG";

	internal static readonly Guid HierarchyTasksListFeatureUid = new Guid("F9CE21F8-F437-4f7e-8BC6-946378C850F0");

	internal static readonly Guid ReportCenterLinkUid = new Guid("4BCEF614-EE25-42F4-8B27-B081BBA821B9");

	internal static readonly Guid BusinessIntelligenceCenterLinkUid = new Guid("E7FC783D-3C3D-42d6-B482-085ECE22AABF");

	public static readonly Guid WssProjectWorkspaceFeatureUid = new Guid("90014905-433F-4a06-8A61-FD153A27A2B5");

	public static readonly Guid PwaRibbonFeatureUid = new Guid("1D253548-C70D-40fd-9930-9D313BEDC359");

	internal static readonly Guid PWSManagedFeatureUid = new Guid("1A2B649C-B783-433F-80F6-A2CAE4584B88");

	internal static readonly Guid PWSVisibilityFeatureUid = new Guid("E7656881-9C59-49B0-B95E-37852E7A803E");
}
