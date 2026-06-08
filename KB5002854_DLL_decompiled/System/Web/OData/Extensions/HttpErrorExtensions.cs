using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Web.Http;
using Microsoft.OData;

namespace System.Web.OData.Extensions;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpErrorExtensions
{
	public static ODataError CreateODataError(this HttpError httpError)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (httpError == null)
		{
			throw Error.ArgumentNull("httpError");
		}
		ODataError val = new ODataError();
		val.Message = httpError.GetPropertyValue<string>(HttpErrorKeys.MessageKey);
		val.ErrorCode = httpError.GetPropertyValue<string>(HttpErrorKeys.ErrorCodeKey);
		val.InnerError = ToODataInnerError(httpError);
		return val;
	}

	private static ODataInnerError ToODataInnerError(HttpError httpError)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		string propertyValue = httpError.GetPropertyValue<string>(HttpErrorKeys.ExceptionMessageKey);
		if (propertyValue == null)
		{
			string propertyValue2 = httpError.GetPropertyValue<string>(HttpErrorKeys.MessageDetailKey);
			if (propertyValue2 == null)
			{
				HttpError propertyValue3 = httpError.GetPropertyValue<HttpError>(HttpErrorKeys.ModelStateKey);
				if (propertyValue3 != null)
				{
					ODataInnerError val = new ODataInnerError();
					val.Message = ConvertModelStateErrors(propertyValue3);
					return val;
				}
				return null;
			}
			ODataInnerError val2 = new ODataInnerError();
			val2.Message = propertyValue2;
			return val2;
		}
		ODataInnerError val3 = new ODataInnerError();
		val3.Message = propertyValue;
		val3.TypeName = httpError.GetPropertyValue<string>(HttpErrorKeys.ExceptionTypeKey);
		val3.StackTrace = httpError.GetPropertyValue<string>(HttpErrorKeys.StackTraceKey);
		HttpError propertyValue4 = httpError.GetPropertyValue<HttpError>(HttpErrorKeys.InnerExceptionKey);
		if (propertyValue4 != null)
		{
			val3.InnerError = ToODataInnerError(propertyValue4);
		}
		return val3;
	}

	private static string ConvertModelStateErrors(HttpError error)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, object> item in (Dictionary<string, object>)(object)error)
		{
			if (item.Value == null)
			{
				continue;
			}
			stringBuilder.Append(item.Key);
			stringBuilder.Append(" : ");
			if (item.Value is IEnumerable<string> enumerable)
			{
				foreach (string item2 in enumerable)
				{
					stringBuilder.AppendLine(item2);
				}
			}
			else
			{
				stringBuilder.AppendLine(item.Value.ToString());
			}
		}
		return stringBuilder.ToString();
	}
}
