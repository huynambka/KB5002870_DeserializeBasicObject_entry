using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridNumericColumn : XmlGridColumn
{
	private const int _defaultWorkDigits = 3;

	protected ConversionType _datatype;

	protected DurationFormatType _durationformat;

	protected WorkFormatType _workformat;

	protected string _currencycode;

	protected override bool SupportsContextMenu => true;

	public DurationFormatType DurationFormat
	{
		get
		{
			return _durationformat;
		}
		set
		{
			_durationformat = value;
		}
	}

	public WorkFormatType WorkFormat
	{
		get
		{
			return _workformat;
		}
		set
		{
			_workformat = value;
		}
	}

	public ConversionType ConvType
	{
		get
		{
			return _datatype;
		}
		set
		{
			_datatype = value;
		}
	}

	public string CurrencyCode
	{
		get
		{
			return _currencycode;
		}
		set
		{
			_currencycode = value;
		}
	}

	public XmlGridNumericColumn(string id, string title, string datasrc, bool editable, ConversionType datatype, DurationFormatType durationformat, WorkFormatType workformat, PJContext pjContext)
		: base("Numeric", id, title, datasrc, editable, isFiller: false, pjContext)
	{
		_clientvalidation = 6;
		_datatype = datatype;
		_durationformat = durationformat;
		_workformat = workformat;
	}

	public XmlGridNumericColumn(string id, string title, string datasrc, bool editable, ConversionType datatype, PJContext pjContext)
		: this(id, title, datasrc, editable, datatype, DurationFormatType.Invalid, WorkFormatType.Invalid, pjContext)
	{
	}

	public XmlGridNumericColumn(string id, string title, string datasrc, bool editable, PJContext pjContext)
		: this(id, title, datasrc, editable, ConversionType.Number, DurationFormatType.Invalid, WorkFormatType.Invalid, pjContext)
	{
	}

	protected XmlGridNumericColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_datatype = (ConversionType)info.GetValue("DataType", typeof(ConversionType));
		_durationformat = (DurationFormatType)info.GetValue("DurationFormat", typeof(DurationFormatType));
		_workformat = (WorkFormatType)info.GetValue("WorkFormat", typeof(WorkFormatType));
	}

	public override void Initialize()
	{
		_TextConv.Duration.DefaultFormat = _durationformat;
		_TextConv.Work.DefaultFormat = _workformat;
		_TextConv.Work.DecimalDigits = 3;
		if (_datatype == ConversionType.Cost)
		{
			if (_currencycode == null)
			{
				_TextConv.SetCurrency(base.ServerCurrency);
			}
			else
			{
				_TextConv.SetCurrency(_currencycode);
			}
		}
	}

	protected override object FormatDataValue(object value)
	{
		if (value is string)
		{
			return value.ToString();
		}
		if (value == DBNull.Value)
		{
			return string.Empty;
		}
		if (value is short || value is int || value is double || value is decimal || value is short || value is byte || value is long || value is float)
		{
			if (_datatype == ConversionType.Duration && _durationformat != DurationFormatType.Invalid)
			{
				return _TextConv.Duration.ToString(value, _durationformat);
			}
			if (_datatype != ConversionType.Duration && _workformat != WorkFormatType.Invalid)
			{
				return _TextConv.Work.ToString(value, _workformat);
			}
			return _TextConv.ToString(_datatype, value);
		}
		return string.Empty;
	}

	public override string GetRawText(XmlGridRow row)
	{
		if (_datatype == ConversionType.Cost)
		{
			if (_currencycode == null)
			{
				_TextConv.SetCurrency(base.ServerCurrency);
			}
			else
			{
				_TextConv.SetCurrency(_currencycode);
			}
		}
		return base.GetRawText(row);
	}

	public override object ValidateInput(string value)
	{
		if (value == null || value.Trim() == string.Empty)
		{
			if (base.ValidationRules.AllowNull)
			{
				return DBNull.Value;
			}
			return 0;
		}
		_TextConv.Work.DefaultFormat = _workformat;
		_TextConv.Duration.DefaultFormat = _durationformat;
		if (_datatype == ConversionType.Cost)
		{
			if (_currencycode == null)
			{
				_TextConv.SetCurrency(base.ServerCurrency);
			}
			else
			{
				_TextConv.SetCurrency(_currencycode);
			}
		}
		if (!_TextConv.TryParse(_datatype, value, out var result) && _TextConv.Status != TextConversionStatus.LossOfPrecision)
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgFormat);
		}
		double num = Convert.ToDouble(result, Thread.CurrentThread.CurrentCulture);
		if (num < (double)base.ValidationRules.MinValue)
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgMinValue);
		}
		if (num > (double)base.ValidationRules.MaxValue)
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgMaxValue);
		}
		return num;
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow row = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (!FireBeforeInitCellEvent(row, boundControl, dataValue))
		{
			base.CreateChildControl(boundControl, dataValue);
			FireAfterInitCellEvent(row, boundControl, dataValue);
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("DataType", _datatype);
		info.AddValue("DurationFormat", _durationformat);
		info.AddValue("WorkFormat", _workformat);
	}
}
