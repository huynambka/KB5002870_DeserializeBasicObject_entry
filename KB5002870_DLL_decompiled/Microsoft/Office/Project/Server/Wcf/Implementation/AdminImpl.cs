using System;
using System.Data;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Admin")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Admin/", Name = "Admin", Description = "Contains the Admin web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class AdminImpl : BusinessObjectWrapperBase, IAdmin
{
	internal AdminImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Admin", errorConversionDelegate)
	{
	}

	internal AdminImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Admin", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public ADSyncGroupSettings GetActiveDirectorySyncGroupSettings()
	{
		ADSyncGroupSettings retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetActiveDirectorySyncGroupSettings", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageActiveDirectorySettings, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetActiveDirectorySyncGroupSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetActiveDirectorySyncGroupSettings(ADSyncGroupSettings settings)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetActiveDirectorySyncGroupSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetActiveDirectorySyncGroupSettings(settings);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueADSyncJob(Guid jobUid, bool erpSync, bool groupSync)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueADSyncJob", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueADSyncJob(jobUid, erpSync, groupSync);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetLineClassDataSet ReadLineClasses(TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState)
	{
		TimesheetLineClassDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLineClasses", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadLineClasses(type, classState);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimePeriodDataSet ReadPeriods(TimesheetEnum.PeriodState p0)
	{
		TimePeriodDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPeriods", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadPeriods(p0);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void PurgeTimesheetAuditLog()
	{
		base.Invoker.InvokeBusinessObjectMethod("PurgeTimesheetAuditLog", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimeTracking);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.PurgeTimesheetAuditLog();
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetAuditExportDataSet ReadTimesheetAuditLog(DateTime auditStart, DateTime auditFinish, DateTime periodStart, DateTime periodFinish, TimesheetEnum.AuditType auditType)
	{
		TimesheetAuditExportDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetAuditLog", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadTimesheetAuditLog(auditStart, auditFinish, periodStart, periodFinish, auditType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateReportingPeriods(TimePeriodDataSet dsDelta, bool validationOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateReportingPeriods", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateReportingPeriods(dsDelta, validationOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateLineClasses(TimesheetLineClassDataSet dsDelta)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateLineClasses", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimeTracking);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateLineClasses(dsDelta);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public UnsubmittedTimesheetDataSet ReadPeriodsWithUnsubmittedTimesheet(Guid[] periods)
	{
		UnsubmittedTimesheetDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPeriodsWithUnsubmittedTimesheet", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadPeriodsWithUnsubmittedTimesheet(periods);
			}
		});
		return retval;
	}

	[Obsolete("Use SPAdministrationWebApplication.UpdateMailSettings instead")]
	[OperationBehavior]
	[WebMethod]
	public int SetNotificationAdminInfoNoResult(string WADMIN_ORG_EMAIL_ADDRESS, string WADMIN_NTFY_FROM_EMAIL, string WADMIN_NTFY_EMAIL_TRAILER, string WADMIN_SMTP_SERVER_NAME, int WADMIN_SMTP_SERVER_PORT, string WADMIN_EMAIL_CHARSET)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("SetNotificationAdminInfoNoResult", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.SetNotificationAdminInfoNoResult(WADMIN_ORG_EMAIL_ADDRESS, WADMIN_NTFY_FROM_EMAIL, WADMIN_NTFY_EMAIL_TRAILER, WADMIN_SMTP_SERVER_NAME, WADMIN_SMTP_SERVER_PORT, WADMIN_EMAIL_CHARSET);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int[] ListInstalledLanguages()
	{
		int[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ListInstalledLanguages", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ListInstalledLanguages();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadServerVersion()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadServerVersion", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadServerVersion();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DepartmentsDataSet ReadDepartments(int language)
	{
		DepartmentsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDepartments", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewProjectCenter, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadDepartments(language);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DepartmentsDataSet ReadDepartmentsByEntity(Guid entityUid, Guid entityTypeUid, int language)
	{
		DepartmentsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDepartmentsByEntity", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadDepartmentsByEntity(entityUid, entityTypeUid, language);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool GetSingleCurrencyEnforced()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("GetSingleCurrencyEnforced", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManageServerConfiguration, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetSingleCurrencyEnforced();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetSingleCurrencyEnforced(bool bEnforced)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetSingleCurrencyEnforced", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetSingleCurrencyEnforced(bEnforced);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string GetServerCurrency()
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetServerCurrency", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetServerCurrency();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetServerCurrency(string sCurrency)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetServerCurrency", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetServerCurrency(sCurrency);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingSettingsDataSet ReadStatusingSettings()
	{
		StatusingSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusingSettings", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadStatusingSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateStatusingSettings(StatusingSettingsDataSet dsDelta)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateStatusingSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimeTracking);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateStatusingSettings(dsDelta);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueApplyResourceCapacityTimeRange(Guid jobUid, bool forceFullSync)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueApplyResourceCapacityTimeRange", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueApplyResourceCapacityTimeRange(jobUid, forceFullSync);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int GetDatabaseTimeout(DatabaseTimeoutType timeoutType)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetDatabaseTimeout", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetDatabaseTimeout(timeoutType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetDatabaseTimeout(DatabaseTimeoutType timeoutType, int timeout)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetDatabaseTimeout", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetDatabaseTimeout(timeoutType, timeout);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public VersionsDataSet GetProjectProfessionalMinimumBuildNumbers()
	{
		VersionsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectProfessionalMinimumBuildNumbers", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetProjectProfessionalMinimumBuildNumbers();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetProjectProfessionalMinimumBuildNumbers(VersionsDataSet versions)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetProjectProfessionalMinimumBuildNumbers", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetProjectProfessionalMinimumBuildNumbers(versions);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateUserSyncSetting(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings userSyncSetting)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateUserSyncSetting", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateUserSyncSetting(userSyncSetting);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SetADSyncReplacementCharacter(char? replacementCharacter)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetADSyncReplacementCharacter", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetADSyncReplacementCharacter(replacementCharacter);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public char? GetADSyncReplacementCharacter()
	{
		char? retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetADSyncReplacementCharacter", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetADSyncReplacementCharacter();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public FiscalPeriodDataSet ReadFiscalPeriods(int fiscalYear)
	{
		FiscalPeriodDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadFiscalPeriods", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadFiscalPeriods(fiscalYear);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public FiscalYearDataSet ReadAllDefinedFiscalYears()
	{
		FiscalYearDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAllDefinedFiscalYears", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadAllDefinedFiscalYears();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimeSheetSettingsDataSet ReadTimeSheetSettings()
	{
		TimeSheetSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimeSheetSettings", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadTimeSheetSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateTimeSheetSettings(TimeSheetSettingsDataSet dsDelta)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateTimeSheetSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimeTracking);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateTimeSheetSettings(dsDelta);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsCachingEnabled(CacheType cacheType)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsCachingEnabled", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.IsCachingEnabled(cacheType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void EnableCaching(CacheType cacheType, bool enable)
	{
		base.Invoker.InvokeBusinessObjectMethod("EnableCaching", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.EnableCaching(cacheType, enable);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetManagersDataSet ReadTimesheetManagers()
	{
		TimesheetManagersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetManagers", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadTimesheetManagers();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateTimesheetManagers(TimesheetManagersDataSet managers)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateTimesheetManagers", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimeTracking);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateTimesheetManagers(managers);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ADSyncERPSettings3 GetActiveDirectorySyncEnterpriseResourcePoolSettings3()
	{
		ADSyncERPSettings3 retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetActiveDirectorySyncEnterpriseResourcePoolSettings3", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetActiveDirectorySyncEnterpriseResourcePoolSettings3();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetActiveDirectorySyncEnterpriseResourcePoolSettings3(ADSyncERPSettings3 settings)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetActiveDirectorySyncEnterpriseResourcePoolSettings3", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetActiveDirectorySyncEnterpriseResourcePoolSettings3(settings);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public char ReadServerListSeparator()
	{
		char retval = '\0';
		base.Invoker.InvokeBusinessObjectMethod("ReadServerListSeparator", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadServerListSeparator();
			}
		});
		return retval;
	}
}
