using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class View : WcfWorkflowProxyBase<IView>
{
	private IPlatformContext _context;

	private IView Impl => new ViewImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public int CopyViewReports(Guid view_uid, string view_new_name)
	{
		return Impl.CopyViewReports(view_uid, view_new_name);
	}

	public int DeleteViewReports(Guid view_uid)
	{
		return Impl.DeleteViewReports(view_uid);
	}

	public ViewFieldsDataSet ReadWorkFields()
	{
		return Impl.ReadWorkFields();
	}

	public ViewFieldsDataSet ReadTimeSheetFields()
	{
		return Impl.ReadTimeSheetFields();
	}

	public ViewFieldsDataSet ReadProjectFields(Guid table_uid)
	{
		return Impl.ReadProjectFields(table_uid);
	}

	public ViewFieldsDataSet ReadPortfolioFields()
	{
		return Impl.ReadPortfolioFields();
	}

	public ViewFieldsDataSet ReadResourceCenterFields()
	{
		return Impl.ReadResourceCenterFields();
	}

	public ViewFieldsDataSet ReadResourceAssignmentFields()
	{
		return Impl.ReadResourceAssignmentFields();
	}

	public ViewFieldsDataSet ReadResourcePlanFields()
	{
		return Impl.ReadResourcePlanFields();
	}

	public GanttSchemesDataSet ReadGanttSchemes(int scheme_type)
	{
		return Impl.ReadGanttSchemes(scheme_type);
	}

	public PWAViewReportsDataSet ReadViewSummaries()
	{
		return Impl.ReadViewSummaries();
	}

	public PWAViewReportsDataSet ReadView(Guid view_uid)
	{
		return Impl.ReadView(view_uid);
	}

	public PWAViewReportsDataSet ReadTimesheetView(Guid ts_uid, Guid view_uid)
	{
		return Impl.ReadTimesheetView(ts_uid, view_uid);
	}

	public void UpdateView(PWAViewReportsDataSet dsNew)
	{
		Impl.UpdateView(dsNew);
	}

	public ViewFieldsDataSet ReadEngagementsFields()
	{
		return Impl.ReadEngagementsFields();
	}

	public ViewFieldsDataSet ReadProjectEngagementsFields()
	{
		return Impl.ReadProjectEngagementsFields();
	}

	public ViewFieldList ReadEngagementsFields2()
	{
		return Impl.ReadEngagementsFields2();
	}

	public ViewFieldList ReadProjectEngagementsFields2()
	{
		return Impl.ReadProjectEngagementsFields2();
	}

	public ViewFieldList ReadWorkFields2()
	{
		return Impl.ReadWorkFields2();
	}

	public ViewFieldList ReadTimeSheetFields2()
	{
		return Impl.ReadTimeSheetFields2();
	}

	public ViewFieldList ReadProjectFields2(Guid table_uid)
	{
		return Impl.ReadProjectFields2(table_uid);
	}

	public ViewFieldList ReadPortfolioFields2()
	{
		return Impl.ReadPortfolioFields2();
	}

	public ViewFieldList ReadResourceCenterFields2()
	{
		return Impl.ReadResourceCenterFields2();
	}

	public ViewFieldList ReadResourceAssignmentFields2()
	{
		return Impl.ReadResourceAssignmentFields2();
	}

	public ViewFieldList ReadResourcePlanFields2()
	{
		return Impl.ReadResourcePlanFields2();
	}

	public Guid[] GetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid)
	{
		return Impl.GetViewRequiredFieldUidsForView(viewTypeNum, tableType, viewUid);
	}

	internal View(IPlatformContext context)
	{
		_context = context;
	}
}
