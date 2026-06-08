using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebProxy", ServerTypeId = "{656a77c4-1634-415c-bf85-c6c0cb286e0e}", SampleUrl = "{apiroot}/SP_WebProxy")]
internal static class SPWebProxy
{
	[ClientCallableMethod]
	public static SPWebResponseInfo Invoke(SPWebRequestInfo requestInfo)
	{
		ULS.SendTraceTag(1949911u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Start processing ({0} {1}).", requestInfo.Method, requestInfo.Url);
		try
		{
			using SPWebProxyContext sPWebProxyContext = new SPWebProxyContext(requestInfo);
			if (sPWebProxyContext.CanBeUsed)
			{
				CreateEndpointRequest(sPWebProxyContext);
				using (GetEndpointResponse(sPWebProxyContext))
				{
					ProcessEndpointResponse(sPWebProxyContext);
				}
			}
			return sPWebProxyContext.ResponseInfo;
		}
		catch (WebException webException)
		{
			return CreateResponseInfoFromWebException(webException);
		}
		catch (SPException spException)
		{
			return CreateResponseInfoFromSPException(spException);
		}
		catch (Exception exception)
		{
			return CreateResponseInfoFromInternalException(exception);
		}
	}

	private static void CreateEndpointRequest(SPWebProxyContext context)
	{
		SPWebRequestInfo requestInfo = context.RequestInfo;
		Uri requestUri = new Uri(requestInfo.Url);
		HttpWebRequest httpWebRequest = (context.EndpointRequest = (HttpWebRequest)SPWebRequest.SafeCreate(requestUri, context.Context, typeof(SPWebProxy), "static"));
		httpWebRequest.Method = requestInfo.Method.ToUpper(CultureInfo.InvariantCulture);
		if (requestInfo.Headers != null)
		{
			CopyRequestInfoHeaders(context);
		}
		AddForwardedForCustomHeader(context);
		AddAccessTokenCustomHeaderIfNecessary(context);
		AddXFdClientIpHeader(context);
		httpWebRequest.Timeout = context.Config.ResponseTimeout * 1000;
		if (!httpWebRequest.Method.Equals("POST") && !httpWebRequest.Method.Equals("PUT"))
		{
			return;
		}
		if (!string.IsNullOrEmpty(requestInfo.Body))
		{
			if (string.IsNullOrWhiteSpace(httpWebRequest.ContentType))
			{
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			}
			byte[] bytes = Encoding.UTF8.GetBytes(requestInfo.Body);
			int count = bytes.Length;
			httpWebRequest.ContentLength = bytes.Length;
			Stream requestStream = httpWebRequest.GetRequestStream();
			requestStream.Write(bytes, 0, count);
			requestStream.Flush();
			requestStream.Close();
		}
		else
		{
			httpWebRequest.ContentLength = 0L;
		}
	}

	private static void CopyRequestInfoHeaders(SPWebProxyContext context)
	{
		HttpWebRequest endpointRequest = context.EndpointRequest;
		endpointRequest.Headers = new WebHeaderCollection();
		foreach (KeyValuePair<string, string> header in context.RequestInfo.Headers)
		{
			string text = header.Key.Trim();
			string text2 = header.Value.Trim();
			if (!CheckHeaderRestrictions(text, text2))
			{
				continue;
			}
			string text3 = text.ToUpperInvariant();
			if (text3.Equals("CONTENT-LENGTH") || text3.Equals("HOST") || text3.Equals("REFERER") || text3.Equals("TRANSFER-ENCODING") || text3.Equals("USER-AGENT") || text3.Equals("TE") || text3.Equals("AUTHORIZATION") || text3.Equals("CONNECTION") || text3.Equals("X-REQUESTDIGEST"))
			{
				ULS.SendTraceTag(1949915u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Request header {0} is not allowed. Silently ignoring this header.", text);
			}
			else if (text3.Equals("ACCEPT"))
			{
				endpointRequest.Accept = text2;
			}
			else if (text3.Equals("CONTENT-TYPE"))
			{
				endpointRequest.ContentType = text2;
			}
			else if (text3.Equals("EXPECT"))
			{
				endpointRequest.Expect = text2;
			}
			else if (text3.Equals("DATE"))
			{
				if (DateTime.TryParse(text2, out var result))
				{
					endpointRequest.Date = result;
					continue;
				}
				ULS.SendTraceTag(1949916u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Request header Date has a value ({0}) that cannot be parsed. Silently ignoring this header.", text2);
			}
			else if (text3.Equals("IF-MODIFIED-SINCE"))
			{
				if (DateTime.TryParse(text2, out var result2))
				{
					endpointRequest.IfModifiedSince = result2;
					continue;
				}
				ULS.SendTraceTag(1949917u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Request header If-Modified-Since has a value ({0}) that cannot be parsed. Silently ignoring this header.", text2);
			}
			else if (text3.Equals("RANGE"))
			{
				CopyRangeHeader(endpointRequest, text2);
			}
			else if (text3.Equals("X-FORWARDED-FOR"))
			{
				context.OriginalForwardedFor = text2;
				ULS.SendTraceTag(2123346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Request header X-Forwarded-For has a value of '{0}'.", text2);
			}
			else if (text3.Equals("X-FD-CLIENTIP"))
			{
				context.OriginalXFdClientIp = text2;
				ULS.SendTraceTag(6411683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Request header X-FD-CLIENTIP has a value of '{0}'.", text2);
			}
			else
			{
				endpointRequest.Headers.Add(text, text2);
			}
		}
		endpointRequest.KeepAlive = false;
	}

	private static bool CheckHeaderRestrictions(string headerName, string headerValue)
	{
		if (string.IsNullOrEmpty(headerName) || string.IsNullOrEmpty(headerValue))
		{
			ULS.SendTraceTag(132183u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header name ({0}) or value ({1}) is null or empty. Silently ignoring this header.", headerName, headerValue);
			return false;
		}
		if (ContainsNonPrintableChars(headerName, isName: true, out var ch, out var index))
		{
			ULS.SendTraceTag(132185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header name ({0}) contains illegal character (0x{1:X4}) at index ({2}). Silently ignoring this header.", headerName, (short)ch, index);
			return false;
		}
		if (ContainsNonPrintableChars(headerValue, isName: false, out ch, out index))
		{
			ULS.SendTraceTag(1949918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header ({0}) value ({1}) contains illegal character (0x{2:X4}) at index ({3}). Silently ignoring this header.", headerName, headerValue, (short)ch, index);
			return false;
		}
		return true;
	}

	private static bool ContainsNonPrintableChars(string str, bool isName, out char ch, out int index)
	{
		ch = '\0';
		int length = str.Length;
		for (index = 0; index < length; index++)
		{
			ch = str[index];
			if (ch < ' ' || '~' < ch || (isName && (ch == ' ' || ch == ':')))
			{
				return true;
			}
		}
		return false;
	}

	private static void CopyRangeHeader(HttpWebRequest endpointRequest, string headerValue)
	{
		if (!Regex.IsMatch(headerValue, "^bytes=\\d*-\\d*(,\\d*-\\d*)*$"))
		{
			ULS.SendTraceTag(132188u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header (Range) value ({0}) is not properly formatted. Silently ignoring this header.", headerValue);
			return;
		}
		string[] array = headerValue.Substring(6).Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Trim().Split('-');
			int num = (string.IsNullOrEmpty(array3[0]) ? (-1) : Convert.ToInt32(array3[0], CultureInfo.InvariantCulture));
			int num2 = (string.IsNullOrEmpty(array3[1]) ? (-1) : Convert.ToInt32(array3[1], CultureInfo.InvariantCulture));
			if (num == -1)
			{
				if (num2 == -1)
				{
					ULS.SendTraceTag(132189u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header(Range) value ({0}) has start ({1}) and end ({2}) range values that arenotvalid. Silently ignoring this header.", headerValue, array3[0], array3[1]);
					break;
				}
				endpointRequest.AddRange(-num2);
			}
			else if (num2 == -1)
			{
				endpointRequest.AddRange(num);
			}
			else
			{
				endpointRequest.AddRange(num, num2);
			}
		}
	}

	private static void AddXFdClientIpHeader(SPWebProxyContext context)
	{
		if (!string.IsNullOrWhiteSpace(context.OriginalXFdClientIp))
		{
			string originalXFdClientIp = context.OriginalXFdClientIp;
			ULS.SendTraceTag(6411714u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Adding X-FD-ClientIP ({0}).", originalXFdClientIp);
			context.EndpointRequest.Headers.Add("X-FD-ClientIP", originalXFdClientIp);
		}
		else
		{
			ULS.SendTraceTag(6411715u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] X-FD-ClientIp doesn't exist, skipping it.");
		}
	}

	private static void AddForwardedForCustomHeader(SPWebProxyContext context)
	{
		string text = context.Context.HttpRequestContext.Request.UserHostAddress;
		if (!string.IsNullOrWhiteSpace(context.OriginalForwardedFor))
		{
			text = context.OriginalForwardedFor.Trim() + ", " + text;
		}
		context.EndpointRequest.Headers.Add("X-Forwarded-For", text);
		ULS.SendTraceTag(2123349u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Adding X-Forwarded-For ({0}).", text);
	}

	private static void AddAccessTokenCustomHeaderIfNecessary(SPWebProxyContext context)
	{
		SPAppPrincipalInfo appPrincipalInfo = context.AppRequestContext.GetAppPrincipalInfo(context.ServiceContext);
		if (appPrincipalInfo.IsAllowedRedirectUri(new Uri(context.RequestInfo.Url)))
		{
			string accessToken = SPServerToAppServerAccessTokenManager.GetAccessToken(context.ServiceContext, context.AppId, context.EndpointRequest.RequestUri, SPApplicationContextAccessTokenType.BrowserHostedAppToken);
			context.EndpointRequest.Headers.Add("X-SP-AccessToken", accessToken);
			ULS.SendTraceTag(1978626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Adding X-SP-AccessToken ({0}).", accessToken);
		}
	}

	private static HttpWebResponse GetEndpointResponse(SPWebProxyContext context)
	{
		context.EndpointResponse = (HttpWebResponse)context.EndpointRequest.GetResponse();
		return context.EndpointResponse;
	}

	private static void ProcessEndpointResponse(SPWebProxyContext context)
	{
		SPWebResponseInfo responseInfo = context.ResponseInfo;
		HttpWebResponse endpointResponse = context.EndpointResponse;
		WebHeaderCollection headers = endpointResponse.Headers;
		responseInfo.StatusCode = (int)endpointResponse.StatusCode;
		responseInfo.Headers = new Dictionary<string, string>();
		for (int i = 0; i < headers.Count; i++)
		{
			responseInfo.Headers.Add(headers.Keys[i], headers[i]);
		}
		using Stream stream = endpointResponse.GetResponseStream();
		int maxResponseSize = context.Config.MaxResponseSize;
		byte[] array = new byte[maxResponseSize + 1];
		int j;
		int num;
		for (j = 0; j <= maxResponseSize; j += num)
		{
			num = stream.Read(array, j, maxResponseSize + 1 - j);
			if (num <= 0)
			{
				break;
			}
		}
		if (j <= maxResponseSize)
		{
			string characterSet = endpointResponse.CharacterSet;
			Encoding encoding = (string.IsNullOrWhiteSpace(characterSet) ? Encoding.UTF8 : Encoding.GetEncoding(characterSet));
			responseInfo.Body = encoding.GetString(array, 0, j);
		}
		else
		{
			responseInfo.StatusCode = 403;
			responseInfo.Body = SPResource.GetString("WebProxyResponseTooBig");
			ULS.SendTraceTag(1978629u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] The endpoint response exceeds the configured size limit ({0}).", maxResponseSize);
		}
	}

	private static SPWebResponseInfo CreateResponseInfoFromWebException(WebException webException)
	{
		SPWebResponseInfo sPWebResponseInfo = new SPWebResponseInfo();
		if (webException.Response is HttpWebResponse httpWebResponse)
		{
			sPWebResponseInfo.StatusCode = (int)httpWebResponse.StatusCode;
			sPWebResponseInfo.Body = SPResource.GetString("WebProxyRemoteServerError", httpWebResponse.StatusDescription);
			ULS.SendTraceTag(1949922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Caught WebException (status {0}) WITH HttpResponse (status code {1} and description '{2}').", webException.Status, httpWebResponse.StatusCode, httpWebResponse.StatusDescription);
		}
		else
		{
			switch (webException.Status)
			{
			case WebExceptionStatus.NameResolutionFailure:
			case WebExceptionStatus.ConnectFailure:
			case WebExceptionStatus.Timeout:
			case WebExceptionStatus.ProxyNameResolutionFailure:
				sPWebResponseInfo.StatusCode = 404;
				sPWebResponseInfo.Body = SPResource.GetString("WebProxyConnectionFailed");
				break;
			case WebExceptionStatus.ProtocolError:
			case WebExceptionStatus.ServerProtocolViolation:
				sPWebResponseInfo.StatusCode = 400;
				sPWebResponseInfo.Body = SPResource.GetString("WebProxyRequestNotAccepted");
				break;
			default:
				sPWebResponseInfo.StatusCode = 500;
				sPWebResponseInfo.Body = SPResource.GetString("WebProxyRemoteException", webException.Message);
				break;
			}
			ULS.SendTraceTag(1949923u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Caught WebException (status {0}) WITHOUT HttpResponse. Converted to http response status code {1}.", webException.Status, sPWebResponseInfo.StatusCode);
		}
		return sPWebResponseInfo;
	}

	private static SPWebResponseInfo CreateResponseInfoFromSPException(SPException spException)
	{
		SPWebResponseInfo sPWebResponseInfo = new SPWebResponseInfo();
		sPWebResponseInfo.StatusCode = 403;
		sPWebResponseInfo.Body = SPResource.GetString("WebProxyProcessingException", spException.Message);
		ULS.SendTraceTag(2367687u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] SPException caught - '{0}'", spException.ToString());
		return sPWebResponseInfo;
	}

	private static SPWebResponseInfo CreateResponseInfoFromInternalException(Exception exception)
	{
		SPWebResponseInfo sPWebResponseInfo = new SPWebResponseInfo();
		sPWebResponseInfo.StatusCode = 502;
		sPWebResponseInfo.Body = SPResource.GetString("WebProxyProcessingException", exception.Message);
		ULS.SendTraceTag(1949952u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[WebProxy] Internal exception caught - '{0}'", exception.ToString());
		return sPWebResponseInfo;
	}
}
