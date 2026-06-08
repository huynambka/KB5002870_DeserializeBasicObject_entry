using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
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
public class FiscalPeriodPage : PJWebPage
{
	private const int _startYear = 1984;

	private const int _finishYear = 2150;

	protected DropDownList idFiscalYearDropdown;

	protected HtmlInputButton idCreateBtn;

	protected HtmlInputButton idDeleteBtn;

	protected XmlGrid idGrid;

	protected Literal idGridEmpty;

	protected Label idError;

	protected PWAButton idSaveBtnTop;

	protected PWAButton idSaveBtnBottom;

	private string _fyNameCol = "TFISCAL_YEAR_NAME";

	private string _fyValueCol = "TFISCAL_YEAR_VALUE";

	private string _fyQuarterCol = "TFISCAL_QUARTER";

	private DataSet _dsYears;

	private FiscalPeriodDataSet _dsFiscalPeriods;

	protected int CurrentFY
	{
		get
		{
			if (((Control)(object)this).ViewState[((Control)(object)this).Page.ID + "CurrentFY"] == null)
			{
				return -1;
			}
			return (int)((Control)(object)this).ViewState[((Control)(object)this).Page.ID + "CurrentFY"];
		}
		set
		{
			((Control)(object)this).ViewState[((Control)(object)this).Page.ID + "CurrentFY"] = value;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.FiscalPeriod;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_FISCALPERIOD");
		idSaveBtnTop.AccessKey = "S";
		idSaveBtnBottom.AccessKey = "S";
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.AllowSorting = false;
		idGrid.Visible = false;
		idGridEmpty.Visible = true;
		LoadAllFiscalYears();
		idGrid.GridStructure = GetGridStruct();
		int num = ((base.PjContext.Request["Edit"] != null) ? int.Parse(base.PjContext.Request["Edit"], Thread.CurrentThread.CurrentCulture) : PJUtility.GetTodaysLocalDate().Year);
		DataRow dataRow = _dsYears.Tables[0].Rows.Find(num);
		if (dataRow != null)
		{
			idFiscalYearDropdown.Items.FindByValue(dataRow[_fyValueCol].ToString()).Selected = true;
			CurrentFY = (LoadFiscalMonths(num) ? num : (-1));
		}
		if (idGrid.DataSource != null)
		{
			idGrid.ValidateChangeList();
		}
		RegisterControls();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("FiscalPeriod");
	}

	private void LoadAllFiscalYears()
	{
		_dsYears = base.PjContext.PSI.AdminWebService.ReadAllDefinedFiscalYears();
		_dsYears.Tables[0].Columns.Add(new DataColumn(_fyNameCol, Type.GetType("System.String")));
		_dsYears.Tables[0].Columns.Add(new DataColumn(_fyValueCol, Type.GetType("System.String")));
		for (int i = 1984; i < 2150; i++)
		{
			DataRow dataRow = _dsYears.Tables[0].Rows.Find(i);
			if (dataRow == null)
			{
				dataRow = _dsYears.Tables[0].NewRow();
				dataRow["WFISCAL_YEAR"] = i;
				dataRow[_fyNameCol] = dataRow["WFISCAL_YEAR"].ToString() + " - " + GetLocalizedString("FISCAL_PERIOD_SECTION1_TEXT1");
				dataRow[_fyValueCol] = dataRow["WFISCAL_YEAR"].ToString() + ",0";
				_dsYears.Tables[0].Rows.Add(dataRow);
			}
			else
			{
				dataRow[_fyNameCol] = dataRow["WFISCAL_YEAR"].ToString();
				dataRow[_fyValueCol] = dataRow["WFISCAL_YEAR"].ToString() + ",1";
			}
		}
		_dsYears.Tables[0].DefaultView.Sort = "WFISCAL_YEAR";
		idFiscalYearDropdown.DataSource = _dsYears.Tables[0].DefaultView;
		idFiscalYearDropdown.DataTextField = _fyNameCol;
		idFiscalYearDropdown.DataValueField = _fyValueCol;
		idFiscalYearDropdown.DataBind();
	}

	private bool LoadFiscalMonths(int year)
	{
		base.PjContext.TryPSITag(1091660u, new StackFrame(0, fNeedFileInfo: true), delegate
		{
			_dsFiscalPeriods = base.PjContext.PSI.AdminWebService.ReadFiscalPeriods(year);
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		if (_dsFiscalPeriods.FiscalPeriods.Count == 0)
		{
			idGrid.Visible = false;
			idGridEmpty.Visible = true;
			return false;
		}
		_dsFiscalPeriods.FiscalPeriods.Columns.Add(new DataColumn(_fyQuarterCol, Type.GetType("System.String")));
		string localizedString = GetLocalizedString("FISCAL_PERIOD_GRID_QUARTER_FORMAT");
		for (int num = 0; num < _dsFiscalPeriods.FiscalPeriods.Count; num++)
		{
			_dsFiscalPeriods.FiscalPeriods[num][_fyQuarterCol] = PJUtility.FormatString(localizedString, _dsFiscalPeriods.FiscalPeriods[num]["WFISCAL_QUARTER"]);
		}
		_dsFiscalPeriods.AcceptChanges();
		idGrid.DataSource = _dsFiscalPeriods;
		idGrid.Visible = true;
		idGridEmpty.Visible = false;
		return true;
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Width = "300px";
		xmlGridStructure.KeyColumn = "WFISCAL_PERIOD_UID";
		XmlGridDateColumn xmlGridDateColumn = new XmlGridDateColumn("WFISCAL_PERIOD_START_DATE", GetLocalizedString("FISCAL_PERIOD_GRID_COLUMN_START"), "WFISCAL_PERIOD_START_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		XmlGridDateColumn xmlGridDateColumn2 = new XmlGridDateColumn("WFISCAL_PERIOD_FINISH_DATE", GetLocalizedString("FISCAL_PERIOD_GRID_COLUMN_FINISH"), "WFISCAL_PERIOD_FINISH_DATE", editable: true, DateFormatType.ShortDate, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("WFISCAL_PERIOD_NAME", GetLocalizedString("FISCAL_PERIOD_GRID_COLUMN_NAME"), "WFISCAL_PERIOD_NAME", editable: true, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn(_fyQuarterCol, GetLocalizedString("FISCAL_PERIOD_GRID_COLUMN_QUARTER"), _fyQuarterCol, editable: false, base.PjContext);
		xmlGridDateColumn2.SuperEditable = true;
		xmlGridDateColumn.Changeable = true;
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridDateColumn);
		xmlGridStructure.Columns.Add(xmlGridDateColumn2);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.ClientValidation = true;
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.AddSortColumn("WFISCAL_MONTH", ListSortDirection.Ascending);
		xmlGridDateColumn2.ValidationRules.AllowNull = false;
		xmlGridDateColumn.OnAfterInitCell += Grid_StartColGridCell;
		return xmlGridStructure;
	}

	private void RegisterControls()
	{
		AddClientIDReference(idCreateBtn);
		AddClientIDReference(idDeleteBtn);
		AddClientIDReference(idFiscalYearDropdown);
		AddClientIDReference(idSaveBtnTop);
		AddClientIDReference(idSaveBtnBottom);
		AddClientIDReference(idError);
	}

	private static void Grid_StartColGridCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (!args.Row.IsGroupHeader)
		{
			HtmlAnchor htmlAnchor = args.Cell.Controls[0] as HtmlAnchor;
			htmlAnchor.Attributes.Remove("contenteditable");
		}
	}

	protected void SaveBtn_OnClick(object sender, CommandEventArgs e)
	{
		if (!idGrid.HasErrors)
		{
			if (_dsFiscalPeriods.HasChanges())
			{
				base.PjContext.TryPSITag(1091661u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
				{
					psi.PWAWebService.AdminUpdateFiscalPeriods(_dsFiscalPeriods.GetChanges() as FiscalPeriodDataSet);
					base.CallbackScript.Add(new RedirectPWAPageAction("Admin/FiscalPeriod.aspx?Edit=" + GetSelectedYear())
					{
						ExitScript = "g_SkipBeforeUnload = true;"
					});
				}, delegate(PSI psi, PSClientError errors)
				{
					if (errors.HasGeneralErrors)
					{
						AddPageError(GetLocalizedString("FISCAL_PERIOD_ERROR_GENERAL"));
					}
					else if (errors.HasDataSetErrors)
					{
						List<PSErrorInfo[]> errInfoList = new List<PSErrorInfo[]>();
						DataSet errorDataSet = errors.GetErrorDataSet("FiscalPeriodDataSet", out errInfoList);
						foreach (DataRow row in errorDataSet.Tables[0].Rows)
						{
							PSErrorInfo[] array = errInfoList[(int)row["ErrorIndex"]];
							foreach (PSErrorInfo pSErrorInfo in array)
							{
								if (pSErrorInfo.ErrId == PSErrorID.TimesheetIncorrectPeriod || pSErrorInfo.ErrId == PSErrorID.GeneralDuplicatedNames)
								{
									AddPageError(PJUtility.FormatString(GetLocalizedString("FISCAL_PERIOD_ERROR_CONFLICT_TEXT1"), pSErrorInfo.ErrorAttributes[0]));
								}
							}
						}
					}
				}, () => false);
			}
			else
			{
				base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx")
				{
					ExitScript = "g_SkipBeforeUnload = true;"
				});
			}
		}
		else
		{
			AddPageError(GetLocalizedString("ADMIN_TIMEPERIOD_ERROR_GENERAL"));
		}
	}

	protected void CreateBtn_OnClick(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/CreateFY.aspx?FY=" + GetSelectedYear().ToString(CultureInfo.InvariantCulture));
	}

	private int GetSelectedYear()
	{
		string value = idFiscalYearDropdown.SelectedItem.Value;
		return int.Parse(value.Split(',')[0], Thread.CurrentThread.CurrentCulture);
	}

	protected void DeleteBtn_OnClick(object sender, EventArgs e)
	{
		base.PjContext.TryPSITag(1091662u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			int selectedYear = GetSelectedYear();
			psi.PWAWebService.AdminDeleteFiscalYears(new int[1] { selectedYear });
			idGrid.Visible = false;
			idGridEmpty.Visible = true;
			base.PjContext.RedirectPWAPage("Admin/FiscalPeriod.aspx?Edit=" + selectedYear);
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (idGrid != null && idGrid.DataSource != null)
		{
			idGrid.DataBind();
		}
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new TimesheetCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
