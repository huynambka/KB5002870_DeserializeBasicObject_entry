using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Admin : WcfWorkflowProxyBase<IAdmin>
{
	private IPlatformContext _context;

	private IAdmin Impl => new AdminImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public ADSyncGroupSettings GetActiveDirectorySyncGroupSettings()
	{
		return Impl.GetActiveDirectorySyncGroupSettings();
	}

	public void SetActiveDirectorySyncGroupSettings(ADSyncGroupSettings settings)
	{
		Impl.SetActiveDirectorySyncGroupSettings(settings);
	}

	public void QueueADSyncJob(Guid jobUid, bool erpSync, bool groupSync)
	{
		Impl.QueueADSyncJob(jobUid, erpSync, groupSync);
	}

	public TimesheetLineClassDataSet ReadLineClasses(TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState)
	{
		return Impl.ReadLineClasses(type, classState);
	}

	public TimePeriodDataSet ReadPeriods(TimesheetEnum.PeriodState p0)
	{
		return Impl.ReadPeriods(p0);
	}

	public void PurgeTimesheetAuditLog()
	{
		Impl.PurgeTimesheetAuditLog();
	}

	public TimesheetAuditExportDataSet ReadTimesheetAuditLog(DateTime auditStart, DateTime auditFinish, DateTime periodStart, DateTime periodFinish, TimesheetEnum.AuditType auditType)
	{
		return Impl.ReadTimesheetAuditLog(auditStart, auditFinish, periodStart, periodFinish, auditType);
	}

	public void UpdateReportingPeriods(TimePeriodDataSet dsDelta, bool validationOnly)
	{
		Impl.UpdateReportingPeriods(dsDelta, validationOnly);
	}

	public void UpdateLineClasses(TimesheetLineClassDataSet dsDelta)
	{
		Impl.UpdateLineClasses(dsDelta);
	}

	public UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheet(Guid[] periods)
	{
		return Impl.ReadPeriodsWithUnsubmittedTimesheet(periods);
	}

	[Obsolete("Use SPAdministrationWebApplication.UpdateMailSettings instead")]
	public int SetNotificationAdminInfoNoResult(string WADMIN_ORG_EMAIL_ADDRESS, string WADMIN_NTFY_FROM_EMAIL, string WADMIN_NTFY_EMAIL_TRAILER, string WADMIN_SMTP_SERVER_NAME, int WADMIN_SMTP_SERVER_PORT, string WADMIN_EMAIL_CHARSET)
	{
		return Impl.SetNotificationAdminInfoNoResult(WADMIN_ORG_EMAIL_ADDRESS, WADMIN_NTFY_FROM_EMAIL, WADMIN_NTFY_EMAIL_TRAILER, WADMIN_SMTP_SERVER_NAME, WADMIN_SMTP_SERVER_PORT, WADMIN_EMAIL_CHARSET);
	}

	public int[] ListInstalledLanguages()
	{
		return Impl.ListInstalledLanguages();
	}

	public DataSet ReadServerVersion()
	{
		return Impl.ReadServerVersion();
	}

	public DepartmentsDataSet ReadDepartments(int language)
	{
		return Impl.ReadDepartments(language);
	}

	public DepartmentsDataSet ReadDepartmentsByEntity(Guid entityUid, Guid entityTypeUid, int language)
	{
		return Impl.ReadDepartmentsByEntity(entityUid, entityTypeUid, language);
	}

	public bool GetSingleCurrencyEnforced()
	{
		return Impl.GetSingleCurrencyEnforced();
	}

	public void SetSingleCurrencyEnforced(bool bEnforced)
	{
		Impl.SetSingleCurrencyEnforced(bEnforced);
	}

	public string GetServerCurrency()
	{
		return Impl.GetServerCurrency();
	}

	public void SetServerCurrency(string sCurrency)
	{
		Impl.SetServerCurrency(sCurrency);
	}

	public StatusingSettingsDataSet ReadStatusingSettings()
	{
		return Impl.ReadStatusingSettings();
	}

	public void UpdateStatusingSettings(StatusingSettingsDataSet dsDelta)
	{
		Impl.UpdateStatusingSettings(dsDelta);
	}

	public void QueueApplyResourceCapacityTimeRange(Guid jobUid, bool forceFullSync)
	{
		Impl.QueueApplyResourceCapacityTimeRange(jobUid, forceFullSync);
	}

	public int GetDatabaseTimeout(DatabaseTimeoutType timeoutType)
	{
		return Impl.GetDatabaseTimeout(timeoutType);
	}

	public void SetDatabaseTimeout(DatabaseTimeoutType timeoutType, int timeout)
	{
		Impl.SetDatabaseTimeout(timeoutType, timeout);
	}

	public VersionsDataSet GetProjectProfessionalMinimumBuildNumbers()
	{
		return Impl.GetProjectProfessionalMinimumBuildNumbers();
	}

	public void SetProjectProfessionalMinimumBuildNumbers(VersionsDataSet versions)
	{
		Impl.SetProjectProfessionalMinimumBuildNumbers(versions);
	}

	public void UpdateUserSyncSetting(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings userSyncSetting)
	{
		Impl.UpdateUserSyncSetting(userSyncSetting);
	}

	public void SetADSyncReplacementCharacter(char? replacementCharacter)
	{
		Impl.SetADSyncReplacementCharacter(replacementCharacter);
	}

	public char? GetADSyncReplacementCharacter()
	{
		return Impl.GetADSyncReplacementCharacter();
	}

	public FiscalPeriodDataSet ReadFiscalPeriods(int fiscalYear)
	{
		return Impl.ReadFiscalPeriods(fiscalYear);
	}

	public FiscalYearDataSet ReadAllDefinedFiscalYears()
	{
		return Impl.ReadAllDefinedFiscalYears();
	}

	public TimeSheetSettingsDataSet ReadTimeSheetSettings()
	{
		return Impl.ReadTimeSheetSettings();
	}

	public void UpdateTimeSheetSettings(TimeSheetSettingsDataSet dsDelta)
	{
		Impl.UpdateTimeSheetSettings(dsDelta);
	}

	public bool IsCachingEnabled(CacheType cacheType)
	{
		return Impl.IsCachingEnabled(cacheType);
	}

	public void EnableCaching(CacheType cacheType, bool enable)
	{
		Impl.EnableCaching(cacheType, enable);
	}

	public TimesheetManagersDataSet ReadTimesheetManagers()
	{
		return Impl.ReadTimesheetManagers();
	}

	public void UpdateTimesheetManagers(TimesheetManagersDataSet managers)
	{
		Impl.UpdateTimesheetManagers(managers);
	}

	public ADSyncERPSettings3 GetActiveDirectorySyncEnterpriseResourcePoolSettings3()
	{
		return Impl.GetActiveDirectorySyncEnterpriseResourcePoolSettings3();
	}

	public void SetActiveDirectorySyncEnterpriseResourcePoolSettings3(ADSyncERPSettings3 settings)
	{
		Impl.SetActiveDirectorySyncEnterpriseResourcePoolSettings3(settings);
	}

	public char ReadServerListSeparator()
	{
		return Impl.ReadServerListSeparator();
	}

	internal Admin(IPlatformContext context)
	{
		_context = context;
	}
}
