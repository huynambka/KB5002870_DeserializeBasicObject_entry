using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TextConvValidator : BaseValidator
{
	private TextConvBox control;

	private TextConvBox comparecontrol;

	private string _controltocompare;

	private ValidationCompareOperator _operator;

	private long _minnumvalue = long.MinValue;

	private long _maxnumvalue = long.MaxValue;

	private DateTime _mindatevalue = DateTime.MinValue;

	private DateTime _maxdatevalue = DateTime.MaxValue;

	private bool _allownull = true;

	private string _errmsgminnum = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_MININT_ERR");

	private string _errmsgmaxnum = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_MAXINT_ERR");

	private string _errmsgmindate = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_INVALIDDATE_ERR");

	private string _errmsgmaxdate = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_INVALIDDATE_ERR");

	private string _errmsgallownull = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_REQUIEDFIELD_ERR");

	private string _errmsginvalidvalue = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_INVALIDVALUE_ERR");

	private string _errmsginvalidcomparison = PJUtility.GetLocalizedString("WEBCONTROLS_TEXTCONVVALIDATOR_INVALIDCOMPARISON_ERR");

	public string ControlToCompare
	{
		get
		{
			return _controltocompare;
		}
		set
		{
			_controltocompare = value;
		}
	}

	public ValidationCompareOperator Operator
	{
		get
		{
			return _operator;
		}
		set
		{
			_operator = value;
		}
	}

	public long MinNumValue
	{
		get
		{
			return _minnumvalue;
		}
		set
		{
			_minnumvalue = value;
		}
	}

	public long MaxNumValue
	{
		get
		{
			return _maxnumvalue;
		}
		set
		{
			_maxnumvalue = value;
		}
	}

	public DateTime MinDateValue
	{
		get
		{
			return _mindatevalue;
		}
		set
		{
			_mindatevalue = value;
		}
	}

	public DateTime MaxDateValue
	{
		get
		{
			return _maxdatevalue;
		}
		set
		{
			_maxdatevalue = value;
		}
	}

	public bool AllowNull
	{
		get
		{
			return _allownull;
		}
		set
		{
			_allownull = value;
		}
	}

	public string ErrMsgMinNum
	{
		get
		{
			return _errmsgminnum;
		}
		set
		{
			_errmsgminnum = value;
		}
	}

	public string ErrMsgMaxNum
	{
		get
		{
			return _errmsgmaxnum;
		}
		set
		{
			_errmsgmaxnum = value;
		}
	}

	public string ErrMsgMinDate
	{
		get
		{
			return _errmsgmindate;
		}
		set
		{
			_errmsgmindate = value;
		}
	}

	public string ErrMsgMaxDate
	{
		get
		{
			return _errmsgmaxdate;
		}
		set
		{
			_errmsgmaxdate = value;
		}
	}

	public string ErrMsgAllowNull
	{
		get
		{
			return _errmsgallownull;
		}
		set
		{
			_errmsgallownull = value;
		}
	}

	public string ErrMsgInvalidValue
	{
		get
		{
			return _errmsginvalidvalue;
		}
		set
		{
			_errmsginvalidvalue = value;
		}
	}

	public string ErrMsgInvalidComparison
	{
		get
		{
			return _errmsginvalidcomparison;
		}
		set
		{
			_errmsginvalidcomparison = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		control = NamingContainer.FindControl(base.ControlToValidate) as TextConvBox;
		if (control == null)
		{
			throw new Exception("TextConvValidator control can only be used to validate TextConvBox controls.");
		}
		if (_controltocompare != null)
		{
			comparecontrol = NamingContainer.FindControl(_controltocompare) as TextConvBox;
			if (comparecontrol == null)
			{
				throw new Exception("TextConvValidator control can only compare values of other TextConvBox controls.");
			}
		}
	}

	private bool SetError(string errmsg)
	{
		base.ErrorMessage = PJUtility.FormatString(errmsg, control.Text.Trim());
		return false;
	}

	private static bool Compare(object leftValue, object rightValue, ValidationCompareOperator op)
	{
		int num2;
		if (leftValue is int num)
		{
			num2 = num.CompareTo(rightValue);
		}
		else if (leftValue is DateTime dateTime)
		{
			num2 = dateTime.CompareTo(rightValue);
		}
		else
		{
			if (!(leftValue is string))
			{
				return true;
			}
			num2 = string.Compare((string)leftValue, (string)rightValue, ignoreCase: false, Thread.CurrentThread.CurrentCulture);
		}
		return op switch
		{
			ValidationCompareOperator.Equal => num2 == 0, 
			ValidationCompareOperator.NotEqual => num2 != 0, 
			ValidationCompareOperator.GreaterThan => num2 > 0, 
			ValidationCompareOperator.GreaterThanEqual => num2 >= 0, 
			ValidationCompareOperator.LessThan => num2 < 0, 
			ValidationCompareOperator.LessThanEqual => num2 <= 0, 
			_ => true, 
		};
	}

	protected override bool EvaluateIsValid()
	{
		if (control.DataSource == null && control.Text.Trim().Length > 0)
		{
			return SetError(_errmsginvalidvalue);
		}
		if (!_allownull && control.Text.Trim().Length == 0)
		{
			return SetError(_errmsgallownull);
		}
		if (control.DataSource != null && (control.DataSource is int || control.DataSource is float || control.DataSource is long || control.DataSource is double || control.DataSource is decimal))
		{
			long num = Convert.ToInt64(control.DataSource, CultureInfo.InvariantCulture);
			if (num < _minnumvalue)
			{
				return SetError(_errmsgminnum);
			}
			if (num > _maxnumvalue)
			{
				return SetError(_errmsgmaxnum);
			}
		}
		else if (control.DataSource != null && control.DataSource is DateTime)
		{
			DateTime dateTime = (DateTime)control.DataSource;
			if (dateTime.CompareTo(_mindatevalue) < 0)
			{
				return SetError(_errmsgmindate);
			}
			if (dateTime.CompareTo(_maxdatevalue) > 0)
			{
				return SetError(_errmsgmaxdate);
			}
		}
		if (comparecontrol != null)
		{
			if (Compare(control.DataSource, comparecontrol.DataSource, _operator))
			{
				return true;
			}
			return SetError(_errmsginvalidcomparison);
		}
		return true;
	}
}
