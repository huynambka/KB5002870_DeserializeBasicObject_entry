using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Tracing;

internal static class TraceWriterExceptionMapper
{
	private const string HttpErrorExceptionMessageFormat = "ExceptionMessage{0}='{1}'";

	private const string HttpErrorExceptionTypeFormat = "ExceptionType{0}='{1}'";

	private const string HttpErrorMessageDetailFormat = "MessageDetail='{0}'";

	private const string HttpErrorModelStateErrorFormat = "ModelStateError=[{0}]";

	private const string HttpErrorModelStatePairFormat = "{0}=[{1}]";

	private const string HttpErrorStackTraceFormat = "StackTrace{0}={1}";

	private const string HttpErrorUserMessageFormat = "UserMessage='{0}'";

	public static void TranslateHttpResponseException(TraceRecord traceRecord)
	{
		HttpResponseException ex = ExtractHttpResponseException(traceRecord.Exception);
		if (ex == null)
		{
			return;
		}
		HttpResponseMessage response = ex.Response;
		if (traceRecord.Status == (HttpStatusCode)0)
		{
			traceRecord.Status = response.StatusCode;
		}
		traceRecord.Level = GetMappedTraceLevel(ex) ?? traceRecord.Level;
		HttpContent content = response.Content;
		ObjectContent val = (ObjectContent)(object)((content is ObjectContent) ? content : null);
		if (val != null && val.Value is HttpError httpError)
		{
			object value = null;
			object value2 = null;
			List<string> list = new List<string>();
			if (httpError.TryGetValue(HttpErrorKeys.MessageKey, out value))
			{
				list.Add(Error.Format("UserMessage='{0}'", value));
			}
			if (httpError.TryGetValue(HttpErrorKeys.MessageDetailKey, out value2))
			{
				list.Add(Error.Format("MessageDetail='{0}'", value2));
			}
			AddExceptions(httpError, list);
			object value3 = null;
			if (httpError.TryGetValue(HttpErrorKeys.ModelStateKey, out value3) && value3 is HttpError modelStateError)
			{
				list.Add(FormatModelStateErrors(modelStateError));
			}
			traceRecord.Message = string.Join(", ", list);
		}
	}

	public static TraceLevel? GetMappedTraceLevel(Exception exception)
	{
		HttpResponseException ex = ExtractHttpResponseException(exception);
		if (ex == null)
		{
			return null;
		}
		return GetMappedTraceLevel(ex);
	}

	public static TraceLevel? GetMappedTraceLevel(HttpResponseException httpResponseException)
	{
		HttpResponseMessage response = httpResponseException.Response;
		TraceLevel? result = null;
		if (response.StatusCode < HttpStatusCode.InternalServerError)
		{
			result = TraceLevel.Warn;
		}
		if (response.StatusCode < HttpStatusCode.BadRequest)
		{
			result = TraceLevel.Info;
		}
		return result;
	}

	private static HttpResponseException ExtractHttpResponseException(Exception exception)
	{
		if (exception == null)
		{
			return null;
		}
		if (exception is HttpResponseException result)
		{
			return result;
		}
		if (exception is AggregateException ex)
		{
			return (from ex2 in ex.Flatten().InnerExceptions.Select(ExtractHttpResponseException)
				where ex2 != null && ex2.Response != null
				orderby ex2.Response.StatusCode descending
				select ex2).FirstOrDefault();
		}
		return ExtractHttpResponseException(exception.InnerException);
	}

	private static void AddExceptions(HttpError httpError, List<string> messages)
	{
		object value = null;
		object value2 = null;
		object value3 = null;
		object value4 = null;
		int num = 0;
		while (httpError != null)
		{
			string text = ((num == 0) ? string.Empty : Error.Format("[{0}]", num));
			if (httpError.TryGetValue(HttpErrorKeys.ExceptionTypeKey, out value2))
			{
				messages.Add(Error.Format("ExceptionType{0}='{1}'", text, value2));
			}
			if (httpError.TryGetValue(HttpErrorKeys.ExceptionMessageKey, out value))
			{
				messages.Add(Error.Format("ExceptionMessage{0}='{1}'", text, value));
			}
			if (httpError.TryGetValue(HttpErrorKeys.StackTraceKey, out value3))
			{
				messages.Add(Error.Format("StackTrace{0}={1}", text, value3));
			}
			if (!httpError.TryGetValue(HttpErrorKeys.InnerExceptionKey, out value4))
			{
				break;
			}
			httpError = value4 as HttpError;
			num++;
		}
	}

	private static string FormatModelStateErrors(HttpError modelStateError)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, object> item in modelStateError)
		{
			if (item.Value is IEnumerable<string> values)
			{
				list.Add(Error.Format("{0}=[{1}]", item.Key, string.Join(", ", values)));
			}
		}
		return Error.Format("ModelStateError=[{0}]", string.Join(", ", list));
	}
}
