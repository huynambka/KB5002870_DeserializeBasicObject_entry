using System;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Admin")]
public interface IAdmin
{
	[PSIWebMethod("Read Group Settings", true, new string[] { "ManageActiveDirectorySettings", "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	ADSyncGroupSettings GetActiveDirectorySyncGroupSettings();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update Group Settings", false, new string[] { "ManageActiveDirectorySettings" })]
	void SetActiveDirectorySyncGroupSettings(ADSyncGroupSettings settings);

	[PSIWebMethod("Run ADSync Now", false, new string[] { "ManageActiveDirectorySettings" })]
	void QueueADSyncJob(Guid jobUid, bool erpSync, bool groupSync);

	[PSIWebMethod("Get all timesheet line classes' names by state", "LogOn", IsReadOnlySafeMethod = true)]
	TimesheetLineClassDataSet ReadLineClasses(TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState);

	[PSIWebMethod("Get all reporting periods of a state", "LogOn", IsReadOnlySafeMethod = true)]
	TimePeriodDataSet ReadPeriods(TimesheetEnum.PeriodState p0);

	[PSIWebMethod("Purge Timesheet Audit log", "ManageTimeTracking")]
	void PurgeTimesheetAuditLog();

	[PSIWebMethod("Export timesheet auditing data", "ManageTimesheetAndFinancialPeriods", IsReadOnlySafeMethod = true)]
	TimesheetAuditExportDataSet ReadTimesheetAuditLog(DateTime auditStart, DateTime auditFinish, DateTime periodStart, DateTime periodFinish, TimesheetEnum.AuditType auditType);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update reporting periods", "ManageTimesheetAndFinancialPeriods")]
	void UpdateReportingPeriods(TimePeriodDataSet dsDelta, bool validationOnly);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update line classes", "ManageTimeTracking")]
	void UpdateLineClasses(TimesheetLineClassDataSet dsDelta);

	[PSIWebMethod("Get all unsubmitted timesheets", "ManageTimesheetAndFinancialPeriods", IsReadOnlySafeMethod = true)]
	UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheet(Guid[] periods);

	[Obsolete("Use SPAdministrationWebApplication.UpdateMailSettings instead")]
	[PSIWebMethod("SetNotificationAdminInfoNoResult", "ManageServerConfiguration")]
	int SetNotificationAdminInfoNoResult(string WADMIN_ORG_EMAIL_ADDRESS, string WADMIN_NTFY_FROM_EMAIL, string WADMIN_NTFY_EMAIL_TRAILER, string WADMIN_SMTP_SERVER_NAME, int WADMIN_SMTP_SERVER_PORT, string WADMIN_EMAIL_CHARSET);

	[PSIWebMethod("Get list of available languages", "NoPermission", IsReadOnlySafeMethod = true)]
	int[] ListInstalledLanguages();

	[PSIWebMethod("Get the server version", "LogOn", IsReadOnlySafeMethod = true)]
	DataSet ReadServerVersion();

	[PSIWebMethod("Read departments", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewProjectCenter", "ViewResourceCenter", "ManageEnterpriseCustomFields", "NewProject" }, IsReadOnlySafeMethod = true)]
	DepartmentsDataSet ReadDepartments(int language);

	[PSIWebMethod("Read departments for entity", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DepartmentsDataSet ReadDepartmentsByEntity(Guid entityUid, Guid entityTypeUid, int language);

	[PSIWebMethod("Get the setting of the enforce currency setting from the server", true, new string[] { "NewProject", "ManageServerConfiguration", "LogOnToProjectServerFromProjectProfessional" }, IsReadOnlySafeMethod = true)]
	bool GetSingleCurrencyEnforced();

	[PSIWebMethod("Set the setting of the enforce currency setting of the server", "ManageServerConfiguration")]
	void SetSingleCurrencyEnforced(bool bEnforced);

	[PSIWebMethod("Get the currency setting from the server", true, new string[] { "LogOn" }, IsReadOnlySafeMethod = true)]
	string GetServerCurrency();

	[PSIWebMethod("Set the currency setting of the server", "ManageServerConfiguration")]
	void SetServerCurrency(string sCurrency);

	[PSIWebMethod("Reads admin settings used for statusing operations.", "LogOn", IsReadOnlySafeMethod = true)]
	StatusingSettingsDataSet ReadStatusingSettings();

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update Statusing admin settings.", "ManageTimeTracking")]
	void UpdateStatusingSettings(StatusingSettingsDataSet dsDelta);

	[PSIWebMethod("Applies the resource capacity time range to Report database", "ManageServerConfiguration")]
	void QueueApplyResourceCapacityTimeRange(Guid jobUid, bool forceFullSync);

	[PSIWebMethod("Reads specified database timeout setting.", "ManageServerConfiguration", IsReadOnlySafeMethod = true)]
	int GetDatabaseTimeout(DatabaseTimeoutType timeoutType);

	[PSIWebMethod("Updates specified database timeout setting.", true, new string[] { "ManageServerConfiguration" })]
	void SetDatabaseTimeout(DatabaseTimeoutType timeoutType, int timeout);

	[PSIWebMethod("Gets the minimum Project Professional build numbers that can connect to the server", "LogOn", IsReadOnlySafeMethod = true)]
	VersionsDataSet GetProjectProfessionalMinimumBuildNumbers();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Sets the minimum Project Professional build numbers that can connect to the server", "ManageServerConfiguration")]
	void SetProjectProfessionalMinimumBuildNumbers(VersionsDataSet versions);

	[PSIWebMethod("Updates the setting for disabling user sync with Windows SharePoint", "ManageWindowsSharePointServices")]
	void UpdateUserSyncSetting(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings userSyncSetting);

	[PSIWebMethod("Sets the character that replaces commas in resource names during AD Sync", false, new string[] { "ManageActiveDirectorySettings" })]
	void SetADSyncReplacementCharacter(char? replacementCharacter);

	[PSIWebMethod("Gets the character that replaces commas in resource names during AD Sync", false, new string[] { "ManageActiveDirectorySettings" }, IsReadOnlySafeMethod = true)]
	char? GetADSyncReplacementCharacter();

	[PSIWebMethod("Get fiscal months in a year", "LogOn", IsReadOnlySafeMethod = true)]
	FiscalPeriodDataSet ReadFiscalPeriods(int fiscalYear);

	[PSIWebMethod("Get all fiscal years", "LogOn", IsReadOnlySafeMethod = true)]
	FiscalYearDataSet ReadAllDefinedFiscalYears();

	[PSIWebMethod("Reads admin settings used for TimeSheet operations.", "LogOn", IsReadOnlySafeMethod = true)]
	TimeSheetSettingsDataSet ReadTimeSheetSettings();

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update TimeSheet admin settings.", "ManageTimeTracking")]
	void UpdateTimeSheetSettings(TimeSheetSettingsDataSet dsDelta);

	[PSIWebMethod("Reads whether caching is enabled for specified cache type.", "ManageServerConfiguration", IsReadOnlySafeMethod = true)]
	bool IsCachingEnabled(CacheType cacheType);

	[PSIWebMethod("Enables/disables caching for for specified cache type.", true, new string[] { "ManageServerConfiguration" })]
	void EnableCaching(CacheType cacheType, bool enable);

	[PSIWebMethod("Reads the configured Timesheet Managers list", "LogOn", IsReadOnlySafeMethod = true)]
	TimesheetManagersDataSet ReadTimesheetManagers();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Updates the configured Timesheet Managers list", "ManageTimeTracking")]
	void UpdateTimesheetManagers(TimesheetManagersDataSet managers);

	[PSIWebMethod("Read ERP Settings", false, new string[] { "ManageActiveDirectorySettings" }, IsReadOnlySafeMethod = true)]
	ADSyncERPSettings3 GetActiveDirectorySyncEnterpriseResourcePoolSettings3();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update ERP Settings", false, new string[] { "ManageActiveDirectorySettings" })]
	void SetActiveDirectorySyncEnterpriseResourcePoolSettings3(ADSyncERPSettings3 settings);

	[BusinessObjectName("Project", "ReadServerListSeparator")]
	[PSIWebMethod("Gets the list separator", "LogOn", IsReadOnlySafeMethod = true)]
	char ReadServerListSeparator();
}
