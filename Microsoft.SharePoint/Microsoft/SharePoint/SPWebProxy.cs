using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001727 RID: 5927
	[ClientCallableType(Name = "WebProxy", ServerTypeId = "{656a77c4-1634-415c-bf85-c6c0cb286e0e}", SampleUrl = "{apiroot}/SP_WebProxy")]
	internal static class SPWebProxy
	{
		// Token: 0x0600F51D RID: 62749 RVA: 0x005FC560 File Offset: 0x005FA760
		[ClientCallableMethod]
		public static SPWebResponseInfo Invoke(SPWebRequestInfo requestInfo)
		{
			ULS.SendTraceTag(1949911U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Start processing ({0} {1}).", new object[] { requestInfo.Method, requestInfo.Url });
			SPWebResponseInfo spwebResponseInfo;
			try
			{
				using (SPWebProxyContext spwebProxyContext = new SPWebProxyContext(requestInfo))
				{
					if (spwebProxyContext.CanBeUsed)
					{
						SPWebProxy.CreateEndpointRequest(spwebProxyContext);
						using (SPWebProxy.GetEndpointResponse(spwebProxyContext))
						{
							SPWebProxy.ProcessEndpointResponse(spwebProxyContext);
						}
					}
					spwebResponseInfo = spwebProxyContext.ResponseInfo;
				}
			}
			catch (WebException ex)
			{
				spwebResponseInfo = SPWebProxy.CreateResponseInfoFromWebException(ex);
			}
			catch (SPException ex2)
			{
				spwebResponseInfo = SPWebProxy.CreateResponseInfoFromSPException(ex2);
			}
			catch (Exception ex3)
			{
				spwebResponseInfo = SPWebProxy.CreateResponseInfoFromInternalException(ex3);
			}
			return spwebResponseInfo;
		}

		// Token: 0x0600F51E RID: 62750 RVA: 0x005FC64C File Offset: 0x005FA84C
		private static void CreateEndpointRequest(SPWebProxyContext context)
		{
			SPWebRequestInfo requestInfo = context.RequestInfo;
			Uri uri = new Uri(requestInfo.Url);
			HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(uri, context.Context, typeof(SPWebProxy), "static");
			context.EndpointRequest = httpWebRequest;
			httpWebRequest.Method = requestInfo.Method.ToUpper(CultureInfo.InvariantCulture);
			if (requestInfo.Headers != null)
			{
				SPWebProxy.CopyRequestInfoHeaders(context);
			}
			SPWebProxy.AddForwardedForCustomHeader(context);
			SPWebProxy.AddAccessTokenCustomHeaderIfNecessary(context);
			SPWebProxy.AddXFdClientIpHeader(context);
			httpWebRequest.Timeout = context.Config.ResponseTimeout * 1000;
			if (httpWebRequest.Method.Equals("POST") || httpWebRequest.Method.Equals("PUT"))
			{
				if (!string.IsNullOrEmpty(requestInfo.Body))
				{
					if (string.IsNullOrWhiteSpace(httpWebRequest.ContentType))
					{
						httpWebRequest.ContentType = "application/x-www-form-urlencoded";
					}
					byte[] bytes = Encoding.UTF8.GetBytes(requestInfo.Body);
					int num = bytes.Length;
					httpWebRequest.ContentLength = (long)bytes.Length;
					Stream requestStream = httpWebRequest.GetRequestStream();
					requestStream.Write(bytes, 0, num);
					requestStream.Flush();
					requestStream.Close();
					return;
				}
				httpWebRequest.ContentLength = 0L;
			}
		}

		// Token: 0x0600F51F RID: 62751 RVA: 0x005FC774 File Offset: 0x005FA974
		private static void CopyRequestInfoHeaders(SPWebProxyContext context)
		{
			HttpWebRequest endpointRequest = context.EndpointRequest;
			endpointRequest.Headers = new WebHeaderCollection();
			foreach (KeyValuePair<string, string> keyValuePair in context.RequestInfo.Headers)
			{
				string text = keyValuePair.Key.Trim();
				string text2 = keyValuePair.Value.Trim();
				if (SPWebProxy.CheckHeaderRestrictions(text, text2))
				{
					string text3 = text.ToUpperInvariant();
					if (text3.Equals("CONTENT-LENGTH") || text3.Equals("HOST") || text3.Equals("REFERER") || text3.Equals("TRANSFER-ENCODING") || text3.Equals("USER-AGENT") || text3.Equals("TE") || text3.Equals("AUTHORIZATION") || text3.Equals("CONNECTION") || text3.Equals("X-REQUESTDIGEST"))
					{
						ULS.SendTraceTag(1949915U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Request header {0} is not allowed. Silently ignoring this header.", new object[] { text });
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
						DateTime dateTime;
						if (DateTime.TryParse(text2, out dateTime))
						{
							endpointRequest.Date = dateTime;
						}
						else
						{
							ULS.SendTraceTag(1949916U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Request header Date has a value ({0}) that cannot be parsed. Silently ignoring this header.", new object[] { text2 });
						}
					}
					else if (text3.Equals("IF-MODIFIED-SINCE"))
					{
						DateTime dateTime2;
						if (DateTime.TryParse(text2, out dateTime2))
						{
							endpointRequest.IfModifiedSince = dateTime2;
						}
						else
						{
							ULS.SendTraceTag(1949917U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Request header If-Modified-Since has a value ({0}) that cannot be parsed. Silently ignoring this header.", new object[] { text2 });
						}
					}
					else if (text3.Equals("RANGE"))
					{
						SPWebProxy.CopyRangeHeader(endpointRequest, text2);
					}
					else if (text3.Equals("X-FORWARDED-FOR"))
					{
						context.OriginalForwardedFor = text2;
						ULS.SendTraceTag(2123346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Request header X-Forwarded-For has a value of '{0}'.", new object[] { text2 });
					}
					else if (text3.Equals("X-FD-CLIENTIP"))
					{
						context.OriginalXFdClientIp = text2;
						ULS.SendTraceTag(6411683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Request header X-FD-CLIENTIP has a value of '{0}'.", new object[] { text2 });
					}
					else
					{
						endpointRequest.Headers.Add(text, text2);
					}
				}
			}
			endpointRequest.KeepAlive = false;
		}

		// Token: 0x0600F520 RID: 62752 RVA: 0x005FCA54 File Offset: 0x005FAC54
		private static bool CheckHeaderRestrictions(string headerName, string headerValue)
		{
			if (string.IsNullOrEmpty(headerName) || string.IsNullOrEmpty(headerValue))
			{
				ULS.SendTraceTag(132183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header name ({0}) or value ({1}) is null or empty. Silently ignoring this header.", new object[] { headerName, headerValue });
				return false;
			}
			char c;
			int num;
			if (SPWebProxy.ContainsNonPrintableChars(headerName, true, out c, out num))
			{
				ULS.SendTraceTag(132185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header name ({0}) contains illegal character (0x{1:X4}) at index ({2}). Silently ignoring this header.", new object[]
				{
					headerName,
					(short)c,
					num
				});
				return false;
			}
			if (SPWebProxy.ContainsNonPrintableChars(headerValue, false, out c, out num))
			{
				ULS.SendTraceTag(1949918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header ({0}) value ({1}) contains illegal character (0x{2:X4}) at index ({3}). Silently ignoring this header.", new object[]
				{
					headerName,
					headerValue,
					(short)c,
					num
				});
				return false;
			}
			return true;
		}

		// Token: 0x0600F521 RID: 62753 RVA: 0x005FCB2C File Offset: 0x005FAD2C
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

		// Token: 0x0600F522 RID: 62754 RVA: 0x005FCB7C File Offset: 0x005FAD7C
		private static void CopyRangeHeader(HttpWebRequest endpointRequest, string headerValue)
		{
			if (!Regex.IsMatch(headerValue, "^bytes=\\d*-\\d*(,\\d*-\\d*)*$"))
			{
				ULS.SendTraceTag(132188U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header (Range) value ({0}) is not properly formatted. Silently ignoring this header.", new object[] { headerValue });
				return;
			}
			string[] array = headerValue.Substring(6).Split(new char[] { ',' });
			foreach (string text in array)
			{
				string[] array3 = text.Trim().Split(new char[] { '-' });
				int num = (string.IsNullOrEmpty(array3[0]) ? (-1) : Convert.ToInt32(array3[0], CultureInfo.InvariantCulture));
				int num2 = (string.IsNullOrEmpty(array3[1]) ? (-1) : Convert.ToInt32(array3[1], CultureInfo.InvariantCulture));
				if (num == -1)
				{
					if (num2 == -1)
					{
						ULS.SendTraceTag(132189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Header(Range) value ({0}) has start ({1}) and end ({2}) range values that arenotvalid. Silently ignoring this header.", new object[]
						{
							headerValue,
							array3[0],
							array3[1]
						});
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

		// Token: 0x0600F523 RID: 62755 RVA: 0x005FCCB0 File Offset: 0x005FAEB0
		private static void AddXFdClientIpHeader(SPWebProxyContext context)
		{
			if (!string.IsNullOrWhiteSpace(context.OriginalXFdClientIp))
			{
				string originalXFdClientIp = context.OriginalXFdClientIp;
				ULS.SendTraceTag(6411714U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Adding X-FD-ClientIP ({0}).", new object[] { originalXFdClientIp });
				context.EndpointRequest.Headers.Add("X-FD-ClientIP", originalXFdClientIp);
				return;
			}
			ULS.SendTraceTag(6411715U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] X-FD-ClientIp doesn't exist, skipping it.");
		}

		// Token: 0x0600F524 RID: 62756 RVA: 0x005FCD20 File Offset: 0x005FAF20
		private static void AddForwardedForCustomHeader(SPWebProxyContext context)
		{
			string text = context.Context.HttpRequestContext.Request.UserHostAddress;
			if (!string.IsNullOrWhiteSpace(context.OriginalForwardedFor))
			{
				text = context.OriginalForwardedFor.Trim() + ", " + text;
			}
			context.EndpointRequest.Headers.Add("X-Forwarded-For", text);
			ULS.SendTraceTag(2123349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Adding X-Forwarded-For ({0}).", new object[] { text });
		}

		// Token: 0x0600F525 RID: 62757 RVA: 0x005FCDA0 File Offset: 0x005FAFA0
		private static void AddAccessTokenCustomHeaderIfNecessary(SPWebProxyContext context)
		{
			SPAppPrincipalInfo appPrincipalInfo = context.AppRequestContext.GetAppPrincipalInfo(context.ServiceContext);
			if (appPrincipalInfo.IsAllowedRedirectUri(new Uri(context.RequestInfo.Url)))
			{
				string accessToken = SPServerToAppServerAccessTokenManager.GetAccessToken(context.ServiceContext, context.AppId, context.EndpointRequest.RequestUri, SPApplicationContextAccessTokenType.BrowserHostedAppToken);
				context.EndpointRequest.Headers.Add("X-SP-AccessToken", accessToken);
				ULS.SendTraceTag(1978626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Adding X-SP-AccessToken ({0}).", new object[] { accessToken });
			}
		}

		// Token: 0x0600F526 RID: 62758 RVA: 0x005FCE2D File Offset: 0x005FB02D
		private static HttpWebResponse GetEndpointResponse(SPWebProxyContext context)
		{
			context.EndpointResponse = (HttpWebResponse)context.EndpointRequest.GetResponse();
			return context.EndpointResponse;
		}

		// Token: 0x0600F527 RID: 62759 RVA: 0x005FCE4C File Offset: 0x005FB04C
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
			using (Stream responseStream = endpointResponse.GetResponseStream())
			{
				int maxResponseSize = context.Config.MaxResponseSize;
				byte[] array = new byte[maxResponseSize + 1];
				int j;
				int num;
				for (j = 0; j <= maxResponseSize; j += num)
				{
					num = responseStream.Read(array, j, maxResponseSize + 1 - j);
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
					responseInfo.Body = SPResource.GetString("WebProxyResponseTooBig", new object[0]);
					ULS.SendTraceTag(1978629U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] The endpoint response exceeds the configured size limit ({0}).", new object[] { maxResponseSize });
				}
			}
		}

		// Token: 0x0600F528 RID: 62760 RVA: 0x005FCFA4 File Offset: 0x005FB1A4
		private static SPWebResponseInfo CreateResponseInfoFromWebException(WebException webException)
		{
			SPWebResponseInfo spwebResponseInfo = new SPWebResponseInfo();
			HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
			if (httpWebResponse != null)
			{
				spwebResponseInfo.StatusCode = (int)httpWebResponse.StatusCode;
				spwebResponseInfo.Body = SPResource.GetString("WebProxyRemoteServerError", new object[] { httpWebResponse.StatusDescription });
				ULS.SendTraceTag(1949922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Caught WebException (status {0}) WITH HttpResponse (status code {1} and description '{2}').", new object[] { webException.Status, httpWebResponse.StatusCode, httpWebResponse.StatusDescription });
			}
			else
			{
				WebExceptionStatus status = webException.Status;
				switch (status)
				{
				case WebExceptionStatus.NameResolutionFailure:
				case WebExceptionStatus.ConnectFailure:
					break;
				default:
					if (status != WebExceptionStatus.ProtocolError)
					{
						switch (status)
						{
						case WebExceptionStatus.ServerProtocolViolation:
							goto IL_00EB;
						case WebExceptionStatus.Timeout:
						case WebExceptionStatus.ProxyNameResolutionFailure:
							goto IL_00C8;
						}
						spwebResponseInfo.StatusCode = 500;
						spwebResponseInfo.Body = SPResource.GetString("WebProxyRemoteException", new object[] { webException.Message });
						goto IL_013D;
					}
					IL_00EB:
					spwebResponseInfo.StatusCode = 400;
					spwebResponseInfo.Body = SPResource.GetString("WebProxyRequestNotAccepted", new object[0]);
					goto IL_013D;
				}
				IL_00C8:
				spwebResponseInfo.StatusCode = 404;
				spwebResponseInfo.Body = SPResource.GetString("WebProxyConnectionFailed", new object[0]);
				IL_013D:
				ULS.SendTraceTag(1949923U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Caught WebException (status {0}) WITHOUT HttpResponse. Converted to http response status code {1}.", new object[] { webException.Status, spwebResponseInfo.StatusCode });
			}
			return spwebResponseInfo;
		}

		// Token: 0x0600F529 RID: 62761 RVA: 0x005FD130 File Offset: 0x005FB330
		private static SPWebResponseInfo CreateResponseInfoFromSPException(SPException spException)
		{
			SPWebResponseInfo spwebResponseInfo = new SPWebResponseInfo();
			spwebResponseInfo.StatusCode = 403;
			spwebResponseInfo.Body = SPResource.GetString("WebProxyProcessingException", new object[] { spException.Message });
			ULS.SendTraceTag(2367687U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] SPException caught - '{0}'", new object[] { spException.ToString() });
			return spwebResponseInfo;
		}

		// Token: 0x0600F52A RID: 62762 RVA: 0x005FD198 File Offset: 0x005FB398
		private static SPWebResponseInfo CreateResponseInfoFromInternalException(Exception exception)
		{
			SPWebResponseInfo spwebResponseInfo = new SPWebResponseInfo();
			spwebResponseInfo.StatusCode = 502;
			spwebResponseInfo.Body = SPResource.GetString("WebProxyProcessingException", new object[] { exception.Message });
			ULS.SendTraceTag(1949952U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[WebProxy] Internal exception caught - '{0}'", new object[] { exception.ToString() });
			return spwebResponseInfo;
		}
	}
}
