using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA;

internal class TimesheetCallBack : PJServerCallBack
{
	protected int _nInputCount;

	protected int _nOutputCount;

	protected string _action;

	protected string[] _sOutputs;

	protected TextConverter _pjTextConverter;

	private int DefaultSpanOfDaysInTimePeriod => 6;

	protected override void ProcessRequest()
	{
		_pjTextConverter = new TextConverter(base.PjContext);
		_nInputCount = GetInputAsInt("_InputParamCount");
		_nOutputCount = GetInputAsInt("_OutputParamCount");
		_action = GetInputAsString("_Action");
		_sOutputs = new string[_nOutputCount];
		try
		{
			if (_action == "DateToString")
			{
				for (int i = 0; i < _nInputCount; i++)
				{
					string inputName = "_Date" + (i + 1).ToString(CultureInfo.InvariantCulture);
					double inputAsDouble = GetInputAsDouble(inputName);
					DateTime date = new DateTime(1970, 1, 1, 0, 0, 0).AddMilliseconds(inputAsDouble);
					ConvertDateToStringNumber(date, out _sOutputs[i]);
				}
			}
			else if (_action == "InsertBeforeOrAfter")
			{
				ProcessInsertBeforeOrAfterCallback();
			}
			else if (_action == "RippleDateToString")
			{
				ConvertDateToStringNumber(GetInputAsLocalizedDateTime("_LastFinish_Date", _pjTextConverter).AddDays(1.0), out _sOutputs[0]);
			}
			if (base.Error != -1 && (_action == "DateToString" || _action == "RippleDateToString" || _action == "InsertBeforeOrAfter"))
			{
				for (int j = 0; j < _nOutputCount; j++)
				{
					string idName = "_DateString" + (j + 1).ToString(CultureInfo.InvariantCulture);
					SetData(idName, _sOutputs[j]);
				}
			}
		}
		catch (Exception)
		{
			base.Error = -1;
		}
	}

	private void ProcessInsertBeforeOrAfterCallback()
	{
		if (_nInputCount != 2 || _nOutputCount != 2)
		{
			throw new ArgumentException("An invalid number of input or output parameters were specified.");
		}
		DateTime date = PJUtility.GetCurrentLocalDateTime();
		DateTime date2 = date.AddDays(DefaultSpanOfDaysInTimePeriod);
		DateTime inputAsLocalizedDateTime = GetInputAsLocalizedDateTime("_Date1", _pjTextConverter);
		DateTime inputAsLocalizedDateTime2 = GetInputAsLocalizedDateTime("_Date2", _pjTextConverter);
		if (inputAsLocalizedDateTime != DateTime.MinValue && inputAsLocalizedDateTime2 != DateTime.MinValue)
		{
			string inputAsString = GetInputAsString("_Op");
			TimeSpan timeSpan = inputAsLocalizedDateTime2 - inputAsLocalizedDateTime;
			if (timeSpan >= TimeSpan.Zero)
			{
				if (inputAsString == "B")
				{
					date2 = inputAsLocalizedDateTime.AddDays(-1.0);
					date = date2.AddDays(-timeSpan.Days);
				}
				else
				{
					date = inputAsLocalizedDateTime2.AddDays(1.0);
					date2 = date.AddDays(timeSpan.Days);
				}
			}
		}
		ConvertDateToStringNumber(date, out _sOutputs[0]);
		ConvertDateToStringNumber(date2, out _sOutputs[1]);
	}

	protected void ConvertDateToStringNumber(DateTime date, out string sOutput)
	{
		_pjTextConverter.Date.DefaultFormat = DateFormatType.ShortDate;
		sOutput = _pjTextConverter.Date.ToString(date);
	}
}
