using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class TimeOffDlgPage : PJDlgPage
{
	protected const string PeriodRangeCol = "WPRD_RANGE";

	protected const string CatValueCol = "TS_LINE_CLASS_CATEGORY_VALUE";

	protected Guid _resUID;

	protected TimesheetLineClassDataSet _dsLineClass;

	protected Guid _periodUID;

	protected string _clientAction = "";

	protected bool _readOnly;

	protected string _timesheetMgrName = string.Empty;

	protected bool _autoApproval;

	protected DropDownList idCatDropdown;

	protected HtmlInputText idDesc;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.TimeOffDlg;
		}
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		_resUID = new Guid(base.PjContext.Request["resUID"]);
		SetTSHoursPerDay(base.PjTextConverter);
		_readOnly = base.PjContext.Request["R"] != null && base.PjContext.Request["R"].ToString() != "0";
		base.PjContext.TryPSITag(1110608u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_dsLineClass = psi.PWAWebService.AdminReadLineClassesForUser(_resUID, TimesheetEnum.LineClassType.AllNonProject, TimesheetEnum.LineClassState.Enabled);
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		PostProcessData();
		BindCategories();
		idCatDropdown.Enabled = true;
		idDesc.Disabled = _readOnly;
		base.PjContext.TryPSITag(1110609u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_autoApproval = true;
			DataSet dataSet = psi.PWAWebService.TimeSheetGetResourceTimesheetMgr(_resUID);
			if (dataSet.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] != DBNull.Value && (Guid)dataSet.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] != _resUID)
			{
				_autoApproval = false;
				_timesheetMgrName = SPHttpUtility.HtmlEncode((string)dataSet.Tables[0].Rows[0]["TimesheetManagerName"]).Replace("\\", "\\\\");
			}
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("shell.js"), false);
	}

	protected void BindCategories()
	{
		idCatDropdown.DataSource = _dsLineClass;
		idCatDropdown.DataTextField = "TS_LINE_CLASS_NAME";
		idCatDropdown.DataValueField = "TS_LINE_CLASS_CATEGORY_VALUE";
		idCatDropdown.DataBind();
	}

	protected void PostProcessData()
	{
		_dsLineClass.LineClasses.Columns.Add(new DataColumn("TS_LINE_CLASS_CATEGORY_VALUE", Type.GetType("System.String")));
		for (int i = 0; i < _dsLineClass.LineClasses.Count; i++)
		{
			DataRow dataRow = _dsLineClass.LineClasses[i];
			dataRow["TS_LINE_CLASS_CATEGORY_VALUE"] = dataRow["TS_LINE_CLASS_UID"].ToString() + "," + dataRow["TS_LINE_CLASS_TYPE"].ToString() + "," + (dataRow.Field<bool>("TS_LINE_CLASS_NEED_APPROVAL") ? 1 : 0).ToString(CultureInfo.InvariantCulture) + "," + (dataRow.Field<bool>("TS_LINE_CLASS_MULTILINE") ? 1 : 0).ToString(CultureInfo.InvariantCulture);
		}
	}
}
