using System;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public static class SPRequestParameterUtility
{
	private const string SHOULD_PROTECT_FORM = "VTI_SHOULD_PROTECT_FORM";

	internal static bool FormBodyProtected
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				ULS.SendTraceTag(18692040u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HttpContext.Current null in get_FormBodyProtected");
				return false;
			}
			if (current.Items["VTI_SHOULD_PROTECT_FORM"] is string text)
			{
				return text == "1";
			}
			return false;
		}
	}

	public static T GetValue<T>(HttpRequest request, string name)
	{
		return GetValueInternal<T>(request, name, CultureInfo.InvariantCulture);
	}

	public static T GetValue<T>(HttpRequest request, string name, SPRequestParameterSource source)
	{
		return GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: true, source);
	}

	public static T GetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index)
	{
		return GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: true, source, index);
	}

	public static T GetValue<T>(HttpRequest request, string name, IFormatProvider format, SPRequestParameterSource source, int index)
	{
		return GetValueInternal<T>(request, name, format, throwException: true, source, index);
	}

	public static T GetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format)
	{
		return GetValueInternal<T>(request, name, format, throwException: true, source, index);
	}

	public static T TryGetValue<T>(HttpRequest request, string name)
	{
		return GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: false);
	}

	public static T TryGetValue<T>(HttpRequest request, string name, SPRequestParameterSource source)
	{
		return GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: false, source);
	}

	public static T TryGetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index)
	{
		return GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: false, source, index);
	}

	public static T TryGetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format)
	{
		return GetValueInternal<T>(request, name, format, throwException: false, source, index);
	}

	public static string GetValueCheckType<T>(HttpRequest request, string name) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture);
	}

	public static string GetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: true, source);
	}

	public static string GetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: true, source, index);
	}

	public static string GetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, format, throwException: true, source, index);
	}

	public static string TryGetValueCheckType<T>(HttpRequest request, string name) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: false);
	}

	public static string TryGetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: false, source);
	}

	public static string TryGetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, throwException: false, source, index);
	}

	public static string TryGetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format) where T : struct
	{
		return GetValueCheckTypeInternal<T>(request, name, format, throwException: false, source, index);
	}

	public static bool HasParameter(HttpRequest request, string name)
	{
		return HasParameterInternal(request, name, SPRequestParameterSource.QueryString);
	}

	public static bool HasParameter(HttpRequest request, string name, SPRequestParameterSource source)
	{
		return HasParameterInternal(request, name, source);
	}

	public static bool IsNotNull(HttpRequest request)
	{
		return IsNotNullInternal(request, SPRequestParameterSource.QueryString);
	}

	public static bool IsNotNull(HttpRequest request, SPRequestParameterSource source)
	{
		return IsNotNullInternal(request, source);
	}

	public static string GetValue(HttpRequest request, string name, string[] allowedValues, StringComparison comparison)
	{
		return AllowedValueInternal(request, name, allowedValues, comparison, SPRequestParameterSource.QueryString);
	}

	public static string GetValue(HttpRequest request, string name, string[] allowedValues, StringComparison comparison, SPRequestParameterSource source)
	{
		return AllowedValueInternal(request, name, allowedValues, comparison, source);
	}

	public static bool QueryStringEquals(HttpRequest request, string name, string value, StringComparison comparison)
	{
		return QueryStringEqualsInternal(request, name, value, comparison);
	}

	private static T GetValueInternal<T>(HttpRequest request, string name, IFormatProvider format, bool throwException = true, SPRequestParameterSource source = SPRequestParameterSource.QueryString, int index = 0)
	{
		string parameterValue = GetParameterValue(request, name, source, index);
		return CheckType<T>(parameterValue, format, throwException);
	}

	private static string GetParameterValue(HttpRequest request, string name, SPRequestParameterSource source = SPRequestParameterSource.QueryString, int index = 0)
	{
		string result = null;
		if (request != null)
		{
			ULS.ShipAssertTag(18692039u, ULSCat.msoulscat_WSS_General, source != SPRequestParameterSource.Form || !FormBodyProtected, "SPRequestParameterUtility should not read form values in an ISAPI context (name = {0}, index = {1}); ", name, index);
			if (source.Equals(SPRequestParameterSource.QueryString) && request.QueryString != null && index == 0)
			{
				result = request.QueryString[name];
			}
			else if (source.Equals(SPRequestParameterSource.Form) && request.Form != null && index == 0)
			{
				result = request.Form[name];
			}
			else if (source.Equals(SPRequestParameterSource.QueryStringValues) && request.QueryString != null)
			{
				string[] values = request.QueryString.GetValues(name);
				if (values != null && values.Length > index)
				{
					result = values[index];
				}
			}
			else if (source.Equals(SPRequestParameterSource.FormValues) && request.Form != null)
			{
				string[] values2 = request.Form.GetValues(name);
				if (values2 != null && values2.Length > index)
				{
					result = values2[index];
				}
			}
		}
		return result;
	}

	private static T CheckType<T>(string value, IFormatProvider format, bool throwException = true)
	{
		T result = default(T);
		Type typeFromHandle = typeof(T);
		typeFromHandle = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
		if (typeFromHandle == typeof(string))
		{
			return (T)(object)value;
		}
		if (!string.IsNullOrEmpty(value))
		{
			try
			{
				if (typeFromHandle.IsEnum)
				{
					result = (T)Enum.Parse(typeFromHandle, value, ignoreCase: true);
					return result;
				}
				if (typeof(IConvertible).IsAssignableFrom(typeFromHandle))
				{
					result = (T)Convert.ChangeType(value, typeFromHandle, format);
					return result;
				}
				if (typeFromHandle == typeof(Guid))
				{
					result = (T)TypeDescriptor.GetConverter(typeof(T)).ConvertFromInvariantString(value);
					return result;
				}
				ULS.SendTraceTag(3282445u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPRequestParameterUtility API does not support type: {0}", typeFromHandle.ToString());
				if (throwException)
				{
					throw new NotSupportedException();
				}
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(3282446u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ArgumentNullException while doing the type conversion for value: {0} and type: {1}", value, typeFromHandle.ToString());
				if (throwException)
				{
					throw;
				}
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(3282447u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FormatException while doing the type conversion for value: {0} and type: {1}", value, typeFromHandle.ToString());
				if (throwException)
				{
					throw;
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(3282448u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ArgumentException while doing the type conversion for value: {0} and type: {1}", value, typeFromHandle.ToString());
				if (throwException)
				{
					throw;
				}
			}
		}
		return result;
	}

	private static string GetValueCheckTypeInternal<T>(HttpRequest request, string name, IFormatProvider format, bool throwException = true, SPRequestParameterSource source = SPRequestParameterSource.QueryString, int index = 0) where T : struct
	{
		string parameterValue = GetParameterValue(request, name, source, index);
		if (!string.IsNullOrEmpty(parameterValue) && !string.Equals(parameterValue, default(T).ToString()))
		{
			T val = CheckType<T>(parameterValue, format, throwException);
			if (!throwException && object.Equals(val, default(T)))
			{
				ULS.SendTraceTag(3282449u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Returning null since type conversion failed for parameter name: {0}", name);
				return null;
			}
		}
		return parameterValue;
	}

	private static bool HasParameterInternal(HttpRequest request, string name, SPRequestParameterSource source)
	{
		string parameterValue = GetParameterValue(request, name, source);
		return parameterValue != null;
	}

	private static bool HasNonEmptyParameterInternal(HttpRequest request, string name, SPRequestParameterSource source)
	{
		string parameterValue = GetParameterValue(request, name, source);
		return !string.IsNullOrWhiteSpace(parameterValue);
	}

	private static bool IsNotNullInternal(HttpRequest request, SPRequestParameterSource source)
	{
		bool flag = false;
		if (source.Equals(SPRequestParameterSource.QueryString))
		{
			return request != null && request.QueryString != null;
		}
		if (source.Equals(SPRequestParameterSource.Form))
		{
			return request != null && request.Form != null;
		}
		throw new ArgumentException("Invalid source option specified.", "source");
	}

	private static bool IsNotEmptyInternal(HttpRequest request, SPRequestParameterSource source)
	{
		bool flag = false;
		if (source.Equals(SPRequestParameterSource.QueryString))
		{
			return request != null && request.QueryString != null && request.QueryString.Count != 0;
		}
		if (source.Equals(SPRequestParameterSource.Form))
		{
			return request != null && request.Form != null && request.Form.Count != 0;
		}
		throw new ArgumentException("Invalid source option specified.", "source");
	}

	private static string AllowedValueInternal(HttpRequest request, string name, string[] allowedValues, StringComparison comparison, SPRequestParameterSource source)
	{
		if (Array.Exists(allowedValues, (string s) => string.IsNullOrEmpty(s)))
		{
			throw new ArgumentException("The allowedValues array cannot contain null or empty string", "allowedValues");
		}
		string value = GetParameterValue(request, name, source);
		if (!string.IsNullOrEmpty(value) && Array.Exists(allowedValues, (string s) => s.Equals(value, comparison)))
		{
			return value;
		}
		return null;
	}

	private static bool QueryStringEqualsInternal(HttpRequest request, string name, string value, StringComparison comparison)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException("The value to be compared cannot be null or empty", "value");
		}
		bool result = false;
		if (request != null)
		{
			string text = request.QueryString[name];
			result = !string.IsNullOrEmpty(text) && text.Equals(value, comparison);
		}
		return result;
	}

	internal static void MarkFormBodyProtected()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(18692041u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HttpContext.Current null in MarkFormBodyProtected()");
		}
		else
		{
			current.Items["VTI_SHOULD_PROTECT_FORM"] = "1";
		}
	}
}
