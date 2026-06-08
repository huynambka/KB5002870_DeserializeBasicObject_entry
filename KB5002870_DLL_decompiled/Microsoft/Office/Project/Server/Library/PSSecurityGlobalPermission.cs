using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSSecurityGlobalPermission
{
	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewProjectView")]
	public static readonly Guid ViewProjectView = new Guid("56013B8C-1437-4338-9356-92A23FEB1F69");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewProjectCenter")]
	public static readonly Guid ViewProjectCenter = new Guid("BEA25870-B1C7-49B8-80E8-589639E83F67");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewResourceCenter")]
	public static readonly Guid ViewResourceCenter = new Guid("AA52DBF7-AC90-483E-A45F-1327285C5DB1");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewReportCenter")]
	public static readonly Guid ViewBusinessIntelligenceLink = new Guid("9EFE1700-113D-452D-AE39-7A0957D0A18C");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewResourceAllocation")]
	public static readonly Guid ViewResourceAvailability = new Guid("7D6548B4-8EE9-448E-BC6D-FFBF77FA8125");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewApprovals")]
	public static readonly Guid ViewApprovals = new Guid("00008F95-48A5-43A1-98A1-F30A75846E46");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewTaskCenter")]
	public static readonly Guid ViewTaskCenter = new Guid("8864C951-0655-499f-BFCF-8C7C92E5C2EE");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_ViewTimesheetCenter")]
	public static readonly Guid ViewTimesheetCenter = new Guid("49658225-46B2-4623-A223-418020C8884A");

	[GlobalSecurityAction(SecurityFeatureEnum.Views, "PSLS_PERMNAME_AssignResourcetoProjectTeam")]
	public static readonly Guid ViewTeamBuilder = new Guid("A5DB765B-5D86-471C-A5FD-9183683544CB");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_Manageusersandgroups")]
	public static readonly Guid ManageUsersAndGroups = new Guid("635423A5-2BC6-45BD-A087-5174E56E2C71");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_Managesecurity")]
	public static readonly Guid ManageSecurity = new Guid("D9CA36C9-0C78-4696-984C-7F244EC8DECB");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_Manageviews")]
	public static readonly Guid ManageViews = new Guid("AD896C92-0F59-46D1-8751-A81F23129B71");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_Manageserverconfiguration")]
	public static readonly Guid ManageServerConfiguration = new Guid("922EC653-016D-46CB-BD7E-C7AEF36EA21C");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_CustomizeProjectWebAccess")]
	public static readonly Guid ManageGanttChartAndGroupingFormats = new Guid("F06BBF57-9E83-4831-AA2B-6C89FBF756F9");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_Manageenterprisefeatures")]
	public static readonly Guid ManageCheckIns = new Guid("DD742D66-7D1D-4E0C-B175-66F3C2DA8A40");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_CleanupProjectServerdatabase")]
	public static readonly Guid CleanupProjectServerDatabase = new Guid("B9726448-8FEF-4ACF-AAF2-9071B59D9427");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageWindowsSharePointServices")]
	public static readonly Guid ManageWindowsSharePointServices = new Guid("CF2C2663-A100-48D9-997D-A08C2B5EB98B");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageEnterpriseCalendars")]
	public static readonly Guid ManageEnterpriseCalendars = new Guid("0000FC8F-56A2-462C-9836-847931291C5F");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageCubeBuildingService")]
	public static readonly Guid ManageCubeBuildingService = new Guid("000047C4-9040-4E5B-A5F1-88D5E8FC4857");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageEnterpriseCustomFields")]
	public static readonly Guid ManageEnterpriseCustomFields = new Guid("0000CB57-2AA1-4EE3-A46B-7BAA4A9F6C64");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageQueue")]
	public static readonly Guid ManageQueue = new Guid("000033F6-671B-468E-8053-AE91E6A1C3B7");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageServerEvents")]
	public static readonly Guid ManageServerEvents = new Guid("00004048-9fae-41ec-86d0-e0b9cf131837");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageActiveDirectorySettings")]
	public static readonly Guid ManageActiveDirectorySettings = new Guid("00007CE4-A116-4E60-9C71-D3E93EB41A09");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_SaveEnterpriseGlobal")]
	public static readonly Guid SaveEnterpriseGlobal = new Guid("BDB8E39D-9447-420B-9ACF-9441AFAED62A");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageSiteWideExchangeSync")]
	public static readonly Guid ManageSiteWideExchangeSync = new Guid("9E443C1A-26A6-482F-BBB6-FA7B7E8D50A0");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ManageWorkflow")]
	public static readonly Guid ManageWorkflow = new Guid("BF912BDE-72FE-453E-B7B7-66D01B115A4F");

	[GlobalSecurityAction(SecurityFeatureEnum.Admin, "PSLS_PERMNAME_ChangeWorkflow")]
	public static readonly Guid ChangeWorkflow = new Guid("75C9DC27-4E79-47AD-828E-CF9AC9530D58");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_ManagePeriods")]
	public static readonly Guid ManageTimesheetAndFinancialPeriods = new Guid("00008BCA-E95B-4070-AE61-E0D9B57B78BA");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_ManageTimeTracking")]
	public static readonly Guid ManageTimeTracking = new Guid("0000C877-21B2-491A-89A0-1DDDD926675B");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_ManageRules")]
	public static readonly Guid ManageRules = new Guid("B2D30397-01EB-452C-9D25-D0953AA06EDB");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_SelfAssignTeamTasks")]
	public static readonly Guid SelfAssignTeamTasks = new Guid("00009AAD-64D0-4FED-B528-EC50EF7E0D5F");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_ViewResourceTimesheet")]
	public static readonly Guid ViewResourceTimesheet = new Guid("00000DE3-506F-4CEF-B1D9-616099AAE798");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PermNAME_ApproveProjectTimesheetLine")]
	public static readonly Guid ApproveProjectTimesheetLine = new Guid("D8DCFB67-08C8-40A8-9406-14A3804DBCCB");

	[GlobalSecurityAction(SecurityFeatureEnum.TimeAndTaskManagement, "PSLS_PERMNAME_StatusBrokerPermission")]
	public static readonly Guid StatusBrokerPermission = new Guid("11FD73DA-C574-4875-AE2D-35F594A5C319");

	[GlobalSecurityAction(SecurityFeatureEnum.StatusReports, "PSLS_PERMNAME_ManageStatusReportRequest")]
	public static readonly Guid EditStatusReportRequest = new Guid("76A9258E-9344-4CF7-B2E0-CC807C1AEB3D");

	[GlobalSecurityAction(SecurityFeatureEnum.PortfolioStrategy, "PSLS_PERMNAME_PortfolioAnalyses")]
	public static readonly Guid ManagePortfolioAnalyses = new Guid("89555D61-DE66-4c39-A9EE-4880D80301EC");

	[GlobalSecurityAction(SecurityFeatureEnum.PortfolioStrategy, "PSLS_PERMNAME_Drivers")]
	public static readonly Guid ManageDrivers = new Guid("4C75FC79-62DF-4D8C-A4AA-C0EAB9557324");

	[GlobalSecurityAction(SecurityFeatureEnum.PortfolioStrategy, "PSLS_PERMNAME_Prioritizations")]
	public static readonly Guid ManagePrioritizations = new Guid("6D60D25B-8A5A-40A8-AF7B-A74508E1CE95");

	[GlobalSecurityAction(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_NewResource")]
	public static readonly Guid NewResource = new Guid("85993AFD-5430-4C0E-BDCF-12E013FA0B1E");

	[GlobalSecurityAction(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_ViewResourcePlan")]
	public static readonly Guid ViewResourcePlan = new Guid("000046AC-7CE5-4FBB-8B52-E0568F3632EB");

	[GlobalSecurityAction(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_SetResourceNotifications")]
	public static readonly Guid ManageResourceNotifications = new Guid("215475D5-0146-42F2-9264-1B2BC07A0038");

	[GlobalSecurityAction(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_ManageDelegations")]
	public static readonly Guid ManageMyDelegations = new Guid("CAE041EC-E6D7-4a85-BBEC-6745B8E5E7B0");

	[GlobalSecurityAction(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_ManageMyResourceDelegations")]
	public static readonly Guid ManageMyResourceDelegations = new Guid("F9EB5EB3-1E40-45b0-BE27-58FF26637F3C");

	[GlobalSecurityAction(SecurityFeatureEnum.Resource, "PSLS_PERMNAME_CanBeDelegate")]
	public static readonly Guid CanBeDelegate = new Guid("71C9F0A1-ED82-452f-AA45-3F732BC514B7");

	[GlobalSecurityAction(SecurityFeatureEnum.Project, "PSLS_PERMNAME_NewProject")]
	public static readonly Guid NewProject = new Guid("114052B8-7608-45DD-856C-E6D36DDAB765");

	[GlobalSecurityAction(SecurityFeatureEnum.Project, "PSLS_PERMNAME_SaveProjectTemplate")]
	public static readonly Guid SaveProjectTemplate = new Guid("17E117C2-33CE-455E-AC75-EADF861B3E80");

	[GlobalSecurityAction(SecurityFeatureEnum.Project, "PSLS_PERMNAME_OpenProjectTemplate")]
	public static readonly Guid OpenProjectTemplate = new Guid("4ABCD8BE-41C7-4E77-BDB7-6A939618E974");

	[GlobalSecurityAction(SecurityFeatureEnum.Project, "PSLS_PERMNAME_BuildTeamOnNewProject")]
	public static readonly Guid BuildTeamOnNewProject = new Guid("F867D4E6-895E-4CE3-8725-B5F5192DBD85");

	[GlobalSecurityAction(SecurityFeatureEnum.Project, "PSLS_PERMNAME_SaveUnprotectedBaseline")]
	public static readonly Guid SaveUnprotectedBaseline = new Guid("000017EA-07D8-4CA1-84D8-80CFA1048FC1");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_LogOn")]
	public static readonly Guid LogOn = new Guid("7C40A2C2-FD15-44E3-8FD3-11B3E0A4E441");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_SetPersonalNotifications")]
	public static readonly Guid ManagePersonalNotifications = new Guid("FFB47A04-9B6A-4BC9-96B3-C333F744CEA3");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_ContributeToProjectWebAccess")]
	public static readonly Guid ContributeToProjectWebAccess = new Guid("0000B236-FBFF-43C5-8429-AD0FAB95D33C");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_ManageListsInProjectWebAccess")]
	public static readonly Guid ManageListsInProjectWebAccess = new Guid("000099F2-4062-4094-A5FE-FC90F40F8001");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_ReadEnterpriseGlobal")]
	public static readonly Guid LogOnToProjectServerFromProjectProfessional = new Guid("D2F88263-31C5-4FF5-BEAE-B98B26C5C116");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_DelegateTask")]
	public static readonly Guid ReassignTask = new Guid("9F9F4BB3-FAF7-4555-A732-28667A399AB6");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_NewTaskAssignment")]
	public static readonly Guid NewTaskAssignment = new Guid("14ABE02D-6AE6-4B65-8DA1-1BF5DDB51A4D");

	[GlobalSecurityAction(SecurityFeatureEnum.General, "PSLS_PERMNAME_AccessProjectDataService")]
	public static readonly Guid AccessProjectDataService = new Guid("00E0DD9D-67D0-4FBD-8A54-1E3A324CF8A1");

	[Obsolete("The AboutMicrosoftOfficeProjectServer global permission has been deprecated. See the Microsoft Project 2010 SDK for more information.")]
	public static readonly Guid AboutMicrosoftOfficeProjectServer = new Guid("AB7015F0-E63D-4B9B-838D-C5284A9F99C9");

	[Obsolete("The ExecuteUpgrade global permission has been deprecated.")]
	public static readonly Guid ExecuteUpgrade = new Guid("0000BA49-525F-42EA-8DFB-BF54E0E3E061");

	[Obsolete("The ManageProjectServerBackup global permission has been deprecated. See the Microsoft Project 2010 SDK for more information.")]
	public static readonly Guid ManageProjectServerBackup = new Guid("00004402-9E14-41D2-9A99-C30951FAEA18");

	[Obsolete("The ManageProjectServerRestore global permission has been deprecated. See the Microsoft Project 2010 SDK for more information.")]
	public static readonly Guid ManageProjectServerRestore = new Guid("0000FDD8-8C71-41BA-8ABA-5338CD7BB9ED");

	[Obsolete("The ChangePassword global permission has been deprecated. See the Microsoft Project SDK for more information.")]
	public static readonly Guid ChangePassword = new Guid("50A1912A-D723-4D7E-96E2-9C2EDE137B7D");

	[Obsolete("The CloseTasksToUpdates global permission has been deprecated.")]
	public static readonly Guid CloseTasksToUpdates = new Guid("AA299046-CCC6-4d74-AC0E-8CAED17EEF0A");

	[Obsolete("The EditStatusReportResponses global permission has been deprecated. See the Microsoft Project 2010 SDK for more information.")]
	public static readonly Guid EditStatusReportResponses = new Guid("163696AB-DE91-4EE6-A333-D42D853788E9");

	[Obsolete("The UpdateAndStatusProjectTasks global permission has been deprecated.")]
	public static readonly Guid UpdateAndStatusProjectTasks = new Guid("57CBA47C-1124-4684-A794-94610CF90E9A");

	[Obsolete("The AcceptTimesheets global permission has been deprecated. See the Microsoft Project 2010 SDK for more information.")]
	public static readonly Guid AcceptTimesheets = new Guid("0000B4BD-1A40-4639-840A-A3AF6B913BD0");

	[Obsolete("The ViewSurrogateTimesheet global permission has been deprecated.")]
	public static readonly Guid ViewSurrogateTimesheet = new Guid("0000C062-7A33-4C36-B1FC-BDEB791CBFDF");

	[Obsolete("The ViewOlapData global permission has been deprecated. See the Microsoft Project 2013 SDK for more information.")]
	public static readonly Guid ViewOlapData = new Guid("13634834-3CEB-45C3-B5E9-91C20FDE7469");

	[Obsolete("The ManageSiteServices permission has been deprecated")]
	public static readonly Guid ManageSiteServices = new Guid("55FE20B7-73D6-421a-A0A8-41B8A482AE8B");

	[Obsolete("The Manage Notification and Reminders permission has been deprecated")]
	public static readonly Guid ManageNotificationAndReminders = new Guid("0000E30E-92FC-4017-BE07-B9D60A7924C8");
}
