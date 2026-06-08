using System;
using System.Data;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PeriodCloseConfirmationPage : PJWebPage
{
	private const string _periodRangeCol = "WPRD_RANGE";

	private const string _rowUID = "ROW_UID";

	private UnsubmittedTimesheetDataSet _ds;

	protected XmlGrid idGrid;

	protected HtmlInputHidden _savedChanges;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.PeriodCloseConfirmation;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PERIODCLOSECONFIRMATION");
			idGrid.GridStructure = GetGridStruct();
			_savedChanges.Value = ((Page)(object)this).Request.Form.Get("changes");
			Guid[] guidsList = PSDBUtility.CommaDelimitedStringToGuidArray(((Page)(object)this).Request.Form.Get("selectedUids"));
			if (guidsList != null)
			{
				base.PjContext.TryPSITag(1091663u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
				{
					_ds = psi.AdminWebService.ReadPeriodsWithUnsubmittedTimesheet(guidsList);
				}, delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
				}, () => false);
				PostProcessData();
			}
			if (guidsList != null && _ds.TimePeriods.Count != 0)
			{
				idGrid.AllowSorting = true;
				idGrid.DataSource = _ds;
				idGrid.DataBind();
				idGrid.HeaderStyle.Height = new Unit(22);
			}
			AddClientIDReference(_savedChanges);
		}
		LogUserEngagement("PeriodCloseConfirmation");
	}

	protected void PostProcessData()
	{
		UnsubmittedTimesheetDataSet.TimePeriodsDataTable timePeriods = _ds.TimePeriods;
		timePeriods.Columns.Add(new DataColumn("WPRD_RANGE", Type.GetType("System.String")));
		timePeriods.Columns.Add(new DataColumn("ROW_UID", Type.GetType("System.Guid")));
		for (int i = 0; i < timePeriods.Count; i++)
		{
			UnsubmittedTimesheetDataSet.TimePeriodsRow timePeriodsRow = timePeriods[i];
			timePeriodsRow["WPRD_RANGE"] = PJUtility.PJFormatPeriodString(timePeriodsRow.WPRD_NAME, timePeriodsRow.WPRD_START_DATE, timePeriodsRow.WPRD_FINISH_DATE);
			timePeriodsRow["ROW_UID"] = PSUtility.NewSequentialUid();
		}
	}

	protected void OnClickSave(object sender, EventArgs e)
	{
		ReturnToTimePeriods("Save");
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		ReturnToTimePeriods("Cancel");
	}

	private void ReturnToTimePeriods(string action)
	{
		SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(TimePeriodPage), "post", $"\r\n                      var timePeriodForm = document.createElement(\"form\");\r\n                      timePeriodForm.setAttribute(\"method\",\"post\");\r\n                      timePeriodForm.setAttribute(\"action\", PJ_GetPWAPageUrl('Admin/TimePeriod.aspx', '{PJUtility.GetPWASiteUrl(PJContext.Current.HttpContext)}'));\r\n\r\n                      var action = document.createElement(\"INPUT\");\r\n                      action.name = 'action';\r\n                      action.value = '{action}';\r\n                      action.style.display = 'none';\r\n\r\n                      var changes = document.createElement(\"INPUT\");\r\n                      changes.name = 'changes';\r\n                      changes.value = '{_savedChanges.Value}';\r\n                      changes.style.display = 'none';\r\n\r\n                      timePeriodForm.appendChild(action);\r\n                      timePeriodForm.appendChild(changes);\r\n                      document.body.appendChild(timePeriodForm);\r\n                      timePeriodForm.submit();");
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.KeyColumn = "ROW_UID";
		XmlGridTextColumn value = new XmlGridTextColumn("RES_NAME", GetLocalizedString("ADMIN_TIMEPERIOD_GRID_RES_NAME"), "RES_NAME", editable: true, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("TS_NAME", GetLocalizedString("ADMIN_TIMEPERIOD_GRID_TIMESHEET_NAME"), "TS_NAME", editable: true, base.PjContext);
		XmlGridTextColumn value3 = new XmlGridTextColumn("WPRD_RANGE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_PERIOD_RANGE"), "WPRD_RANGE", editable: false, base.PjContext);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		return xmlGridStructure;
	}
}
