using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class View : BusinessObject
{
	private static Guid SecurityAvailableViewKillSwitch = new Guid("7c092bb2-24ed-405f-9f06-0abb01633dc2");

	public View(IPlatformContext context)
		: base(context)
	{
	}

	public virtual int CopyViewReports(Guid view_uid, string view_new_name)
	{
		_context.Error.SendTraceTag(947154225u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start CopyViewReportsForViewIDNoResult( view_uid='{view_uid}', view_new_name='{PIIUtility.FormatForPIIScrub(view_new_name)}') by resource '{_context.ResId}'.");
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return -1;
		}
		if (view_uid == ViewConstants.MyWorkDetailsViewUID)
		{
			_context.Error.AddGeneralErrorTag(946431281u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Cannot copy the builtin mywork details view.", PSErrorID.AdminViewCannotCopyDefaultView);
			return -1;
		}
		if (view_uid == ViewConstants.MyTimesheetViewUID)
		{
			_context.Error.AddGeneralErrorTag(946431282u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Cannot copy the builtin my timesheet view.", PSErrorID.AdminViewCannotCopyDefaultView);
			return -1;
		}
		if (view_new_name == null || view_new_name.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(946431283u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Cannot create a view with empty name", PSErrorID.GeneralInvalidColumnValue, null);
			return -1;
		}
		view_new_name = view_new_name.Trim();
		if (view_new_name.Length > 255)
		{
			_context.Error.AddGeneralErrorTag(946431284u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View name has more than 255 characters.", PSErrorID.GeneralInvalidColumnValue, "WVIEW_NAME");
			return -1;
		}
		DAL dal = _context.Dal;
		PWAViewReportsDataSet pWAViewReportsDataSet = dal.Operational.View.ReadViewSummariesAll();
		LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, dal.Context);
		int num = -1;
		PWAViewReportsDataSet.ViewReportsRow viewReportsRow = pWAViewReportsDataSet.ViewReports.FindByWVIEW_UID(view_uid);
		if (viewReportsRow != null)
		{
			num = viewReportsRow.WVIEW_TYPE;
			if (num == 6 && Engagement.IsResourceEngagementsFeatureEnabled(_context))
			{
				_context.Error.AddGeneralErrorTag(8754338u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Attempt to copy view for unsupported resource plan.", PSErrorID.ResourcePlanFeatureNotSupported);
				return -1;
			}
		}
		foreach (PWAViewReportsDataSet.ViewReportsRow row in pWAViewReportsDataSet.ViewReports.Rows)
		{
			if (row.WVIEW_NAME.Trim() == view_new_name && row.WVIEW_TYPE == num)
			{
				_context.Error.AddGeneralErrorTag(880435578u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View with the same name and type already exists", PSErrorID.AdminViewNameAlreadyExists, null);
				return -1;
			}
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)207, (ProjectEntity)29);
		int result = dal.Operational.View.CopyViewReportsForViewID(view_uid, view_new_name);
		_context.Error.SendTraceTag(947154226u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End CopyViewReportsForViewIDNoResult( view_uid='{view_uid}', view_new_name='{PIIUtility.FormatForPIIScrub(view_new_name)}') by resource '{_context.ResId}'.");
		return result;
	}

	public virtual int DeleteViewReports(Guid view_uid)
	{
		_context.Error.SendTraceTag(947154227u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start DeleteViewReportsForViewIDNoResult( view_uid='{view_uid}') by resource '{_context.ResId}'.");
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return -1;
		}
		if (view_uid == ViewConstants.MyWorkDetailsViewUID)
		{
			_context.Error.AddGeneralErrorTag(946431285u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Cannot delete the builtin mywork details view.", PSErrorID.AdminViewCannotDeleteDefaultView);
			return -1;
		}
		if (view_uid == ViewConstants.MyTimesheetViewUID)
		{
			_context.Error.AddGeneralErrorTag(946431286u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Cannot delete the builtin my timesheet view.", PSErrorID.AdminViewCannotDeleteDefaultView);
			return -1;
		}
		if (view_uid == ViewConstants.SelectTasksForTLViewUID)
		{
			_context.Error.AddGeneralErrorTag(2228997u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Cannot delete the builtin select tasks for timeline view.", PSErrorID.AdminViewCannotDeleteDefaultView);
			return -1;
		}
		PWAViewReportsDataSet pWAViewReportsDataSet = ReadViewInternal(view_uid);
		if (pWAViewReportsDataSet == null)
		{
			return -1;
		}
		if (pWAViewReportsDataSet.ViewReports.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(946431287u, ULSCat.msoulscat_PS_ProjectServerGeneral, $"Submitted data has been tampered with, received invalid Guid (view_uid='{view_uid}')", PSErrorID.AdminViewDataWasTampered, null);
			return -1;
		}
		int status = -1;
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)207, (ProjectEntity)29);
		_context.Dal.Operational.View.DeleteViewReportsForViewID(view_uid, out status);
		if (status != 0)
		{
			_context.Error.AddGeneralErrorTag(20022356u, ULSCat.msoulscat_PS_ProjectServerGeneral, "You need to create a new view for this type before you delete this view", PSErrorID.AdminViewOnlyOneViewExists);
		}
		int columnAsInt = PSDataTable.GetColumnAsInt32(pWAViewReportsDataSet.ViewReports.Rows[0], "WVIEW_TYPE");
		if (columnAsInt == 9)
		{
			new TimeSheet(_context).UpdateCurrentTimesheetViewSet();
		}
		_context.Error.SendTraceTag(947154228u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End DeleteViewReportsForViewIDNoResult( view_uid='{view_uid}') by resource '{_context.ResId}'.");
		return status;
	}

	public virtual ViewFieldsDataSet ReadWorkFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.MYWORK);
	}

	public ViewFieldList ReadWorkFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.MYWORK);
	}

	public virtual ViewFieldsDataSet ReadTimeSheetFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.TIMESHEET);
	}

	public virtual ViewFieldList ReadTimeSheetFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.TIMESHEET);
	}

	public virtual ViewFieldsDataSet ReadProjectFields(Guid table_uid)
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.PROJECT, table_uid);
	}

	public virtual ViewFieldList ReadProjectFields2(Guid table_uid)
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.PROJECT, table_uid);
	}

	public virtual ViewFieldsDataSet ReadPortfolioFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.PORTFOLIO);
	}

	public virtual ViewFieldList ReadPortfolioFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.PORTFOLIO);
	}

	public virtual ViewFieldsDataSet ReadResourceCenterFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.RESCENTER);
	}

	public virtual ViewFieldList ReadResourceCenterFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.RESCENTER);
	}

	public virtual ViewFieldsDataSet ReadResourceAssignmentFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.RESOURCEASSN);
	}

	public virtual ViewFieldList ReadResourceAssignmentFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.RESOURCEASSN);
	}

	public virtual ViewFieldsDataSet ReadResourcePlanFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.RESPLAN);
	}

	public virtual ViewFieldList ReadResourcePlanFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.RESPLAN);
	}

	public virtual ViewFieldsDataSet ReadEngagementsFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.ENGAGEMENT);
	}

	public virtual ViewFieldList ReadEngagementsFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.ENGAGEMENT);
	}

	public virtual ViewFieldsDataSet ReadProjectEngagementsFields()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.PROJECTENGAGEMENT);
	}

	public virtual ViewFieldList ReadProjectEngagementsFields2()
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewFieldsForView(ViewConstants.ViewType.PROJECTENGAGEMENT);
	}

	public virtual Guid[] GetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid)
	{
		if (!typeof(ViewConstants.ViewType).IsEnumDefined(viewTypeNum))
		{
			_context.Error.AddGeneralErrorTag(8271369u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View type does not exist.", PSErrorID.GeneralInvalidValue, viewTypeNum);
			return new Guid[0];
		}
		return GetViewRequiredFieldUidsForView((ViewConstants.ViewType)viewTypeNum, tableType, viewUid);
	}

	public virtual Guid[] GetViewRequiredFieldUidsForView(ViewConstants.ViewType viewType, TableConstants.TableType tableType, Guid viewUid)
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		return _context.GetViewRequiredFieldUidsForView(viewType, tableType, viewUid);
	}

	public virtual GanttSchemesDataSet ReadGanttSchemes(int scheme_type)
	{
		GanttSchemesDataSet ganttSchemesDataSet = null;
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		DAL dal = _context.Dal;
		ganttSchemesDataSet = dal.Operational.View.GetGanttSchemesForType(scheme_type);
		PrjAdminResourceManager.LocalizeColumns(ganttSchemesDataSet.GanttSchemes, _context, ganttSchemesDataSet.GanttSchemes.WGANTT_SCHEME_NAMEColumn.ColumnName);
		return ganttSchemesDataSet;
	}

	public PWAViewReportsDataSet ReadViewSummaries()
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = _context.Dal.Operational.View.ReadViewSummariesAll();
		LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, _context);
		bool flag = Engagement.IsResourceEngagementsFeatureEnabled(_context);
		DeleteViewsFromDataSet(pWAViewReportsDataSet, new Guid[2]
		{
			ViewConstants.ViewReportProjectEngagementSummary,
			ViewConstants.ViewReportProjectEngagementSummary2
		});
		if (!flag)
		{
			Guid[] viewUids = new Guid[4]
			{
				ViewConstants.ViewReportEngagementDetails,
				ViewConstants.ViewReportEngagementSummary,
				ViewConstants.ViewReportEngagementDetails2,
				ViewConstants.ViewReportEngagementSummary2
			};
			DeleteViewsFromDataSet(pWAViewReportsDataSet, viewUids);
		}
		else
		{
			(from row in pWAViewReportsDataSet.ViewReports.OfType<PWAViewReportsDataSet.ViewReportsRow>()
				where row.RowState != DataRowState.Deleted && !row.IsWVIEW_TYPENull() && row.WVIEW_TYPE == 6
				select row).Apply(delegate(PWAViewReportsDataSet.ViewReportsRow row)
			{
				row.Delete();
			});
		}
		pWAViewReportsDataSet.ViewReports.AcceptChanges();
		return pWAViewReportsDataSet;
	}

	public virtual PWAViewReportsDataSet ManagerReadView(Guid view_uid)
	{
		return ReadViewInternal(view_uid);
	}

	private PWAViewReportsDataSet ReadViewInternal(Guid view_uid, bool bCheckUserPermission = false, bool localizeNameAndDescription = true)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = null;
		bool flag = Engagement.IsResourceEngagementsFeatureEnabled(_context);
		Guid guid = new Guid("1b52c8cd-16fe-4a65-bd2f-dd8c406c6331");
		DAL dal = _context.Dal;
		if (!bCheckUserPermission)
		{
			pWAViewReportsDataSet = ((!OptimizeSelectViewFieldsDatabaseUpgrade.IsInstalled(dal) || SPKillSwitch.IsActivated(guid, "12/7/2017", "ProjectServer_OptimizedSelectViewFieldsKillSwitch")) ? dal.Operational.View.GetViewReportAndFieldsForViewUID_Obsolete(view_uid) : dal.Operational.View.GetViewReportAndFieldsForViewUID3(view_uid));
		}
		else
		{
			int status = -1;
			pWAViewReportsDataSet = ((!SecurityAvailableViewsDatabaseUpgrade.IsInstalled(dal) || SPKillSwitch.IsActivated(SecurityAvailableViewKillSwitch, "12/27/2017", "ProjectServer_SecurityAvailableViewKillSwitch")) ? dal.Operational.View.GetViewReportAndFieldsUserCanSeeForViewUID_Obsolete(view_uid, _context.EncodedClaims, _context.ResId, out status) : dal.Operational.View.GetViewReportAndFieldsUserCanSeeForViewUID3(view_uid, _context.EncodedClaims, _context.ResId, out status));
			if (status != 0)
			{
				_context.Error.AddGeneralErrorTag(880435760u, ULSCat.msoulscat_PS_ProjectServerGeneral, "User does not have permission to this view.", PSErrorID.AdminViewNotAccessibleToUser);
				return null;
			}
		}
		if (flag)
		{
			CleanupResourcePlanExistsField(pWAViewReportsDataSet);
		}
		if (flag && pWAViewReportsDataSet != null && pWAViewReportsDataSet.ViewReports.OfType<PWAViewReportsDataSet.ViewReportsRow>().Any((PWAViewReportsDataSet.ViewReportsRow row) => row.WVIEW_TYPE == 6))
		{
			_context.Error.AddGeneralErrorTag(8754339u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Attempt to access PWA view for unsupported resource plan feature.", PSErrorID.ResourcePlanFeatureNotSupported);
			return null;
		}
		FillViewFieldsConvStringColumn(pWAViewReportsDataSet.ViewReportFields);
		if (pWAViewReportsDataSet != null && localizeNameAndDescription)
		{
			LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, _context);
			FixUpSecurityCategory(pWAViewReportsDataSet.SecurityCategoryObjects);
		}
		return pWAViewReportsDataSet;
	}

	private static void CleanupResourcePlanExistsField(PWAViewReportsDataSet ds)
	{
		if (ds == null || ds.ViewReports == null || ds.ViewReports.Count == 0)
		{
			return;
		}
		ViewConstants.ViewType wVIEW_TYPE = (ViewConstants.ViewType)ds.ViewReports[0].WVIEW_TYPE;
		Guid wVIEW_UID = ds.ViewReports[0].WVIEW_UID;
		if (wVIEW_TYPE == ViewConstants.ViewType.PORTFOLIO || wVIEW_TYPE == ViewConstants.ViewType.ANALYSIS || wVIEW_TYPE == ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION)
		{
			PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow = ds.ViewReportFields.FindByWFIELD_UIDWVIEW_UID(ViewFieldUid.ResourcePlanExists, wVIEW_UID);
			if (viewReportFieldsRow != null)
			{
				viewReportFieldsRow.Delete();
				viewReportFieldsRow.AcceptChanges();
			}
		}
	}

	internal void FixUpSecurityCategory(PWAViewReportsDataSet.SecurityCategoryObjectsDataTable securityCategoryObjectsDataTable)
	{
		PrjAdminResourceManager.LocalizeColumns(securityCategoryObjectsDataTable, _context, "WSEC_CAT_NAME");
	}

	internal static void LocalizeViewNameAndDescriptionColumns(DataTable viewReportsDataTable, ITextConvCultureProvider cultureProvider)
	{
		if (viewReportsDataTable.HasColumn("WVIEW_DESCRIPTION"))
		{
			PrjAdminResourceManager.LocalizeColumns(viewReportsDataTable, cultureProvider, "WVIEW_NAME", "WVIEW_DESCRIPTION");
		}
		else
		{
			PrjAdminResourceManager.LocalizeColumns(viewReportsDataTable, cultureProvider, "WVIEW_NAME");
		}
	}

	private void FillViewFieldsConvStringColumn(PWAViewReportsDataSet.ViewReportFieldsDataTable table, bool useSQLName = false)
	{
		if (table == null || table.Rows == null || table.Columns == null)
		{
			return;
		}
		foreach (PWAViewReportsDataSet.ViewReportFieldsRow row in table.Rows)
		{
			if (string.IsNullOrEmpty(row.CONV_STRING) || row.IsWFIELD_IS_CUSTOM_FIELDNull() || row.WFIELD_IS_CUSTOM_FIELD != 1)
			{
				string text = ConvStringUtility.TryGetViewFieldToken(row.WFIELD_UID);
				if (!string.IsNullOrEmpty(text))
				{
					row.CONV_STRING = PrjAdminResourceManager.GetString(text, _context);
				}
				else if (useSQLName)
				{
					row.CONV_STRING = row.WFIELD_NAME_SQL;
				}
				else
				{
					_context.Error.SendTraceTag(5564251u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, $"Could not find the string token for [ViewFieldUid={row.WFIELD_UID}], possible cause: missing key from dictionary.");
				}
			}
		}
		table.AcceptChanges();
	}

	public virtual PWAViewReportsDataSet ReadView(Guid view_uid)
	{
		return ReadViewInternal(view_uid, bCheckUserPermission: true);
	}

	public PWAViewReportsDataSet ReadTimesheetViewWithFallback(Guid ts_uid, ref Guid view_uid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = null;
		if (_context.Error.HasErrors)
		{
			return null;
		}
		DAL dal = _context.Dal;
		pWAViewReportsDataSet = dal.Operational.View.GetViewReportAndFieldsForTimesheetViewUIDWithFallback(ts_uid, view_uid);
		if (pWAViewReportsDataSet != null && pWAViewReportsDataSet.ViewReports != null && pWAViewReportsDataSet.ViewReports.Rows.Count > 0)
		{
			Guid wVIEW_UID = pWAViewReportsDataSet.ViewReports[0].WVIEW_UID;
			if (wVIEW_UID != view_uid)
			{
				_context.Error.SendTraceTag(6682641u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "ReadTimesheetViewWithFallback, unable to find requested view_uid. [ts_uid = {0}][requested_view_uid = {1}][returned_view_uid = {2}]", ts_uid, view_uid, wVIEW_UID);
				view_uid = wVIEW_UID;
			}
		}
		else
		{
			_context.Error.SendTraceTag(6682642u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.High, "ReadTimesheetViewWithFallback, unable to find any views for timesheet. [ts_uid = {0}][requested_view_uid = {1}]", ts_uid, view_uid);
		}
		FillViewFieldsConvStringColumn(pWAViewReportsDataSet.ViewReportFields, useSQLName: true);
		LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, _context);
		return pWAViewReportsDataSet;
	}

	public virtual PWAViewReportsDataSet ReadTimesheetView(Guid ts_uid, Guid view_uid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = null;
		if (_context.Error.HasErrors)
		{
			return null;
		}
		DAL dal = _context.Dal;
		pWAViewReportsDataSet = dal.Operational.View.GetViewReportAndFieldsForTimesheetViewUID(ts_uid, view_uid);
		FillViewFieldsConvStringColumn(pWAViewReportsDataSet.ViewReportFields, useSQLName: true);
		LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, _context);
		return pWAViewReportsDataSet;
	}

	public virtual bool CheckDuplicateViewName(int viewType, string viewName)
	{
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		DAL dal = _context.Dal;
		PWAViewReportsDataSet pWAViewReportsDataSet = dal.Operational.View.ReadViewSummariesAll();
		LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, _context);
		foreach (PWAViewReportsDataSet.ViewReportsRow row in pWAViewReportsDataSet.ViewReports.Rows)
		{
			if (PSDataTable.GetColumnAsString(row, "WVIEW_NAME").Trim() == viewName.Trim() && PSDataTable.GetColumnAsInt32(row, "WVIEW_TYPE") == viewType)
			{
				_context.Error.AddGeneralErrorTag(946431288u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View with the same name and type already exists", PSErrorID.AdminViewNameAlreadyExists, null);
				return false;
			}
		}
		return true;
	}

	public virtual void UpdateView(PWAViewReportsDataSet dsNew)
	{
		_context.Error.SendTraceTag(947154229u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start UpdateView( language_id='{_context.LCID}') by resource '{_context.ResId}'.");
		CheckViewsPermission(PSSecurityGlobalPermission.ManageViews);
		if (_context.Error.HasErrors)
		{
			return;
		}
		DAL dal = _context.Dal;
		DataRow row = dsNew.ViewReports.Rows[0];
		Guid columnAsGuid = PSDataTable.GetColumnAsGuid(row, "WVIEW_UID");
		if (columnAsGuid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(896872825u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Submitted data has been tampered with", PSErrorID.AdminViewDataWasTampered, null);
			return;
		}
		if (dsNew.ViewReports[0].RowState == DataRowState.Added && dsNew.ViewReports[0].IsWVIEW_TYPENull())
		{
			_context.Error.AddGeneralErrorTag(946431289u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View type cannot be null.", PSErrorID.GeneralInvalidColumnValue, "WVIEW_TYPE");
			return;
		}
		string text = PSDataTable.GetColumnAsString(row, "WVIEW_NAME").Trim();
		int columnAsInt = PSDataTable.GetColumnAsInt32(row, "WVIEW_TYPE");
		if (columnAsInt == ViewConstants.ObsoleteDataAnalysisViewTypeId)
		{
			_context.Error.AddGeneralErrorTag(1630626150u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Data Analysis views are obsolete; you cannot create views of that type any more.", PSErrorID.GeneralInvalidValue);
			return;
		}
		if (text.Length > 255)
		{
			_context.Error.AddGeneralErrorTag(947350881u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View name has more than 255 characters.", PSErrorID.GeneralInvalidColumnValue, "WVIEW_NAME");
			return;
		}
		_context.Error.SendTraceTag(947154230u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"UpdateView: viewUID='{columnAsGuid}, viewname='{PIIUtility.FormatForPIIScrub(text)}', viewtype={columnAsInt}.");
		int columnAsInt2 = PSDataTable.GetColumnAsInt32(row, "WVIEW_SPLITTER_POS");
		if (columnAsInt2 < 0 || columnAsInt2 > 10000)
		{
			_context.Error.AddGeneralErrorTag(880435577u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Left offset for spliter-bar is an integer and has range of 0-1000", PSErrorID.AdminViewInvalidDividerPosition, null);
			return;
		}
		PWAViewReportsDataSet pWAViewReportsDataSet = dal.Operational.View.ReadViewSummariesAll();
		LocalizeViewNameAndDescriptionColumns(pWAViewReportsDataSet.ViewReports, _context);
		foreach (PWAViewReportsDataSet.ViewReportsRow row2 in pWAViewReportsDataSet.ViewReports.Rows)
		{
			if (columnAsInt == PSDataTable.GetColumnAsInt32(row2, "WVIEW_TYPE") && PSDataTable.GetColumnAsString(row2, "WVIEW_NAME").Trim() == text && columnAsGuid != PSDataTable.GetColumnAsGuid(row2, "WVIEW_UID"))
			{
				_context.Error.AddGeneralErrorTag(18416513u, ULSCat.msoulscat_PS_ProjectServerGeneral, "View with the same name and type already exists", PSErrorID.AdminViewNameAlreadyExists, null);
				return;
			}
		}
		PWAViewReportsDataSet pWAViewReportsDataSet2 = ReadViewInternal(columnAsGuid, bCheckUserPermission: false, localizeNameAndDescription: false);
		if (pWAViewReportsDataSet2 == null)
		{
			return;
		}
		if (pWAViewReportsDataSet2.ViewReports.Rows.Count > 0 && pWAViewReportsDataSet2.ViewReports[0].WVIEW_TYPE != columnAsInt)
		{
			_context.Error.AddGeneralErrorTag(896872826u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Submitted data has been tampered with", PSErrorID.AdminViewDataWasTampered, null);
			return;
		}
		if (GetAddedAndModifiedRowCount(dsNew.ViewReportFields) > 256)
		{
			_context.Error.AddGeneralErrorTag(909339507u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Exceeded the maximum number of items allowed for the displayed fileds list", PSErrorID.AdminViewMaxDisplayedFieldsNumberExceeded, null);
			return;
		}
		Guid[] viewRequiredFieldUidsForView = GetViewRequiredFieldUidsForView((ViewConstants.ViewType)columnAsInt, TableConstants.GetTableTypeFromGuid(PSDataTable.GetColumnAsGuid(row, "WTABLE_UID")), columnAsGuid);
		Guid[] array = viewRequiredFieldUidsForView;
		foreach (Guid guid in array)
		{
			PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow = dsNew.ViewReportFields.FindByWFIELD_UIDWVIEW_UID(guid, columnAsGuid);
			if (viewReportFieldsRow == null || viewReportFieldsRow.RowState == DataRowState.Deleted)
			{
				_context.Error.AddGeneralErrorTag(8271370u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Required field not present", PSErrorID.AdminViewRequiredFieldNotPresent, guid);
				return;
			}
		}
		PrjAdminResourceManager.TrimChanges(dsNew.ViewReports, pWAViewReportsDataSet2.ViewReports, _context, "WVIEW_NAME", "WVIEW_DESCRIPTION");
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)207, (ProjectEntity)29);
		dal.Operational.View.UpdateViewReportsDataSetToDatabase(dsNew);
		if (columnAsInt == 9)
		{
			new TimeSheet(_context).UpdateCurrentTimesheetViewSet();
		}
		_context.Error.SendTraceTag(947154231u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End UpdateView( language_id='{_context.LCID}') by resource '{_context.ResId}'.");
	}

	public virtual PWAViewReportsDataSet ReadViewWithRetry(ViewConstants.ViewType viewType, ref Guid viewUid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new View(_context).ReadView(viewUid);
		if (pWAViewReportsDataSet == null)
		{
			_context.Error.ClearAllGeneralErrors();
			Guid guid = viewUid;
			if (SecurityAvailableViewsDatabaseUpgrade.IsInstalled(_context.Dal) && !SPKillSwitch.IsActivated(SecurityAvailableViewKillSwitch, "12/27/2017", "ProjectServer_SecurityAvailableViewKillSwitch"))
			{
				viewUid = _context.Dal.Operational.View.GetAvailableViewForType2(_context.EncodedClaims, _context.ResId, (int)viewType);
			}
			else
			{
				viewUid = _context.Dal.Operational.View.GetAvailableViewForType_Obsolete(_context.EncodedClaims, _context.ResId, (int)viewType);
			}
			if (viewUid == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(5325597u, ULSCat.msoulscat_PS_ProjectServerGeneral, "User does not have permission to any view.", PSErrorID.AdminViewNotAccessibleToUser);
				return null;
			}
			_context.Error.SendTraceTag(5325598u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Reloading View Data Set. Old ViewId:{0}, New ViewId:{1}", guid, viewUid);
			pWAViewReportsDataSet = new View(_context).ReadView(viewUid);
		}
		return pWAViewReportsDataSet;
	}

	private static int GetAddedAndModifiedRowCount(PWAViewReportsDataSet.ViewReportFieldsDataTable viewReportFieldsDataTable)
	{
		int num = 0;
		foreach (PWAViewReportsDataSet.ViewReportFieldsRow item in viewReportFieldsDataTable)
		{
			if (item.RowState != DataRowState.Deleted)
			{
				num++;
			}
		}
		return num;
	}

	private void CheckViewsPermission(Guid permission)
	{
		Security security = new Security(_context);
		if (!security.CheckUserGlobalPermission(permission))
		{
			_context.Error.AddGeneralErrorTag(930112879u, ULSCat.msoulscat_PS_ProjectServerGeneral, "User does not have permission to manage views.", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	private static void DeleteViewsFromDataSet(PWAViewReportsDataSet ds, IEnumerable<Guid> viewUids)
	{
		foreach (Guid viewUid in viewUids)
		{
			ds.ViewReports.FindByWVIEW_UID(viewUid)?.Delete();
		}
	}

	public ViewFieldsDataSet GetAllPortfolioFieldsAndTypesTyped()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetAllPortfolioFieldsAndTypesTyped", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.PORTFOLIO);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ViewFieldList GetAllPortfolioFieldsAndTypesTyped2()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetAllPortfolioFieldsAndTypesTyped2", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			return _context.GetViewFieldsForView(ViewConstants.ViewType.PORTFOLIO);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ViewFieldsDataSet GetAllProjectFieldsAndTypesTyped(Guid table_uid)
	{
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.PROJECT, table_uid);
	}

	public ViewFieldList GetAllProjectFieldsAndTypesTyped2(Guid table_uid)
	{
		return _context.GetViewFieldsForView(ViewConstants.ViewType.PROJECT, table_uid);
	}

	public ViewFieldsDataSet GetAllResRegFieldsAndTypesTyped()
	{
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.RESCENTER);
	}

	public ViewFieldList GetAllResRegFieldsAndTypesTyped2()
	{
		return _context.GetViewFieldsForView(ViewConstants.ViewType.RESCENTER);
	}

	public ViewFieldsDataSet GetResourceAssignmentFieldsAndTypesTyped()
	{
		return _context.GetViewFieldsDataSetForView(ViewConstants.ViewType.RESOURCEASSN);
	}

	public ViewFieldList GetResourceAssignmentFieldsAndTypesTyped2()
	{
		return _context.GetViewFieldsForView(ViewConstants.ViewType.RESOURCEASSN);
	}

	public DataSet GetViewReportsByType(ViewConstants.ViewType viewType, Guid tsUID)
	{
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		dataSet = ((!SecurityAvailableViewsDatabaseUpgrade.IsInstalled(dal) || SPKillSwitch.IsActivated(SecurityAvailableViewKillSwitch, "12/27/2017", "ProjectServer_SecurityAvailableViewKillSwitch")) ? dal.Operational.View.GetViewReportsByType_Obsolete(_context.EncodedClaims, _context.ResId, (int)viewType, tsUID) : ((!RestrictViewDropdownDatabaseUpgrade.IsInstalled(dal) || SPKillSwitch.IsActivated(new Guid("fcd566ca-eb05-4a3e-b456-5b03e808196f"), "1/8/2018", "ProjectServer_RestrictViewDropdownKillSwitch")) ? dal.Operational.View.GetViewReportsByType2_Obsolete(_context.EncodedClaims, _context.ResId, (int)viewType, tsUID) : dal.Operational.View.GetViewReportsByType3(_context.EncodedClaims, _context.ResId, (int)viewType, tsUID)));
		LocalizeViewNameAndDescriptionColumns(dataSet.Tables[0], _context);
		return dataSet;
	}
}
