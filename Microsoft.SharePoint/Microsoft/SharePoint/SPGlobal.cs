using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x0200119C RID: 4508
	internal class SPGlobal
	{
		// Token: 0x170036B0 RID: 14000
		// (get) Token: 0x0600B550 RID: 46416 RVA: 0x0048DC32 File Offset: 0x0048BE32
		internal static bool Allow400CharacterFileNames
		{
			get
			{
				return !SPKillSwitch.IsActivated(new Guid("801DAE2E-5E5A-4E31-8397-3D7C5549D091"), "11/03/2017", "SPEED_Disallow400CharFileNames");
			}
		}

		// Token: 0x170036B1 RID: 14001
		// (get) Token: 0x0600B551 RID: 46417 RVA: 0x0048DC50 File Offset: 0x0048BE50
		internal static int MAX_DIRNAME_LENGTH
		{
			get
			{
				if (SPGlobal.Allow400CharacterFileNames)
				{
					return 400;
				}
				return 256;
			}
		}

		// Token: 0x170036B2 RID: 14002
		// (get) Token: 0x0600B552 RID: 46418 RVA: 0x0048DC64 File Offset: 0x0048BE64
		internal static int MAX_FULL_URL_LENGTH
		{
			get
			{
				if (SPGlobal.Allow400CharacterFileNames)
				{
					return 400;
				}
				return 260;
			}
		}

		// Token: 0x170036B3 RID: 14003
		// (get) Token: 0x0600B553 RID: 46419 RVA: 0x0048DC78 File Offset: 0x0048BE78
		internal static int MAX_LEAFNAME_LENGTH
		{
			get
			{
				if (SPGlobal.Allow400CharacterFileNames)
				{
					return 400;
				}
				return 260;
			}
		}

		// Token: 0x0600B554 RID: 46420 RVA: 0x0048DC8C File Offset: 0x0048BE8C
		internal static bool ContainReservedWebNames(string strUrl)
		{
			return SPGlobal.ContainReservedWebNames(strUrl, false);
		}

		// Token: 0x0600B555 RID: 46421 RVA: 0x0048DC98 File Offset: 0x0048BE98
		internal static bool ContainReservedWebNames(string strUrl, bool bCreate)
		{
			bool flag = false;
			strUrl = strUrl.ToLower(CultureInfo.InvariantCulture);
			if (!strUrl.StartsWith("/"))
			{
				strUrl = "/" + strUrl;
			}
			if (strUrl.IndexOf("/_") != -1)
			{
				return true;
			}
			int num = 0;
			while (num < SPGlobal.s_strReservedWebNames.Length && !flag)
			{
				if (strUrl.IndexOf(SPGlobal.s_strReservedWebNames[num] + "/") != -1)
				{
					flag = true;
				}
				else if (strUrl.EndsWith(SPGlobal.s_strReservedWebNames[num]))
				{
					flag = true;
				}
				num++;
			}
			if (bCreate && !flag)
			{
				int num2 = 0;
				while (num2 < SPGlobal.s_strReservedWebNamesCreate.Length && !flag)
				{
					if (strUrl.IndexOf(SPGlobal.s_strReservedWebNamesCreate[num2] + "/") != -1)
					{
						flag = true;
					}
					else if (strUrl.EndsWith(SPGlobal.s_strReservedWebNamesCreate[num2]))
					{
						flag = true;
					}
					num2++;
				}
			}
			return flag;
		}

		// Token: 0x0600B556 RID: 46422 RVA: 0x0048DD70 File Offset: 0x0048BF70
		internal static void ValidateWebName(string strWebName, bool bAcceptLeadingTrailingSlash, bool bCreate)
		{
			if (strWebName == null)
			{
				throw new ArgumentNullException();
			}
			int num;
			if ((num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(strWebName, false)) >= 0)
			{
				throw new SPException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					strWebName,
					strWebName[num]
				}));
			}
			if (!bAcceptLeadingTrailingSlash && (strWebName.EndsWith("/") || strWebName.StartsWith("/")))
			{
				throw new SPException(SPResource.GetString("LeadingTailingSlashNotAcceptable", new object[] { strWebName }));
			}
			if (SPGlobal.ContainReservedWebNames(strWebName, bCreate))
			{
				throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { strWebName }));
			}
		}

		// Token: 0x170036B4 RID: 14004
		// (get) Token: 0x0600B557 RID: 46423 RVA: 0x0048DE1D File Offset: 0x0048C01D
		internal static CultureInfo ServerCulture
		{
			get
			{
				return SPAdministrationServiceUtilities.ServerCulture;
			}
		}

		// Token: 0x0600B558 RID: 46424 RVA: 0x0048DE24 File Offset: 0x0048C024
		internal static string GetNamedStringItem(XmlNode node, string strName)
		{
			XmlAttributeCollection attributes = node.Attributes;
			XmlNode namedItem = attributes.GetNamedItem(strName);
			if (namedItem == null)
			{
				return null;
			}
			return namedItem.Value;
		}

		// Token: 0x0600B559 RID: 46425 RVA: 0x0048DE4C File Offset: 0x0048C04C
		internal static bool GetNamedBoolItem(XmlNode node, string strName)
		{
			XmlAttributeCollection attributes = node.Attributes;
			XmlNode namedItem = attributes.GetNamedItem(strName);
			return namedItem != null && (namedItem.Value == "TRUE" || namedItem.Value == "-1");
		}

		// Token: 0x0600B55A RID: 46426 RVA: 0x0048DE94 File Offset: 0x0048C094
		internal static bool GetNamedIntItem(XmlNode node, string strName, out int iValue)
		{
			XmlAttributeCollection attributes = node.Attributes;
			XmlNode namedItem = attributes.GetNamedItem(strName);
			if (namedItem != null)
			{
				iValue = Convert.ToInt32(namedItem.Value, CultureInfo.InvariantCulture);
				return true;
			}
			iValue = -1;
			return false;
		}

		// Token: 0x0600B55B RID: 46427 RVA: 0x0048DECC File Offset: 0x0048C0CC
		internal static bool GetNamedDoubleItem(XmlNode node, string strName, out double dblValue)
		{
			dblValue = -1.0;
			XmlAttributeCollection attributes = node.Attributes;
			XmlNode namedItem = attributes.GetNamedItem(strName);
			if (namedItem != null)
			{
				dblValue = Convert.ToDouble(namedItem.Value, CultureInfo.InvariantCulture);
				return true;
			}
			return false;
		}

		// Token: 0x0600B55C RID: 46428 RVA: 0x0048DF0C File Offset: 0x0048C10C
		internal static string SetNamedStringItem(XmlDocument xdDoc, XmlNode node, string strName, string strValue)
		{
			XmlNode namedItem = node.Attributes.GetNamedItem(strName);
			if (namedItem != null)
			{
				namedItem.Value = strValue;
			}
			else
			{
				XmlAttribute xmlAttribute = xdDoc.CreateAttribute(strName);
				xmlAttribute.Value = strValue;
				node.Attributes.SetNamedItem(xmlAttribute);
			}
			return strValue;
		}

		// Token: 0x0600B55D RID: 46429 RVA: 0x0048DF50 File Offset: 0x0048C150
		internal static bool SetNamedBoolItem(XmlDocument xdDoc, XmlNode node, string strName, bool bValue)
		{
			XmlNode namedItem = node.Attributes.GetNamedItem(strName);
			if (namedItem != null)
			{
				namedItem.Value = (bValue ? "TRUE" : "FALSE");
			}
			else
			{
				XmlAttribute xmlAttribute = xdDoc.CreateAttribute(strName);
				xmlAttribute.Value = (bValue ? "TRUE" : "FALSE");
				node.Attributes.SetNamedItem(xmlAttribute);
			}
			return bValue;
		}

		// Token: 0x0600B55E RID: 46430 RVA: 0x0048DFB0 File Offset: 0x0048C1B0
		internal static int SetNamedIntItem(XmlDocument xdDoc, XmlNode node, string strName, int iValue)
		{
			XmlNode namedItem = node.Attributes.GetNamedItem(strName);
			if (namedItem != null)
			{
				namedItem.Value = Convert.ToString(iValue, CultureInfo.InvariantCulture);
			}
			else
			{
				XmlAttribute xmlAttribute = xdDoc.CreateAttribute(strName);
				xmlAttribute.Value = Convert.ToString(iValue, CultureInfo.InvariantCulture);
				node.Attributes.SetNamedItem(xmlAttribute);
			}
			return iValue;
		}

		// Token: 0x0600B55F RID: 46431 RVA: 0x0048E008 File Offset: 0x0048C208
		internal static double SetNamedDoubleItem(XmlDocument xdDoc, XmlNode node, string strName, double dblValue)
		{
			XmlNode namedItem = node.Attributes.GetNamedItem(strName);
			if (namedItem != null)
			{
				namedItem.Value = Convert.ToString(dblValue, CultureInfo.InvariantCulture);
			}
			else
			{
				XmlAttribute xmlAttribute = xdDoc.CreateAttribute(strName);
				xmlAttribute.Value = Convert.ToString(dblValue, CultureInfo.InvariantCulture);
				node.Attributes.SetNamedItem(xmlAttribute);
			}
			return dblValue;
		}

		// Token: 0x0600B560 RID: 46432 RVA: 0x0048E060 File Offset: 0x0048C260
		internal static XmlNode CreateNodeAndSetAttrib(XmlDocument xdDoc, string strNodeName, string strAttribName, string strAttribValue)
		{
			XmlElement xmlElement = xdDoc.CreateElement(strNodeName);
			SPGlobal.SetNamedStringItem(xdDoc, xmlElement, strAttribName, strAttribValue);
			return xmlElement;
		}

		// Token: 0x0600B561 RID: 46433 RVA: 0x0048E080 File Offset: 0x0048C280
		internal static XmlNode CreateNodeAndSetInnerXml(XmlDocument xdDoc, string strNodeName, string strInnerXml)
		{
			XmlElement xmlElement = xdDoc.CreateElement(strNodeName);
			xmlElement.InnerXml = strInnerXml;
			return xmlElement;
		}

		// Token: 0x0600B562 RID: 46434 RVA: 0x0048E09D File Offset: 0x0048C29D
		internal static void HandleException(Exception ex)
		{
			throw ex;
		}

		// Token: 0x0600B563 RID: 46435 RVA: 0x0048E0A0 File Offset: 0x0048C2A0
		internal static void HandleUnauthorizedAccessException(UnauthorizedAccessException ex, bool allowCompleteRequest = false)
		{
			if (!SPSecurity.CatchAccessDeniedException)
			{
				throw ex;
			}
			if (allowCompleteRequest)
			{
				SPUtility.HandleAccessDenied(HttpContext.Current, allowCompleteRequest);
				return;
			}
			SPUtility.HandleAccessDenied(ex);
		}

		// Token: 0x0600B564 RID: 46436 RVA: 0x0048E0C4 File Offset: 0x0048C2C4
		internal static void HandleComException(COMException comEx)
		{
			if (comEx.ErrorCode == -2147024860 || comEx.ErrorCode == -2147024749)
			{
				SPGlobal.HandleThrottleException(comEx);
				return;
			}
			if (comEx.ErrorCode == -2130575251 || comEx.ErrorCode == -2130575252)
			{
				SPGlobal.HandleCanaryValidationException(comEx);
				if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Form != null)
				{
					string text = HttpContext.Current.Request.Form.Get("__REQUESTDIGEST");
					if (string.Equals(text, "noDigest"))
					{
						ULS.SendExceptionTag(0U, ULSCat.msoulscat_WSS_PolicyEnforcement, comEx, "Invalid Digest found", new object[0]);
						return;
					}
				}
				return;
			}
			throw new SPException(comEx);
		}

		// Token: 0x0600B565 RID: 46437 RVA: 0x0048E17C File Offset: 0x0048C37C
		internal static void HandleCanaryValidationException(COMException comEx)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || httpContext.Request == null)
			{
				throw comEx;
			}
			bool flag;
			bool flag2;
			SPUtility.IsSOAPOrWECRequest(out flag, out flag2);
			if (!flag && !flag2 && (SPUtility.IsBrowserRequest(httpContext.Request) || SPUtility.IsMobileBrowserRequest(httpContext.Request)))
			{
				throw new SPException(comEx);
			}
			httpContext.Items["CanaryValidationFailure"] = true;
		}

		// Token: 0x0600B566 RID: 46438 RVA: 0x0048E1E4 File Offset: 0x0048C3E4
		internal static void HandleThrottleException(COMException comEx)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || httpContext.Request == null || SPControl.GetContextWeb(httpContext) == null)
			{
				throw new SPQueryThrottledException(comEx);
			}
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			SPWebApplication webApplication = contextWeb.Site.WebApplication;
			if (webApplication.UnthrottledPrivilegedOperationWindowEnabled)
			{
				string text = comEx.Message;
				SPTimeZone timeZone = contextWeb.RegionalSettings.TimeZone;
				DateTime todayStartTime = webApplication.LargeListThrottleSettings.GetTodayStartTime(timeZone);
				DateTime dateTime = todayStartTime.AddHours(webApplication.DailyUnthrottledPrivilegedOperationsDuration);
				text += SPResource.GetString("DataViewThrottleServiceWindow", new object[]
				{
					todayStartTime.ToLongTimeString(),
					dateTime.ToLongTimeString()
				});
				throw new SPQueryThrottledException(text, comEx.ErrorCode);
			}
			throw new SPQueryThrottledException(comEx);
		}

		// Token: 0x0600B567 RID: 46439 RVA: 0x0048E2B0 File Offset: 0x0048C4B0
		internal static void LogSPRequestMethodParametersOnException(string methodName, string userPrincipalName, string appPrincipalName, string[] parameterNames, object[] parameterValues, Exception ex)
		{
			if (!SPUtility.FIsFatalException(ex))
			{
				SPGlobal.LogSPRequestMethodParameters(ULSTraceLevel.High, methodName, userPrincipalName, appPrincipalName, parameterNames, parameterValues);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(2209172U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}: {1}, StackTrace: {2}", new object[]
					{
						ex.GetType().FullName,
						ex.Message,
						SPUtility.StackTraceString(2)
					});
				}
			}
		}

		// Token: 0x0600B568 RID: 46440 RVA: 0x0048E324 File Offset: 0x0048C524
		private static void LogSPRequestMethodParameters(ULSTraceLevel traceLevel, string methodName, string userPrincipalName, string appPrincipalName, string[] parameterNames, object[] parameterValues)
		{
			if (parameterNames != null && parameterValues != null && parameterNames.Length == parameterValues.Length && ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, traceLevel))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("SPRequest.");
				stringBuilder.Append(methodName);
				stringBuilder.Append(": UserPrincipalName=");
				stringBuilder.Append(userPrincipalName);
				stringBuilder.Append(", AppPrincipalName=");
				stringBuilder.Append(appPrincipalName);
				for (int i = 0; i < parameterNames.Length; i++)
				{
					object obj = parameterValues[i];
					if (obj == null)
					{
						stringBuilder.Append(" ,");
						stringBuilder.Append(parameterNames[i]);
						stringBuilder.Append("=<null>");
					}
					else
					{
						Type type = obj.GetType();
						if (type == typeof(string))
						{
							string text = SPGlobal.SanitizeSPRequestStringMethodParameter((string)obj);
							stringBuilder.Append(" ,");
							stringBuilder.Append(parameterNames[i]);
							stringBuilder.Append("=");
							stringBuilder.Append(text);
						}
						else if (type.IsPrimitive || type.IsEnum || type == typeof(Guid) || type == typeof(DateTime) || type == typeof(decimal) || type == typeof(TimeSpan))
						{
							stringBuilder.Append(" ,");
							stringBuilder.Append(parameterNames[i]);
							stringBuilder.Append("=");
							stringBuilder.Append(obj);
						}
					}
				}
				ULS.SendTraceTag(2193609U, ULSCat.msoulscat_WSS_General, traceLevel, stringBuilder.ToString());
			}
		}

		// Token: 0x0600B569 RID: 46441 RVA: 0x0048E4D4 File Offset: 0x0048C6D4
		private static string SanitizeSPRequestStringMethodParameter(string parameter)
		{
			if (parameter.Length > 300)
			{
				parameter = parameter.Substring(0, 300);
			}
			string text;
			if (!ULSSanitizer.TrySanitizeAbsoluteUriString(parameter, out text))
			{
				return parameter;
			}
			return text;
		}

		// Token: 0x170036B5 RID: 14005
		// (get) Token: 0x0600B56A RID: 46442 RVA: 0x0048E509 File Offset: 0x0048C709
		internal static bool IsSPO
		{
			get
			{
				return SPFarm.IsSPO;
			}
		}

		// Token: 0x170036B6 RID: 14006
		// (get) Token: 0x0600B56B RID: 46443 RVA: 0x0048E510 File Offset: 0x0048C710
		internal static bool IsSPOSingleTenant
		{
			get
			{
				return SPFarm.IsSPOSingleTenant;
			}
		}

		// Token: 0x0600B56C RID: 46444 RVA: 0x0048E518 File Offset: 0x0048C718
		internal static bool GetIsSPO(bool defaultValue)
		{
			bool flag = defaultValue;
			try
			{
				flag = SPFarm.IsSPO;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7090438U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception loading flag status. Exception: '{0}'.", new object[] { ex });
				flag = defaultValue;
			}
			return flag;
		}

		// Token: 0x0600B56D RID: 46445 RVA: 0x0048E568 File Offset: 0x0048C768
		internal static int GetUnmanagedThreadId()
		{
			return SPKernel32.GetCurrentThreadId();
		}

		// Token: 0x0600B56E RID: 46446 RVA: 0x0048E570 File Offset: 0x0048C770
		internal static void HandleSPRequestInvalidCastException(InvalidCastException castEx, ApartmentState apartmentState, int managedThreadId, int unmanagedThreadId, string constructorStackTrace)
		{
			string text = "InvalidCastException in SPRequest: " + castEx.Message + "\n" + castEx.StackTrace;
			ULS.SendTraceTag(926246448U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text });
			text = "InvalidCastException: SPRequest_Apartment: {0}, SPRequest_MngThreadId: {1}, SPRequest_ThreadId: 0x{2:X}, Current_Apartment: {3}, Current_MngThreadId: {4}, Current_ThreadId: 0x{5:X} SPRequest_StackTrace: {6}";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				apartmentState,
				managedThreadId,
				unmanagedThreadId,
				Thread.CurrentThread.GetApartmentState(),
				Thread.CurrentThread.ManagedThreadId,
				SPGlobal.GetUnmanagedThreadId(),
				constructorStackTrace
			});
			ULS.SendTraceTag(926246449U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text });
		}

		// Token: 0x0600B56F RID: 46447 RVA: 0x0048E648 File Offset: 0x0048C848
		internal static void HandleSPRequestNullReferenceException(NullReferenceException nullEx, string stackTraceOnCreate, string stackTraceOnRelease)
		{
			string text = "NullReferenceException in SPRequest: " + nullEx.Message + "\n" + nullEx.StackTrace;
			ULS.SendTraceTag(946155572U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			text = "NullReferenceException in SPRequest. stackTrace at create: {0}";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { stackTraceOnCreate });
			ULS.SendTraceTag(946155573U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			text = "NullReferenceException in SPRequest. stackTrace at release: {0}";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { stackTraceOnRelease });
			ULS.SendTraceTag(946155574U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
		}

		// Token: 0x0600B570 RID: 46448 RVA: 0x0048E6E4 File Offset: 0x0048C8E4
		[AspNetHostingPermission(SecurityAction.Assert, Level = AspNetHostingPermissionLevel.Low)]
		public static Uri GetVTIRequestUrl(HttpRequest r, SPRequest req)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				object obj = httpContext.Items["Microsoft.SharePoint.SPGlobal.GetVTIRequestUrl"];
				if (obj != null)
				{
					ULS.SendTraceTag(20985744U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPGlobal.GetVTIRequestUrl, found KEY_GETVTIREQUESTURL: {0}", new object[] { obj.ToString() });
					return (Uri)obj;
				}
			}
			Uri uri;
			if (SPFarm.Joined)
			{
				uri = SPAlternateUrl.ContextUri;
			}
			else
			{
				uri = r.Url;
			}
			string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
			Uri uri2;
			if (originalServerRelativeRequestUrl == null)
			{
				uri2 = uri;
			}
			else
			{
				if (originalServerRelativeRequestUrl.Length >= 2 && originalServerRelativeRequestUrl[1] == '/' && originalServerRelativeRequestUrl[0] == '/')
				{
					ULS.SendTraceTag(20985745U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPGlobal.GetVTIRequestUrl, before Send404, strWebUrl: {0}", new object[] { originalServerRelativeRequestUrl.ToString() });
					SPUtilityInternal.Send404(HttpContext.Current);
					return null;
				}
				uri2 = new Uri(uri, originalServerRelativeRequestUrl);
			}
			if (httpContext != null)
			{
				httpContext.Items["Microsoft.SharePoint.SPGlobal.GetVTIRequestUrl"] = uri2;
			}
			ULS.SendTraceTag(20985746U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPGlobal.GetVTIRequestUrl, result: {0}", new object[] { uri2.ToString() });
			return uri2;
		}

		// Token: 0x0600B571 RID: 46449 RVA: 0x0048E808 File Offset: 0x0048CA08
		[AspNetHostingPermission(SecurityAction.Assert, Level = AspNetHostingPermissionLevel.Low)]
		internal static SPRequest CreateSPRequestAndSetIdentity(SPSite site, string name, bool bNotGlobalAdminCode, string strUrl, bool bNotAddToContext, byte[] UserToken, SPAppPrincipalToken appPrincipalToken, string userName, bool bIgnoreTokenTimeout, bool bAsAnonymous)
		{
			if (SPRequestManager.MaxSPRequestsInThread > 0 && SPRequestManager.ActiveSPRequestsInThread + 1 > SPRequestManager.MaxSPRequestsInThread)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ClientRequestExceedMaxResources", new object[0]));
			}
			string text = null;
			bool flag = false;
			string text2 = null;
			if (appPrincipalToken != null)
			{
				text = appPrincipalToken.Name;
				flag = appPrincipalToken.IsHostHeaderAppPrincipal;
				text2 = appPrincipalToken.AppPrincipalPerms;
			}
			string text3 = ((SPAppRequestContext.Current == null) ? null : SPAppRequestContext.Current.OriginalAppIdentifier);
			SPRequest sprequest = new SPRequest();
			sprequest.m_Name = name;
			sprequest.m_AllowCleanupWhenThreadEnds = !bNotAddToContext;
			bool flag2 = HttpContext.Current != null && !bNotAddToContext;
			try
			{
				if (flag2)
				{
					object obj = HttpContext.Current.Items["Microsoft.SharePoint.TlsHeap"];
					IntPtr intPtr;
					if (obj != null)
					{
						intPtr = (IntPtr)obj;
					}
					else
					{
						intPtr = new IntPtr(0);
					}
					sprequest.InitHeap(ref intPtr);
					if (obj == null)
					{
						HttpContext.Current.Items["Microsoft.SharePoint.TlsHeap"] = intPtr;
					}
				}
				else
				{
					IntPtr intPtr2 = new IntPtr(0);
					sprequest.InitHeap(ref intPtr2);
				}
				if (HttpContext.Current != null)
				{
					string text4 = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
					sprequest.SetIPAddr(text4);
				}
				Guid currentThreadLockerId = SPUtility.GetCurrentThreadLockerId();
				uint num = 0U;
				string text5 = null;
				string text6 = null;
				bool flag3 = false;
				bool flag4 = true;
				string text7 = string.Empty;
				if (!bAsAnonymous)
				{
					if (UserToken != null)
					{
						flag3 = true;
					}
					else if (SPSecurity.ApplicationPrincipal != null)
					{
						UserToken = SPSecurity.ApplicationPrincipal.DelegatedUserToken.BinaryToken;
						flag3 = UserToken != null;
					}
					else
					{
						IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
						flag4 = currentUserIdentity is WindowsIdentity;
						flag3 = currentUserIdentity.IsAuthenticated;
						if (flag3 && !flag4)
						{
							userName = SPUtility.FormatAccountName(currentUserIdentity.Name).ToLowerInvariant();
							text7 = userName;
							text5 = SPSecurity.GetRolesForUser(out num);
							if (SPSecurity.UseMembershipUserKey)
							{
								using (SPGlobal.CreateClaimOperationContextScopeOrDefault(site))
								{
									text6 = SPUtility.GetFullUserKeyFromIdentity(currentUserIdentity);
								}
							}
						}
					}
				}
				uint num2 = (flag3 ? 8U : 0U);
				if (!bNotGlobalAdminCode)
				{
					num2 |= 16U;
				}
				bool isClaimsServiceRequest = SPUtilityInternal.IsClaimsServiceRequest;
				HttpContext httpContext = HttpContext.Current;
				bool flag5 = httpContext != null && !isClaimsServiceRequest;
				string text8 = null;
				string text9 = null;
				if (flag5)
				{
					SPGlobal.HttpRequestInfo parametersFromHttpRequest = SPGlobal.GetParametersFromHttpRequest(site, flag3);
					text9 = parametersFromHttpRequest.requestMethod;
					text8 = parametersFromHttpRequest.canary;
					num2 |= parametersFromHttpRequest.flags;
				}
				else if (SPProxyThreadEnabler.InProxyCall)
				{
					text9 = (string)SPThreadContext.Get("REQUESTMETHOD_KEY");
					if (!string.IsNullOrEmpty(text9))
					{
						text8 = (string)SPThreadContext.Get("FORMDIGEST_KEY");
						num2 |= (uint)SPThreadContext.Get("REQUESTFLAGS_KEY");
					}
					else
					{
						num2 |= 1U;
					}
				}
				else
				{
					num2 |= 1U;
				}
				if (site != null && site.WebApplication.UseClaimsAuthentication && !string.IsNullOrEmpty(userName))
				{
					if (UserToken != null)
					{
						SPUserToken spuserToken = new SPUserToken(UserToken);
						text6 = spuserToken.GetClaimsUserKey();
						flag4 = false;
					}
					else
					{
						using (SPGlobal.CreateClaimOperationContextScopeOrDefault(site))
						{
							text6 = SPUtility.GetFullUserKeyFromFullName(userName);
							flag4 = false;
						}
					}
				}
				if (flag3 && !flag4 && string.IsNullOrEmpty(text7))
				{
					try
					{
						IIdentity currentUserIdentity2 = SPUtilityInternal.CurrentUserIdentity;
						if (currentUserIdentity2 != null && !(currentUserIdentity2 is WindowsIdentity) && currentUserIdentity2.IsAuthenticated)
						{
							text7 = SPUtility.FormatAccountName(currentUserIdentity2.Name).ToLowerInvariant();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4837894U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception getting claims current user identity. Exception: '{0}'. Stack: '{1}'.", new object[] { ex, ex.StackTrace });
					}
				}
				string text10 = string.Empty;
				if (!flag4 && !string.IsNullOrEmpty(text7) && text7 == userName.ToLowerInvariant())
				{
					text10 = SPSecurity.GetClaimsUserEmail();
				}
				SPStringCallback spstringCallback = null;
				if (httpContext != null)
				{
					spstringCallback = httpContext.Items["X-RequestDigest"] as SPStringCallback;
					if (spstringCallback == null)
					{
						spstringCallback = new SPStringCallback();
						httpContext.Items["X-RequestDigest"] = spstringCallback;
					}
				}
				if (text != null || userName != null || text6 != null || text5 != null)
				{
					ULS.SendTraceTag(2409235U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.VerboseEx, "SPRequestParameterUtilitys: AppPrincipal={0}, UserName={1}, UserKye={2}, RoleCount={3}, Roles={4}", new object[] { text, userName, text6, num, text5 });
				}
				if (SPWebService.s_InvalidateNativeCacheOnNextRequest)
				{
					ULS.SendTraceTag(4997474U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Something changed a config setting that is cached in native code. Invalidating the native config cache now.");
				}
				string text11 = null;
				if (httpContext != null && httpContext.Request != null)
				{
					text11 = httpContext.Request.UserAgent;
				}
				Guid guid = Guid.Empty;
				if (flag3 && !flag4)
				{
					guid = SPSecurity.GetClaimsUserSubscriptionId();
					ULSTraceLevel ulstraceLevel = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
					ULS.SendTraceTag(18412098U, ULSCat.msoulscat_WSS_Topology, ulstraceLevel, "CreateSPRequestAndSetIdentity: Got user site subscription id: '{0}'. IsHttpRequest: '{1}'. IsClaimServiceRequest: '{2}'.", new object[] { guid, flag5, isClaimsServiceRequest });
				}
				long num3 = 0L;
				long num4 = 0L;
				string text12 = null;
				if (flag5 || isClaimsServiceRequest)
				{
					ApplicationPrincipalInfo applicationPrincipalInfo;
					if (SPSecurity.ApplicationPrincipal != null)
					{
						applicationPrincipalInfo = SPSecurity.ApplicationPrincipal.ConvertToUnmanaged();
					}
					else
					{
						applicationPrincipalInfo = default(ApplicationPrincipalInfo);
					}
					sprequest.SetHttpParameters(text9, text8, num2, currentThreadLockerId, ref UserToken, bIgnoreTokenTimeout, userName, text6, num, text5, flag4, text, text2, flag, text3, ref applicationPrincipalInfo, SPWebService.s_InvalidateNativeCacheOnNextRequest, AppDomain.CurrentDomain.Id, new SPManagedObjectFactory(), SafeModeSettings.SafeModeDefaults.CallStack, spstringCallback, guid, text10, text11, num3, num4, text12);
					SPWebService.s_InvalidateNativeCacheOnNextRequest = false;
				}
				else
				{
					if (!SPListEvent.EventsEnabledThisThread)
					{
						num2 |= 32U;
					}
					ApplicationPrincipalInfo applicationPrincipalInfo2 = default(ApplicationPrincipalInfo);
					sprequest.SetHttpParameters(text9, text8, num2, currentThreadLockerId, ref UserToken, bIgnoreTokenTimeout, userName, text6, 0U, null, flag4, text, text2, flag, text3, ref applicationPrincipalInfo2, SPWebService.s_InvalidateNativeCacheOnNextRequest, AppDomain.CurrentDomain.Id, new SPManagedObjectFactory(), true, spstringCallback, guid, text10, text11, num3, num4, null);
					SPWebService.s_InvalidateNativeCacheOnNextRequest = false;
				}
				sprequest.m_AppPrincipalName = text;
				sprequest.m_UserPrincipalName = ((text6 == null) ? userName : text6);
				SPRequestManager.Add(sprequest, flag2);
			}
			catch (Exception)
			{
				if (sprequest != null)
				{
					sprequest.ReleaseResources();
					sprequest = null;
				}
				throw;
			}
			return sprequest;
		}

		// Token: 0x0600B572 RID: 46450 RVA: 0x0048EE78 File Offset: 0x0048D078
		private static SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault(SPSite site)
		{
			SPClaimsOperationContextScope spclaimsOperationContextScope = null;
			try
			{
				if (SPClaimsOperationContext.Current != null)
				{
					ULS.SendTraceTag(4486041U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", new object[] { SPClaimsOperationContext.Current.Uri });
				}
				else if (site == null || null == site.PrimaryUri)
				{
					ULS.SendTraceTag(4486042U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since site uri is null");
				}
				else
				{
					ULS.SendTraceTag(4486043U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Creating Claims Operations Scope for Site Primary Uri: '{0}'", new object[] { site.PrimaryUri });
					spclaimsOperationContextScope = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(site));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4486044U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't create claims operation from claims identity. Site: '{0}',  Exception: {1}", new object[]
				{
					(site == null) ? string.Empty : site.ToString(),
					ex
				});
			}
			return spclaimsOperationContextScope;
		}

		// Token: 0x0600B573 RID: 46451 RVA: 0x0048EF68 File Offset: 0x0048D168
		internal static SPRequest CreateSPRequestAndSetIdentity(string name, bool bNotGlobalAdminCode, string strUrl)
		{
			return SPGlobal.CreateSPRequestAndSetIdentity(null, name, bNotGlobalAdminCode, strUrl, false, null, null, null, false, false);
		}

		// Token: 0x0600B574 RID: 46452 RVA: 0x0048EF84 File Offset: 0x0048D184
		internal static SPGlobal.HttpRequestInfo GetParametersFromHttpRequest(SPSite site, bool bAuthenticated)
		{
			string text = null;
			string text2 = null;
			uint num = 0U;
			if (HttpContext.Current != null)
			{
				text = HttpContext.Current.Request.HttpMethod;
				bool flag = false;
				if (site != null)
				{
					flag = site.WebApplication.RequireDynamicCanary(site.Zone);
				}
				if (HttpContext.Current.Items["FormDigestValidated"] != null || (SPFarm.CheckFlag(ServerDebugFlags.BypassFormDigestValidationForEmptyBearerHeader) ? SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current) : SPApplicationRequestHelper.ShouldBypassFormDigestValidationForOAuth(HttpContext.Current)))
				{
					num |= 1U;
				}
				if (string.Compare(HttpContext.Current.Request.HttpMethod, "POST", StringComparison.Ordinal) == 0)
				{
					if (Utility.IsClientQuery(HttpContext.Current))
					{
						num |= 192U;
					}
					else
					{
						bool flag2;
						bool flag3;
						SPUtility.IsSOAPOrWECRequest(out flag2, out flag3);
						if (flag3 && !flag)
						{
							num |= 1U;
						}
						else if (flag2)
						{
							if (!flag)
							{
								num |= 1U;
							}
							num |= 64U;
						}
					}
					if ((num & 1U) == 0U && bAuthenticated)
					{
						if (!SPRequestParameterUtility.FormBodyProtected)
						{
							text2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "__REQUESTDIGEST", SPRequestParameterSource.Form);
						}
						if (text2 == null)
						{
							text2 = HttpContext.Current.Request.Headers["X-RequestDigest"];
						}
					}
				}
				else if (Utility.IsClientQuery(HttpContext.Current))
				{
					num |= 192U;
				}
				if (text2 == null)
				{
					text2 = HttpContext.Current.Request.Headers["X-RequestDigest"];
				}
				if (SPUtilityInternal.GetLayoutsFlag(HttpContext.Current))
				{
					num |= 2U;
				}
				if (HttpContext.Current.Items[SPConstants.RequestFromAdminPort] != null)
				{
					num |= 4U;
				}
				if (HttpContext.Current.Items["Microsoft.SharePoint.Linq.DataService"] != null)
				{
					num |= 64U;
				}
			}
			return new SPGlobal.HttpRequestInfo(text, text2, num);
		}

		// Token: 0x0600B575 RID: 46453 RVA: 0x0048F123 File Offset: 0x0048D323
		internal static string HtmlDecode(string encoded)
		{
			return HttpUtility.HtmlDecode(encoded);
		}

		// Token: 0x0600B576 RID: 46454 RVA: 0x0048F12C File Offset: 0x0048D32C
		internal static void FilterSize(string InputString, int MaxSize, string ParamName)
		{
			if (InputString != null && InputString.Length > MaxSize)
			{
				throw new SPException(SPResource.GetString("FilterSize", new object[]
				{
					ParamName,
					MaxSize.ToString()
				}));
			}
		}

		// Token: 0x0600B577 RID: 46455 RVA: 0x0048F16C File Offset: 0x0048D36C
		internal static void FilterNullSize(string InputString, int MaxSize, string ParamName)
		{
			if (InputString == null || InputString.Length > MaxSize)
			{
				throw new SPException(SPResource.GetString("FilterNullSize", new object[]
				{
					ParamName,
					MaxSize.ToString()
				}));
			}
		}

		// Token: 0x0600B578 RID: 46456 RVA: 0x0048F1AC File Offset: 0x0048D3AC
		internal static void FilterBlankSize(string InputString, int MaxSize, string ParamName)
		{
			if (InputString == null || InputString.Trim() == "" || InputString.Length > MaxSize)
			{
				throw new SPException(SPResource.GetString("FilterBlankSize", new object[]
				{
					ParamName,
					MaxSize.ToString()
				}));
			}
		}

		// Token: 0x0600B579 RID: 46457 RVA: 0x0048F200 File Offset: 0x0048D400
		internal static void FilterInvalidSchemeInUri(Uri uri)
		{
			if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
			{
				throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[] { uri.ToString() }));
			}
		}

		// Token: 0x0600B57A RID: 46458 RVA: 0x0048F254 File Offset: 0x0048D454
		internal static string ConvertSidToStringSid(byte[] byteSid)
		{
			if (byteSid == null || byteSid.Length == 0 || byteSid.Length > 128)
			{
				throw new ArgumentException();
			}
			IntPtr intPtr = UnsafeNativeMethods.LocalAlloc(0U, (IntPtr)byteSid.Length);
			Marshal.Copy(byteSid, 0, intPtr, byteSid.Length);
			if (intPtr == IntPtr.Zero)
			{
				throw new ArgumentException();
			}
			IntPtr intPtr2;
			if (!UnsafeNativeMethods.ConvertSidToStringSid(intPtr, out intPtr2))
			{
				throw new ArgumentException();
			}
			string text = Marshal.PtrToStringUni(intPtr2);
			UnsafeNativeMethods.LocalFree(intPtr2);
			if (intPtr != IntPtr.Zero)
			{
				UnsafeNativeMethods.LocalFree(intPtr);
			}
			return text;
		}

		// Token: 0x0600B57B RID: 46459 RVA: 0x0048F2DC File Offset: 0x0048D4DC
		internal static byte[] ConvertStringSidToSid(string stringSid)
		{
			IntPtr intPtr;
			if (!UnsafeNativeMethods.ConvertStringSidToSid(stringSid, out intPtr))
			{
				throw new ArgumentException("stringSid");
			}
			int lengthSid = UnsafeNativeMethods.GetLengthSid(intPtr);
			byte[] array = new byte[lengthSid];
			Marshal.Copy(intPtr, array, 0, lengthSid);
			UnsafeNativeMethods.LocalFree(intPtr);
			return array;
		}

		// Token: 0x0600B57C RID: 46460 RVA: 0x0048F320 File Offset: 0x0048D520
		internal static string GetFieldRefAttrValueByType(XmlNode node, string strAttributeName, string strType)
		{
			if (node == null)
			{
				return string.Empty;
			}
			XmlNodeReader xmlNodeReader = new XmlNodeReader(node);
			while (xmlNodeReader.Read())
			{
				if (xmlNodeReader.NodeType == XmlNodeType.Element && xmlNodeReader.Name == "FieldRef" && xmlNodeReader.HasAttributes)
				{
					string attribute = xmlNodeReader.GetAttribute("RefType");
					if (attribute == strType)
					{
						return xmlNodeReader.GetAttribute(strAttributeName);
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x0600B57D RID: 46461 RVA: 0x0048F38C File Offset: 0x0048D58C
		internal static string GetFieldRefValueByType(XmlNode node, string strType)
		{
			if (node == null)
			{
				return string.Empty;
			}
			XmlNodeReader xmlNodeReader = new XmlNodeReader(node);
			while (xmlNodeReader.Read())
			{
				if (xmlNodeReader.NodeType == XmlNodeType.Element && xmlNodeReader.Name == "FieldRef" && xmlNodeReader.HasAttributes)
				{
					string attribute = xmlNodeReader.GetAttribute("RefType");
					if (attribute == strType && xmlNodeReader.Read())
					{
						return SPUtility.GetLocalizedString(xmlNodeReader.Value, "core", (uint)CultureInfo.CurrentUICulture.LCID);
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x170036B7 RID: 14007
		// (get) Token: 0x0600B57E RID: 46462 RVA: 0x0048F413 File Offset: 0x0048D613
		internal static int iMaxLengthOfFileNameNoSuffix
		{
			get
			{
				if (SPGlobal.Allow400CharacterFileNames)
				{
					return 395;
				}
				return 255;
			}
		}

		// Token: 0x170036B8 RID: 14008
		// (get) Token: 0x0600B57F RID: 46463 RVA: 0x0048F428 File Offset: 0x0048D628
		internal static string strReturnUrl
		{
			get
			{
				if (SPGlobal.s_StrReturnUrl == null)
				{
					lock (SPGlobal.s_StrReturnUrlLock)
					{
						if (SPGlobal.s_StrReturnUrl == null)
						{
							try
							{
								SPGlobal.s_StrReturnUrl = ConfigurationManager.AppSettings["aspnet:FormsAuthReturnUrlVar"];
								if (SPGlobal.s_StrReturnUrl == null)
								{
									SPGlobal.s_StrReturnUrl = "ReturnUrl";
									ULS.SendTraceTag(898121U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initializing return url query string parameter to default '{0}'", new object[] { SPGlobal.s_StrReturnUrl });
								}
								else
								{
									ULS.SendTraceTag(898122U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initializing return url query string parameter to '{0}'", new object[] { SPGlobal.s_StrReturnUrl });
								}
							}
							catch (Exception ex)
							{
								SPGlobal.s_StrReturnUrl = "ReturnUrl";
								ULS.SendTraceTag(898123U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initializing return url query string parameter to default '{0}' because of exception '{1}'", new object[]
								{
									SPGlobal.s_StrReturnUrl,
									ex.ToString()
								});
							}
						}
					}
				}
				return SPGlobal.s_StrReturnUrl;
			}
		}

		// Token: 0x170036B9 RID: 14009
		// (get) Token: 0x0600B580 RID: 46464 RVA: 0x0048F548 File Offset: 0x0048D748
		// (set) Token: 0x0600B581 RID: 46465 RVA: 0x0048F59C File Offset: 0x0048D79C
		internal static SPWorkflowManager WorkflowManager
		{
			get
			{
				if (SPGlobal.m_workflowManager == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPGlobal.m_workflowManager == null)
						{
							SPGlobal.m_workflowManager = new SPWorkflowManager();
						}
					}
				}
				return SPGlobal.m_workflowManager;
			}
			set
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					SPGlobal.m_workflowManager = value;
				}
			}
		}

		// Token: 0x0600B582 RID: 46466 RVA: 0x0048F5D4 File Offset: 0x0048D7D4
		internal static void ForceDehydrateHttpContextWorkflows(HttpContext context)
		{
			if (SPGlobal.m_workflowManager != null)
			{
				using (new SPMonitoredScope("ForceDehydrateHttpContextWorkflows", 500U, new ISPScopedPerformanceMonitor[0]))
				{
					SPGlobal.m_workflowManager.ForceDehydrateHttpContextWorkflows(context);
				}
			}
		}

		// Token: 0x0400677B RID: 26491
		internal const int MAX_PREFIX_LENGTH = 55;

		// Token: 0x0400677C RID: 26492
		internal const uint STD_VIEW_ROWLIMIT = 30U;

		// Token: 0x0400677D RID: 26493
		internal const string ILLEGAL_STORE_CHARS = "\"#%\\*:<>?\\\\|\\x7F";

		// Token: 0x0400677E RID: 26494
		private const string SPTlsHeap = "Microsoft.SharePoint.TlsHeap";

		// Token: 0x0400677F RID: 26495
		internal const string SharePointHttpContextWorkflows = "Microsoft.SharePoint.Workflow.Workflows";

		// Token: 0x04006780 RID: 26496
		internal const string SharePointHttpContextDehydrating = "Microsoft.SharePoint.Workflow.Dehydrating";

		// Token: 0x04006781 RID: 26497
		internal const int MinSupportedStpVersion = 3;

		// Token: 0x04006782 RID: 26498
		private const string KEY_GETVTIREQUESTURL = "Microsoft.SharePoint.SPGlobal.GetVTIRequestUrl";

		// Token: 0x04006783 RID: 26499
		internal const string strAccessToken = "X-SP-AccessToken";

		// Token: 0x04006784 RID: 26500
		internal const string strContextToken = "X-SP-ContextToken";

		// Token: 0x04006785 RID: 26501
		internal const string strCorrelationId = "X-SP-CorrelationId";

		// Token: 0x04006786 RID: 26502
		internal const string strErrorCode = "X-SP-ErrorCode";

		// Token: 0x04006787 RID: 26503
		internal const string strErrorMessage = "X-SP-ErrorMessage";

		// Token: 0x04006788 RID: 26504
		internal const string strEncodedErrorMessage = "X-SP-EncodedErrorMessage";

		// Token: 0x04006789 RID: 26505
		internal const string strForwardedFor = "X-Forwarded-For";

		// Token: 0x0400678A RID: 26506
		internal const string strXFdClientIp = "X-FD-ClientIP";

		// Token: 0x0400678B RID: 26507
		internal const string strDefaultSharePointNameSpace = "http://schemas.microsoft.com/sharepoint/";

		// Token: 0x0400678C RID: 26508
		internal const string strSchema = "s:Schema";

		// Token: 0x0400678D RID: 26509
		internal const string strElementType = "s:ElementType";

		// Token: 0x0400678E RID: 26510
		internal const string strAttributeType = "s:AttributeType";

		// Token: 0x0400678F RID: 26511
		internal const string strName = "name";

		// Token: 0x04006790 RID: 26512
		internal const string strData = "rs:data";

		// Token: 0x04006791 RID: 26513
		internal const string strRow = "z:row";

		// Token: 0x04006792 RID: 26514
		internal const string strTRUE = "TRUE";

		// Token: 0x04006793 RID: 26515
		internal const string strFALSE = "FALSE";

		// Token: 0x04006794 RID: 26516
		internal const string strFormBody = "FormBody";

		// Token: 0x04006795 RID: 26517
		internal const string strFormHeader = "FormHeader";

		// Token: 0x04006796 RID: 26518
		internal const uint iMAX_ROW_LIMIT = 2147483647U;

		// Token: 0x04006797 RID: 26519
		internal const string strMAX_ROW_LIMIT_TEXT = "2147483647";

		// Token: 0x04006798 RID: 26520
		internal const string strFormFieldDecoration = "urn:schemas-microsoft-com:office:office#";

		// Token: 0x04006799 RID: 26521
		internal const string strEventPropertyDecoration = "EventProperty#";

		// Token: 0x0400679A RID: 26522
		internal const string strRecurrencePatternDecoration = "RecurrencePattern#";

		// Token: 0x0400679B RID: 26523
		internal const string strCrossProjectLinkDecoration = "CPLink#";

		// Token: 0x0400679C RID: 26524
		internal const string strNewFormsDecoration = "NewForms#";

		// Token: 0x0400679D RID: 26525
		internal const string strAttendeeEmailDecoration = "AttendeeEmail#";

		// Token: 0x0400679E RID: 26526
		internal const string strOwsPrefix = "ows_";

		// Token: 0x0400679F RID: 26527
		internal const string strTypeHTML = "HTML";

		// Token: 0x040067A0 RID: 26528
		internal const string strTypeGrid = "GRID";

		// Token: 0x040067A1 RID: 26529
		internal const string strTypeCalendar = "CALENDAR";

		// Token: 0x040067A2 RID: 26530
		internal const string strTypeRecurrence = "RECURRENCE";

		// Token: 0x040067A3 RID: 26531
		internal const string strTypeChart = "CHART";

		// Token: 0x040067A4 RID: 26532
		internal const string strTypeGantt = "GANTT";

		// Token: 0x040067A5 RID: 26533
		internal const string strID = "ID";

		// Token: 0x040067A6 RID: 26534
		internal const string strGUID = "GUID";

		// Token: 0x040067A7 RID: 26535
		internal const string strTitle = "Title";

		// Token: 0x040067A8 RID: 26536
		internal const string strVersion = "owshiddenversion";

		// Token: 0x040067A9 RID: 26537
		internal const string strModerated = "Moderated";

		// Token: 0x040067AA RID: 26538
		internal const string strFetchPropertyBag = "FetchPropertyBagForListView";

		// Token: 0x040067AB RID: 26539
		internal const string strGmailAssignedTo = "EnableAssignToEmail";

		// Token: 0x040067AC RID: 26540
		internal const string strSendToLocationName = "SendToLocationName";

		// Token: 0x040067AD RID: 26541
		internal const string strSendToLocationUrl = "SendToLocationUrl";

		// Token: 0x040067AE RID: 26542
		internal const string strShowUsernames = "showUsernames";

		// Token: 0x040067AF RID: 26543
		internal const string strEnablePeopleSelector = "enablePeopleSelector";

		// Token: 0x040067B0 RID: 26544
		internal const string strEnableResourceSelector = "enableResourceSelector";

		// Token: 0x040067B1 RID: 26545
		internal const string strAllowEveryoneViewItems = "AllowEveryoneViewItems";

		// Token: 0x040067B2 RID: 26546
		internal const string strSyndicationDisabled = "syndicationDisabled";

		// Token: 0x040067B3 RID: 26547
		internal const string strIrmEnabled = "IrmEnabled";

		// Token: 0x040067B4 RID: 26548
		internal const string strIrmExpire = "IrmExpire";

		// Token: 0x040067B5 RID: 26549
		internal const string strIrmReject = "IrmReject";

		// Token: 0x040067B6 RID: 26550
		internal const string strWriteSecurity = "WriteSecurity";

		// Token: 0x040067B7 RID: 26551
		internal const string strReadSecurity = "ReadSecurity";

		// Token: 0x040067B8 RID: 26552
		internal const string strGlobalMtgDataList = "GlobalMtgDataList";

		// Token: 0x040067B9 RID: 26553
		internal const string strForceDefaultCT = "ForceDefaultContentType";

		// Token: 0x040067BA RID: 26554
		internal const string strDateGregorian = "DatesInGregorian";

		// Token: 0x040067BB RID: 26555
		internal const string strTimesInUTC = "TimesInUTC";

		// Token: 0x040067BC RID: 26556
		internal const string strISO8601Gregorian = "yyyy-MM-dd'T'HH:mm:ss'Z'";

		// Token: 0x040067BD RID: 26557
		internal const string strISO8601GregorianMSecs = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

		// Token: 0x040067BE RID: 26558
		internal const string strValidationFormula = "ValidationFormula";

		// Token: 0x040067BF RID: 26559
		internal const string strValidationMessage = "ValidationMessage";

		// Token: 0x040067C0 RID: 26560
		internal const string strEnforceDataValidation = "EnforceDataValidation";

		// Token: 0x040067C1 RID: 26561
		internal const string strCurrentUserIdentity = "CurrentUserIdentity";

		// Token: 0x040067C2 RID: 26562
		internal const string strCatchAccessDeniedType = "CatchAccessDeniedType";

		// Token: 0x040067C3 RID: 26563
		internal const string strCatchAccessDeniedName = "CatchAccessDeniedName";

		// Token: 0x040067C4 RID: 26564
		internal const string strAccessDeniedOnDiffWeb = "AccessDeniedOnDiffWeb";

		// Token: 0x040067C5 RID: 26565
		internal const string strAccessDeniedAgainstExternalWebId = "AccessDeniedAgainstExternalWebId";

		// Token: 0x040067C6 RID: 26566
		internal const string strAccessDeniedAgainstExternalListId = "AccessDeniedAgainstExternalListId";

		// Token: 0x040067C7 RID: 26567
		internal const string strFormDigestValidated = "FormDigestValidated";

		// Token: 0x040067C8 RID: 26568
		internal const string strCSOMMondoSProcList = "CSOMMondoSprocList";

		// Token: 0x040067C9 RID: 26569
		internal const string strViewDefGroupViewScope = "GroupViewScope";

		// Token: 0x040067CA RID: 26570
		internal const string strViewDefGroupViewID = "GroupViewID";

		// Token: 0x040067CB RID: 26571
		internal const string strViewDefPermObjType = "PermObjType";

		// Token: 0x040067CC RID: 26572
		internal const string strViewDefPermObjID = "PermObjID";

		// Token: 0x040067CD RID: 26573
		internal const string strViewDefMembershipViewScope = "MembershipViewScope";

		// Token: 0x040067CE RID: 26574
		internal const string strViewDefMembershipViewID = "MembershipViewID";

		// Token: 0x040067CF RID: 26575
		internal const string strViewGlobalByID = "GlobalByID";

		// Token: 0x040067D0 RID: 26576
		internal const string strViewLocalByID = "LocalByID";

		// Token: 0x040067D1 RID: 26577
		internal const string strViewGlobalByExactName = "GlobalByExactName";

		// Token: 0x040067D2 RID: 26578
		internal const string strViewLocalByExactName = "LocalByExactName";

		// Token: 0x040067D3 RID: 26579
		internal const string strViewGlobal = "Global";

		// Token: 0x040067D4 RID: 26580
		internal const string strViewLocal = "Local";

		// Token: 0x040067D5 RID: 26581
		internal const string strViewGlobalByMember = "GlobalByMember";

		// Token: 0x040067D6 RID: 26582
		internal const string strViewLocalByMember = "LocalByMember";

		// Token: 0x040067D7 RID: 26583
		internal const string strViewGlobalByOwner = "GlobalByOwner";

		// Token: 0x040067D8 RID: 26584
		internal const string strViewWeb = "Web";

		// Token: 0x040067D9 RID: 26585
		internal const string strViewList = "List";

		// Token: 0x040067DA RID: 26586
		internal const string strViewDoc = "Doc";

		// Token: 0x040067DB RID: 26587
		internal const string strViewByID = "ByID";

		// Token: 0x040067DC RID: 26588
		internal const string strViewByLogin = "ByLogin";

		// Token: 0x040067DD RID: 26589
		internal const string strViewBySID = "BySID";

		// Token: 0x040067DE RID: 26590
		internal const string strViewSite = "Site";

		// Token: 0x040067DF RID: 26591
		internal const string strViewGlobalGroup = "GlobalGroup";

		// Token: 0x040067E0 RID: 26592
		internal const string strViewLocalGroup = "LocalGroup";

		// Token: 0x040067E1 RID: 26593
		internal const string strViewTimelineDueDate = "TimelineDueDate";

		// Token: 0x040067E2 RID: 26594
		internal const string strViewStrikeThroughPercentComplete = "StrikeThroughPercentComplete";

		// Token: 0x040067E3 RID: 26595
		internal const string strIMEModeInactive = "inactive";

		// Token: 0x040067E4 RID: 26596
		internal const string strLastUsedContentTypeId = "LastUsedContentTypeId";

		// Token: 0x040067E5 RID: 26597
		internal const string strContentTypeName = "EventContentTypeName";

		// Token: 0x040067E6 RID: 26598
		internal const string strRecentlySharedItemsListName = "Recently Shared Items";

		// Token: 0x040067E7 RID: 26599
		internal const string strRecentlySharedItemsListDescription = "SharePoint list for recently shared items";

		// Token: 0x040067E8 RID: 26600
		internal const string strHashtagListName = "HashTagInfo_02F0B776_8B0A_4AC0_8621_BD631931CC3D";

		// Token: 0x040067E9 RID: 26601
		internal const string strHashtagListDescription = "A list of hashtags";

		// Token: 0x040067EA RID: 26602
		internal const string strHashtagStoreListName = "HashtagStore_02F0B776_8B0A_4AC0_8621_BD631931CC3D";

		// Token: 0x040067EB RID: 26603
		internal const string strBlockedHashtagsListName = "BlockedHashtags_02F0B776_8B0A_4AC0_8621_BD631931CC3D";

		// Token: 0x040067EC RID: 26604
		internal const string strHybridB2BPoliciesListName = "Hybrid B2B Policies";

		// Token: 0x040067ED RID: 26605
		internal const string strHybridB2BPoliciesListDescription = "Sharepoint list for hybrid B2B policies";

		// Token: 0x040067EE RID: 26606
		internal const string strStrict = "strict";

		// Token: 0x040067EF RID: 26607
		internal const string strPermissive = "permissive";

		// Token: 0x040067F0 RID: 26608
		internal const string strNewValue = "New";

		// Token: 0x040067F1 RID: 26609
		internal const string strAutoValue = "Auto";

		// Token: 0x040067F2 RID: 26610
		internal const string strClassicValue = "Classic";

		// Token: 0x040067F3 RID: 26611
		internal const string strNoDigest = "noDigest";

		// Token: 0x040067F4 RID: 26612
		internal const int verDefaultSetupPathVersion = 16;

		// Token: 0x040067F5 RID: 26613
		internal const string strAttachmentsToBeRecycled = "attachmentsToBeRecycledFromServer";

		// Token: 0x040067F6 RID: 26614
		internal const string strAttachmentsToBeDeleted = "attachmentsToBeDeletedFromServer";

		// Token: 0x040067F7 RID: 26615
		internal const string strAttachmentNamesToBeRecycled = "attachmentNamesToBeRecycledFromServer";

		// Token: 0x040067F8 RID: 26616
		internal const string strAttachmentNamesToBeDeleted = "attachmentNamesToBeDeletedFromServer";

		// Token: 0x040067F9 RID: 26617
		internal const string strDisableFolders = "DisableFolders";

		// Token: 0x040067FA RID: 26618
		internal const string strFormDigestRegistered = "FormDigestRegistered";

		// Token: 0x040067FB RID: 26619
		internal const string strMergeBaseViewID = "7";

		// Token: 0x040067FC RID: 26620
		internal const string strRepairBaseViewID = "9";

		// Token: 0x040067FD RID: 26621
		internal const string strShowMergeViewFieldID = "{086F2B30-460C-4251-B75A-DA88A5B205C1}";

		// Token: 0x040067FE RID: 26622
		internal const string strShowRepairViewFieldID = "{11851948-B05E-41be-9D9F-BC3BF55D1DE3}";

		// Token: 0x040067FF RID: 26623
		internal const string strAttendeesBaseViewID = "1";

		// Token: 0x04006800 RID: 26624
		internal const string strManageABaseViewID = "2";

		// Token: 0x04006801 RID: 26625
		internal const string strHomepagePostBaseViewID = "0";

		// Token: 0x04006802 RID: 26626
		internal const string strPostpagePostBaseViewID = "7";

		// Token: 0x04006803 RID: 26627
		internal const string strCategorypagePostBaseViewID = "8";

		// Token: 0x04006804 RID: 26628
		internal const string strDatepagePostBaseViewID = "9";

		// Token: 0x04006805 RID: 26629
		internal const string strCategoryBaseViewID = "0";

		// Token: 0x04006806 RID: 26630
		internal const string strCommentsBaseViewID = "0";

		// Token: 0x04006807 RID: 26631
		internal const string strLinksBaseViewID = "4";

		// Token: 0x04006808 RID: 26632
		internal const string strDefaultSPFieldJSLink = "clienttemplates.js";

		// Token: 0x04006809 RID: 26633
		internal const string strRefRecurrence = "Recurrence";

		// Token: 0x0400680A RID: 26634
		internal const string strRefEventType = "EventType";

		// Token: 0x0400680B RID: 26635
		internal const string strRefUID = "UID";

		// Token: 0x0400680C RID: 26636
		internal const string strRefRecurrenceID = "RecurrenceId";

		// Token: 0x0400680D RID: 26637
		internal const string strRefEventCancel = "EventCancel";

		// Token: 0x0400680E RID: 26638
		internal const string strRefEventDate = "EventDate";

		// Token: 0x0400680F RID: 26639
		internal const string strRefStartDate = "StartDate";

		// Token: 0x04006810 RID: 26640
		internal const string strRefEndDate = "EndDate";

		// Token: 0x04006811 RID: 26641
		internal const string strRefRecurrenceData = "RecurData";

		// Token: 0x04006812 RID: 26642
		internal const string strRefDuration = "Duration";

		// Token: 0x04006813 RID: 26643
		internal const string strRefTimeZone = "TimeZone";

		// Token: 0x04006814 RID: 26644
		internal const string strRefXMLTimeZone = "XMLTZone";

		// Token: 0x04006815 RID: 26645
		internal const string strRefCrossProjectLink = "CPLink";

		// Token: 0x04006816 RID: 26646
		internal const string strRefCrossProjectLinkUrl = "LinkURL";

		// Token: 0x04006817 RID: 26647
		internal const string strRefMasterSeriesID = "MasterSeriesItemID";

		// Token: 0x04006818 RID: 26648
		internal const string strNewForms = "NewForms";

		// Token: 0x04006819 RID: 26649
		internal const string strRecurrRecurrence = "recurrence";

		// Token: 0x0400681A RID: 26650
		internal const string strRecurrRule = "rule";

		// Token: 0x0400681B RID: 26651
		internal const string strRecurrFirstDayofWeek = "firstDayOfWeek";

		// Token: 0x0400681C RID: 26652
		internal const string strRecurrRepeat = "repeat";

		// Token: 0x0400681D RID: 26653
		internal const string strRecurrDaily = "daily";

		// Token: 0x0400681E RID: 26654
		internal const string strRecurrDayFrequency = "dayFrequency";

		// Token: 0x0400681F RID: 26655
		internal const string strRecurrWeekDay = "weekday";

		// Token: 0x04006820 RID: 26656
		internal const string strRecurrWeekly = "weekly";

		// Token: 0x04006821 RID: 26657
		internal const string strRecurrWeekFrequency = "weekFrequency";

		// Token: 0x04006822 RID: 26658
		internal const string strRecurrMonthly = "monthly";

		// Token: 0x04006823 RID: 26659
		internal const string strRecurrMonthFrequency = "monthFrequency";

		// Token: 0x04006824 RID: 26660
		internal const string strRecurrMonthlyByDay = "monthlyByDay";

		// Token: 0x04006825 RID: 26661
		internal const string strRecurrWeekdayOfMonth = "weekdayOfMonth";

		// Token: 0x04006826 RID: 26662
		internal const string strRecurrYearly = "yearly";

		// Token: 0x04006827 RID: 26663
		internal const string strRecurrYearFrequency = "yearFrequency";

		// Token: 0x04006828 RID: 26664
		internal const string strRecurrYearlyByDay = "yearlyByDay";

		// Token: 0x04006829 RID: 26665
		internal const string strRecurrMonth = "month";

		// Token: 0x0400682A RID: 26666
		internal const string strRecurrRepeatInstances = "repeatInstances";

		// Token: 0x0400682B RID: 26667
		internal const string strRecurrRepeatForever = "repeatForever";

		// Token: 0x0400682C RID: 26668
		internal const string strRecurrWindowEnd = "windowEnd";

		// Token: 0x0400682D RID: 26669
		internal const string strFormatEventList = "EventList";

		// Token: 0x0400682E RID: 26670
		internal const string strInstanceID = "InstanceID";

		// Token: 0x0400682F RID: 26671
		internal const string str_ows_ID = "ows_ID";

		// Token: 0x04006830 RID: 26672
		internal const string str_ows_Title = "ows_Title";

		// Token: 0x04006831 RID: 26673
		internal const string str_ows_MemberID = "ows_MemberID";

		// Token: 0x04006832 RID: 26674
		internal const string str_ows_PermMask = "ows_PermMask";

		// Token: 0x04006833 RID: 26675
		internal const string str_ows_IsUnique = "ows_IsUnique";

		// Token: 0x04006834 RID: 26676
		internal const string str_ows_EMail = "ows_EMail";

		// Token: 0x04006835 RID: 26677
		internal const string str_ows_Notes = "ows_Notes";

		// Token: 0x04006836 RID: 26678
		internal const string str_ows_Login = "ows_Login";

		// Token: 0x04006837 RID: 26679
		internal const string str_ows_Owner = "ows_Owner";

		// Token: 0x04006838 RID: 26680
		internal const string str_ows_OwnerIsUser = "ows_OwnerIsUser";

		// Token: 0x04006839 RID: 26681
		internal const string str_ows_OwnerName = "ows_OwnerName";

		// Token: 0x0400683A RID: 26682
		internal const string str_ows_OwnerGlobal = "ows_OwnerGlobal";

		// Token: 0x0400683B RID: 26683
		internal const string str_ows_Description = "ows_Description";

		// Token: 0x0400683C RID: 26684
		internal const string str_ows_RoleType = "ows_Type";

		// Token: 0x0400683D RID: 26685
		internal const string str_ows_Hidden = "ows_Hidden";

		// Token: 0x0400683E RID: 26686
		internal const string str_ows_SID = "ows_SID";

		// Token: 0x0400683F RID: 26687
		internal const string str_ows_IsSiteAdmin = "ows_IsSiteAdmin";

		// Token: 0x04006840 RID: 26688
		internal const string strCalendarDate = "CalendarDate";

		// Token: 0x04006841 RID: 26689
		internal const string strCalendarPeriod = "CalendarPeriod";

		// Token: 0x04006842 RID: 26690
		internal const string strExpandedWeeks = "ExpandedWeeks";

		// Token: 0x04006843 RID: 26691
		internal const string strCalendarTime = "CalendarTime";

		// Token: 0x04006844 RID: 26692
		internal const string strCalendarAllday = "CalendarAllday";

		// Token: 0x04006845 RID: 26693
		internal const string strSource = "Source";

		// Token: 0x04006846 RID: 26694
		internal const string strMonth = "month";

		// Token: 0x04006847 RID: 26695
		internal const string strWeek = "week";

		// Token: 0x04006848 RID: 26696
		internal const string strDay = "day";

		// Token: 0x04006849 RID: 26697
		internal const string strWeekGroup = "weekgroup";

		// Token: 0x0400684A RID: 26698
		internal const string strDayGroup = "daygroup";

		// Token: 0x0400684B RID: 26699
		internal const string strYear = "year";

		// Token: 0x0400684C RID: 26700
		internal const string strHiddenLabelFormat = "<label for=\"{0}\" style=\"display:none\">{1}</label>";

		// Token: 0x0400684D RID: 26701
		internal const string strUser = "User";

		// Token: 0x0400684E RID: 26702
		internal const string strUserMulti = "UserMulti";

		// Token: 0x0400684F RID: 26703
		internal const string strNoWinForm = "NoWinForm";

		// Token: 0x04006850 RID: 26704
		internal const string strCalendarViewPresentOnPage = "CalendarViewPresentOnPage";

		// Token: 0x04006851 RID: 26705
		internal const string strCalendarViewStyleType = "CalendarViewStyleType";

		// Token: 0x04006852 RID: 26706
		internal const string strTelemetryAdminAccount = "TelemetryAdminAccount";

		// Token: 0x04006853 RID: 26707
		internal const string strStaticConfigureWebAppAuth = "StaticConfigureWebAppAuth";

		// Token: 0x04006854 RID: 26708
		internal const string strConfigureIisInternetSettings = "ConfigureIisInternetSettings";

		// Token: 0x04006855 RID: 26709
		internal const string strInitSettingKeyConfigureWindowsAuthProvider = "ConfigureWindowsAuthProvider";

		// Token: 0x04006856 RID: 26710
		internal const string strInitSettingKeyWindowsAuthAllowAnonymous = "WindowsAuthAllowAnonymous";

		// Token: 0x04006857 RID: 26711
		internal const string strInitSettingKeyWindowsAuthDisableKerberos = "WindowsAuthDisableKerberos";

		// Token: 0x04006858 RID: 26712
		internal const string strInitSettingKeyWindowsAuthUseWindowsIntegratedAuthentication = "WindowsAuthUseWindowsIntegratedAuthentication";

		// Token: 0x04006859 RID: 26713
		internal const string strInitSettingKeyWindowsAuthUseBasicAuthentication = "WindowsAuthUseBasicAuthentication";

		// Token: 0x0400685A RID: 26714
		internal const string strInitSettingKeyConfigureFBAClaimProvider = "ConfigureFBAClaimProvider";

		// Token: 0x0400685B RID: 26715
		internal const string strInitSettingKeyFBAClaimProviderName = "FBAClaimProviderName";

		// Token: 0x0400685C RID: 26716
		internal const string strInitSettingKeyFBASignInRedirectUrl = "FBASignInRedirectUrl";

		// Token: 0x0400685D RID: 26717
		internal const string strInitSettingKeyFBAMembershipProviderName = "FBAMembershipProviderName";

		// Token: 0x0400685E RID: 26718
		internal const string strInitSettingKeyFBARoleProviderName = "FBARoleProviderName";

		// Token: 0x0400685F RID: 26719
		internal const string strInitSettingKeyDefaultWebApplication = "DefaultWebApplication";

		// Token: 0x04006860 RID: 26720
		internal const string strInitSettingKeyPageThrottleThreshold = "PageThrottleThreshold";

		// Token: 0x04006861 RID: 26721
		internal const string strInitSettingKeyGridSiteCreationProviderType = "GridSiteCreationProviderType";

		// Token: 0x04006862 RID: 26722
		internal const string strInitSettingKeyEnableGridSiteCollectionSchemeBehavior = "EnableGridSiteCollectionSchemeBehavior";

		// Token: 0x04006863 RID: 26723
		internal const string strInitSettingKeyGuestSharingUIEnabled = "GuestSharingUIEnabled";

		// Token: 0x04006864 RID: 26724
		internal const string strInitSettingKeyFarmNameIdentifier = "FarmNameIdentifier";

		// Token: 0x04006865 RID: 26725
		internal const string strInitSettingKeyDiagnosticsULSLocation = "DiagnosticsULSLocation";

		// Token: 0x04006866 RID: 26726
		internal const string strInitSettingKeyDiagnosticsLogCutInterval = "DiagnosticsLogCutInterval";

		// Token: 0x04006867 RID: 26727
		internal const string strInitSettingKeyDiagnosticsEventLogFloodProtectionEnabled = "DiagnosticsEventLogFloodProtectionEnabled";

		// Token: 0x04006868 RID: 26728
		internal const string strInitSettingKeyDiagnosticsLogMaxDiskSpaceUsageEnabled = "DiagnosticsLogMaxDiskSpaceUsageEnabled";

		// Token: 0x04006869 RID: 26729
		internal const string strInitSettingKeyDiagnosticsLogDiskSpaceUsageGB = "DiagnosticsLogDiskSpaceUsageGB";

		// Token: 0x0400686A RID: 26730
		internal const string strInitSettingKeyDiagnosticsMemoryHeapSizes = "DiagnosticsMemoryHeapSizes";

		// Token: 0x0400686B RID: 26731
		internal const string strInitSettingKeyRecycleBinRetentionPeriod = "RecycleBinRetentionPeriod";

		// Token: 0x0400686C RID: 26732
		internal const string strInitSettingKeySecondStageRecycleBinQuota = "SecondStageRecycleBinQuota";

		// Token: 0x0400686D RID: 26733
		internal const string strInitSettingKeyBrowserCEIPEnabled = "BrowserCEIPEnabled";

		// Token: 0x0400686E RID: 26734
		internal const string strInitSettingKeyErrorReportingEnabled = "ErrorReportingEnabled";

		// Token: 0x0400686F RID: 26735
		internal const string strInitSettingKeyDownloadErrorReportingUpdates = "DownloadErrorReportingUpdates";

		// Token: 0x04006870 RID: 26736
		internal const string strInitSettingKeyErrorReportingAutomaticUpload = "ErrorReportingAutomaticUpload";

		// Token: 0x04006871 RID: 26737
		internal const string strInitSettingKeyClientPerformanceMeasurementEnabled = "ClientPerformanceMeasurementEnabled";

		// Token: 0x04006872 RID: 26738
		internal const string strInitSettingKeyEnableExchangeOnlineDomain = "EnableExchangeOnlineDomain";

		// Token: 0x04006873 RID: 26739
		internal const string strInitSettingKeyEnableExchangeOnlineUserPhotoImport = "EnableExchangeOnlineUserPhotoImport";

		// Token: 0x04006874 RID: 26740
		internal const string strInitSettingsKeyCentralAdminNTLM = "CentralAdminNTLM";

		// Token: 0x04006875 RID: 26741
		internal const string strInitSettingKeyULSMaxLoggingGapInMilliseconds = "ULSMaxLoggingGapInMilliseconds";

		// Token: 0x04006876 RID: 26742
		internal const string strInitSettingKeyULSExpandForcedMessages = "ULSExpandForcedMessages";

		// Token: 0x04006877 RID: 26743
		internal const string strInitSettingKeyULSExpandCachedMessages = "ULSExpandCachedMessages";

		// Token: 0x04006878 RID: 26744
		internal const string strInitSettingKeyHstsEnabled = "HttpStrictTransportSecurityEnabled";

		// Token: 0x04006879 RID: 26745
		internal const string strInitSettingKeyHstsMaxAge = "HttpStrictTransportSecurityMaxAge";

		// Token: 0x0400687A RID: 26746
		internal const string strInitSettingKeyDiagnosticsDistributedCacheCounters = "DiagnosticsDistributedCacheCounters";

		// Token: 0x0400687B RID: 26747
		internal const string strInitSettingKeyDiagnosticsProcessCPUCounters = "DiagnosticsProcessCPUCounters";

		// Token: 0x0400687C RID: 26748
		internal const string strUpgradeReminderDelay = "UpgradeReminderDelay";

		// Token: 0x0400687D RID: 26749
		internal const string strChangeLogRetentionPeriod = "ChangeLogRetentionPeriod";

		// Token: 0x0400687E RID: 26750
		internal const string strInitSettingKeyMaximumFileSize = "MaximumFileSize";

		// Token: 0x0400687F RID: 26751
		internal const string strCreateServiceApplicationUsage = "CreateServiceApplicationUsage";

		// Token: 0x04006880 RID: 26752
		internal const string strSharedServiceApplicationPoolName = "SharedServiceApplicationPoolName";

		// Token: 0x04006881 RID: 26753
		internal const string strUsageServiceLogDir = "UsageServiceLogDir";

		// Token: 0x04006882 RID: 26754
		internal const string strUsageServiceLogMaxSpaceGB = "UsageServiceLogMaxSpaceGB";

		// Token: 0x04006883 RID: 26755
		internal const string strUsageServiceLogCutTime = "UsageServiceLogCutTime";

		// Token: 0x04006884 RID: 26756
		internal const string strUsageProvidersToEnable = "UsageProvidersToEnable";

		// Token: 0x04006885 RID: 26757
		internal const string strUsageProvidersToSetMaxTotalSize = "UsageProvidersToSetMaxTotalSize";

		// Token: 0x04006886 RID: 26758
		internal const string strUsageProvidersMaxTotalSizeInBytes = "UsageProvidersMaxTotalSizeInBytes";

		// Token: 0x04006887 RID: 26759
		internal const string strSQLAzureLocationProperty = "SQL_SQLAzureEndpoint";

		// Token: 0x04006888 RID: 26760
		internal const string strRootFolder = "RootFolder";

		// Token: 0x04006889 RID: 26761
		internal const string strCtype = "ctype";

		// Token: 0x0400688A RID: 26762
		internal const string strSourceUrl = "Source";

		// Token: 0x0400688B RID: 26763
		internal const string strLoginAsDifferentUser = "loginasanotheruser";

		// Token: 0x0400688C RID: 26764
		internal const string strCorrelationIdUrl = "correlation";

		// Token: 0x0400688D RID: 26765
		internal const string strRemoteSiteId = "RemoteSiteId";

		// Token: 0x0400688E RID: 26766
		internal const string strRemoteWebId = "RemoteWebId";

		// Token: 0x0400688F RID: 26767
		internal const string strRemoteFolderId = "RemoteFolderId";

		// Token: 0x04006890 RID: 26768
		internal const string strMPPrefix = "MPPrefix";

		// Token: 0x04006891 RID: 26769
		internal const string strGroupSiteUrl = "GroupSiteUrl";

		// Token: 0x04006892 RID: 26770
		internal const string strGroupId = "GroupId";

		// Token: 0x04006893 RID: 26771
		private const string strReturnUrlDefaultValue = "ReturnUrl";

		// Token: 0x04006894 RID: 26772
		private const string strReturnUrlAspnetConfigurationKey = "aspnet:FormsAuthReturnUrlVar";

		// Token: 0x04006895 RID: 26773
		internal const string strInternalDelimiter = ";#";

		// Token: 0x04006896 RID: 26774
		internal const string strInternalSubDelimiter = ",#";

		// Token: 0x04006897 RID: 26775
		internal const string strUnknownUserId = "-1";

		// Token: 0x04006898 RID: 26776
		internal const string strUnknownUserPrefix = "-1;#";

		// Token: 0x04006899 RID: 26777
		internal const int UnknownUserId = -1;

		// Token: 0x0400689A RID: 26778
		internal const string strSecretFieldValue = "***";

		// Token: 0x0400689B RID: 26779
		internal const string strMobileFieldSeparator = ", ";

		// Token: 0x0400689C RID: 26780
		internal const string strMobileFieldValueSeparator = "; ";

		// Token: 0x0400689D RID: 26781
		internal const string strClaimsAuthRoleProviderName = "c";

		// Token: 0x0400689E RID: 26782
		internal const string strClaimsAuthMembershipProviderName = "i";

		// Token: 0x0400689F RID: 26783
		internal const int i_ProviderName = 50;

		// Token: 0x040068A0 RID: 26784
		internal const int i_UserAccountName = 249;

		// Token: 0x040068A1 RID: 26785
		internal const int i_UserLogin = 251;

		// Token: 0x040068A2 RID: 26786
		internal const int i_UserEmail = 255;

		// Token: 0x040068A3 RID: 26787
		internal const int i_UserName = 255;

		// Token: 0x040068A4 RID: 26788
		internal const int i_UserMobilePhone = 127;

		// Token: 0x040068A5 RID: 26789
		internal const int i_UserNotes = 1023;

		// Token: 0x040068A6 RID: 26790
		internal const int i_GroupName = 255;

		// Token: 0x040068A7 RID: 26791
		internal const int i_GroupDescription = 512;

		// Token: 0x040068A8 RID: 26792
		internal const int i_Guid = 38;

		// Token: 0x040068A9 RID: 26793
		internal const int i_ViewTitle = 255;

		// Token: 0x040068AA RID: 26794
		internal const string DefaultWikiPageLibFolder = "SitePages";

		// Token: 0x040068AB RID: 26795
		internal const string DefaultWikiFileLibFolder = "SiteAssets";

		// Token: 0x040068AC RID: 26796
		internal const int defaultDiffLimit = 1500;

		// Token: 0x040068AD RID: 26797
		internal const int versionDiffUpperLimit = 5000;

		// Token: 0x040068AE RID: 26798
		internal const string strRoleName = "RoleName";

		// Token: 0x040068AF RID: 26799
		internal const int DefaultSequenceNumber = 2147483647;

		// Token: 0x040068B0 RID: 26800
		internal const string asyncRedirectLocationKey = "System.Web.UI.PageRequestManager:AsyncPostBackRedirectLocation";

		// Token: 0x040068B1 RID: 26801
		internal const string DownloadPage = "download.aspx";

		// Token: 0x040068B2 RID: 26802
		internal const string DownloadPageUniqueIdQueryPara = "UniqueId";

		// Token: 0x040068B3 RID: 26803
		internal const SPBasePermissions DefaultWebAnonRights = SPBasePermissions.ViewListItems | SPBasePermissions.ViewVersions | SPBasePermissions.Open | SPBasePermissions.ViewPages;

		// Token: 0x040068B4 RID: 26804
		internal const SPBasePermissions MeetingUpdateRightsForInheritedWeb = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ManageSubwebs;

		// Token: 0x040068B5 RID: 26805
		internal const SPBasePermissions MeetingUpdateRightsForUniqueWeb = SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.ManageWeb;

		// Token: 0x040068B6 RID: 26806
		private static readonly Guid SendPolicyFlagsForOriginatingUserKillSwitch = new Guid("58afc8d8-6d95-434e-9434-9d96da541953");

		// Token: 0x040068B7 RID: 26807
		private static readonly Guid SendOtherPolicyFlagsWhenBypassPresent = new Guid("51b8b440-91a2-4b14-b16d-d90bf349e5c9");

		// Token: 0x040068B8 RID: 26808
		private static string[] s_strReservedWebNames = new string[] { "/wpresources" };

		// Token: 0x040068B9 RID: 26809
		private static string[] s_strReservedWebNamesCreate = new string[]
		{
			"/con", "/prn", "/aux", "/nul", "/com1", "/com2", "/com3", "/com4", "/com5", "/com6",
			"/com7", "/com8", "/com9", "/lpt1", "/lpt2", "/lpt3", "/lpt4", "/lpt5", "/lpt6", "/lpt7",
			"/lpt8", "/lpt9"
		};

		// Token: 0x040068BA RID: 26810
		private static object s_StrReturnUrlLock = new object();

		// Token: 0x040068BB RID: 26811
		private static string s_StrReturnUrl = null;

		// Token: 0x040068BC RID: 26812
		private static volatile SPWorkflowManager m_workflowManager = null;

		// Token: 0x0200119D RID: 4509
		internal struct HttpRequestInfo
		{
			// Token: 0x0600B585 RID: 46469 RVA: 0x0048F757 File Offset: 0x0048D957
			internal HttpRequestInfo(string requestMethod, string canary, uint flags)
			{
				this.requestMethod = requestMethod;
				this.canary = canary;
				this.flags = flags;
			}

			// Token: 0x040068BD RID: 26813
			internal string requestMethod;

			// Token: 0x040068BE RID: 26814
			internal string canary;

			// Token: 0x040068BF RID: 26815
			internal uint flags;
		}

		// Token: 0x0200119E RID: 4510
		internal static class SearchXMLHelper
		{
			// Token: 0x0600B586 RID: 46470 RVA: 0x0048F770 File Offset: 0x0048D970
			internal static void WriteIndexedProperties(XmlWriter w, ISet<string> keys, Hashtable properties)
			{
				w.WriteStartElement("IndexedProperties");
				foreach (string text in keys)
				{
					w.WriteStartElement("Property");
					w.WriteAttributeString("Name", text);
					object obj = properties[text];
					string text2 = "";
					string text3 = "";
					if (obj != null)
					{
						text2 = obj.GetType().ToString();
						if (obj is DateTime)
						{
							text3 = ((DateTime)obj).ToString("u", CultureInfo.InvariantCulture);
						}
						else if (obj is int)
						{
							text3 = ((int)obj).ToString(CultureInfo.InvariantCulture);
						}
						else
						{
							text3 = obj.ToString();
						}
					}
					w.WriteAttributeString("Type", text2);
					w.WriteAttributeString("Value", text3);
					w.WriteEndElement();
				}
				w.WriteEndElement();
			}

			// Token: 0x040068C0 RID: 26816
			internal const uint s_MaxItems = 4000U;

			// Token: 0x040068C1 RID: 26817
			internal const uint s_MaxActiveSPRequests = 50U;

			// Token: 0x040068C2 RID: 26818
			internal const long s_MaxChangesToFetch = 500L;

			// Token: 0x040068C3 RID: 26819
			internal const uint s_MaxItemsPerIdQuery = 15U;

			// Token: 0x040068C4 RID: 26820
			internal const int s_DisconnectionCheckInterval = 500;

			// Token: 0x040068C5 RID: 26821
			internal const string s_AccessPolicy = "AccessPolicy";

			// Token: 0x040068C6 RID: 26822
			internal const string s_VirtualServer = "VirtualServer";

			// Token: 0x040068C7 RID: 26823
			internal const string s_Metadata = "Metadata";

			// Token: 0x040068C8 RID: 26824
			internal const string s_IndexedProperties = "IndexedProperties";

			// Token: 0x040068C9 RID: 26825
			internal const string s_Property = "Property";

			// Token: 0x040068CA RID: 26826
			internal const string s_ChangeId = "ChangeId";

			// Token: 0x040068CB RID: 26827
			internal const string s_EventId = "EventId";

			// Token: 0x040068CC RID: 26828
			internal const string s_ChangeTime = "ChangeTime";

			// Token: 0x040068CD RID: 26829
			internal const string s_GetChangesResult = "GetChangesResult";

			// Token: 0x040068CE RID: 26830
			internal const string s_GetChangesFromPartialChangeResult = "GetChangesFromPartialChangeResult";

			// Token: 0x040068CF RID: 26831
			internal const string s_ContentDatabases = "ContentDatabases";

			// Token: 0x040068D0 RID: 26832
			internal const string s_ContentDatabase = "ContentDatabase";

			// Token: 0x040068D1 RID: 26833
			internal const string s_ContentDatabaseId = "ContentDatabaseId";

			// Token: 0x040068D2 RID: 26834
			internal const string s_Servers = "Servers";

			// Token: 0x040068D3 RID: 26835
			internal const string s_Server = "Server";

			// Token: 0x040068D4 RID: 26836
			internal const string s_Sites = "Sites";

			// Token: 0x040068D5 RID: 26837
			internal const string s_Site = "Site";

			// Token: 0x040068D6 RID: 26838
			internal const string s_SiteId = "SiteId";

			// Token: 0x040068D7 RID: 26839
			internal const string s_ChangeType = "ChangeType";

			// Token: 0x040068D8 RID: 26840
			internal const string s_ObjectId = "ObjectId";

			// Token: 0x040068D9 RID: 26841
			internal const string s_ParentId = "ParentId";

			// Token: 0x040068DA RID: 26842
			internal const string s_URL = "URL";

			// Token: 0x040068DB RID: 26843
			internal const string s_URLZone = "URLZone";

			// Token: 0x040068DC RID: 26844
			internal const string s_URLIsHostHeader = "URLIsHostHeader";

			// Token: 0x040068DD RID: 26845
			internal const string s_MoreChanges = "MoreChanges";

			// Token: 0x040068DE RID: 26846
			internal const string s_StartChangeId = "StartChangeId";

			// Token: 0x040068DF RID: 26847
			internal const string s_EndChangeId = "EndChangeId";

			// Token: 0x040068E0 RID: 26848
			internal const string s_LastModified = "LastModified";

			// Token: 0x040068E1 RID: 26849
			internal const string s_Created = "Created";

			// Token: 0x040068E2 RID: 26850
			internal const string s_PortalURL = "PortalURL";

			// Token: 0x040068E3 RID: 26851
			internal const string s_UserProfileGUID = "UserProfileGUID";

			// Token: 0x040068E4 RID: 26852
			internal const string s_RootWebId = "RootWebId";

			// Token: 0x040068E5 RID: 26853
			internal const string s_Groups = "Groups";

			// Token: 0x040068E6 RID: 26854
			internal const string s_Group = "Group";

			// Token: 0x040068E7 RID: 26855
			internal const string s_GroupId = "GroupId";

			// Token: 0x040068E8 RID: 26856
			internal const string s_Webs = "Webs";

			// Token: 0x040068E9 RID: 26857
			internal const string s_Web = "Web";

			// Token: 0x040068EA RID: 26858
			internal const string s_WebId = "WebId";

			// Token: 0x040068EB RID: 26859
			internal const string s_Item = "Item";

			// Token: 0x040068EC RID: 26860
			internal const string s_Users = "Users";

			// Token: 0x040068ED RID: 26861
			internal const string s_ID = "ID";

			// Token: 0x040068EE RID: 26862
			internal const string s_Version = "Version";

			// Token: 0x040068EF RID: 26863
			internal const string s_Title = "Title";

			// Token: 0x040068F0 RID: 26864
			internal const string s_DefaultTitle = "DefaultTitle";

			// Token: 0x040068F1 RID: 26865
			internal const string s_Description = "Description";

			// Token: 0x040068F2 RID: 26866
			internal const string s_LogoURL = "LogoURL";

			// Token: 0x040068F3 RID: 26867
			internal const string s_LogoDescription = "LogoDescription";

			// Token: 0x040068F4 RID: 26868
			internal const string s_Author = "Author";

			// Token: 0x040068F5 RID: 26869
			internal const string s_Language = "Language";

			// Token: 0x040068F6 RID: 26870
			internal const string s_CRC = "CRC";

			// Token: 0x040068F7 RID: 26871
			internal const string s_NoIndex = "NoIndex";

			// Token: 0x040068F8 RID: 26872
			internal const string s_CrawlNonDefaultViews = "CrawlNonDefaultViews";

			// Token: 0x040068F9 RID: 26873
			internal const string s_UseFormsForDisplay = "UseFormsForDisplay";

			// Token: 0x040068FA RID: 26874
			internal const string s_DefaultHomePage = "DefaultHomePage";

			// Token: 0x040068FB RID: 26875
			internal const string s_DefaultHomePageListId = "DefaultHomePageListId";

			// Token: 0x040068FC RID: 26876
			internal const string s_DefaultHomePageItemId = "DefaultHomePageItemId";

			// Token: 0x040068FD RID: 26877
			internal const string s_DefaultHomePageScopeId = "DefaultHomePageScopeId";

			// Token: 0x040068FE RID: 26878
			internal const string s_WebTemplate = "WebTemplate";

			// Token: 0x040068FF RID: 26879
			internal const string s_SiteTemplate = "SiteTemplate";

			// Token: 0x04006900 RID: 26880
			internal const string s_SiteTemplateId = "SiteTemplateId";

			// Token: 0x04006901 RID: 26881
			internal const string s_UIVersion = "UIVersion";

			// Token: 0x04006902 RID: 26882
			internal const string s_ExternalSecurity = "ExternalSecurity";

			// Token: 0x04006903 RID: 26883
			internal const string s_ScopeID = "ScopeID";

			// Token: 0x04006904 RID: 26884
			internal const string s_Scope = "Scope";

			// Token: 0x04006905 RID: 26885
			internal const string s_InheritedSecurity = "InheritedSecurity";

			// Token: 0x04006906 RID: 26886
			internal const string s_AllowAnonymousAccess = "AllowAnonymousAccess";

			// Token: 0x04006907 RID: 26887
			internal const string s_AnonymousViewListItems = "AnonymousViewListItems";

			// Token: 0x04006908 RID: 26888
			internal const string s_AnonymousPermMask = "AnonymousPermMask";

			// Token: 0x04006909 RID: 26889
			internal const string s_AnonymousPermMaskRaw = "AnonymousPermMaskRaw";

			// Token: 0x0400690A RID: 26890
			internal const string s_ACL = "ACL";

			// Token: 0x0400690B RID: 26891
			internal const string s_Lists = "Lists";

			// Token: 0x0400690C RID: 26892
			internal const string s_List = "List";

			// Token: 0x0400690D RID: 26893
			internal const string s_ListId = "ListId";

			// Token: 0x0400690E RID: 26894
			internal const string s_BaseType = "BaseType";

			// Token: 0x0400690F RID: 26895
			internal const string s_BaseTemplate = "BaseTemplate";

			// Token: 0x04006910 RID: 26896
			internal const string s_DefaultViewUrl = "DefaultViewUrl";

			// Token: 0x04006911 RID: 26897
			internal const string s_DefaultViewItemUrl = "DefaultViewItemUrl";

			// Token: 0x04006912 RID: 26898
			internal const string s_RootFolder = "RootFolder";

			// Token: 0x04006913 RID: 26899
			internal const string s_RootFolderId = "RootFolderId";

			// Token: 0x04006914 RID: 26900
			internal const string s_ItemCount = "ItemCount";

			// Token: 0x04006915 RID: 26901
			internal const string s_ReadSecurity = "ReadSecurity";

			// Token: 0x04006916 RID: 26902
			internal const string s_Schema = "Schema";

			// Token: 0x04006917 RID: 26903
			internal const string s_Field = "Field";

			// Token: 0x04006918 RID: 26904
			internal const string s_Name = "Name";

			// Token: 0x04006919 RID: 26905
			internal const string s_Value = "Value";

			// Token: 0x0400691A RID: 26906
			internal const string s_Type = "Type";

			// Token: 0x0400691B RID: 26907
			internal const string s_TypeAsString = "TypeAsString";

			// Token: 0x0400691C RID: 26908
			internal const string s_SourceId = "SourceId";

			// Token: 0x0400691D RID: 26909
			internal const string s_Indexed = "Indexed";

			// Token: 0x0400691E RID: 26910
			internal const string s_FPFolder = "FPFolder";

			// Token: 0x0400691F RID: 26911
			internal const string s_Folders = "Folders";

			// Token: 0x04006920 RID: 26912
			internal const string s_Folder = "Folder";

			// Token: 0x04006921 RID: 26913
			internal const string s_Files = "Files";

			// Token: 0x04006922 RID: 26914
			internal const string s_File = "File";

			// Token: 0x04006923 RID: 26915
			internal const string s_Count = "Count";

			// Token: 0x04006924 RID: 26916
			internal const string s_Attachment = "Attachment";

			// Token: 0x04006925 RID: 26917
			internal const string s_Views = "Views";

			// Token: 0x04006926 RID: 26918
			internal const string s_View = "View";

			// Token: 0x04006927 RID: 26919
			internal const string s_SiteSubscriptionId = "SiteSubscriptionId";

			// Token: 0x04006928 RID: 26920
			internal const string s_IsSurveyQuestion = "IsSurveyQuestion";

			// Token: 0x04006929 RID: 26921
			internal const string s_IsRichText = "IsRichText";

			// Token: 0x0400692A RID: 26922
			internal const string s_AllowedInRoot = "AllowedInRoot";

			// Token: 0x0400692B RID: 26923
			internal const string s_LastItemIdOnPage = "LastItemIdOnPage";

			// Token: 0x0400692C RID: 26924
			internal const string s_IsMultiValued = "IsMultiValued";

			// Token: 0x0400692D RID: 26925
			internal const string s_IRMSupportedTypes = "IRMSupportedTypes";

			// Token: 0x0400692E RID: 26926
			internal const string s_IsIRMProtected = "IsIRMProtected";

			// Token: 0x0400692F RID: 26927
			internal const string s_IRMPolicyTitle = "IRMPolicyTitle";

			// Token: 0x04006930 RID: 26928
			internal const string s_WebApplicationId = "WebApplicationId";

			// Token: 0x04006931 RID: 26929
			internal const string s_ShareByEmailEnabled = "ShareByEmailEnabled";

			// Token: 0x04006932 RID: 26930
			internal const string s_DomainList = "DomainList";

			// Token: 0x04006933 RID: 26931
			internal const string s_RestrictedToRegion = "RestrictedToRegion";

			// Token: 0x04006934 RID: 26932
			internal const string s_ComplianceAttribute = "ComplianceAttribute";

			// Token: 0x04006935 RID: 26933
			internal const string s_UpdateSecurity = "UpdateSecurity";

			// Token: 0x04006936 RID: 26934
			internal const string s_UpdateSecurityWithinScope = "UpdateSecurityWithinScope";

			// Token: 0x04006937 RID: 26935
			internal const string s_DepartmentId = "DepartmentId";

			// Token: 0x04006938 RID: 26936
			internal const string s_IsDeletedForMigration = "IsDeletedForMigration";

			// Token: 0x04006939 RID: 26937
			internal const string s_GeoLocation = "GeoLocation";

			// Token: 0x0400693A RID: 26938
			internal const string s_DoNotCrawl = "DoNotCrawl";

			// Token: 0x0400693B RID: 26939
			internal const string s_IsDeepChange = "IsDeepChange";

			// Token: 0x0400693C RID: 26940
			internal const string s_IsHubSite = "IsHubSite";

			// Token: 0x0400693D RID: 26941
			internal const string s_IsUserChange = "IsUserChange";
		}

		// Token: 0x0200119F RID: 4511
		internal class FieldNames
		{
			// Token: 0x0400693E RID: 26942
			internal const string strID = "ID";

			// Token: 0x0400693F RID: 26943
			internal const string strUniqueId = "UniqueId";

			// Token: 0x04006940 RID: 26944
			internal const string strProgId = "ProgId";

			// Token: 0x04006941 RID: 26945
			internal const string strScopeId = "ScopeId";

			// Token: 0x04006942 RID: 26946
			internal const string strClientId = "ClientId";

			// Token: 0x04006943 RID: 26947
			internal const string strTitle = "Title";

			// Token: 0x04006944 RID: 26948
			internal const string strName = "Name";

			// Token: 0x04006945 RID: 26949
			internal const string strBaseName = "BaseName";

			// Token: 0x04006946 RID: 26950
			internal const string strBody = "Body";

			// Token: 0x04006947 RID: 26951
			internal const string strFileRef = "FileRef";

			// Token: 0x04006948 RID: 26952
			internal const string strFileLeafRef = "FileLeafRef";

			// Token: 0x04006949 RID: 26953
			internal const string strFileDirRef = "FileDirRef";

			// Token: 0x0400694A RID: 26954
			internal const string strLinkFilename = "LinkFilename";

			// Token: 0x0400694B RID: 26955
			internal const string strLinkFilenameNoMenu = "LinkFilenameNoMenu";

			// Token: 0x0400694C RID: 26956
			internal const string strNameOrTitle = "NameOrTitle";

			// Token: 0x0400694D RID: 26957
			internal const string strURL = "URL";

			// Token: 0x0400694E RID: 26958
			internal const string strURLwMenu = "URLwMenu";

			// Token: 0x0400694F RID: 26959
			internal const string strFSObjType = "FSObjType";

			// Token: 0x04006950 RID: 26960
			internal const string strAttachments = "Attachments";

			// Token: 0x04006951 RID: 26961
			internal const string strCopySource = "_CopySource";

			// Token: 0x04006952 RID: 26962
			internal const string strHasCopies = "_HasCopyDestinations";

			// Token: 0x04006953 RID: 26963
			internal const string strPermMask = "PermMask";

			// Token: 0x04006954 RID: 26964
			internal const string strUIVersion = "_UIVersion";

			// Token: 0x04006955 RID: 26965
			internal const string strHTMLFileType = "HTML_x0020_File_x0020_Type";

			// Token: 0x04006956 RID: 26966
			internal const string strFileType = "File_x0020_Type";

			// Token: 0x04006957 RID: 26967
			internal const string strCreatedDate = "Created_x0020_Date";

			// Token: 0x04006958 RID: 26968
			internal const string strModifiedDate = "Last_x0020_Modified";

			// Token: 0x04006959 RID: 26969
			internal const string strOverlayIcon = "IconOverlay";

			// Token: 0x0400695A RID: 26970
			internal const string strContentTypeId = "ContentTypeId";

			// Token: 0x0400695B RID: 26971
			internal const string strContentType = "ContentType";

			// Token: 0x0400695C RID: 26972
			internal const string strNotes = "Notes";

			// Token: 0x0400695D RID: 26973
			internal const string strSipAddress = "SipAddress";

			// Token: 0x0400695E RID: 26974
			internal const string strJobTitle = "JobTitle";

			// Token: 0x0400695F RID: 26975
			internal const string strDepartment = "Department";

			// Token: 0x04006960 RID: 26976
			internal const string strTaskGroup = "TaskGroup";

			// Token: 0x04006961 RID: 26977
			internal const string strEmailSender = "EmailSender";

			// Token: 0x04006962 RID: 26978
			internal const string strEMail = "EMail";

			// Token: 0x04006963 RID: 26979
			internal const string strFirstName = "FirstName";

			// Token: 0x04006964 RID: 26980
			internal const string strCompany = "Company";

			// Token: 0x04006965 RID: 26981
			internal const string strModerationStatus = "_ModerationStatus";

			// Token: 0x04006966 RID: 26982
			internal const string strModerationComments = "_ModerationComments";

			// Token: 0x04006967 RID: 26983
			internal const string strMobilePhone = "MobilePhone";

			// Token: 0x04006968 RID: 26984
			internal const string strWikiField = "WikiField";

			// Token: 0x04006969 RID: 26985
			internal const string strParticipantsPicker = "ParticipantsPicker";

			// Token: 0x0400696A RID: 26986
			internal const string strResource = "Facilities";

			// Token: 0x0400696B RID: 26987
			internal const string strLinkTitle = "LinkTitle";

			// Token: 0x0400696C RID: 26988
			internal const string strLinkTitleNoMenu = "LinkTitleNoMenu";

			// Token: 0x0400696D RID: 26989
			internal const string strRecurrenceData = "RecurrenceData";

			// Token: 0x0400696E RID: 26990
			internal const string strRecurrenceID = "RecurrenceID";

			// Token: 0x0400696F RID: 26991
			internal const string strfRecurrence = "fRecurrence";

			// Token: 0x04006970 RID: 26992
			internal const string strfAllDayEvent = "fAllDayEvent";

			// Token: 0x04006971 RID: 26993
			internal const string strMasterSeriesItemID = "MasterSeriesItemID";

			// Token: 0x04006972 RID: 26994
			internal const string strLevel = "_Level";

			// Token: 0x04006973 RID: 26995
			internal const string strEdit = "Edit";

			// Token: 0x04006974 RID: 26996
			internal const string strOrder = "Order";

			// Token: 0x04006975 RID: 26997
			internal const string strParentID = "ParentID";

			// Token: 0x04006976 RID: 26998
			internal const string strSelectTitle = "SelectTitle";

			// Token: 0x04006977 RID: 26999
			internal const string strFileSize = "File_x0020_Size";

			// Token: 0x04006978 RID: 27000
			internal const string strMetaInfo = "MetaInfo";

			// Token: 0x04006979 RID: 27001
			internal const string strIsCheckedoutToLocal = "IsCheckedoutToLocal";

			// Token: 0x0400697A RID: 27002
			internal const string strDocConcurrencyNumber = "DocConcurrencyNumber";

			// Token: 0x0400697B RID: 27003
			internal const string strDocVersion = "owshiddenversion";

			// Token: 0x0400697C RID: 27004
			internal const string strDocParentId = "ParentUniqueId";

			// Token: 0x0400697D RID: 27005
			internal const string strStreamHash = "StreamHash";

			// Token: 0x0400697E RID: 27006
			internal const string strItemChildCount = "ItemChildCount";

			// Token: 0x0400697F RID: 27007
			internal const string strFolderChildCount = "FolderChildCount";

			// Token: 0x04006980 RID: 27008
			internal const string strRelatedItems = "RelatedItems";

			// Token: 0x04006981 RID: 27009
			internal const string strRestricted = "Restricted";

			// Token: 0x04006982 RID: 27010
			internal const string strSharedWithUsers = "SharedWithUsers";

			// Token: 0x04006983 RID: 27011
			internal const string strSharedWithDetails = "SharedWithDetails";

			// Token: 0x04006984 RID: 27012
			internal const string strSharingHintHash = "SharingHintHash";

			// Token: 0x04006985 RID: 27013
			internal const string strOriginatorId = "OriginatorId";

			// Token: 0x04006986 RID: 27014
			internal const string strLastSharedByUser = "LastSharedByUser";

			// Token: 0x04006987 RID: 27015
			internal const string strLastSharedByTime = "LastSharedByTime";

			// Token: 0x04006988 RID: 27016
			internal const string strNoExecute = "NoExecute";

			// Token: 0x04006989 RID: 27017
			internal const string strHashtags = "_STS_x0020_Hashtags";

			// Token: 0x0400698A RID: 27018
			internal const string strAppliedHashtags = "_STS_x0020_AppliedHashtags";

			// Token: 0x0400698B RID: 27019
			internal const string strContentVersion = "ContentVersion";

			// Token: 0x0400698C RID: 27020
			internal const string strFileSizeDisplay = "FileSizeDisplay";

			// Token: 0x0400698D RID: 27021
			internal const string strComplianceTag = "_ComplianceTag";

			// Token: 0x0400698E RID: 27022
			internal const string strComplianceFlags = "_ComplianceFlags";

			// Token: 0x0400698F RID: 27023
			internal const string strComplianceTagUserId = "_ComplianceTagUserId";

			// Token: 0x04006990 RID: 27024
			internal const string strComplianceTagWrittenTime = "_ComplianceTagWrittenTime";

			// Token: 0x04006991 RID: 27025
			internal const string strBSN = "BSN";

			// Token: 0x04006992 RID: 27026
			internal const string strCheckedOutUserId = "CheckedOutUserId";

			// Token: 0x04006993 RID: 27027
			internal const string strCheckedOutTitle = "CheckedOutTitle";

			// Token: 0x04006994 RID: 27028
			internal const string strSMTotalSize = "SMTotalSize";

			// Token: 0x04006995 RID: 27029
			internal const string strSMTotalFileStreamSize = "SMTotalFileStreamSize";

			// Token: 0x04006996 RID: 27030
			internal const string strAccessPolicy = "AccessPolicy";

			// Token: 0x04006997 RID: 27031
			internal const string strListSchemaVersion = "_ListSchemaVersion";

			// Token: 0x04006998 RID: 27032
			internal const string strDirty = "_Dirty";

			// Token: 0x04006999 RID: 27033
			internal const string strParsable = "_Parsable";

			// Token: 0x0400699A RID: 27034
			internal const string strStubFile = "_StubFile";

			// Token: 0x0400699B RID: 27035
			internal const string strMediaServiceMetadata = "MediaServiceMetadata";

			// Token: 0x0400699C RID: 27036
			internal const string strMediaServiceFastMetadata = "MediaServiceFastMetadata";

			// Token: 0x0400699D RID: 27037
			internal const string strVirusStatus = "_VirusStatus";

			// Token: 0x0400699E RID: 27038
			internal const string strVirusVendorID = "_VirusVendorID";

			// Token: 0x0400699F RID: 27039
			internal const string strVirusInfo = "_VirusInfo";

			// Token: 0x040069A0 RID: 27040
			internal const string strOtherMail = "OtherMail";

			// Token: 0x040069A1 RID: 27041
			internal const string strPrincipalCount = "PrincipalCount";

			// Token: 0x040069A2 RID: 27042
			internal const string strCommentCount = "_CommentCount";

			// Token: 0x040069A3 RID: 27043
			internal const string strLikeCount = "_LikeCount";

			// Token: 0x040069A4 RID: 27044
			internal const string strCommentFlags = "_CommentFlags";
		}

		// Token: 0x020011A0 RID: 4512
		internal enum DelimiterType
		{
			// Token: 0x040069A6 RID: 27046
			Internal,
			// Token: 0x040069A7 RID: 27047
			InternalSub
		}

		// Token: 0x020011A1 RID: 4513
		internal enum Schema
		{
			// Token: 0x040069A9 RID: 27049
			Fields,
			// Token: 0x040069AA RID: 27050
			Views,
			// Token: 0x040069AB RID: 27051
			Forms,
			// Token: 0x040069AC RID: 27052
			ListTemplates,
			// Token: 0x040069AD RID: 27053
			DocumentTemplates = 5
		}
	}
}
