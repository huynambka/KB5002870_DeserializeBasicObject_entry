using System;
using System.Collections.Generic;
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
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CreateFYPage : PJWebPage
{
	protected RadioButton idPeriodModel1;

	protected RadioButton idPeriodModel2;

	protected RadioButton idPeriodModel3;

	protected RadioButton idPeriodModel5;

	protected RadioButton idPeriodModel4;

	protected TextBox idNamePrefix;

	protected TextBox idNameSeq;

	protected TextBox idNameSuffix;

	protected Label idNameSample;

	protected DatePickerLink dtStartPicker;

	protected TextConvBox idStartDate;

	protected int _fiscalYear;

	protected Label idError;

	protected HtmlInputButton idCreateTop;

	protected HtmlInputButton idCancelTop;

	protected HtmlInputButton idCreateBottom;

	protected HtmlInputButton idCancelBottom;

	protected RegularExpressionValidator RegularExpressionValidator1;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CreateFY;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		_fiscalYear = int.Parse(base.PjContext.Request["FY"], Thread.CurrentThread.CurrentCulture);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idStartDate.DataType = ConversionType.Date;
			idStartDate.TextConv.Date.DefaultFormat = DateFormatType.ShortDate;
			idStartDate.DataSource = new DateTime(_fiscalYear, 1, 1);
		}
		RegisterControls();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("CreateFY");
	}

	private void RegisterControls()
	{
		AddClientIDReference(idNamePrefix);
		AddClientIDReference(idNameSeq);
		AddClientIDReference(idNameSuffix);
		AddClientIDReference(idNameSample);
		AddClientIDReference(idStartDate);
		AddClientIDReference(idPeriodModel1);
		AddClientIDReference(idPeriodModel2);
		AddClientIDReference(idPeriodModel3);
		AddClientIDReference(idPeriodModel4);
		AddClientIDReference(idPeriodModel5);
		AddClientIDReference(idCreateTop);
		AddClientIDReference(idCancelTop);
		AddClientIDReference(idCreateBottom);
		AddClientIDReference(idCancelBottom);
		AddClientIDReference(RegularExpressionValidator1);
		AddClientIDReference(idError);
	}

	protected void SaveBtn_OnClick(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		int num = 12;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num2 = 0;
		int[] array = new int[3];
		int[] array2 = array;
		DateTime dateTime = (DateTime)idStartDate.DataSource;
		if (idPeriodModel1.Checked)
		{
			array2[0] = 4;
			array2[1] = 5;
			array2[2] = 4;
		}
		else if (idPeriodModel2.Checked)
		{
			array2[0] = 4;
			array2[1] = 4;
			array2[2] = 5;
		}
		else if (idPeriodModel3.Checked)
		{
			array2[0] = 5;
			array2[1] = 4;
			array2[2] = 4;
		}
		else if (!idPeriodModel5.Checked && idPeriodModel4.Checked)
		{
			num = 13;
		}
		num2 = int.Parse(idNameSeq.Text, Thread.CurrentThread.CurrentCulture);
		empty = idNamePrefix.Text;
		empty2 = idNameSuffix.Text;
		FiscalPeriodDataSet dsFiscalPeriods = new FiscalPeriodDataSet();
		DateTime dateTime2 = dateTime;
		for (int i = 0; i < num; i++)
		{
			string wFISCAL_PERIOD_NAME = empty + num2++.ToString(CultureInfo.InvariantCulture) + empty2;
			int wFISCAL_QUARTER = ((i == 12) ? 4 : (1 + i / 3));
			DateTime wFISCAL_PERIOD_FINISH_DATE;
			if (idPeriodModel5.Checked)
			{
				wFISCAL_PERIOD_FINISH_DATE = dateTime2.AddMonths(i + 1).AddDays(-1.0);
			}
			else if (idPeriodModel4.Checked)
			{
				wFISCAL_PERIOD_FINISH_DATE = dateTime.AddDays(27.0);
			}
			else
			{
				int num3 = i % 3;
				wFISCAL_PERIOD_FINISH_DATE = dateTime.AddDays(7 * array2[num3] - 1);
			}
			FiscalPeriodDataSet.FiscalPeriodsRow fiscalPeriodsRow = dsFiscalPeriods.FiscalPeriods.NewFiscalPeriodsRow();
			fiscalPeriodsRow.WFISCAL_PERIOD_UID = PSUtility.NewSequentialUid();
			fiscalPeriodsRow.WFISCAL_MONTH = i + 1;
			fiscalPeriodsRow.WFISCAL_QUARTER = wFISCAL_QUARTER;
			fiscalPeriodsRow.WFISCAL_YEAR = _fiscalYear;
			fiscalPeriodsRow.WFISCAL_PERIOD_START_DATE = dateTime;
			fiscalPeriodsRow.WFISCAL_PERIOD_FINISH_DATE = wFISCAL_PERIOD_FINISH_DATE;
			fiscalPeriodsRow.WFISCAL_PERIOD_NAME = wFISCAL_PERIOD_NAME;
			dsFiscalPeriods.FiscalPeriods.AddFiscalPeriodsRow(fiscalPeriodsRow);
			dateTime = wFISCAL_PERIOD_FINISH_DATE.AddDays(1.0);
		}
		base.PjContext.TryPSITag(1906461u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.PWAWebService.AdminUpdateFiscalPeriods(dsFiscalPeriods);
			base.PjContext.RedirectPWAPage("Admin/FiscalPeriod.aspx?Edit=" + _fiscalYear);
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
					PSErrorInfo[] array3 = errInfoList[(int)row["ErrorIndex"]];
					foreach (PSErrorInfo pSErrorInfo in array3)
					{
						if (pSErrorInfo.ErrId == PSErrorID.TimesheetIncorrectPeriod || pSErrorInfo.ErrId == PSErrorID.GeneralDuplicatedNames)
						{
							AddPageError(GetLocalizedString("FISCAL_PERIOD_ERROR_CONFLICT_TEXT2"));
						}
					}
				}
			}
		}, () => false);
	}

	protected void CancelBtn_OnClick(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/FiscalPeriod.aspx");
	}
}
