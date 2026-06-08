using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ValidationRules
{
	private bool _allownull = true;

	private int _minvalue = int.MinValue;

	private int _maxvalue = int.MaxValue;

	private DateTime _mindate = PJUtility.ProjectMinDate;

	private DateTime _maxdate = PJUtility.ProjectMaxDate;

	private Regex _validationregex;

	private string _errmsgnullstring;

	private string _errmsgminvalue;

	private string _errmsgmaxvalue;

	private string _errmsgmindate;

	private string _errmsgmaxdate;

	private string _errmsgregex;

	private string _errmsgformat;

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

	public int MinValue
	{
		get
		{
			return _minvalue;
		}
		set
		{
			_minvalue = value;
		}
	}

	public int MaxValue
	{
		get
		{
			return _maxvalue;
		}
		set
		{
			_maxvalue = value;
		}
	}

	public DateTime MinDate
	{
		get
		{
			return _mindate;
		}
		set
		{
			_mindate = value;
		}
	}

	public DateTime MaxDate
	{
		get
		{
			return _maxdate;
		}
		set
		{
			_maxdate = value;
		}
	}

	public Regex ValidationRegEx
	{
		get
		{
			return _validationregex;
		}
		set
		{
			_validationregex = value;
		}
	}

	public string ErrMsgNullString
	{
		get
		{
			return _errmsgnullstring;
		}
		set
		{
			_errmsgnullstring = HttpUtility.HtmlEncode(value);
		}
	}

	public string ErrMsgMinValue
	{
		get
		{
			return _errmsgminvalue;
		}
		set
		{
			_errmsgminvalue = HttpUtility.HtmlEncode(value);
		}
	}

	public string ErrMsgMaxValue
	{
		get
		{
			return _errmsgmaxvalue;
		}
		set
		{
			_errmsgmaxvalue = HttpUtility.HtmlEncode(value);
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
			_errmsgmindate = HttpUtility.HtmlEncode(value);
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
			_errmsgmaxdate = HttpUtility.HtmlEncode(value);
		}
	}

	public string ErrMsgRegEx
	{
		get
		{
			return _errmsgregex;
		}
		set
		{
			_errmsgregex = HttpUtility.HtmlEncode(value);
		}
	}

	public string ErrMsgFormat
	{
		get
		{
			return _errmsgformat;
		}
		set
		{
			_errmsgformat = HttpUtility.HtmlEncode(value);
		}
	}

	public ValidationRules(ITextConvCultureProvider textConvCultureProvider)
	{
		TextConverter textConverter = new TextConverter(textConvCultureProvider);
		ErrMsgNullString = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_NULL_ERR");
		ErrMsgMinValue = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_MINVALUE_ERR", MinValue.ToString(CultureInfo.InvariantCulture));
		ErrMsgMaxValue = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_MAXVALUE_ERR", MaxValue.ToString(CultureInfo.InvariantCulture));
		ErrMsgMinDate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_MINDATE_ERR", textConverter.Date.ToString(MinDate, DateFormatType.ShortDate));
		ErrMsgMaxDate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_MAXDATE_ERR", textConverter.Date.ToString(MaxDate, DateFormatType.ShortDate));
		ErrMsgRegEx = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_INVALIDVALUE_ERR");
		ErrMsgFormat = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDSTRUCTS_INVALIDFORMAT_ERR");
	}
}
