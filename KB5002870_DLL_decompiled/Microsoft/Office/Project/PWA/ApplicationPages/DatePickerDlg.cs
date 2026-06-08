using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.StatusingLib;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class DatePickerDlg : PJWebPage, ICallbackEventHandler
{
	public enum DatePickerDialogFlavor
	{
		SelectDate,
		SelectDateRange,
		SelectPeriod
	}

	public enum DatePickerLabelFlavor
	{
		Default,
		ResourcePlans
	}

	[Flags]
	public enum DateValidationStatus
	{
		OK = 0,
		DateIsInvalid = 1,
		DateIsLessThanProjectMinDate = 2,
		DateIsMoreThanProjectMaxDate = 4,
		DateRangeFromIsInvalid = 8,
		DateRangeFromIsLessThanProjectMinDate = 0x10,
		DateRangeFromIsMoreThanProjectMaxDate = 0x20,
		DateRangeToIsInvalid = 0x40,
		DateRangeToIsLessThanProjectMinDate = 0x80,
		DateRangeToIsMoreThanProjectMaxDate = 0x100,
		DateRangeFromIsAfterTo = 0x200,
		DateRangesTooFarApart = 0x400
	}

	public class DateValidation
	{
		public DateValidationStatus ValidationStatus { get; set; }

		public string DateTimeFromShortDate { get; set; }

		public string DateTimeSerializedFrom { get; set; }

		public string DateTimeToShortDate { get; set; }

		public string DateTimeSerializedTo { get; set; }

		public DateValidation()
		{
			ValidationStatus = DateValidationStatus.OK;
			DateTimeFromShortDate = string.Empty;
			DateTimeSerializedFrom = string.Empty;
			DateTimeToShortDate = string.Empty;
			DateTimeSerializedTo = string.Empty;
		}
	}

	protected const string OPERATION = "OPERATION";

	protected const string FROM = "FROM";

	protected const string TO = "TO";

	protected const string VALIDATE_DATE_OPERATION_NAME = "ValidateDate";

	protected const string VALIDATE_DATE_RANGE_OPERATION_NAME = "ValidateDateRange";

	protected DatePickerDialogFlavor _dialogFlavor;

	protected DatePickerLabelFlavor _labelFlavor;

	protected Panel idPanelMain;

	protected DatePickerLink idDatePickerFromDate;

	protected DatePickerLink idDatePickerToDate;

	protected HtmlTableRow idTRTo;

	protected HtmlTableRow idTRFrom;

	protected HtmlTableRow idTRPeriod;

	protected HtmlTableRow idTRToError;

	protected HtmlTableRow idTRFromError;

	protected HtmlInputText idFromDate;

	protected HtmlInputText idToDate;

	protected Literal idFromTextLabel;

	protected Literal idToTextLabel;

	protected HtmlGenericControl idFromErrorText;

	protected HtmlGenericControl idToErrorText;

	protected PWADropdown mnuPeriods;

	protected int _maxRange;

	private string _callbackResult;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs ea)
	{
		_dialogFlavor = (DatePickerDialogFlavor)PJUtility.GetQSNumber(((Page)(object)this).Request, "DlgFlavor");
		_labelFlavor = (DatePickerLabelFlavor)PJUtility.GetQSNumber(((Page)(object)this).Request, "LblFlavor", 0);
		_maxRange = PJUtility.GetQSNumber(((Page)(object)this).Request, "maxRange", -1);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		switch (_dialogFlavor)
		{
		case DatePickerDialogFlavor.SelectDate:
			idTRTo.Style.Add(HtmlTextWriterStyle.Display, "none");
			idTRToError.Style.Add(HtmlTextWriterStyle.Display, "none");
			idTRPeriod.Style.Add(HtmlTextWriterStyle.Display, "none");
			idTRFrom.Disabled = false;
			switch (_labelFlavor)
			{
			case DatePickerLabelFlavor.ResourcePlans:
				idFromTextLabel.Text = PJUtility.GetLocalizedString("SHARED_DATEPICKER_CALCULATE_UTILIZATION_UNTIL_TEXT");
				idFromDate.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_DATEPICKER_UTILIZATION_DATE_TOOLTIP"));
				break;
			case DatePickerLabelFlavor.Default:
				idFromTextLabel.Text = PJUtility.GetLocalizedString("SHARED_DATEPICKER_SHOW_PERIOD_THAT_CONTAINS_TEXT");
				idFromDate.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_DATEPICKER_SHOW_PERIOD_SELECT_PERIOD_TEXT"));
				break;
			}
			InitFromAndToDateValues(dateRange: false);
			break;
		case DatePickerDialogFlavor.SelectDateRange:
			idTRTo.Style.Add(HtmlTextWriterStyle.Display, "");
			idTRToError.Style.Add(HtmlTextWriterStyle.Display, "");
			idTRTo.Disabled = false;
			idTRFrom.Disabled = false;
			idTRPeriod.Style.Add(HtmlTextWriterStyle.Display, "none");
			InitFromAndToDateValues(dateRange: true);
			break;
		case DatePickerDialogFlavor.SelectPeriod:
			if (new StatusingAdminSettings(base.PjContext).AllowFreeformPeriods)
			{
				idTRTo.Style.Add(HtmlTextWriterStyle.Display, "");
				idTRToError.Style.Add(HtmlTextWriterStyle.Display, "");
				idTRTo.Disabled = false;
				idTRFrom.Disabled = false;
				InitFromAndToDateValues(dateRange: true);
			}
			else
			{
				idTRTo.Style.Add(HtmlTextWriterStyle.Display, "none");
				idTRFrom.Style.Add(HtmlTextWriterStyle.Display, "none");
			}
			idTRPeriod.Disabled = false;
			PopulateTimesheetDropdown();
			break;
		}
		AddClientIDReferences();
		InitCallbackFunctions();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}

	private void InitFromAndToDateValues(bool dateRange)
	{
		idFromDate.Value = GetDateStringFromSerialized(PJUtility.GetQS(((Page)(object)this).Request, "fromDate"));
		if (dateRange)
		{
			idToDate.Value = GetDateStringFromSerialized(PJUtility.GetQS(((Page)(object)this).Request, "toDate"));
		}
	}

	private void InitCallbackFunctions()
	{
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "arg", "OnSuccessCallback", "context");
		string text = "function CallServer(arg, context) { " + callbackEventReference + "; }";
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "CallServer", text);
	}

	private void PopulateTimesheetDropdown()
	{
		TimesheetListDataSet timesheetListDataSet = base.PjContext.PSI.TimeSheetWebService.ReadTimesheetList(base.PjContext.UserGuid, new DateTime(1980, 1, 1), new DateTime(2149, 1, 1), 32);
		DataView dataView = timesheetListDataSet.DefaultViewManager.CreateDataView(timesheetListDataSet.Timesheets);
		dataView.Sort = "WPRD_START_DATE";
		base.PjTextConverter.Date.RoundToMinute = false;
		mnuPeriods.AppendDataBoundItems = true;
		mnuPeriods.Items.Add(new PWADropdownItem(PJUtility.GetLocalizedString("SHARED_DATEPICKER_SELECTPERIOD_TEXT"), string.Empty, 0));
		mnuPeriods.DataSource = dataView;
		mnuPeriods.ItemBound += mnuPeriods_ItemBound;
		mnuPeriods.DataBind();
		if (dataView.Count == 0)
		{
			mnuPeriods.Enabled = false;
		}
	}

	private void mnuPeriods_ItemBound(PWADropdown sender, PWADropdownEventArgs args)
	{
		string propertyValue = DataBinder.GetPropertyValue(args.DataItem, "WPRD_NAME", null);
		DateTime dateTime = base.PjTextConverter.Date.Parse(DataBinder.GetPropertyValue(args.DataItem, "WPRD_START_DATE", null));
		DateTime dateTime2 = base.PjTextConverter.Date.Parse(DataBinder.GetPropertyValue(args.DataItem, "WPRD_FINISH_DATE", null));
		string text = base.PjTextConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
		string text2 = base.PjTextConverter.Date.ToString(dateTime2, DateFormatType.ShortDate);
		args.Item.Attributes.Add("Start", text);
		args.Item.Attributes.Add("End", text2);
		args.Item.Text = PJUtility.GetLocalizedString("STATUSING_IMPORT_DROPDOWN_OPTION_TEXT", propertyValue, text, text2);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idTRFrom);
		AddClientIDReference(idTRTo);
		AddClientIDReference(idTRPeriod);
		AddClientIDReference(idDatePickerFromDate);
		AddClientIDReference(idDatePickerToDate);
		AddClientIDReference(idFromDate);
		AddClientIDReference(idToDate);
		AddClientIDReference(idFromErrorText);
		AddClientIDReference(idToErrorText);
		AddClientIDReference(mnuPeriods);
	}

	private string GetDateStringFromSerialized(string dateTimeSerialized)
	{
		string result = string.Empty;
		try
		{
			DateTime dateTime = ((!string.IsNullOrEmpty(dateTimeSerialized)) ? (JsonUtility.DeserializeDateTime(dateTimeSerialized).HasValue ? JsonUtility.DeserializeDateTime(dateTimeSerialized).Value : PJUtility.GetCurrentLocalDateTime()) : PJUtility.GetCurrentLocalDateTime());
			TextConverter textConverter = new TextConverter(PJContext.Current);
			result = textConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
		}
		catch
		{
		}
		return result;
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		Dictionary<string, string> dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(eventArgument);
		if (dictionary["OPERATION"] == "ValidateDate")
		{
			_callbackResult = Serializer.Shared.SerializeToJson((object)ValidateFromDate(dictionary["FROM"]));
		}
		else
		{
			_callbackResult = Serializer.Shared.SerializeToJson((object)ValidateDateRange(dictionary["FROM"], dictionary["TO"]));
		}
	}

	string ICallbackEventHandler.GetCallbackResult()
	{
		return _callbackResult;
	}

	private DateValidation ValidateFromDate(string fromDate)
	{
		TextConverter textConverter = new TextConverter(PJContext.Current);
		DateValidation dateValidation = new DateValidation();
		dateValidation.ValidationStatus = ValidateDate_Worker(fromDate, textConverter, out var dateTime, out var dateTimeSerialized);
		dateValidation.DateTimeFromShortDate = textConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
		dateValidation.DateTimeSerializedFrom = dateTimeSerialized;
		return dateValidation;
	}

	private DateValidation ValidateDateRange(string fromDate, string toDate)
	{
		TextConverter textConverter = new TextConverter(PJContext.Current);
		DateValidation dateValidation = new DateValidation();
		dateValidation.ValidationStatus = DateValidationStatus.OK;
		DateTime dateTime;
		string dateTimeSerialized;
		DateValidationStatus dateValidationStatus = ValidateDate_Worker(fromDate, textConverter, out dateTime, out dateTimeSerialized);
		DateTime dateTime2;
		string dateTimeSerialized2;
		DateValidationStatus dateValidationStatus2 = ValidateDate_Worker(toDate, textConverter, out dateTime2, out dateTimeSerialized2);
		dateValidation.DateTimeSerializedFrom = dateTimeSerialized;
		dateValidation.DateTimeSerializedTo = dateTimeSerialized2;
		if (dateValidationStatus == DateValidationStatus.OK && dateValidationStatus2 == DateValidationStatus.OK)
		{
			if (dateTime > dateTime2)
			{
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeFromIsAfterTo;
			}
			else
			{
				dateValidation.DateTimeFromShortDate = textConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
				dateValidation.DateTimeToShortDate = textConverter.Date.ToString(dateTime2, DateFormatType.ShortDate);
			}
			if (_maxRange > -1 && (dateTime2 - dateTime).Days > _maxRange)
			{
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangesTooFarApart;
			}
		}
		else
		{
			switch (dateValidationStatus)
			{
			case DateValidationStatus.DateIsInvalid:
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeFromIsInvalid;
				break;
			case DateValidationStatus.DateIsLessThanProjectMinDate:
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeFromIsLessThanProjectMinDate;
				break;
			case DateValidationStatus.DateIsMoreThanProjectMaxDate:
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeFromIsMoreThanProjectMaxDate;
				break;
			}
			switch (dateValidationStatus2)
			{
			case DateValidationStatus.DateIsInvalid:
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeToIsInvalid;
				break;
			case DateValidationStatus.DateIsLessThanProjectMinDate:
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeToIsLessThanProjectMinDate;
				break;
			case DateValidationStatus.DateIsMoreThanProjectMaxDate:
				dateValidation.ValidationStatus |= DateValidationStatus.DateRangeToIsMoreThanProjectMaxDate;
				break;
			}
		}
		return dateValidation;
	}

	private static DateValidationStatus ValidateDate_Worker(string date, TextConverter tc, out DateTime dateTime, out string dateTimeSerialized)
	{
		DateTime result;
		bool flag = tc.Date.TryParse(date, MissingTimeAction.None, out result);
		dateTime = result;
		dateTimeSerialized = string.Empty;
		if (flag)
		{
			dateTimeSerialized = JsonUtility.SerializeDateTime(result);
			if (result > PJUtility.ProjectMaxDate)
			{
				return DateValidationStatus.DateIsMoreThanProjectMaxDate;
			}
			if (result < PJUtility.ProjectMinDate)
			{
				return DateValidationStatus.DateIsLessThanProjectMinDate;
			}
			return DateValidationStatus.OK;
		}
		return DateValidationStatus.DateIsInvalid;
	}
}
