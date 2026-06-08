using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Reporting : BusinessObject
{
	public Reporting(IPlatformContext context)
		: base(context)
	{
	}

	public void AttributeReportingSettingsChanged(Guid olapDatabaseUid, Hashtable attributeUidHashTable)
	{
		if (attributeUidHashTable == null)
		{
			return;
		}
		foreach (Guid key in attributeUidHashTable.Keys)
		{
			QueueSystem.SendReportingAttributeCubeSettingsChanged(_context, key, olapDatabaseUid);
		}
	}

	public void AttributeReportingDepartmentsChanged(Guid olapDatabaseUid, Guid CustomFieldPropGuid, List<Guid> attributeUidListTable)
	{
		if (attributeUidListTable == null)
		{
			return;
		}
		foreach (Guid item in attributeUidListTable)
		{
			QueueSystem.SendReportingAttributeCubeDepartmentChanged(_context, item, olapDatabaseUid, CustomFieldPropGuid);
		}
	}

	public void ReportingOlapDatabaseSettingsChanged(Guid olapDatabaseUid, bool IsInactiveTasksEnabled)
	{
		QueueSystem.SendReportingOlapDatabaseSettingsChanged(_context, olapDatabaseUid, IsInactiveTasksEnabled);
	}

	public bool GetResourceCapacityTimeRange(out DateTime start, out DateTime end)
	{
		ReportingResourceDal reportingResource = _context.Dal.Reporting.ReportingResource;
		TimeRange resourceCapacityTimeRange = reportingResource.GetResourceCapacityTimeRange();
		start = DateTime.MinValue;
		end = DateTime.MinValue;
		if (resourceCapacityTimeRange != null)
		{
			start = resourceCapacityTimeRange.Start;
			end = resourceCapacityTimeRange.End;
			return true;
		}
		return false;
	}

	public string GetProjectWorkspaceInternalHRef(Guid projectUid)
	{
		Admin admin = new Admin(_context);
		if (admin.TryGetServerRootURL(projectUid, out var wssServerRootUrl, out var webName))
		{
			return wssServerRootUrl + "/" + webName;
		}
		return string.Empty;
	}

	public bool VerifyRDBViews()
	{
		try
		{
			if (RDBUtils.IsRDBUserViewsEnabled())
			{
				return _context.Dal.Reporting.ReportingMetadata.CheckReportingViews() == 0;
			}
			_context.Error.SendTraceTag(8945801u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Flight is turned off. Online Config");
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(8945802u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "VerifyRDBViews failed. Error: {0}", ex);
			return false;
		}
		return true;
	}

	public bool RepairRDBViews()
	{
		bool result = true;
		try
		{
			if (RDBUtils.IsRDBUserViewsEnabled())
			{
				using DAL.IAppLockScope appLockScope = _context.Dal.GetAppLockScope();
				_context.Dal.BeginTransaction();
				ReportingMetadataDal reportingMetadata = _context.Dal.Reporting.ReportingMetadata;
				appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Shared);
				result = ((!RepairReportingViewsDatabaseUpgrade.IsInstalled(_context.Dal)) ? (reportingMetadata.RepairReportingViews_Obsolete() == 0) : (reportingMetadata.RepairReportingViews2() == 0));
				_context.Dal.CommitTransaction();
			}
			else
			{
				_context.Error.SendTraceTag(8945804u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Flight is turned off. Online Config");
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(8945805u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, $"RepairRDBViews failed. Error: {ex.ToString()}");
			_context.Dal.RollbackTransaction();
			return false;
		}
		return result;
	}
}
