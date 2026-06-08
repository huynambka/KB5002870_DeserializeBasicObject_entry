using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02000664 RID: 1636
	[SubsetCallableType]
	internal class SPUtilityInternal
	{
		// Token: 0x06004013 RID: 16403 RVA: 0x0020246E File Offset: 0x0020066E
		internal static bool AllowPoundPercentInPathKillSwitchActivated()
		{
			return SPKillSwitch.IsActivated(SPUtilityInternal.PoundPercentInPathNameKillSwitch, "11/01/2016", "PoundPercentInPathNameKillSwitch");
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x00202484 File Offset: 0x00200684
		internal static bool DisallowPoundPercentUnsafe()
		{
			return false;
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x00202487 File Offset: 0x00200687
		[SubsetCallableIncludeInternalMember]
		[PoundPercentUnsafe("Use IsLegalCharInUrl(char, bool, bool) instead", "94414645-95d1-46af-88a5-a9747052afff")]
		internal static bool IsLegalCharInUrl(char ch, bool fAllowSlash)
		{
			return SPUtilityInternal.IsLegalCharInUrl(ch, fAllowSlash, false);
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x00202494 File Offset: 0x00200694
		[SubsetCallableIncludeInternalMember]
		internal static bool IsLegalCharInUrl(char ch, bool fAllowSlash, bool fAllowPoundPercent)
		{
			bool flag = ch >= '\u00a0' || SPUtilityInternal.s_LegalUrlChars[(int)ch];
			if (!fAllowSlash && ch == '/')
			{
				flag = false;
			}
			if (!flag && fAllowPoundPercent && (ch == '#' || ch == '%'))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x002024D1 File Offset: 0x002006D1
		[PoundPercentUnsafe("Use IndexOfIllegalCharInUrlLeafName(string, bool) instead", "9489c473-8531-417b-9979-447cab465bcd")]
		[SubsetCallableIncludeInternalMember]
		internal static int IndexOfIllegalCharInUrlLeafName(string strLeafName)
		{
			return SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(strLeafName, false);
		}

		// Token: 0x06004018 RID: 16408 RVA: 0x002024DC File Offset: 0x002006DC
		[SubsetCallableIncludeInternalMember]
		internal static int IndexOfIllegalCharInUrlLeafName(string strLeafName, bool allowPoundPercent)
		{
			if (strLeafName == null)
			{
				throw new ArgumentNullException();
			}
			if (strLeafName.Length > 0)
			{
				if (strLeafName[strLeafName.Length - 1] == '.')
				{
					return strLeafName.Length - 1;
				}
				for (int i = 0; i < strLeafName.Length; i++)
				{
					if (!SPUtilityInternal.IsLegalCharInUrl(strLeafName[i], false, allowPoundPercent))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06004019 RID: 16409 RVA: 0x0020253A File Offset: 0x0020073A
		[PoundPercentUnsafe("Use IndexOfIllegalCharInUrlPath(string, bool) instead", "c73189eb-d57a-488a-95f5-ed5defc435d1")]
		[SubsetCallableIncludeInternalMember]
		internal static int IndexOfIllegalCharInUrlPath(string strPath)
		{
			return SPUtilityInternal.IndexOfIllegalCharInUrlPath(strPath, false);
		}

		// Token: 0x0600401A RID: 16410 RVA: 0x00202544 File Offset: 0x00200744
		[SubsetCallableIncludeInternalMember]
		internal static int IndexOfIllegalCharInUrlPath(string strPath, bool allowPoundPercent)
		{
			if (strPath == null)
			{
				throw new ArgumentNullException();
			}
			if (strPath.Length > 0)
			{
				char c = '\0';
				for (int i = 0; i < strPath.Length; i++)
				{
					if ((strPath[i] < '\u00a0' && !SPUtilityInternal.IsLegalCharInUrl(strPath[i], true, allowPoundPercent)) || (strPath[i] == '/' && c == '/'))
					{
						return i;
					}
					c = strPath[i];
				}
			}
			return -1;
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x002025B0 File Offset: 0x002007B0
		internal static void ValidateString(string stringToValidate, char[] illegalCharacters)
		{
			int num = stringToValidate.IndexOfAny(illegalCharacters);
			if (num != -1)
			{
				throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					stringToValidate,
					stringToValidate[num]
				}));
			}
		}

		// Token: 0x0600401C RID: 16412 RVA: 0x002025F4 File Offset: 0x002007F4
		internal static bool IsLogLocationValid(string path, int maxLength)
		{
			string text = ((!string.IsNullOrEmpty(path)) ? Environment.ExpandEnvironmentVariables(path) : null);
			if (string.IsNullOrEmpty(text) || text[0] == '\\' || text.Length > maxLength || !Path.IsPathRooted(text))
			{
				return false;
			}
			string pathRoot = Path.GetPathRoot(text);
			return !string.IsNullOrEmpty(pathRoot) && Directory.Exists(pathRoot);
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x00202654 File Offset: 0x00200854
		internal static void ValidateServerRelativeUrl(string strUrl)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException();
			}
			if (strUrl.Length < 1 || strUrl[0] != '/')
			{
				throw new SPException(SPResource.GetString("InvalidUrl", new object[] { strUrl }));
			}
			int num;
			if ((num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(strUrl, false)) >= 0)
			{
				throw new SPException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					strUrl,
					strUrl[num]
				}));
			}
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x002026D4 File Offset: 0x002008D4
		internal static string ReduceToSafeChars(string urlProposed, bool fAllowSlash)
		{
			if (string.IsNullOrEmpty(urlProposed))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(urlProposed);
			int num = 0;
			for (int i = 0; i < urlProposed.Length; i++)
			{
				if ((urlProposed[i] >= '\u00a0' || SPUtilityInternal.IsLegalCharInUrl(urlProposed[i], fAllowSlash, false)) && urlProposed[i] != '+')
				{
					stringBuilder[num++] = urlProposed[i];
				}
			}
			stringBuilder.Length = num;
			if (stringBuilder.Length > 0 && stringBuilder[0] == '.')
			{
				stringBuilder.Remove(0, 1);
			}
			if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '.')
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x0020279C File Offset: 0x0020099C
		internal static string ReplaceUnsafeCharsInUrlFragment(string urlProposed, bool allowSlash, char replacementChar)
		{
			if (string.IsNullOrEmpty(urlProposed))
			{
				return string.Empty;
			}
			if ((int)replacementChar < SPUtilityInternal.s_LegalUrlChars.Length && !SPUtilityInternal.IsLegalCharInUrl(replacementChar, allowSlash, false))
			{
				throw new ArgumentException("The replacementChar '" + replacementChar + "' is an illegal character.");
			}
			StringBuilder stringBuilder = new StringBuilder(urlProposed.Length);
			for (int i = 0; i < urlProposed.Length; i++)
			{
				if (((int)urlProposed[i] < SPUtilityInternal.s_LegalUrlChars.Length && !SPUtilityInternal.IsLegalCharInUrl(urlProposed[i], allowSlash, false)) || urlProposed[i] == '+')
				{
					stringBuilder.Append(replacementChar);
				}
				else
				{
					stringBuilder.Append(urlProposed[i]);
				}
			}
			if (stringBuilder.Length > 0 && stringBuilder[0] == '.')
			{
				stringBuilder.Remove(0, 1);
			}
			if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '.')
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06004020 RID: 16416 RVA: 0x00202894 File Offset: 0x00200A94
		internal static bool IsClaimsServiceRequest
		{
			get
			{
				bool flag = false;
				try
				{
					flag = ServiceSecurityContext.Current != null && ServiceSecurityContext.Current.PrimaryIdentity is IClaimsIdentity && OperationContext.Current != null && OperationContext.Current.RequestContext.RequestMessage.Headers.FindHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext") >= 0;
				}
				catch (Exception)
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06004021 RID: 16417 RVA: 0x00202908 File Offset: 0x00200B08
		internal static IIdentity CurrentUserIdentity
		{
			[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
			get
			{
				if (SPSecurity.ApplicationPrincipal != null)
				{
					throw new InvalidOperationException();
				}
				if (SPUtilityInternal.IsClaimsServiceRequest && !SPSecurity.ImpersonatingSelf)
				{
					return ServiceSecurityContext.Current.PrimaryIdentity;
				}
				if (HttpContext.Current == null || SPSecurity.ImpersonatingSelf)
				{
					return WindowsIdentity.GetCurrent();
				}
				if (HttpContext.Current.User != null)
				{
					return HttpContext.Current.User.Identity;
				}
				return new GenericIdentity(string.Empty);
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x00202975 File Offset: 0x00200B75
		internal static bool IsUserAuthenticated
		{
			get
			{
				if (SPSecurity.ApplicationPrincipal != null)
				{
					return SPSecurity.ApplicationPrincipal.DelegatedUserToken.BinaryToken != null;
				}
				return SPUtilityInternal.CurrentUserIdentity.IsAuthenticated;
			}
		}

		// Token: 0x06004023 RID: 16419 RVA: 0x002029A0 File Offset: 0x00200BA0
		internal static void EnsureNTAuthentication(HttpContext context)
		{
			if (!(context.User.Identity is WindowsIdentity))
			{
				SPUtilityInternal.Send403(context, false);
			}
			WindowsIdentity windowsIdentity = (WindowsIdentity)context.User.Identity;
			if (windowsIdentity.IsAnonymous || !windowsIdentity.IsAuthenticated)
			{
				SPUtilityInternal.Send401(context);
			}
		}

		// Token: 0x06004024 RID: 16420 RVA: 0x002029F0 File Offset: 0x00200BF0
		internal static void SendThrottledResponse(HttpContext context, int retryAfterInterval, Dictionary<string, string> extraheaders = null)
		{
			if (!SPUtilityInternal.TrySendVroom429IfVroomRequest(context, false, retryAfterInterval))
			{
				Dictionary<string, string> dictionary = extraheaders ?? new Dictionary<string, string>();
				dictionary.Add("Retry-After", retryAfterInterval.ToString(CultureInfo.InvariantCulture));
				SPUtilityInternal.SendResponse(context, 503, "503 SERVICE UNAVAILABLE", "text/plain", dictionary, false);
			}
		}

		// Token: 0x06004025 RID: 16421 RVA: 0x00202A40 File Offset: 0x00200C40
		internal static void SendResourceThrottledResponse(HttpContext context, int retryAfterInterval = 120, bool allowCompleteRequest = false)
		{
			bool flag = true;
			try
			{
				if (SPUtility.ShouldRedirectToResourceThrottledPage(context))
				{
					SPUtility.RedirectToResourceThrottledPage(context);
					flag = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6825484U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Error redirecting to Resource Throttled page: {0}", new object[] { ex });
			}
			if (flag)
			{
				SPUtilityInternal.Send429(context, retryAfterInterval, allowCompleteRequest);
			}
		}

		// Token: 0x06004026 RID: 16422 RVA: 0x00202AA4 File Offset: 0x00200CA4
		internal static void SendResponse(HttpContext context, int code, string strBody, string strContentType, Dictionary<string, string> headers = null, bool allowCompleteRequest = false)
		{
			if (!SPKillSwitch.IsActivated(SPUtilityInternal.SendResponseRequestHeadersAddedKillSwitchId, "03/04/2018", "Add RequestHeadersAdded to http context"))
			{
				context.Items["SPRequestHeadersAdded"] = true;
			}
			HttpResponse response = context.Response;
			object obj = context.Items["ResponseEnded"];
			if (obj != null && (bool)obj)
			{
				return;
			}
			context.Items["ResponseEnded"] = true;
			ULS.SendTraceTag(1647734834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sending HTTP response {0} - {1}:{2}.", new object[] { code, strContentType, strBody });
			if (!string.IsNullOrEmpty(strContentType))
			{
				response.ContentType = strContentType;
			}
			context.ClearError();
			response.StatusCode = code;
			response.Clear();
			if (headers != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in headers)
				{
					response.Headers[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			if (strBody != null)
			{
				response.Write(strBody);
			}
			if (allowCompleteRequest)
			{
				context.Items["CompleteRequestWasCalled"] = "true";
				context.ApplicationInstance.CompleteRequest();
				return;
			}
			response.End();
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x00202BF8 File Offset: 0x00200DF8
		internal static void Send401(HttpContext context)
		{
			SPUtilityInternal.SendResponse(context, 401, "401 UNAUTHORIZED", "text/plain", null, false);
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x00202C11 File Offset: 0x00200E11
		internal static void Send403(HttpContext context, bool allowCompleteRequest = false)
		{
			SPUtilityInternal.SendResponse(context, 403, "403 FORBIDDEN", "text/plain", null, allowCompleteRequest);
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x00202C2C File Offset: 0x00200E2C
		internal static void Send404(HttpContext context)
		{
			SPStringCallback spstringCallback = new SPStringCallback();
			SPStringCallback spstringCallback2 = new SPStringCallback();
			SPAlternateUrl.ContextUri.ToString();
			StorePath storePath;
			storePath.strPath = SPHttpUtility.UrlPathDecode(SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path), false);
			string text = "404 FILE NOT FOUND";
			string text2 = null;
			try
			{
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					requestNoAuth.RenderErrorPage(404, storePath, spstringCallback, spstringCallback2);
					text = spstringCallback.StringResult;
					text2 = spstringCallback2.StringResult;
				}
			}
			catch (Exception)
			{
				text = "404 FILE NOT FOUND";
				text2 = "text/plain";
			}
			SPUtilityInternal.SendResponse(context, 404, text, text2, null, false);
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x00202CE4 File Offset: 0x00200EE4
		internal static void Send429(HttpContext context, int retryAfterInterval = 120, bool allowCompleteRequest = false)
		{
			if (!SPUtilityInternal.TrySendVroom429IfVroomRequest(context, allowCompleteRequest, retryAfterInterval))
			{
				SPUtilityInternal.SendResponse(context, 429, "429 TOO MANY REQUESTS", "text/plain", new Dictionary<string, string> { 
				{
					"Retry-After",
					retryAfterInterval.ToString(CultureInfo.InvariantCulture)
				} }, allowCompleteRequest);
			}
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x00202D4C File Offset: 0x00200F4C
		internal static bool TrySendVroom429IfVroomRequest(HttpContext context, bool allowCompleteRequest = false, int retryAfterInterval = 0)
		{
			if (!SPKillSwitch.IsActivated(SPUtilityInternal.SendVroomResponseWhenThrottledKillSwitch, "20180226", "SendVroomResponseWhenThrottledKillSwitch") && FileServiceHelper.IsCurrentRequestVroomCall(context))
			{
				HttpResponseMessage errorResponseFromException = FileServiceHelper.GetErrorResponseFromException(new WebException("429 TOO MANY REQUESTS"));
				if (errorResponseFromException != null)
				{
					IEnumerable<string> enumerable = null;
					if (errorResponseFromException.Headers.TryGetValues("Retry-After", out enumerable) && enumerable.FirstOrDefault<string>().Equals("0"))
					{
						errorResponseFromException.Headers.Remove("Retry-After");
						if (retryAfterInterval > 0)
						{
							errorResponseFromException.Headers.Add("Retry-After", retryAfterInterval.ToString());
						}
					}
					ULS.SendTraceTag(36475201U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Request is throttled, returning a Vroom-style 429 response");
					SPUtilityInternal.SendResponse(context, 429, errorResponseFromException.Content.ReadAsStringAsync().Result, "application/json", errorResponseFromException.Headers.ToDictionary<KeyValuePair<string, IEnumerable<string>>, string, string>((KeyValuePair<string, IEnumerable<string>> x) => x.Key, (KeyValuePair<string, IEnumerable<string>> x) => string.Join(",", x.Value)), allowCompleteRequest);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x00202E68 File Offset: 0x00201068
		internal static void Send500(HttpContext context)
		{
			SPUtilityInternal.SendResponse(context, 500, "500 INTERNAL SERVER ERROR", "text/plain", null, false);
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x00202E81 File Offset: 0x00201081
		internal static void Send500Empty(HttpContext context)
		{
			SPUtilityInternal.SendResponse(context, 500, null, null, null, false);
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x00202E92 File Offset: 0x00201092
		internal static bool ValidString(string strIn)
		{
			return SPUtilityInternal.ValidString(strIn, 2048U);
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x00202E9F File Offset: 0x0020109F
		internal static bool ValidString(string strIn, uint nMaxLength)
		{
			return strIn != null && strIn.Length > 0 && (long)strIn.Length <= (long)((ulong)nMaxLength);
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x00202EC0 File Offset: 0x002010C0
		internal static string GetServerRelUrlFromFullUrl(string strUrl)
		{
			int num = strUrl.IndexOf("//");
			if (num < 0 || num == strUrl.Length - 2)
			{
				throw new ArgumentException();
			}
			int num2 = strUrl.IndexOf('/', num + 2);
			string text;
			if (num2 < 0)
			{
				text = "/";
			}
			else
			{
				text = strUrl.Substring(num2);
				if (text.Length > 1 && text[text.Length - 1] == '/')
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			return text;
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x00202F3C File Offset: 0x0020113C
		internal static string GetNormalizedDataSource(string server, string instance)
		{
			if (server != null && instance != null && instance.Length != 0)
			{
				int num = server.IndexOf('\\');
				if (0 <= num)
				{
					server = server.Substring(0, num);
				}
				num = instance.IndexOf('\\');
				if (0 > num)
				{
					server = server + '\\' + instance;
				}
				else if (num <= instance.Length)
				{
					server += instance.Substring(num);
				}
			}
			return server;
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x00202FA8 File Offset: 0x002011A8
		internal static bool StsCompareStrings(string str1, string str2)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			return 0 == compareInfo.Compare(str1, str2, CompareOptions.IgnoreCase);
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x00202FCC File Offset: 0x002011CC
		internal static int StsBinaryCompareIndexOf(string str1, string str2)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			return compareInfo.IndexOf(str1, str2, CompareOptions.Ordinal);
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x00202FF4 File Offset: 0x002011F4
		internal static bool StsContains(string str1, string str2)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			return compareInfo.IndexOf(str1, str2, CompareOptions.IgnoreCase) != -1;
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x0020301C File Offset: 0x0020121C
		internal static bool StsStartsWith(string strMain, string strBegining)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			return compareInfo.IsPrefix(strMain, strBegining, CompareOptions.IgnoreCase);
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x00203040 File Offset: 0x00201240
		internal static string ArrayToDelimitedString(string[] array, string delimiter)
		{
			if (array.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(500);
			stringBuilder.Append(array[0]);
			for (int i = 1; i < array.Length; i++)
			{
				stringBuilder.Append(delimiter);
				stringBuilder.Append(array[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004037 RID: 16439 RVA: 0x00203094 File Offset: 0x00201294
		internal static bool StsEndsWith(string strMain, string strEnd)
		{
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			return compareInfo.IsSuffix(strMain, strEnd, CompareOptions.IgnoreCase);
		}

		// Token: 0x06004038 RID: 16440 RVA: 0x002030B5 File Offset: 0x002012B5
		internal static string StsUrlValidation(string strUrl)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException();
			}
			if (strUrl[0] != '/' && !SPUtilityInternal.StsStartsWith(strUrl, "http:") && !SPUtilityInternal.StsStartsWith(strUrl, "https:"))
			{
				throw new ArgumentException();
			}
			return strUrl;
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x002030EC File Offset: 0x002012EC
		internal static string AppendQueryStringParameterToUrl(string strUrl, string key, int value)
		{
			return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, key, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x00203101 File Offset: 0x00201301
		internal static string AppendQueryStringParameterToUrl(string strUrl, string key, Guid value)
		{
			return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, key, value.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600403B RID: 16443 RVA: 0x00203120 File Offset: 0x00201320
		internal static string AppendQueryStringParameterToUrl(string strUrl, string key, string value)
		{
			if (strUrl.IndexOf('?') == -1)
			{
				strUrl += "?";
			}
			else
			{
				strUrl += "&";
			}
			strUrl = strUrl + SPHttpUtility.UrlKeyValueEncode(key) + "=" + SPHttpUtility.UrlKeyValueEncode(value);
			return strUrl;
		}

		// Token: 0x0600403C RID: 16444 RVA: 0x0020316E File Offset: 0x0020136E
		internal static Uri AppendQueryStringParameterToUrl(Uri url, string key, string value)
		{
			return new Uri(SPUtilityInternal.AppendQueryStringParameterToUrl(url.AbsoluteUri, key, value));
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x00203184 File Offset: 0x00201384
		internal static string AppendFragmentParameterToUrl(string strUrl, string key, string value, bool encodeKey = true)
		{
			if (string.IsNullOrEmpty(strUrl))
			{
				throw new ArgumentNullException("strUrl");
			}
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new ArgumentNullException("key");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentNullException("value");
			}
			if (strUrl.IndexOf('#') == -1)
			{
				strUrl += "#";
			}
			else
			{
				strUrl += "&";
			}
			string text = key;
			if (encodeKey)
			{
				text = SPHttpUtility.UrlKeyValueEncode(key);
			}
			strUrl = strUrl + text + "=" + SPHttpUtility.UrlKeyValueEncode(value);
			return strUrl;
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x00203212 File Offset: 0x00201412
		internal static bool GetLayoutsFlag(HttpContext context)
		{
			return context.Items["Layouts"] != null;
		}

		// Token: 0x0600403F RID: 16447 RVA: 0x0020322A File Offset: 0x0020142A
		internal static void SetLayoutsFlag(HttpContext context, bool value)
		{
			if (value)
			{
				context.Items["Layouts"] = true;
			}
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x00203248 File Offset: 0x00201448
		internal static string AppendQueryParametersToUrl(string strUrl, IEnumerable<string> parametersToInclude, NameValueCollection src)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in parametersToInclude)
			{
				if (text.EndsWith("?"))
				{
					string text2 = text.Substring(0, text.Length - 1);
					int num = 1;
					string text3;
					while (!string.IsNullOrEmpty(text3 = src[text2 + num.ToString(CultureInfo.InvariantCulture)]))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("&");
						}
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2 + num.ToString(CultureInfo.InvariantCulture), text3));
						num++;
					}
				}
				else
				{
					string text4 = src[text];
					if (!string.IsNullOrEmpty(text4))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("&");
						}
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text, text4));
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				int num2 = strUrl.IndexOf('?');
				if (num2 < 0)
				{
					strUrl = strUrl + "?" + stringBuilder.ToString();
				}
				else if (num2 == strUrl.Length - 1)
				{
					strUrl += stringBuilder.ToString();
				}
				else
				{
					strUrl = strUrl + "&" + stringBuilder.ToString();
				}
			}
			return strUrl;
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x002033B0 File Offset: 0x002015B0
		internal static void CreateDefaultSharePointGroups(SPWeb web)
		{
			SPUtilityInternal.CreateDefaultSharePointGroups(web, null, null, null);
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x002033BC File Offset: 0x002015BC
		private static string GetUniqueGroupName(string baseGroupName, SPWeb web)
		{
			int num = -1;
			SPGroup spgroup = null;
			string text;
			do
			{
				if (++num == 0)
				{
					text = baseGroupName;
				}
				else
				{
					text = baseGroupName + num.ToString(CultureInfo.CurrentCulture);
				}
				try
				{
					spgroup = web.SiteGroups.GetByNameNoThrow(text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6108751U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Cannot get existing permission group {0} for url {1}, exception: {2}", new object[] { text, web.Url, ex });
					throw;
				}
			}
			while (spgroup != null);
			return text;
		}

		// Token: 0x06004043 RID: 16451 RVA: 0x00203448 File Offset: 0x00201648
		internal static bool ShouldUseEditRole(SPWeb web)
		{
			return web.RoleDefinitions.GetByTypeNoThrow(SPRoleType.Editor) != null && web.UseEditRole;
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x00203460 File Offset: 0x00201660
		internal static void UpdateDefaultSharePointGroupsDescription(SPWeb web, bool bIncludeVisitorGroup = true, bool bIncludeMemberGroup = true, bool bIncludeOwnerGroup = true)
		{
			bIncludeMemberGroup = bIncludeMemberGroup && web.AssociatedMemberGroup != null;
			bIncludeVisitorGroup = bIncludeVisitorGroup && web.AssociatedVisitorGroup != null;
			bIncludeOwnerGroup = bIncludeOwnerGroup && web.AssociatedOwnerGroup != null;
			SPFieldMultiLineText spfieldMultiLineText = null;
			try
			{
				SPField spfield = web.SiteUserInfoList.Fields[SPBuiltInFieldId.Notes];
				spfieldMultiLineText = spfield as SPFieldMultiLineText;
			}
			catch (ArgumentException)
			{
			}
			if (spfieldMultiLineText != null)
			{
				int[] array = new int[]
				{
					bIncludeOwnerGroup ? web.AssociatedOwnerGroup.ID : (-1),
					bIncludeVisitorGroup ? web.AssociatedVisitorGroup.ID : (-1),
					bIncludeMemberGroup ? web.AssociatedMemberGroup.ID : (-1)
				};
				bool[] array2 = new bool[] { bIncludeOwnerGroup, bIncludeVisitorGroup, bIncludeMemberGroup };
				string[] array3;
				if (spfieldMultiLineText.RichText)
				{
					array3 = new string[]
					{
						SPResource.GetString(web.LanguageCulture, "DefaultOwnerGroupDescriptionRichText", new object[]
						{
							SPHttpUtility.HtmlEncode(web.Title),
							SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(web.ServerRelativeUrl, false))
						}),
						SPResource.GetString(web.LanguageCulture, "DefaultVisitorGroupDescriptionRichText", new object[]
						{
							SPHttpUtility.HtmlEncode(web.Title),
							SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(web.ServerRelativeUrl, false))
						}),
						SPResource.GetString(web.LanguageCulture, "DefaultMemberGroupDescriptionRichText", new object[]
						{
							SPHttpUtility.HtmlEncode(web.Title),
							SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(web.ServerRelativeUrl, false))
						})
					};
				}
				else
				{
					array3 = new string[]
					{
						SPResource.GetString(web.LanguageCulture, "DefaultOwnerGroupDescription", new object[] { web.Title }),
						SPResource.GetString(web.LanguageCulture, "DefaultVisitorGroupDescription", new object[] { web.Title }),
						SPResource.GetString(web.LanguageCulture, "DefaultMemberGroupDescription", new object[] { web.Title })
					};
				}
				for (int i = 0; i < array.Length; i++)
				{
					if (array2[i])
					{
						SPListItem itemByIdSelectedFields = web.SiteUserInfoList.GetItemByIdSelectedFields(array[i], new string[0]);
						itemByIdSelectedFields[spfieldMultiLineText.InternalName] = array3[i];
						itemByIdSelectedFields.Update();
					}
				}
			}
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x002036F8 File Offset: 0x002018F8
		internal static void GenerateDefaultSharePointGroupNames(SPWeb web, string strGroupNameSeed, out string visitorGroupName, out string memberGroupName, out string ownerGroupName)
		{
			if (string.IsNullOrEmpty(strGroupNameSeed))
			{
				strGroupNameSeed = web.Title;
			}
			visitorGroupName = SPResource.GetString(web.LanguageCulture, "DefaultVisitorGroupName", new object[] { strGroupNameSeed });
			memberGroupName = SPResource.GetString(web.LanguageCulture, "DefaultMemberGroupName", new object[] { strGroupNameSeed });
			ownerGroupName = SPResource.GetString(web.LanguageCulture, "DefaultOwnerGroupName", new object[] { strGroupNameSeed });
			visitorGroupName = SPUtilityInternal.NormalizeSharePointGroupName(visitorGroupName, strGroupNameSeed);
			memberGroupName = SPUtilityInternal.NormalizeSharePointGroupName(memberGroupName, strGroupNameSeed);
			ownerGroupName = SPUtilityInternal.NormalizeSharePointGroupName(ownerGroupName, strGroupNameSeed);
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x00203790 File Offset: 0x00201990
		internal static void CreateDefaultSharePointGroups(SPWeb web, string strUserLogin, string strUserLogin2)
		{
			SPUtilityInternal.CreateDefaultSharePointGroups(web, strUserLogin, strUserLogin2, null);
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x0020379B File Offset: 0x0020199B
		internal static void CreateDefaultSharePointGroups(SPWeb web, string strUserLogin, string strUserLogin2, string strGroupNameSeed)
		{
			SPUtilityInternal.CreateDefaultSharePointGroups(web, strUserLogin, strUserLogin2, strGroupNameSeed, true);
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x002037A8 File Offset: 0x002019A8
		internal static void CreateDefaultSharePointGroups(SPWeb web, string strUserLogin, string strUserLogin2, string strGroupNameSeed, bool currentUserIsBackupOwner)
		{
			ULS.SendTraceTag(6108752U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Creating Default Sharepoint Permission Groups ");
			if (!web.HasUniqueRoleAssignments)
			{
				throw new ArgumentException();
			}
			string text;
			string text2;
			string text3;
			SPUtilityInternal.GenerateDefaultSharePointGroupNames(web, strGroupNameSeed, out text, out text2, out text3);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			string text4 = web.AllProperties["vti_createdassociategroups"] as string;
			StringBuilder stringBuilder = new StringBuilder((text4 == null) ? "" : text4);
			SPUser spuser;
			if (string.IsNullOrEmpty(strUserLogin))
			{
				spuser = web.CurrentUser;
			}
			else
			{
				spuser = web.SiteUsers[strUserLogin];
			}
			bool flag4 = SPKillSwitch.IsActivated(new Guid("09CAF4DF-67CE-4714-BE6C-C4AAD5067672"), "01/04/2018", "CreateDefaultAssociatedGroupsWithoutBackupOwner") || !string.IsNullOrEmpty(strUserLogin) || currentUserIsBackupOwner;
			SPGroup spgroup;
			if (web.AssociatedOwnerGroup == null)
			{
				ULS.SendTraceTag(6108753U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Getting unique name for the owner group");
				string uniqueGroupName = SPUtilityInternal.GetUniqueGroupName(text3, web);
				ULS.SendTraceTag(6108754U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Adding owner group {0}", new object[] { uniqueGroupName });
				web.SiteGroups.Add(uniqueGroupName, spuser, flag4 ? spuser : null, null);
				spgroup = web.SiteGroups[uniqueGroupName];
				if (web.Site.CompatibilityLevel >= 15)
				{
					spgroup.OnlyAllowMembersViewMembership = false;
				}
				spgroup.Owner = spgroup;
				spgroup.RequestToJoinLeaveEmailSetting = spuser.Email;
				spgroup.Update();
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(spgroup.ID.ToString(CultureInfo.InvariantCulture));
				flag3 = true;
			}
			else
			{
				spgroup = web.AssociatedOwnerGroup;
				if (flag4)
				{
					spgroup.AddUser(spuser);
				}
			}
			SPGroup spgroup2;
			if (web.AssociatedVisitorGroup == null)
			{
				ULS.SendTraceTag(6108755U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Getting unique name for the visitor group");
				string uniqueGroupName2 = SPUtilityInternal.GetUniqueGroupName(text, web);
				ULS.SendTraceTag(6108756U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Adding visitor group {0}", new object[] { uniqueGroupName2 });
				web.SiteGroups.Add(uniqueGroupName2, spgroup, null, null);
				spgroup2 = web.SiteGroups[uniqueGroupName2];
				spgroup2.RequestToJoinLeaveEmailSetting = spuser.Email;
				if (web.Site.CompatibilityLevel >= 15)
				{
					spgroup2.OnlyAllowMembersViewMembership = false;
				}
				spgroup2.Update();
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(spgroup2.ID.ToString(CultureInfo.InvariantCulture));
				flag = true;
			}
			else
			{
				spgroup2 = web.AssociatedVisitorGroup;
			}
			SPGroup spgroup3;
			if (web.AssociatedMemberGroup == null)
			{
				ULS.SendTraceTag(6108757U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Getting unique name for the visitor group");
				string uniqueGroupName3 = SPUtilityInternal.GetUniqueGroupName(text2, web);
				ULS.SendTraceTag(6108758U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Adding member group {0}", new object[] { uniqueGroupName3 });
				web.SiteGroups.Add(uniqueGroupName3, spgroup, null, null);
				spgroup3 = web.SiteGroups[uniqueGroupName3];
				spgroup3.OnlyAllowMembersViewMembership = false;
				spgroup3.AllowMembersEditMembership = true;
				spgroup3.RequestToJoinLeaveEmailSetting = spuser.Email;
				spgroup3.Update();
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(spgroup3.ID.ToString(CultureInfo.InvariantCulture));
				flag2 = true;
			}
			else
			{
				spgroup3 = web.AssociatedMemberGroup;
			}
			if (!string.IsNullOrEmpty(strUserLogin2))
			{
				SPUser spuser2 = web.SiteUsers[strUserLogin2];
				spgroup.AddUser(spuser2);
			}
			SPRoleType sproleType = (SPUtilityInternal.ShouldUseEditRole(web) ? SPRoleType.Editor : SPRoleType.Contributor);
			try
			{
				if (flag3)
				{
					SPUtilityInternal.GrantPermissionToSharePointGroup(web, spgroup, SPRoleType.Administrator);
				}
				if (flag)
				{
					SPUtilityInternal.GrantPermissionToSharePointGroup(web, spgroup2, SPRoleType.Reader);
				}
				if (flag2)
				{
					SPUtilityInternal.GrantPermissionToSharePointGroup(web, spgroup3, sproleType);
				}
				if (flag3)
				{
					web.RoleAssignments.RemoveById(spuser.ID);
				}
			}
			catch (ArgumentException)
			{
			}
			ULS.SendTraceTag(6108759U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Updating associated group properties");
			web.AssociatedMemberGroup = spgroup3;
			web.AssociatedVisitorGroup = spgroup2;
			web.AssociatedOwnerGroup = spgroup;
			web.AllProperties["vti_createdassociategroups"] = stringBuilder.ToString();
			web.Update();
			SPUtilityInternal.UpdateDefaultSharePointGroupsDescription(web, flag, flag2, flag3);
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x00203BE0 File Offset: 0x00201DE0
		internal static void RenameDefaultSharePointGroups(SPWeb web, string strGroupNameSeed)
		{
			if (!web.HasUniqueRoleAssignments)
			{
				throw new ArgumentException();
			}
			string[] array = new string[3];
			SPGroup[] array2 = new SPGroup[] { web.AssociatedVisitorGroup, web.AssociatedMemberGroup, web.AssociatedOwnerGroup };
			SPUtilityInternal.GenerateDefaultSharePointGroupNames(web, strGroupNameSeed, out array[0], out array[1], out array[2]);
			for (int i = 0; i < 3; i++)
			{
				if (array2[i] != null && array2[i].Name != array[i])
				{
					array2[i].Name = array[i];
					array2[i].Update();
				}
			}
			SPUtilityInternal.UpdateDefaultSharePointGroupsDescription(web, true, true, true);
		}

		// Token: 0x0600404A RID: 16458 RVA: 0x00203C84 File Offset: 0x00201E84
		internal static string NormalizeSharePointGroupName(string name, string webTitle)
		{
			name = name.Trim();
			int num = name.Length - 255;
			if (num > 0)
			{
				name = name.Replace(webTitle, webTitle.Substring(0, webTitle.Length - num));
				if (name.Length > 255)
				{
					name = name.Substring(0, 255);
				}
			}
			char[] array = name.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if ("/\\[]:|<>+=;,?*'\"@".IndexOf(array[i]) >= 0)
				{
					array[i] = '_';
				}
			}
			return new string(array);
		}

		// Token: 0x0600404B RID: 16459 RVA: 0x00203D10 File Offset: 0x00201F10
		internal static void GrantPermissionToSharePointGroup(SPWeb web, SPGroup group, SPRoleType roleType)
		{
			SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			sproleDefinitionBindingCollection.Add(web.RoleDefinitions.GetByType(roleType));
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(group);
			sproleAssignment.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
			web.RoleAssignments.Add(sproleAssignment);
		}

		// Token: 0x0600404C RID: 16460 RVA: 0x00203D4F File Offset: 0x00201F4F
		internal static string GetLocalMachineRegistryValue(string path, string keyName)
		{
			return SPUtilityInternal.GetLocalMachineRegistryValue<string>(path, keyName, null);
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x00203D5C File Offset: 0x00201F5C
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		internal static T GetLocalMachineRegistryValue<T>(string path, string keyName, T defaultValue)
		{
			T t;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(path))
					{
						if (registryKey == null)
						{
							t = defaultValue;
						}
						else
						{
							object value = registryKey.GetValue(keyName);
							if (value is T)
							{
								t = (T)((object)value);
							}
							else
							{
								t = defaultValue;
							}
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			return t;
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x00203DE0 File Offset: 0x00201FE0
		internal static void SetLocalMachineRegistryValue(string path, string keyName, object value)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					RegistryKey registryKey = null;
					try
					{
						registryKey = Registry.LocalMachine.OpenSubKey(path, true);
						if (registryKey == null)
						{
							registryKey = Registry.LocalMachine.CreateSubKey(path);
						}
						registryKey.SetValue(keyName, value);
					}
					catch (SecurityException ex)
					{
						ULSEvent.eventWSSCannotWriteRegistry.Send(string.Empty, keyName, path, ex.Message);
						throw;
					}
					catch (UnauthorizedAccessException ex2)
					{
						ULSEvent.eventWSSCannotWriteRegistry.Send(string.Empty, keyName, path, ex2.Message);
						throw;
					}
					finally
					{
						if (registryKey != null)
						{
							registryKey.Close();
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x00203EAC File Offset: 0x002020AC
		internal static int RunCommand(string strCommand, string strArguments, TimeSpan tsMaxWait)
		{
			return SPAdministrationServiceUtilities.RunCommand(strCommand, strArguments, tsMaxWait);
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x00203EB6 File Offset: 0x002020B6
		internal static int CombineHashCodes(int h1, int h2)
		{
			return ((h1 << 5) + h1) ^ h2;
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x00203EC0 File Offset: 0x002020C0
		internal static T GetReceiverInstance<T>(string assemblyName, string typeName) where T : class
		{
			Assembly assembly = null;
			try
			{
				ULS.SendTraceTag(1970043498U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Loading receriver assembly {0}...", new object[] { assemblyName });
				assembly = Assembly.Load(assemblyName);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(SPResource.GetString("FeatureLoadAssemblyFailed", new object[] { assemblyName }) + ": " + ex.ToString());
			}
			T t = default(T);
			try
			{
				ULS.SendTraceTag(1970043499U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Getting receiver type {0}...", new object[] { typeName });
				Type type = assembly.GetType(typeName);
				ULS.SendTraceTag(1970043500U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating receiver type instance...");
				t = (T)((object)Activator.CreateInstance(type));
			}
			catch (Exception ex2)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureCreateReceiverFailed", new object[] { assemblyName, typeName }) + ": " + ex2.ToString());
			}
			if (t == null)
			{
				throw new InvalidOperationException(SPResource.GetString("FeatureCreateReceiverFailed", new object[] { assemblyName, typeName }));
			}
			ULS.SendTraceTag(1970043502U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Receiver type instance created successfully.");
			return t;
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x00204020 File Offset: 0x00202220
		internal static ISet<string> GetIndexedPropertyKeys(Hashtable htProperties)
		{
			ISet<string> set = new HashSet<string>();
			string text = (string)htProperties["vti_indexedpropertykeys"];
			if (text != null)
			{
				string[] array = text.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text2 in array)
				{
					try
					{
						set.Add(Encoding.Unicode.GetString(Convert.FromBase64String(text2)));
					}
					catch (FormatException)
					{
					}
				}
			}
			return set;
		}

		// Token: 0x06004053 RID: 16467 RVA: 0x002040A8 File Offset: 0x002022A8
		internal static void SetIndexedPropertyKeys(Hashtable htProperties, ISet<string> keys)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in keys)
			{
				if (htProperties.ContainsKey(text))
				{
					stringBuilder.Append(Convert.ToBase64String(Encoding.Unicode.GetBytes(text)));
					stringBuilder.Append('|');
				}
			}
			htProperties["vti_indexedpropertykeys"] = stringBuilder.ToString();
		}

		// Token: 0x06004054 RID: 16468 RVA: 0x0020412C File Offset: 0x0020232C
		internal static string GetDataContractObjectAsXmlString(object dataContractObject)
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(dataContractObject.GetType());
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					dataContractSerializer.WriteObject(memoryStream, dataContractObject);
					memoryStream.Flush();
					memoryStream.Position = 0L;
					text = streamReader.ReadToEnd();
				}
			}
			return text;
		}

		// Token: 0x06004055 RID: 16469 RVA: 0x002041A4 File Offset: 0x002023A4
		internal static ObjectType GetDataContractObjectFromXmlString<ObjectType>(string xmlString)
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(ObjectType));
			ObjectType objectType;
			using (StringReader stringReader = new StringReader(xmlString))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					objectType = (ObjectType)((object)dataContractSerializer.ReadObject(xmlReader));
				}
			}
			return objectType;
		}

		// Token: 0x06004056 RID: 16470 RVA: 0x00204214 File Offset: 0x00202414
		internal static string GetSharingUrl(SPWeb web, SPList list, SPListItem listItem)
		{
			string text;
			try
			{
				if (web == null)
				{
					ULS.SendTraceTag(2450270U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Web cannot be null.");
					text = string.Empty;
				}
				else if (list == null)
				{
					ULS.SendTraceTag(2450271U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "List cannot be null.");
					text = string.Empty;
				}
				else if (listItem == null)
				{
					ULS.SendTraceTag(2982171U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "List item cannot be null.");
					text = string.Empty;
				}
				else
				{
					int contextCompatibilityLevel = SPRequestModule.ContextCompatibilityLevel;
					if (contextCompatibilityLevel < 15)
					{
						ULS.SendTraceTag(2475096U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "No file sharing url for compatibility level {0}.", new object[] { contextCompatibilityLevel });
						text = string.Empty;
					}
					else if (!listItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && (!list.RequestAccessEnabled || !web.RequestAccessEnabled || !web.Site.WebApplication.RequestAccessEnabled))
					{
						ULS.SendTraceTag(2982172U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "The document cannot be shared, so no sharing url is returned.");
						text = string.Empty;
					}
					else
					{
						int id = listItem.ID;
						string text2;
						if (!SPKillSwitch.IsActivated(SPWOPIHost.PerfImprovementKillSwitch, "03/25/2016", "WAC perf improvement"))
						{
							text2 = list.RootFolderUrl;
						}
						else
						{
							text2 = list.DefaultViewUrl;
						}
						string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, text2);
						if (!string.IsNullOrEmpty(fullUrl))
						{
							string text3 = string.Empty;
							if (fullUrl.IndexOf("?", StringComparison.OrdinalIgnoreCase) == -1)
							{
								text3 = "{0}?sharingDialogForListItemId={1}";
							}
							else
							{
								text3 = "{0}&sharingDialogForListItemId={1}";
							}
							text3 += "&{2}=1";
							text = string.Format(CultureInfo.InvariantCulture, text3, new object[] { fullUrl, id, "mbypass" });
						}
						else
						{
							text = string.Empty;
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(2982173U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exception is thrown when generating sharing url. [Exception: {0}]", new object[] { ex });
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x040028D4 RID: 10452
		internal const int MajorBuildVersion = 16;

		// Token: 0x040028D5 RID: 10453
		internal const string WSSv2RTM = "6.0.2.5530";

		// Token: 0x040028D6 RID: 10454
		internal const string VNAME_Version = "Version";

		// Token: 0x040028D7 RID: 10455
		internal const string HTTP_VTI_SCRIPT_NAME = "HTTP_VTI_SCRIPT_NAME";

		// Token: 0x040028D8 RID: 10456
		internal const string VTI_SCRIPT_NAME = "VTI_SCRIPT_NAME";

		// Token: 0x040028D9 RID: 10457
		internal const string VTI_REQUEST_METHOD = "VTI_REQUEST_METHOD";

		// Token: 0x040028DA RID: 10458
		internal const string VTI_TRANSLATE = "VTI_TRANSLATE";

		// Token: 0x040028DB RID: 10459
		internal const string VTI_IS_INCLUDED_PATH = "VTI_IS_INCLUDED_PATH";

		// Token: 0x040028DC RID: 10460
		internal const string VTI_USE_OWSSVR = "VTI_USE_OWSSVR";

		// Token: 0x040028DD RID: 10461
		internal const string VTI_ANONSVC_PATH = "VTI_ANONSVC_PATH";

		// Token: 0x040028DE RID: 10462
		internal const string VTI_IS_CRAWLER = "VTI_IS_CRAWLER";

		// Token: 0x040028DF RID: 10463
		internal const string VTI_IS_ACCESSIBILITY_MODE = "VTI_IS_ACCESSIBILITY_MODE";

		// Token: 0x040028E0 RID: 10464
		internal const string USE_ISAPI_MODULE = "USE_ISAPI_MODULE";

		// Token: 0x040028E1 RID: 10465
		internal const string HttpHandlerSPSiteKey = "HttpHandlerSPSite";

		// Token: 0x040028E2 RID: 10466
		internal const string HttpHandlerSPSiteSubscriptionIdKey = "HttpHandlerSPSiteSubscriptionId";

		// Token: 0x040028E3 RID: 10467
		internal const string HttpHandlerSPRequestContextKey = "HttpHandlerSPRequestContext";

		// Token: 0x040028E4 RID: 10468
		internal const string HttpHandlerSPWebKey = "HttpHandlerSPWeb";

		// Token: 0x040028E5 RID: 10469
		internal const string HttpHandlerSPListKey = "HttpHandlerSPList";

		// Token: 0x040028E6 RID: 10470
		internal const string HttpHandlerSPListItemKey = "HttpHandlerSPListItem";

		// Token: 0x040028E7 RID: 10471
		internal const string HttpHandlerSPFieldControlKey = "HttpHandlerSPFieldControl";

		// Token: 0x040028E8 RID: 10472
		internal const string HttpHandlerException = "HttpHandlerException";

		// Token: 0x040028E9 RID: 10473
		internal const string ContextSPRequestAnySPWebKey = "ContextSPRequestAnyWeb";

		// Token: 0x040028EA RID: 10474
		internal const string ServerRedirectShouldFallBack = "ServerRedirectShouldFallBack";

		// Token: 0x040028EB RID: 10475
		internal const string ShouldDeferLoadModuleLinkControl = "ShouldDeferLoadModuleLinkControl";

		// Token: 0x040028EC RID: 10476
		internal const string IsGhostedPage = "IsGhostedPage";

		// Token: 0x040028ED RID: 10477
		internal const string StreamFieldName = "_vti_copyfieldstreamname";

		// Token: 0x040028EE RID: 10478
		internal const string ResponseEndedKey = "ResponseEnded";

		// Token: 0x040028EF RID: 10479
		private const string strLayoutsKey = "Layouts";

		// Token: 0x040028F0 RID: 10480
		internal const string FormDigestName = "__REQUESTDIGEST";

		// Token: 0x040028F1 RID: 10481
		internal const string FormDigestHeader = "X-RequestDigest";

		// Token: 0x040028F2 RID: 10482
		internal const string CanaryValidationFailure = "CanaryValidationFailure";

		// Token: 0x040028F3 RID: 10483
		internal const string CanaryValidationDescription = "FORBIDDEN";

		// Token: 0x040028F4 RID: 10484
		internal const int CanaryResponseCode = 403;

		// Token: 0x040028F5 RID: 10485
		internal const string MKEY_VirusStatus = "vti_virusstatus";

		// Token: 0x040028F6 RID: 10486
		internal const string MKEY_VirusInfo = "vti_virusinfo";

		// Token: 0x040028F7 RID: 10487
		internal const string MKEY_VirusInfoEx = "vti_virusinfoex";

		// Token: 0x040028F8 RID: 10488
		internal const string MKEY_VirusVendorId = "vti_virusvendorid";

		// Token: 0x040028F9 RID: 10489
		internal const string MKEY_PrincipalCount = "vti_principalcount";

		// Token: 0x040028FA RID: 10490
		internal const string MKEY_Title = "vti_title";

		// Token: 0x040028FB RID: 10491
		internal const string MKEY_FileSize = "vti_filesize";

		// Token: 0x040028FC RID: 10492
		internal const string MKEY_TotalSize = "vti_totalsize";

		// Token: 0x040028FD RID: 10493
		internal const string MKEY_Author = "vti_author";

		// Token: 0x040028FE RID: 10494
		internal const string MKEY_TimeCreated = "vti_timecreated";

		// Token: 0x040028FF RID: 10495
		internal const string MKEY_TimeLastWritten = "vti_timelastwritten";

		// Token: 0x04002900 RID: 10496
		internal const string MKEY_ModifiedBy = "vti_modifiedby";

		// Token: 0x04002901 RID: 10497
		internal const string MKEY_TimeLastModified = "vti_timelastmodified";

		// Token: 0x04002902 RID: 10498
		internal const string MKEY_TimeLastModified_NoOverWrite = "vti_timelastmodified_nooverwrite";

		// Token: 0x04002903 RID: 10499
		internal const string MKEY_NextToLastTimeModified = "vti_nexttolasttimemodified";

		// Token: 0x04002904 RID: 10500
		internal const string MKEY_CheckinComment = "vti_sourcecontrolcheckincomment";

		// Token: 0x04002905 RID: 10501
		internal const string MKEY_CheckedOutBy = "vti_sourcecontrolcheckedoutby";

		// Token: 0x04002906 RID: 10502
		internal const string MKEY_FileNotFoundPage = "vti_filenotfoundpage";

		// Token: 0x04002907 RID: 10503
		internal const string MKEY_TimeCheckedOut = "vti_sourcecontroltimecheckedout";

		// Token: 0x04002908 RID: 10504
		internal const string MKEY_LockExpiresValue = "vti_sourcecontrollockexpiresvalue";

		// Token: 0x04002909 RID: 10505
		internal const string MKEY_LockType = "vti_sourcecontrollocktype";

		// Token: 0x0400290A RID: 10506
		internal const string MKEY_LockId = "vti_sourcecontrollockid";

		// Token: 0x0400290B RID: 10507
		internal const string MKEY_ETag = "vti_etag";

		// Token: 0x0400290C RID: 10508
		internal const string MKEY_Generator = "vti_generator";

		// Token: 0x0400290D RID: 10509
		internal const string MKEY_Language = "vti_language";

		// Token: 0x0400290E RID: 10510
		internal const string MKEY_CharSetName = "vti_charset";

		// Token: 0x0400290F RID: 10511
		internal const string MKEY_ProgID = "vti_progid";

		// Token: 0x04002910 RID: 10512
		internal const string MKEY_MoveOp = "vti_moveop";

		// Token: 0x04002911 RID: 10513
		internal const string MKEY_SourceControlVersion = "vti_sourcecontrolversion";

		// Token: 0x04002912 RID: 10514
		internal const string MKEY_DocStoreVersion = "vti_docstoreversion";

		// Token: 0x04002913 RID: 10515
		internal const string MKEY_MetaInfoVersion = "vti_metainfoversion";

		// Token: 0x04002914 RID: 10516
		internal const string MKEY_ContentTag = "vti_contenttag";

		// Token: 0x04002915 RID: 10517
		internal const string MKEY_ContentVersionIsDirty = "vti_contentversionisdirty";

		// Token: 0x04002916 RID: 10518
		internal const string MKEY_NextBSN = "vti_nextbsn";

		// Token: 0x04002917 RID: 10519
		internal const string MKEY_NextBSNAllocated = "vti_nextbsnallocated";

		// Token: 0x04002918 RID: 10520
		internal const string MKEY_MetadataNextBSN = "vti_metadatanextbsn";

		// Token: 0x04002919 RID: 10521
		internal const string MKEY_PreviewNextBSN = "vti_previewnextbsn";

		// Token: 0x0400291A RID: 10522
		internal const string MKEY_PreviewNextBSNAlloc = "vti_previewnextbsnalloc";

		// Token: 0x0400291B RID: 10523
		internal const string MKEY_DocVizNextBSN = "vti_docviznextbsn";

		// Token: 0x0400291C RID: 10524
		internal const string MKEY_DurableStreamMetadataNextBSN = "vti_durablestreammetadatanextbsn";

		// Token: 0x0400291D RID: 10525
		internal const string MKEY_CoauthMetadataNextBSN = "vti_coauthmetadatanextbsn";

		// Token: 0x0400291E RID: 10526
		internal const string MKEY_BSN = "vti_bsn";

		// Token: 0x0400291F RID: 10527
		internal const string MKEY_StreamSchema = "vti_streamschema";

		// Token: 0x04002920 RID: 10528
		internal const string MKEY_StreamHash = "vti_streamhash";

		// Token: 0x04002921 RID: 10529
		internal const string MKEY_InternalVersion = "vti_internalversion";

		// Token: 0x04002922 RID: 10530
		internal const string MKEY_ContentVersion = "vti_contentversion";

		// Token: 0x04002923 RID: 10531
		internal const string MKEY_WelcomePage = "vti_welcomepage";

		// Token: 0x04002924 RID: 10532
		internal const string MKEY_WelcomePagePath = "vti_welcomepagepath";

		// Token: 0x04002925 RID: 10533
		internal const string MKEY_WelcomePageQuery = "vti_welcomepagequery";

		// Token: 0x04002926 RID: 10534
		internal const string MKEY_ContentTypeOrder = "vti_contenttypeorder";

		// Token: 0x04002927 RID: 10535
		internal const string MKEY_ListVersioned = "vti_listenableversioning";

		// Token: 0x04002928 RID: 10536
		internal const string MKEY_ListRequireCheckout = "vti_listrequirecheckout";

		// Token: 0x04002929 RID: 10537
		internal const string MKEY_ListMinorVersioned = "vti_listenableminorversions";

		// Token: 0x0400292A RID: 10538
		internal const string MKEY_ListModerated = "vti_listenablemoderation";

		// Token: 0x0400292B RID: 10539
		internal const string MKEY_CopyDestinations = "vti_copydestinations";

		// Token: 0x0400292C RID: 10540
		internal const string MKEY_HasCopyDests = "vti_HasCopyDests";

		// Token: 0x0400292D RID: 10541
		internal const string MKEY_CopyMaskedOutFieldNames = "vti_copymaskedoutfieldnames";

		// Token: 0x0400292E RID: 10542
		internal const string MKEY_SuggestedCopyLocations = "vti_suggestedcopylocations";

		// Token: 0x0400292F RID: 10543
		internal const string MKEY_LinkInfo = "vti_linkinfo";

		// Token: 0x04002930 RID: 10544
		internal const string MKEY_BackLinkInfo = "vti_backlinkinfo";

		// Token: 0x04002931 RID: 10545
		internal const string MKEY_CreatedFromEmail = "vti_createdfromemail";

		// Token: 0x04002932 RID: 10546
		internal const string MKEY_EmailUseSecurity = "vti_emailusesecurity";

		// Token: 0x04002933 RID: 10547
		internal const string MKEY_EmailSaveAttachments = "vti_emailsaveattachments";

		// Token: 0x04002934 RID: 10548
		internal const string MKEY_EmailSaveMeetings = "vti_emailsavemeetings";

		// Token: 0x04002935 RID: 10549
		internal const string MKEY_EmailAttachmentFolders = "vti_emailattachmentfolders";

		// Token: 0x04002936 RID: 10550
		internal const string MKEY_EmailOverwrite = "vti_emailoverwrite";

		// Token: 0x04002937 RID: 10551
		internal const string MKEY_EmailSaveOriginal = "vti_emailsaveoriginal";

		// Token: 0x04002938 RID: 10552
		internal const string MKEY_EmailAutoApprove = "vti_emailautoapprove";

		// Token: 0x04002939 RID: 10553
		internal const string MKEY_UniqueId = "vti_replid";

		// Token: 0x0400293A RID: 10554
		internal const string MKEY_ParentId = "vti_parentid";

		// Token: 0x0400293B RID: 10555
		internal const string MKEY_ListId = "vti_listid";

		// Token: 0x0400293C RID: 10556
		internal const string MKEY_CurrentVersion = "vti_currentversion";

		// Token: 0x0400293D RID: 10557
		internal const string MKEY_Level = "vti_level";

		// Token: 0x0400293E RID: 10558
		internal const string MKEY_FolderItemCount = "vti_folderitemcount";

		// Token: 0x0400293F RID: 10559
		internal const string MKEY_SetupPath = "vti_setuppath";

		// Token: 0x04002940 RID: 10560
		internal const string MKEY_HasDefaultContent = "vti_hasdefaultcontent";

		// Token: 0x04002941 RID: 10561
		internal const string MKEY_AssociateGroups = "vti_associategroups";

		// Token: 0x04002942 RID: 10562
		internal const string MKEY_CreatedAssociateGroups = "vti_createdassociategroups";

		// Token: 0x04002943 RID: 10563
		internal const string MKEY_AssociateVisitorGroup = "vti_associatevisitorgroup";

		// Token: 0x04002944 RID: 10564
		internal const string MKEY_AssociateMemberGroup = "vti_associatemembergroup";

		// Token: 0x04002945 RID: 10565
		internal const string MKEY_AssociateOwnerGroup = "vti_associateownergroup";

		// Token: 0x04002946 RID: 10566
		internal const char AssociateGroupSeparator = ';';

		// Token: 0x04002947 RID: 10567
		internal const string MKEY_WorkflowUserGroup = "vti_workflowusergroup";

		// Token: 0x04002948 RID: 10568
		internal const string UserInfoListName = "UserInfo";

		// Token: 0x04002949 RID: 10569
		internal const string SolutionsListName = "Solutions";

		// Token: 0x0400294A RID: 10570
		internal const string MKEY_CheckoutToLocal = "vti_sourcecontrolcheckouttolocal";

		// Token: 0x0400294B RID: 10571
		internal const string MKEY_DTParentVersion = "vti_dtparentversion";

		// Token: 0x0400294C RID: 10572
		internal const string MKEY_DTTransformerId = "vti_dttransformerid";

		// Token: 0x0400294D RID: 10573
		internal const string MKEY_DTParentLeafName = "vti_dtparentleafname";

		// Token: 0x0400294E RID: 10574
		internal const string MKEY_FileDialogPostProcessorId = "vti_filedialogpostprocessorid";

		// Token: 0x0400294F RID: 10575
		internal const string MKEY_CustomUploadPage = "vti_customuploadpage";

		// Token: 0x04002950 RID: 10576
		internal const string MKEY_ContentChangeUnit = "vti_contentchangeunit";

		// Token: 0x04002951 RID: 10577
		internal const string MKEY_SyncUpdateHiddenVersion = "vti_syncupdatehiddenversion";

		// Token: 0x04002952 RID: 10578
		internal const string MKEY_ClientId = "vti_clientid";

		// Token: 0x04002953 RID: 10579
		internal const string MKEY_OneNoteClientFileId = "vti_onenoteclientfileid";

		// Token: 0x04002954 RID: 10580
		internal const string MKEY_BitsStubFile = "vti_bitsstubfile";

		// Token: 0x04002955 RID: 10581
		internal const string MKEY_LastBitsSessionId = "vti_lastbitssessionid";

		// Token: 0x04002956 RID: 10582
		internal const string MKEY_LastBITSCommit = "vti_lastbitscommit";

		// Token: 0x04002957 RID: 10583
		internal const string MKEY_WriteValidationToken = "vti_writevalidationtoken";

		// Token: 0x04002958 RID: 10584
		internal const string MKEY_PrivateListExempt = "vti_privatelistexempt";

		// Token: 0x04002959 RID: 10585
		internal const string MKEY_ForceCreateDocumentVersion = "vti_forcecreatedocumentversion";

		// Token: 0x0400295A RID: 10586
		internal const string MKEY_DoNotTrimVersions = "vti_donottrimversions";

		// Token: 0x0400295B RID: 10587
		internal const string MKEY_IgnoreComplianceFlagsForFile = "vti_ignorecomplianceflagforfile";

		// Token: 0x0400295C RID: 10588
		internal const string MKEY_BackgroundSave = "vti_backgroundsave";

		// Token: 0x0400295D RID: 10589
		internal const string MKEY_IndexedPropertyKeys = "vti_indexedpropertykeys";

		// Token: 0x0400295E RID: 10590
		internal const string MKEY_SearchVersion = "vti_searchversion";

		// Token: 0x0400295F RID: 10591
		internal const string MKEY_SiteMasterId = "vti_sitemasterid";

		// Token: 0x04002960 RID: 10592
		internal const string MKEY_UserIrmEnabledOnFile = "vti_irm_IrmEnabled";

		// Token: 0x04002961 RID: 10593
		internal const string MKEY_IrmOfflineOnFile = "vti_irm_IrmOffline";

		// Token: 0x04002962 RID: 10594
		internal const string MKEY_IrmOfflineDaysOnFile = "vti_irm_IrmOfflineDays";

		// Token: 0x04002963 RID: 10595
		internal const string MKEY_DlpIrmEnabledOnFile = "vti_irm_dlp_IrmEnabled";

		// Token: 0x04002964 RID: 10596
		internal const string MKEY_DlpIrmTemplateIdOnFile = "vti_irm_dlp_IrmTemplateId";

		// Token: 0x04002965 RID: 10597
		internal const string MKEY_DlpIrmOfflineOnFile = "vti_irm_dlp_IrmOffline";

		// Token: 0x04002966 RID: 10598
		internal const string MKEY_DlpIrmOfflineDaysOnFile = "vti_irm_dlp_IrmOfflineDays";

		// Token: 0x04002967 RID: 10599
		internal const string MKEY_DlpIrmLicenseCacheExpireOnFile = "vti_irm_dlp_IrmLicenseCacheExpire";

		// Token: 0x04002968 RID: 10600
		internal const string MKEY_DlpIrmLicenseCacheExpireDaysOnFile = "vti_irm_dlp_IrmLicenseCacheExpireDays";

		// Token: 0x04002969 RID: 10601
		internal const string MKEY_DlpIrmDisableDocumentBrowserViewOnFile = "vti_irm_dlp_IrmDisableDocumentBrowserView";

		// Token: 0x0400296A RID: 10602
		internal const string MKEY_DlpIrmEnableDocumentBrowserPublishingViewOnFile = "vti_irm_dlp_IrmEnableDocumentBrowserPublishingView";

		// Token: 0x0400296B RID: 10603
		internal const string MKEY_DlpIrmDescriptionOnFile = "vti_irm_dlp_IrmDescription";

		// Token: 0x0400296C RID: 10604
		internal const string MKEY_DlpIrmPrintOnFile = "vti_irm_dlp_IrmPrint";

		// Token: 0x0400296D RID: 10605
		internal const string MKEY_DlpIrmVBAOnFile = "vti_irm_dlp_IrmVBA";

		// Token: 0x0400296E RID: 10606
		internal const string MKEY_DlpIrmWriteCopyOnFile = "vti_irm_dlp_IrmWriteCopy";

		// Token: 0x0400296F RID: 10607
		internal const string MKEY_DlpIrmGroupProtectionOnFile = "vti_irm_dlp_IrmGroupProtection";

		// Token: 0x04002970 RID: 10608
		internal const string MKEY_DlpIrmGroupNameOnFile = "vti_irm_dlp_IrmGroupName";

		// Token: 0x04002971 RID: 10609
		internal const string MKEY_DlpIrmTitleOnFile = "vti_irm_dlp_IrmTitle";

		// Token: 0x04002972 RID: 10610
		internal const string MKEY_IrmCopyFromLicense = "vti_irm_IrmCopyFromLicense";

		// Token: 0x04002973 RID: 10611
		internal const string MKEY_StorageMetricsTotalSize = "vti_storagemetricstotalsize";

		// Token: 0x04002974 RID: 10612
		internal const string MKEY_StorageMetricsLastModified = "vti_storagemetricslastmodified";

		// Token: 0x04002975 RID: 10613
		internal const string MKEY_StorageMetricsTotalFileStreamSize = "vti_storagemetricstotalfilestreamsize";

		// Token: 0x04002976 RID: 10614
		internal const string MKEY_StorageMetricsTotalFileCount = "vti_storagemetricstotalfilecount";

		// Token: 0x04002977 RID: 10615
		internal const string MKEY_ShortcutTarget = "vti_shortcuturl";

		// Token: 0x04002978 RID: 10616
		internal const string MKEY_ShortcutSiteId = "vti_shortcutsiteid";

		// Token: 0x04002979 RID: 10617
		internal const string MKEY_ShortcutWebId = "vti_shortcutwebid";

		// Token: 0x0400297A RID: 10618
		internal const string MKEY_ShortcutUniqueId = "vti_shortcutuniqueid";

		// Token: 0x0400297B RID: 10619
		internal const string MKEY_AsyncCachedCustomProps = "vti_asynccachedcustomprops";

		// Token: 0x0400297C RID: 10620
		internal const string MKEY_MediaServicePersistedMetadata = "vti_mediaservicepersistedmetadata";

		// Token: 0x0400297D RID: 10621
		internal const string PropertyKey_SiteDisableCompanyWideSharingLinks = "SiteDisableCompanyWideSharingLinks";

		// Token: 0x0400297E RID: 10622
		internal const string RequestAccessDeniedHeader = "Access-Denied";

		// Token: 0x0400297F RID: 10623
		internal const string RequestThrottledRetryAfterHeader = "Retry-After";

		// Token: 0x04002980 RID: 10624
		internal const int RequestThrottledRetryAfterIntervalDefault = 120;

		// Token: 0x04002981 RID: 10625
		internal const string RequestAccessDeniedResponse = "REQUEST_ACCESS_DENIED_RESPONSE";

		// Token: 0x04002982 RID: 10626
		internal const string HttpResponseContentTypeTextPlain = "text/plain";

		// Token: 0x04002983 RID: 10627
		internal const string HttpResponseContentTypeTextHtml = "text/html";

		// Token: 0x04002984 RID: 10628
		internal const string HttpResponseContentTypeApplicationJson = "application/json";

		// Token: 0x04002985 RID: 10629
		internal const string HttpStrictTransportSecurityHeader = "Strict-Transport-Security";

		// Token: 0x04002986 RID: 10630
		internal static readonly Version WSSv2RTMVersion = new Version("6.0.2.5530");

		// Token: 0x04002987 RID: 10631
		internal static readonly string VKEY_FPSE = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

		// Token: 0x04002988 RID: 10632
		internal static readonly string VKEY_FPSE12 = SPUtilityInternal.VKEY_FPSE + "\\12.0";

		// Token: 0x04002989 RID: 10633
		internal static readonly string VKEY_FPSE6 = SPUtilityInternal.VKEY_FPSE + "\\6.0";

		// Token: 0x0400298A RID: 10634
		internal static readonly string VKEY_FPSEHeapSettings = SPUtilityInternal.VKEY_FPSE + "\\HeapSettings";

		// Token: 0x0400298B RID: 10635
		internal static readonly string VKEY_FPSEVer = SPAdministrationServiceUtilities.VKEY_FPSEVer;

		// Token: 0x0400298C RID: 10636
		internal static readonly string VKEY_Secure = "\\Secure";

		// Token: 0x0400298D RID: 10637
		internal static readonly string VKEY_FPSESecureGlobal = SPUtilityInternal.VKEY_FPSE + SPUtilityInternal.VKEY_Secure;

		// Token: 0x0400298E RID: 10638
		internal static readonly string VKEY_FPSEVerSecureGlobal = SPUtilityInternal.VKEY_FPSEVer + SPUtilityInternal.VKEY_Secure;

		// Token: 0x0400298F RID: 10639
		internal static readonly string VKEY_FPSEV3ConfigDb = SPUtilityInternal.VKEY_FPSE12 + SPUtilityInternal.VKEY_Secure + "\\ConfigDB";

		// Token: 0x04002990 RID: 10640
		internal static readonly string VKEY_FPSEV2ConfigDb = SPUtilityInternal.VKEY_FPSE6 + SPUtilityInternal.VKEY_Secure + "\\ConfigDB";

		// Token: 0x04002991 RID: 10641
		internal static readonly string VKEY_FPSEConfigDb = SPUtilityInternal.VKEY_FPSEVerSecureGlobal + "\\ConfigDB";

		// Token: 0x04002992 RID: 10642
		internal static readonly string VKEY_FPSEConfigDbNonSecure = SPUtilityInternal.VKEY_FPSEVer + "\\Config";

		// Token: 0x04002993 RID: 10643
		internal static readonly string VKEY_FPSECredentials = SPUtilityInternal.VKEY_FPSEVerSecureGlobal + "\\Credentials";

		// Token: 0x04002994 RID: 10644
		internal static readonly string VKEY_FPSEFarmCredentials = SPUtilityInternal.VKEY_FPSEVerSecureGlobal + "\\FarmCredentials";

		// Token: 0x04002995 RID: 10645
		internal static readonly string VKEY_FPSEFarmAdmin = SPUtilityInternal.VKEY_FPSEVerSecureGlobal + "\\FarmAdmin";

		// Token: 0x04002996 RID: 10646
		internal static readonly string VKEY_FPSEV3FarmAdmin = SPUtilityInternal.VKEY_FPSE12 + SPUtilityInternal.VKEY_Secure + "\\FarmAdmin";

		// Token: 0x04002997 RID: 10647
		internal static readonly Guid Name_FieldID = new Guid("8553196d-ec8d-4564-9861-3dbe931050c8");

		// Token: 0x04002998 RID: 10648
		internal static readonly Guid Title_FieldID = new Guid("fa564e0f-0c70-4ab9-b863-0177e6ddd247");

		// Token: 0x04002999 RID: 10649
		internal static readonly Guid IsMyDocuments_FieldID = new Guid("8100a343-029a-470a-ae87-27e8d038d781");

		// Token: 0x0400299A RID: 10650
		internal static readonly Guid SharedWithInternal_FieldID = new Guid("6898f701-4b04-49fc-b1f9-77392f75ddbc");

		// Token: 0x0400299B RID: 10651
		internal static readonly Guid ContentType_FieldID = new Guid("c042a256-787d-4a6f-8a8a-cf6ab767f12d");

		// Token: 0x0400299C RID: 10652
		private static bool[] s_LegalUrlChars = new bool[]
		{
			false, false, false, false, false, false, false, false, false, false,
			false, false, false, false, false, false, false, false, false, false,
			false, false, false, false, false, false, false, false, false, false,
			false, false, true, true, false, false, true, false, true, true,
			true, true, false, true, true, true, true, true, true, true,
			true, true, true, true, true, true, true, true, false, true,
			false, true, false, false, true, true, true, true, true, true,
			true, true, true, true, true, true, true, true, true, true,
			true, true, true, true, true, true, true, true, true, true,
			true, true, false, true, true, true, true, true, true, true,
			true, true, true, true, true, true, true, true, true, true,
			true, true, true, true, true, true, true, true, true, true,
			true, true, true, true, false, true, true, false, false, false,
			false, false, false, false, false, false, false, false, false, false,
			false, false, false, false, false, false, false, false, false, false,
			false, false, false, false, false, false, false, false, false, false
		};

		// Token: 0x0400299D RID: 10653
		internal static readonly Guid RenameDefaultAssociatedGroups = new Guid("CE33F7F3-C68E-4EDE-918D-BB5C5E767F54");

		// Token: 0x0400299E RID: 10654
		internal static readonly Guid PoundPercentInPathNameKillSwitch = new Guid("f5108c63-87cc-4ba0-a51b-2ee5e8bb7e69");

		// Token: 0x0400299F RID: 10655
		internal static readonly Guid SendResponseRequestHeadersAddedKillSwitchId = new Guid("7dfc3bc5-b6bf-4412-9056-20ffa8017c8d");

		// Token: 0x040029A0 RID: 10656
		private static readonly Guid SendVroomResponseWhenThrottledKillSwitch = Guid.Parse("4335c804-5bee-48ea-8ec8-7ecb1d5f726f");
	}
}
