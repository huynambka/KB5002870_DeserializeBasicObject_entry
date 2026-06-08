using System;
using System.Data;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Admin/", Name = "Admin")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IAdmin
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetActiveDirectorySyncGroupSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetActiveDirectorySyncGroupSettingsResponse")]
	ADSyncGroupSettings GetActiveDirectorySyncGroupSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetActiveDirectorySyncGroupSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetActiveDirectorySyncGroupSettingsResponse")]
	void SetActiveDirectorySyncGroupSettings(ADSyncGroupSettings settings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/QueueADSyncJob", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/QueueADSyncJobResponse")]
	void QueueADSyncJob(Guid jobUid, bool erpSync, bool groupSync);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadLineClasses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadLineClassesResponse")]
	TimesheetLineClassDataSet ReadLineClasses(TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadPeriods", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadPeriodsResponse")]
	TimePeriodDataSet ReadPeriods(TimesheetEnum.PeriodState p0);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/PurgeTimesheetAuditLog", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/PurgeTimesheetAuditLogResponse")]
	void PurgeTimesheetAuditLog();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadTimesheetAuditLog", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadTimesheetAuditLogResponse")]
	TimesheetAuditExportDataSet ReadTimesheetAuditLog(DateTime auditStart, DateTime auditFinish, DateTime periodStart, DateTime periodFinish, TimesheetEnum.AuditType auditType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateReportingPeriods", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateReportingPeriodsResponse")]
	void UpdateReportingPeriods(TimePeriodDataSet dsDelta, bool validationOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateLineClasses", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateLineClassesResponse")]
	void UpdateLineClasses(TimesheetLineClassDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadPeriodsWithUnsubmittedTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadPeriodsWithUnsubmittedTimesheetResponse")]
	UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheet(Guid[] periods);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Use SPAdministrationWebApplication.UpdateMailSettings instead")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetNotificationAdminInfoNoResult", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetNotificationAdminInfoNoResultResponse")]
	int SetNotificationAdminInfoNoResult(string WADMIN_ORG_EMAIL_ADDRESS, string WADMIN_NTFY_FROM_EMAIL, string WADMIN_NTFY_EMAIL_TRAILER, string WADMIN_SMTP_SERVER_NAME, int WADMIN_SMTP_SERVER_PORT, string WADMIN_EMAIL_CHARSET);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ListInstalledLanguages", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ListInstalledLanguagesResponse")]
	int[] ListInstalledLanguages();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadServerVersion", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadServerVersionResponse")]
	DataSet ReadServerVersion();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadDepartments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadDepartmentsResponse")]
	DepartmentsDataSet ReadDepartments(int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadDepartmentsByEntity", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadDepartmentsByEntityResponse")]
	DepartmentsDataSet ReadDepartmentsByEntity(Guid entityUid, Guid entityTypeUid, int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetSingleCurrencyEnforced", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetSingleCurrencyEnforcedResponse")]
	bool GetSingleCurrencyEnforced();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetSingleCurrencyEnforced", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetSingleCurrencyEnforcedResponse")]
	void SetSingleCurrencyEnforced(bool bEnforced);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetServerCurrency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetServerCurrencyResponse")]
	string GetServerCurrency();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetServerCurrency", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetServerCurrencyResponse")]
	void SetServerCurrency(string sCurrency);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadStatusingSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadStatusingSettingsResponse")]
	StatusingSettingsDataSet ReadStatusingSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateStatusingSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateStatusingSettingsResponse")]
	void UpdateStatusingSettings(StatusingSettingsDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/QueueApplyResourceCapacityTimeRange", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/QueueApplyResourceCapacityTimeRangeResponse")]
	void QueueApplyResourceCapacityTimeRange(Guid jobUid, bool forceFullSync);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetDatabaseTimeout", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetDatabaseTimeoutResponse")]
	int GetDatabaseTimeout(DatabaseTimeoutType timeoutType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetDatabaseTimeout", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetDatabaseTimeoutResponse")]
	void SetDatabaseTimeout(DatabaseTimeoutType timeoutType, int timeout);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetProjectProfessionalMinimumBuildNumbers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetProjectProfessionalMinimumBuildNumbersResponse")]
	VersionsDataSet GetProjectProfessionalMinimumBuildNumbers();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetProjectProfessionalMinimumBuildNumbers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetProjectProfessionalMinimumBuildNumbersResponse")]
	void SetProjectProfessionalMinimumBuildNumbers(VersionsDataSet versions);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateUserSyncSetting", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateUserSyncSettingResponse")]
	void UpdateUserSyncSetting(Admin.UserSyncSettings userSyncSetting);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetADSyncReplacementCharacter", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetADSyncReplacementCharacterResponse")]
	void SetADSyncReplacementCharacter(char? replacementCharacter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetADSyncReplacementCharacter", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetADSyncReplacementCharacterResponse")]
	char? GetADSyncReplacementCharacter();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadFiscalPeriods", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadFiscalPeriodsResponse")]
	FiscalPeriodDataSet ReadFiscalPeriods(int fiscalYear);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadAllDefinedFiscalYears", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadAllDefinedFiscalYearsResponse")]
	FiscalYearDataSet ReadAllDefinedFiscalYears();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadTimeSheetSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadTimeSheetSettingsResponse")]
	TimeSheetSettingsDataSet ReadTimeSheetSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateTimeSheetSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateTimeSheetSettingsResponse")]
	void UpdateTimeSheetSettings(TimeSheetSettingsDataSet dsDelta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/IsCachingEnabled", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/IsCachingEnabledResponse")]
	bool IsCachingEnabled(CacheType cacheType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/EnableCaching", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/EnableCachingResponse")]
	void EnableCaching(CacheType cacheType, bool enable);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadTimesheetManagers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadTimesheetManagersResponse")]
	TimesheetManagersDataSet ReadTimesheetManagers();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateTimesheetManagers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/UpdateTimesheetManagersResponse")]
	void UpdateTimesheetManagers(TimesheetManagersDataSet managers);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetActiveDirectorySyncEnterpriseResourcePoolSettings3", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/GetActiveDirectorySyncEnterpriseResourcePoolSettings3Response")]
	ADSyncERPSettings3 GetActiveDirectorySyncEnterpriseResourcePoolSettings3();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetActiveDirectorySyncEnterpriseResourcePoolSettings3", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/SetActiveDirectorySyncEnterpriseResourcePoolSettings3Response")]
	void SetActiveDirectorySyncEnterpriseResourcePoolSettings3(ADSyncERPSettings3 settings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadServerListSeparator", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Admin/ReadServerListSeparatorResponse")]
	char ReadServerListSeparator();
}
