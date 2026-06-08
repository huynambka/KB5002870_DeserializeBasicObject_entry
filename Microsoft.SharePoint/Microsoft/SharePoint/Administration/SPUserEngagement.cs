using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A47 RID: 2631
	public static class SPUserEngagement
	{
		// Token: 0x06006DE0 RID: 28128 RVA: 0x003372D8 File Offset: 0x003354D8
		public static void WriteLog(string engagementName, Dictionary<string, object> properties = null)
		{
			SPUserEngagement.WriteLogInternal(engagementName, properties, SPLogType.Engagement, null, "UserEngagement");
		}

		// Token: 0x06006DE1 RID: 28129 RVA: 0x003372FC File Offset: 0x003354FC
		public static void WriteLog(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties = null)
		{
			try
			{
				SPUserEngagement.AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, properties, SPLogType.Engagement.ToString(), null, "UserEngagement", false, null, false, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5793224U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLog({0}, {1}, {2}, {3}) Error message: {4}", new object[] { engagementName, userLogin, siteSubscriptionId, properties, ex });
			}
		}

		// Token: 0x06006DE2 RID: 28130 RVA: 0x0033737C File Offset: 0x0033557C
		public static void WriteDiagnosticEvent(string eventName, Dictionary<string, object> properties = null)
		{
			SPUserEngagement.WriteLogInternal(eventName, properties, SPLogType.Diagnostic, null, "UserEngagement");
		}

		// Token: 0x06006DE3 RID: 28131 RVA: 0x0033739F File Offset: 0x0033559F
		public static void WriteLogInternal(string engagementName, Dictionary<string, object> properties, SPLogType logType, long? duration, string source)
		{
			SPUserEngagement.WriteLogInternal(engagementName, null, Guid.Empty, properties, logType, duration, source);
		}

		// Token: 0x06006DE4 RID: 28132 RVA: 0x003373B2 File Offset: 0x003355B2
		public static void WriteLogInternal(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties, SPLogType logType, long? duration, string source)
		{
			SPUserEngagement.WriteLogInternal(engagementName, userLogin, siteSubscriptionId, properties, logType, duration, source, null);
		}

		// Token: 0x06006DE5 RID: 28133 RVA: 0x003373C4 File Offset: 0x003355C4
		public static void WriteLogInternal(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties, SPLogType logType, long? duration, string source, string userAgent)
		{
			try
			{
				SPUserEngagement.AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, properties, logType.ToString(), duration, source, false, null, false, userAgent, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5793225U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogInternal({0}, {1}, {2}, {3}, {4}, {5}, {6}) Error message: {7}", new object[] { engagementName, userLogin, siteSubscriptionId, properties, logType, duration, source, ex });
			}
		}

		// Token: 0x06006DE6 RID: 28134 RVA: 0x00337458 File Offset: 0x00335658
		private static void AddUserEngagementCommonPropertiesAndLog(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties, string logType, long? duration, string source, bool useBagAndPiiSupport = false, SPUserEngagementBag propertyBag = null, bool invokedFromNativeCode = false, string nativeUserAgent = null, string nativeUserKey = null)
		{
			SPRequestsProfiler.Local.UserEngagementUsageLogged();
			string text;
			if (useBagAndPiiSupport)
			{
				text = SPUserEngagement.SerializePropertyBagWithSizeCheck(propertyBag);
			}
			else
			{
				text = SPUserEngagement.SerializeWithSizeCheck(properties);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EngagementName", engagementName);
			dictionary.Add("UserAgent", string.IsNullOrEmpty(nativeUserAgent) ? SPUserEngagement.GetUserAgent() : nativeUserAgent);
			dictionary.Add("Properties", text);
			dictionary.Add("UserKey", string.IsNullOrEmpty(nativeUserKey) ? SPUserEngagement.GetUserKey() : nativeUserKey);
			dictionary.Add("EngagementId", Guid.NewGuid());
			dictionary.Add("LogType", logType);
			dictionary.Add("Duration", duration);
			dictionary.Add("Source", source);
			dictionary.Add("ClientLanguage", string.Empty);
			dictionary.Add("ServerLanguage", CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("SiteId", Guid.Empty.ToString());
			dictionary.Add("WebId", Guid.Empty.ToString());
			dictionary.Add("ListId", Guid.Empty.ToString());
			dictionary.Add("GroupId", Guid.Empty.ToString());
			if (SPContext.IsCurrentContextInitialized)
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext.Site != null)
				{
					dictionary["SiteId"] = spcontext.Site.ID.ToString();
					dictionary["GroupId"] = spcontext.Site.GroupId.ToString();
				}
				if (spcontext.Web != null)
				{
					dictionary["WebId"] = spcontext.Web.ID.ToString();
				}
				if (spcontext.IsListIdSet)
				{
					dictionary["ListId"] = spcontext.ListId.ToString();
				}
			}
			SPSimpleUsageEventLog.LogUsageEvent(new SPLogEventUsageEntry("UserEngagement", dictionary)
			{
				SiteSubscriptionId = siteSubscriptionId,
				User = userLogin
			}, invokedFromNativeCode);
		}

		// Token: 0x06006DE7 RID: 28135 RVA: 0x003376A8 File Offset: 0x003358A8
		private static string SerializeWithSizeCheck(Dictionary<string, object> properties)
		{
			Serializer serializer = new Serializer();
			string text = ((properties == null) ? string.Empty : serializer.SerializeToJson(properties));
			return SPUserEngagement.GetLengthCompliantJSONString(text, 3072);
		}

		// Token: 0x06006DE8 RID: 28136 RVA: 0x003376D8 File Offset: 0x003358D8
		private static string SerializePropertyBagWithSizeCheck(SPUserEngagementBag propertyBag)
		{
			string text = propertyBag.Serialize();
			return SPUserEngagement.GetLengthCompliantJSONString(text, 4096);
		}

		// Token: 0x06006DE9 RID: 28137 RVA: 0x003376F8 File Offset: 0x003358F8
		private static string GetLengthCompliantJSONString(string serialized, int maxLength)
		{
			int length = serialized.Length;
			if (length > 3072)
			{
				string text = string.Format("Size of custom properties is {0} and exceeds {1} characters", length, 3072);
				serialized = new Serializer().SerializeToJson(new Dictionary<string, object>
				{
					{ "ERROR", text },
					{
						"TruncatedData",
						serialized.Substring(0, maxLength)
					}
				});
			}
			return serialized;
		}

		// Token: 0x06006DEA RID: 28138 RVA: 0x00337764 File Offset: 0x00335964
		public static string GetUserAgent()
		{
			string text = string.Empty;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Request != null)
			{
				text = httpContext.Request.UserAgent;
			}
			return text;
		}

		// Token: 0x06006DEB RID: 28139 RVA: 0x00337798 File Offset: 0x00335998
		public static string GetUserKey()
		{
			string text;
			try
			{
				ULS.SendTraceTag(21516358U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Getting user key.");
				SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(true);
				if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.UserKey))
				{
					ULS.SendTraceTag(21516359U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Got user key. Value: '{0}'.", new object[] { currentIdentityLoggingInfo.UserKey });
					text = currentIdentityLoggingInfo.UserKey;
				}
				else
				{
					ULS.SendTraceTag(21516360U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Got anonymous user key.");
					text = "anonymous";
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21516361U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception getting user key. Exception: '{0}'.", new object[] { ex });
				text = "error";
			}
			return text;
		}

		// Token: 0x06006DEC RID: 28140 RVA: 0x00337860 File Offset: 0x00335A60
		public static void WriteLogWithPii(string engagementName, SPUserEngagementBag propertyBag = null)
		{
			try
			{
				SPUserEngagement.AddUserEngagementCommonPropertiesAndLog(engagementName, null, Guid.Empty, null, SPLogType.Engagement.ToString(), null, "UserEngagementWithBag", true, propertyBag, false, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8406166U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogWithPii({0}, {1}) Error message: {2}", new object[] { engagementName, propertyBag, ex });
			}
		}

		// Token: 0x06006DED RID: 28141 RVA: 0x003378D8 File Offset: 0x00335AD8
		public static void WriteLogWithPii(string engagementName, string userLogin, Guid siteSubscriptionId, SPUserEngagementBag propertyBag = null)
		{
			try
			{
				SPUserEngagement.AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, null, SPLogType.Engagement.ToString(), null, "UserEngagementWithBag", true, propertyBag, false, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5904023U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogWithPii({0}, {1}, {2}, {3}) Error message: {4}", new object[] { engagementName, userLogin, siteSubscriptionId, propertyBag, ex });
			}
		}

		// Token: 0x06006DEE RID: 28142 RVA: 0x00337958 File Offset: 0x00335B58
		internal static void WriteLogWithPiiNative(string engagementName, string userLogin, Guid siteSubscriptionId, string userAgent, string userKey, SPUserEngagementBag propertyBag)
		{
			try
			{
				SPUserEngagement.AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, null, SPLogType.Engagement.ToString(), null, "UserEngagementWithBag", true, propertyBag, true, userAgent, userKey);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6103711U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogInternalWithPii({0}, {1}, {2}, {3}, {4}, {5}) Error message: {6}", new object[] { engagementName, userLogin, siteSubscriptionId, userAgent, userKey, propertyBag, ex });
			}
		}

		// Token: 0x0400404E RID: 16462
		private const int MaxJsonCharLength = 3072;

		// Token: 0x0400404F RID: 16463
		private const int MaxJsonCharLengthPii = 4096;

		// Token: 0x04004050 RID: 16464
		private const string _userEngagementPiiStreamName = "UserEngagement";

		// Token: 0x04004051 RID: 16465
		private const string _userEngagementPiiSourceName = "UserEngagementWithBag";
	}
}
