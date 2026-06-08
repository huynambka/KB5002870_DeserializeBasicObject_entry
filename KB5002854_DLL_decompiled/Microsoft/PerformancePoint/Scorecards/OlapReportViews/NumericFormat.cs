using System;
using System.Globalization;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Formatting;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

public class NumericFormat : INumericFormatProperties, ICloneable
{
	private const int MAX_DECIMAL_PLACES = 30;

	private const int MIN_DECIMAL_PLACES = 0;

	private string _memberName;

	private FormatType _formatType;

	private string _currencySymbol = CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol;

	private int _decimalPlaces = 2;

	private FormatNegativeSymbol _negativeSymbol;

	private string _showZeroAs = ClientResources.GetString("AnalyticCtrl_ShowZeroAs");

	private bool _useThousandsSeparator = true;

	private string _additionalTextLeft;

	private string _additionalTextRight;

	private OLAPReportNumericFormatting _formatter;

	public string MemberName
	{
		get
		{
			return _memberName;
		}
		set
		{
			_memberName = value;
			settingChange();
		}
	}

	[XmlElement]
	public FormatType FormatType
	{
		get
		{
			return _formatType;
		}
		set
		{
			_formatType = value;
			settingChange();
		}
	}

	[XmlElement]
	public string CurrencySymbol
	{
		get
		{
			return _currencySymbol;
		}
		set
		{
			_currencySymbol = value;
			settingChange();
		}
	}

	[XmlElement]
	public int DecimalPlaces
	{
		get
		{
			return _decimalPlaces;
		}
		set
		{
			_decimalPlaces = value;
			settingChange();
		}
	}

	[XmlElement]
	public FormatNegativeSymbol NegativeSymbol
	{
		get
		{
			return _negativeSymbol;
		}
		set
		{
			_negativeSymbol = value;
			settingChange();
		}
	}

	[XmlElement]
	public string ShowZeroAs
	{
		get
		{
			return _showZeroAs;
		}
		set
		{
			_showZeroAs = value;
			settingChange();
		}
	}

	[XmlElement]
	public bool UseThousandsSeparator
	{
		get
		{
			return _useThousandsSeparator;
		}
		set
		{
			_useThousandsSeparator = value;
			settingChange();
		}
	}

	[XmlElement]
	public string AdditionalTextLeft
	{
		get
		{
			return _additionalTextLeft;
		}
		set
		{
			_additionalTextLeft = value;
			settingChange();
		}
	}

	[XmlElement]
	public string AdditionalTextRight
	{
		get
		{
			return _additionalTextRight;
		}
		set
		{
			_additionalTextRight = value;
			settingChange();
		}
	}

	public bool CanIncreaseDecimalPlace => _decimalPlaces < 30;

	public bool CanDecreaseDecimalPlace => _decimalPlaces > 0;

	[XmlIgnore]
	public OLAPReportNumericFormatting Formatter
	{
		get
		{
			if (_formatter == null)
			{
				_formatter = new OLAPReportNumericFormatting(this);
			}
			return _formatter;
		}
	}

	public void IncreaseDecimalPlace()
	{
		_decimalPlaces = (CanIncreaseDecimalPlace ? (_decimalPlaces + 1) : _decimalPlaces);
		settingChange();
	}

	public void DecreaseDecimalPlace()
	{
		_decimalPlaces = (CanDecreaseDecimalPlace ? (_decimalPlaces - 1) : _decimalPlaces);
		settingChange();
	}

	private void settingChange()
	{
		_formatter = null;
	}

	public object Clone()
	{
		NumericFormat numericFormat = new NumericFormat();
		numericFormat.MemberName = MemberName;
		numericFormat.FormatType = FormatType;
		numericFormat.CurrencySymbol = CurrencySymbol;
		numericFormat.DecimalPlaces = DecimalPlaces;
		numericFormat.NegativeSymbol = NegativeSymbol;
		numericFormat.ShowZeroAs = ShowZeroAs;
		numericFormat.UseThousandsSeparator = UseThousandsSeparator;
		numericFormat.AdditionalTextLeft = AdditionalTextLeft;
		numericFormat.AdditionalTextRight = AdditionalTextRight;
		return numericFormat;
	}
}
