using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TextConvBox : TextBox
{
	protected TextConverter _TextConv;

	protected ConversionType _DataType;

	protected DurationFormatType _DurationFormat;

	protected WorkFormatType _WorkFormat;

	protected bool _Required;

	protected string _DataField;

	protected int _MinsPerDay = 480;

	protected string _CurrencyCode;

	protected double _DateDefaultStartSecs = 28800.0;

	protected double _DateDefaultFinishSecs = 61200.0;

	private PJContext _pjContext;

	public TextConverter TextConv
	{
		get
		{
			return _TextConv;
		}
		set
		{
			_TextConv = value;
		}
	}

	public ConversionType DataType
	{
		get
		{
			return _DataType;
		}
		set
		{
			_DataType = value;
		}
	}

	public DurationFormatType DurationFormat
	{
		get
		{
			return _DurationFormat;
		}
		set
		{
			_DurationFormat = value;
		}
	}

	public WorkFormatType WorkFormat
	{
		get
		{
			return _WorkFormat;
		}
		set
		{
			_WorkFormat = value;
		}
	}

	public object DataSource
	{
		get
		{
			return ViewState[UniqueID + "_DataSource"];
		}
		set
		{
			ViewState[UniqueID + "_DataSource"] = value;
		}
	}

	public bool Required
	{
		get
		{
			return _Required;
		}
		set
		{
			_Required = value;
		}
	}

	public string DataField
	{
		get
		{
			return _DataField;
		}
		set
		{
			_DataField = value;
		}
	}

	public int MinsPerDay
	{
		get
		{
			return _MinsPerDay;
		}
		set
		{
			_MinsPerDay = value;
		}
	}

	public double DateDefaultStartSecs
	{
		get
		{
			return _DateDefaultStartSecs;
		}
		set
		{
			_DateDefaultStartSecs = value;
		}
	}

	public double DateDefaultFinishSecs
	{
		get
		{
			return _DateDefaultFinishSecs;
		}
		set
		{
			_DateDefaultFinishSecs = value;
		}
	}

	internal PJContext PjContext
	{
		get
		{
			bool found = false;
			if (_pjContext == null || _pjContext.IsDisposed)
			{
				PJContext pJContextForWebControl = WebControlPJContextHelper.GetPJContextForWebControl(this, out found);
				if (!found)
				{
					return pJContextForWebControl;
				}
				_pjContext = pJContextForWebControl;
			}
			return _pjContext;
		}
	}

	public string CurrencyCode
	{
		get
		{
			if (_CurrencyCode == null)
			{
				_CurrencyCode = PjContext.ServerCurrency;
			}
			return _CurrencyCode;
		}
		set
		{
			_CurrencyCode = value;
		}
	}

	public new void EnsureID()
	{
		base.EnsureID();
	}

	public TextConvBox()
	{
		_TextConv = new TextConverter(PjContext);
		_DataType = ConversionType.String;
		_DurationFormat = DurationFormatType.Invalid;
		_WorkFormat = WorkFormatType.Invalid;
		_TextConv.Date.DefaultFormat = DateFormatType.ShortDate;
	}

	protected override void OnTextChanged(EventArgs e)
	{
		if (Text == string.Empty)
		{
			DataSource = null;
			return;
		}
		try
		{
			switch (_DataType)
			{
			case ConversionType.Duration:
			{
				_TextConv.Duration.DefaultFormat = _DurationFormat;
				if (_MinsPerDay != 480)
				{
					_TextConv.MinutesPerDay = _MinsPerDay;
				}
				int num = _TextConv.Duration.Parse(Text);
				DataSource = ((num < 0) ? null : ((object)num));
				break;
			}
			case ConversionType.Work:
			{
				_TextConv.Work.DefaultFormat = _WorkFormat;
				if (_MinsPerDay != 480)
				{
					_TextConv.MinutesPerDay = _MinsPerDay;
				}
				double num2 = _TextConv.Work.Parse(Text);
				DataSource = ((num2 < 0.0) ? null : ((object)num2));
				break;
			}
			case ConversionType.Percent:
			case ConversionType.PercentWithDecimals:
			{
				double num3 = _TextConv.Percent.Parse(Text);
				DataSource = ((num3 < 0.0) ? null : ((object)num3));
				break;
			}
			case ConversionType.Cost:
				if (_TextConv.Configuration.CurrencyCode == string.Empty)
				{
					_TextConv.SetCurrency(CurrencyCode);
				}
				DataSource = _TextConv.Cost.Parse(Text);
				break;
			case ConversionType.StartDate:
				_TextConv.Configuration.DateDefaultStartSecs = _DateDefaultStartSecs;
				DataSource = _TextConv.Parse(_DataType, Text);
				break;
			case ConversionType.FinishDate:
				_TextConv.Configuration.DateDefaultFinishSecs = _DateDefaultFinishSecs;
				DataSource = _TextConv.Parse(_DataType, Text);
				break;
			default:
				DataSource = _TextConv.Parse(_DataType, Text);
				break;
			}
		}
		catch (FormatException)
		{
			DataSource = null;
		}
		base.OnTextChanged(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (ReadOnly)
		{
			base.Style.Add("background", "#d9d9d9");
		}
		else
		{
			base.Style.Remove("background");
		}
		if (DataSource == null)
		{
			return;
		}
		switch (_DataType)
		{
		case ConversionType.Duration:
			_TextConv.Duration.DefaultFormat = _DurationFormat;
			if (_MinsPerDay != 480)
			{
				_TextConv.MinutesPerDay = _MinsPerDay;
			}
			Text = _TextConv.ToString(_DataType, (int)_DurationFormat, DataSource);
			break;
		case ConversionType.Work:
			_TextConv.Work.DefaultFormat = _WorkFormat;
			if (_MinsPerDay != 480)
			{
				_TextConv.MinutesPerDay = _MinsPerDay;
			}
			Text = _TextConv.ToString(_DataType, (int)_WorkFormat, DataSource);
			break;
		case ConversionType.Date:
		case ConversionType.FinishDate:
		{
			DateTime dateTime = (DateTime)DataSource;
			if (dateTime != DateTime.MinValue)
			{
				Text = _TextConv.ToString(_DataType, DataSource);
			}
			else
			{
				Text = string.Empty;
			}
			break;
		}
		case ConversionType.Cost:
			if (_TextConv.Configuration.CurrencyCode == string.Empty)
			{
				_TextConv.SetCurrency(_CurrencyCode);
			}
			Text = _TextConv.Cost.ToString(DataSource);
			break;
		default:
			Text = _TextConv.ToString(_DataType, DataSource);
			break;
		}
	}
}
