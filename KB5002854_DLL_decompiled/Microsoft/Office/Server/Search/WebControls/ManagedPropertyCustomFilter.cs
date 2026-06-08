using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ManagedPropertyCustomFilter
{
	public const string MappingType_ValueMapping = "valuemapping";

	public const string MappingType_RangeMapping = "rangemapping";

	public const string DataType_String = "string";

	public const string DataType_Numeric = "numeric";

	public const string DataType_Date = "date";

	public const string ValueReference_Absolute = "absolute";

	public const string ValueReference_Relative = "relative";

	private const string _eq = "=";

	private const string _colon = ":";

	private const string _dots = "..";

	private const string _lt = "<";

	private const string _ge = ">=";

	private CultureInfo _QueryCulture;

	private string _CustomValue;

	private string _MappingType;

	private string _DataType;

	private string _ValueReference;

	private string _Frequency = string.Empty;

	private string _Operator = string.Empty;

	private string _FilterValue = string.Empty;

	private string _UrlParameterValue = string.Empty;

	private string _StringValue;

	private DateTime _DateValue1;

	private DateTime _DateValue2;

	private float _NumericValue1;

	private float _NumericValue2;

	public CultureInfo QueryCulture
	{
		get
		{
			return _QueryCulture;
		}
		set
		{
			_QueryCulture = value;
		}
	}

	public string CustomValue => _CustomValue;

	public string MappingType => _MappingType;

	public string DataType => _DataType;

	public string ValueReference => _ValueReference;

	public string Frequency
	{
		get
		{
			return _Frequency;
		}
		set
		{
			_Frequency = value;
		}
	}

	public string Operator => _Operator;

	public string FilterValue => _FilterValue;

	public string UrlParameterValue => _UrlParameterValue;

	internal string StringValue => _StringValue;

	internal DateTime DateValue1 => _DateValue1;

	internal DateTime DateValue2 => _DateValue2;

	internal float NumericValue1 => _NumericValue1;

	internal float NumericValue2 => _NumericValue2;

	public ManagedPropertyCustomFilter(string mappingType, string dataType, string valueReference, string customValue, string originalValue, CultureInfo queryCulture)
	{
		if (!IsValidMappingType(mappingType) || !IsValidDataType(dataType) || !IsValidValueReference(valueReference) || string.IsNullOrEmpty(customValue) || originalValue == null)
		{
			throw new ArgumentException("Custom filter configuration has empty or missing properties");
		}
		CultureInfo provider = CultureInfo.CurrentCulture;
		if (HttpContext.Current != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb != null)
			{
				CultureInfo cultureInfo = null;
				int language = (int)contextWeb.Language;
				try
				{
					cultureInfo = new CultureInfo(language, useUserOverride: false);
					if (cultureInfo != null)
					{
						provider = cultureInfo;
					}
				}
				catch (ArgumentOutOfRangeException ex)
				{
					ULS.SendTraceTag(1731225958u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Argument out of range, when getting culture from SPWeb language. Default to system culture. " + ex.GetType());
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(1731225959u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Argument exception, when getting culture from SPWeb language. Default to system culture. " + ex2.GetType());
				}
			}
		}
		mappingType = mappingType.ToLower();
		dataType = dataType.ToLower();
		valueReference = valueReference.ToLower();
		_CustomValue = customValue;
		_MappingType = mappingType;
		_DataType = dataType;
		_ValueReference = valueReference;
		_Operator = null;
		_QueryCulture = queryCulture;
		string text = null;
		string text2 = null;
		if (mappingType.Equals("valuemapping", StringComparison.OrdinalIgnoreCase) && dataType.Equals("string", StringComparison.OrdinalIgnoreCase) && valueReference.Equals("absolute", StringComparison.OrdinalIgnoreCase))
		{
			_Operator = "=";
			_StringValue = originalValue;
		}
		else
		{
			if (!mappingType.Equals("rangemapping", StringComparison.OrdinalIgnoreCase) || ((!dataType.Equals("numeric", StringComparison.OrdinalIgnoreCase) || !valueReference.Equals("absolute", StringComparison.OrdinalIgnoreCase)) && (!dataType.Equals("date", StringComparison.OrdinalIgnoreCase) || (!valueReference.Equals("absolute", StringComparison.OrdinalIgnoreCase) && !valueReference.Equals("relative", StringComparison.OrdinalIgnoreCase)))))
			{
				throw new ArgumentException("Custom filter configuration is invalid");
			}
			int num = originalValue.IndexOf("..");
			if (num < 0)
			{
				throw new ArgumentException("Custom filter's raw value is mis-formatted");
			}
			text = originalValue.Substring(0, num);
			text2 = originalValue.Substring(num + "..".Length);
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				_Operator = "..";
			}
			else if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
			{
				_Operator = ">=";
			}
			else
			{
				if (!string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
				{
					throw new ArgumentException("Custom filter's raw value is mis-formatted");
				}
				_Operator = "<";
			}
			try
			{
				if (dataType.Equals("numeric", StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrEmpty(text))
					{
						_NumericValue1 = float.MinValue;
					}
					else
					{
						_NumericValue1 = float.Parse(text, provider);
					}
					if (string.IsNullOrEmpty(text2))
					{
						_NumericValue2 = float.MaxValue;
					}
					else
					{
						_NumericValue2 = float.Parse(text2, provider);
					}
					if (_NumericValue1 > _NumericValue2)
					{
						throw new ArgumentException("Custom filter range's left boundary should be less than or equal to right boundary.");
					}
				}
				else
				{
					if (!dataType.Equals("date", StringComparison.OrdinalIgnoreCase))
					{
						throw new ArgumentException("Custom filter configuration is invalid");
					}
					if (valueReference.Equals("absolute", StringComparison.OrdinalIgnoreCase))
					{
						if (string.IsNullOrEmpty(text))
						{
							_DateValue1 = DateTime.MinValue;
						}
						else
						{
							_DateValue1 = DateTime.Parse(text, provider);
							text = DateValue1.ToString("d", QueryCulture);
						}
						if (string.IsNullOrEmpty(text2))
						{
							_DateValue2 = DateTime.MaxValue;
						}
						else
						{
							_DateValue2 = DateTime.Parse(text2, provider);
							text2 = _DateValue2.ToString("d", QueryCulture);
						}
						if (_DateValue1 > _DateValue2)
						{
							throw new ArgumentException("Custom filter range's left boundary should be less than or equal to right boundary.");
						}
					}
					else
					{
						if (!valueReference.Equals("relative", StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException("Custom filter configuration's data type is invalid");
						}
						int num2 = (string.IsNullOrEmpty(text) ? int.MinValue : int.Parse(text, provider));
						int num3 = (string.IsNullOrEmpty(text2) ? int.MaxValue : int.Parse(text2, provider));
						if (num2 > num3)
						{
							throw new ArgumentException("Custom filter range's left boundary should be less than or equal to right boundary.");
						}
						DateTime currentLocalTime = GetCurrentLocalTime();
						currentLocalTime -= currentLocalTime.TimeOfDay;
						if (num2 == int.MinValue)
						{
							_DateValue1 = DateTime.MinValue;
							text = string.Empty;
						}
						else
						{
							_DateValue1 = ((num2 >= 0) ? (currentLocalTime + new TimeSpan(num2, 0, 0, 0)) : (currentLocalTime - new TimeSpan(-num2, 0, 0, 0)));
							text = _DateValue1.ToString("d", _QueryCulture);
						}
						if (num3 == int.MaxValue)
						{
							_DateValue2 = DateTime.MaxValue;
							text2 = string.Empty;
						}
						else
						{
							_DateValue2 = ((num3 >= 0) ? (currentLocalTime + new TimeSpan(num3, 0, 0, 0)) : (currentLocalTime - new TimeSpan(-num3, 0, 0, 0)));
							text2 = _DateValue2.ToString("d", _QueryCulture);
						}
					}
				}
			}
			catch (FormatException ex3)
			{
				throw new ArgumentException("Custom filter configuration is invalid: " + ex3.Message);
			}
		}
		switch (_Operator)
		{
		case "=":
		{
			_FilterValue = originalValue;
			string urlParameterValue3 = _UrlParameterValue;
			_UrlParameterValue = urlParameterValue3 + _Operator + "\"" + originalValue + "\"";
			break;
		}
		case "<":
		{
			_FilterValue = text2;
			string urlParameterValue2 = _UrlParameterValue;
			_UrlParameterValue = urlParameterValue2 + _Operator + "\"" + text2 + "\"";
			break;
		}
		case ">=":
		{
			_FilterValue = text;
			string urlParameterValue = _UrlParameterValue;
			_UrlParameterValue = urlParameterValue + _Operator + "\"" + text + "\"";
			break;
		}
		case "..":
			_FilterValue = text + ".." + text2;
			_UrlParameterValue = _UrlParameterValue + ":\"" + _FilterValue + "\"";
			break;
		default:
			throw new ArgumentException("Custom filter configuration is invalid");
		}
	}

	public static bool IsValidMappingType(string mappingType)
	{
		if (!string.IsNullOrEmpty(mappingType) && (mappingType.Equals("valuemapping", StringComparison.OrdinalIgnoreCase) || mappingType.Equals("rangemapping", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	public static bool IsValidDataType(string dataType)
	{
		if (!string.IsNullOrEmpty(dataType) && (dataType.Equals("date", StringComparison.OrdinalIgnoreCase) || dataType.Equals("string", StringComparison.OrdinalIgnoreCase) || dataType.Equals("numeric", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	public static bool IsValidValueReference(string valueReference)
	{
		if (!string.IsNullOrEmpty(valueReference) && (valueReference.Equals("absolute", StringComparison.OrdinalIgnoreCase) || valueReference.Equals("relative", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	public bool IsMatching(string val)
	{
		if (val == null)
		{
			throw new ArgumentException("Null raw filter value when doing the custom filter mapping lookup");
		}
		try
		{
			if (MappingType.Equals("valuemapping", StringComparison.OrdinalIgnoreCase) || DataType.Equals("string", StringComparison.OrdinalIgnoreCase))
			{
				return _StringValue.Equals(val, StringComparison.OrdinalIgnoreCase);
			}
			if (MappingType.Equals("rangemapping", StringComparison.OrdinalIgnoreCase))
			{
				if (DataType.Equals("numeric", StringComparison.OrdinalIgnoreCase))
				{
					float num = float.Parse(val, QueryCulture);
					return _NumericValue1 <= num && num < _NumericValue2;
				}
				if (DataType.Equals("date", StringComparison.OrdinalIgnoreCase))
				{
					DateTime dateTime = DateTime.Parse(val, QueryCulture);
					return _DateValue1 <= dateTime && dateTime < _DateValue2;
				}
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1684943155u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "The property value in the results mismatch with the custom filer configuration: " + ex.GetType());
			return false;
		}
		throw new InvalidOperationException("Custom filter configuration is inconsistent during lookup");
	}

	private static DateTime GetCurrentLocalTime()
	{
		SPWeb val = null;
		SPUser val2 = null;
		if (HttpContext.Current != null)
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
			if (val != null)
			{
				val2 = val.CurrentUser;
			}
		}
		if (val2 != null && val2.RegionalSettings != null)
		{
			return val2.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		}
		if (val != null)
		{
			return val.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		}
		return DateTime.Now;
	}
}
