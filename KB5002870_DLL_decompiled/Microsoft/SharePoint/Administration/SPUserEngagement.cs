using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration;

public static class SPUserEngagement
{
	private const int MaxJsonCharLength = 3072;

	private const int MaxJsonCharLengthPii = 4096;

	private const string _userEngagementPiiStreamName = "UserEngagement";

	private const string _userEngagementPiiSourceName = "UserEngagementWithBag";

	public static void WriteLog(string engagementName, Dictionary<string, object> properties = null)
	{
		WriteLogInternal(engagementName, properties, SPLogType.Engagement, null, "UserEngagement");
	}

	public static void WriteLog(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties = null)
	{
		try
		{
			AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, properties, SPLogType.Engagement.ToString(), null, "UserEngagement");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5793224u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLog({0}, {1}, {2}, {3}) Error message: {4}", engagementName, userLogin, siteSubscriptionId, properties, ex);
		}
	}

	public static void WriteDiagnosticEvent(string eventName, Dictionary<string, object> properties = null)
	{
		WriteLogInternal(eventName, properties, SPLogType.Diagnostic, null, "UserEngagement");
	}

	public static void WriteLogInternal(string engagementName, Dictionary<string, object> properties, SPLogType logType, long? duration, string source)
	{
		WriteLogInternal(engagementName, null, Guid.Empty, properties, logType, duration, source);
	}

	public static void WriteLogInternal(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties, SPLogType logType, long? duration, string source)
	{
		WriteLogInternal(engagementName, userLogin, siteSubscriptionId, properties, logType, duration, source, null);
	}

	public static void WriteLogInternal(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties, SPLogType logType, long? duration, string source, string userAgent)
	{
		try
		{
			AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, properties, logType.ToString(), duration, source, useBagAndPiiSupport: false, null, invokedFromNativeCode: false, userAgent);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5793225u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogInternal({0}, {1}, {2}, {3}, {4}, {5}, {6}) Error message: {7}", engagementName, userLogin, siteSubscriptionId, properties, logType, duration, source, ex);
		}
	}

	private static void AddUserEngagementCommonPropertiesAndLog(string engagementName, string userLogin, Guid siteSubscriptionId, Dictionary<string, object> properties, string logType, long? duration, string source, bool useBagAndPiiSupport = false, SPUserEngagementBag propertyBag = null, bool invokedFromNativeCode = false, string nativeUserAgent = null, string nativeUserKey = null)
	{
		SPRequestsProfiler.Local.UserEngagementUsageLogged();
		string value = ((!useBagAndPiiSupport) ? SerializeWithSizeCheck(properties) : SerializePropertyBagWithSizeCheck(propertyBag));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EngagementName", engagementName);
		dictionary.Add("UserAgent", string.IsNullOrEmpty(nativeUserAgent) ? GetUserAgent() : nativeUserAgent);
		dictionary.Add("Properties", value);
		dictionary.Add("UserKey", string.IsNullOrEmpty(nativeUserKey) ? GetUserKey() : nativeUserKey);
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
			SPContext current = SPContext.Current;
			if (current.Site != null)
			{
				dictionary["SiteId"] = current.Site.ID.ToString();
				dictionary["GroupId"] = current.Site.GroupId.ToString();
			}
			if (current.Web != null)
			{
				dictionary["WebId"] = current.Web.ID.ToString();
			}
			if (current.IsListIdSet)
			{
				dictionary["ListId"] = current.ListId.ToString();
			}
		}
		SPLogEventUsageEntry sPLogEventUsageEntry = new SPLogEventUsageEntry("UserEngagement", dictionary);
		sPLogEventUsageEntry.SiteSubscriptionId = siteSubscriptionId;
		sPLogEventUsageEntry.User = userLogin;
		SPSimpleUsageEventLog.LogUsageEvent(sPLogEventUsageEntry, invokedFromNativeCode);
	}

	private static string SerializeWithSizeCheck(Dictionary<string, object> properties)
	{
		Serializer serializer = new Serializer();
		string serialized = ((properties == null) ? string.Empty : serializer.SerializeToJson(properties));
		return GetLengthCompliantJSONString(serialized, 3072);
	}

	private static string SerializePropertyBagWithSizeCheck(SPUserEngagementBag propertyBag)
	{
		string serialized = propertyBag.Serialize();
		return GetLengthCompliantJSONString(serialized, 4096);
	}

	private static string GetLengthCompliantJSONString(string serialized, int maxLength)
	{
		int length = serialized.Length;
		if (length > 3072)
		{
			string value = $"Size of custom properties is {length} and exceeds {3072} characters";
			serialized = new Serializer().SerializeToJson(new Dictionary<string, object>
			{
				{ "ERROR", value },
				{
					"TruncatedData",
					serialized.Substring(0, maxLength)
				}
			});
		}
		return serialized;
	}

	public static string GetUserAgent()
	{
		string result = string.Empty;
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null)
		{
			result = current.Request.UserAgent;
		}
		return result;
	}

	public static string GetUserKey()
	{
		try
		{
			ULS.SendTraceTag(21516358u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Getting user key.");
			SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo();
			if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.UserKey))
			{
				ULS.SendTraceTag(21516359u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Got user key. Value: '{0}'.", currentIdentityLoggingInfo.UserKey);
				return currentIdentityLoggingInfo.UserKey;
			}
			ULS.SendTraceTag(21516360u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Got anonymous user key.");
			return "anonymous";
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21516361u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception getting user key. Exception: '{0}'.", ex);
			return "error";
		}
	}

	public static void WriteLogWithPii(string engagementName, SPUserEngagementBag propertyBag = null)
	{
		try
		{
			AddUserEngagementCommonPropertiesAndLog(engagementName, null, Guid.Empty, null, SPLogType.Engagement.ToString(), null, "UserEngagementWithBag", useBagAndPiiSupport: true, propertyBag);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8406166u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogWithPii({0}, {1}) Error message: {2}", engagementName, propertyBag, ex);
		}
	}

	public static void WriteLogWithPii(string engagementName, string userLogin, Guid siteSubscriptionId, SPUserEngagementBag propertyBag = null)
	{
		try
		{
			AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, null, SPLogType.Engagement.ToString(), null, "UserEngagementWithBag", useBagAndPiiSupport: true, propertyBag);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5904023u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogWithPii({0}, {1}, {2}, {3}) Error message: {4}", engagementName, userLogin, siteSubscriptionId, propertyBag, ex);
		}
	}

	internal static void WriteLogWithPiiNative(string engagementName, string userLogin, Guid siteSubscriptionId, string userAgent, string userKey, SPUserEngagementBag propertyBag)
	{
		try
		{
			AddUserEngagementCommonPropertiesAndLog(engagementName, userLogin, siteSubscriptionId, null, SPLogType.Engagement.ToString(), null, "UserEngagementWithBag", useBagAndPiiSupport: true, propertyBag, invokedFromNativeCode: true, userAgent, userKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6103711u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPUserEngagement.WriteLogInternalWithPii({0}, {1}, {2}, {3}, {4}, {5}) Error message: {6}", engagementName, userLogin, siteSubscriptionId, userAgent, userKey, propertyBag, ex);
		}
	}
}
