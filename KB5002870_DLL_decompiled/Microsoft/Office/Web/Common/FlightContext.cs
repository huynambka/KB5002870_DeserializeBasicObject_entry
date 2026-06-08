using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Web;
using Microsoft.Office.OpenWebApplication;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Flighting;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.RequestParser;

namespace Microsoft.Office.Web.Common;

public static class FlightContext
{
	private class FlightData
	{
		public readonly string applicationId = string.Empty;

		public readonly string hostName = string.Empty;

		public readonly string uiCulture = string.Empty;

		public readonly string userId = string.Empty;

		public readonly string ownerId = string.Empty;

		public readonly string testFlightId = string.Empty;

		public readonly string allowEarlyFeatures = string.Empty;

		public FlightData(HttpContextBase context)
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			AppUrlComponents val = new UrlParser(HttpHelper.GetCurrentBrowserPageUri(context).ToString()).ParseUrlToAppActionHostComponents();
			RegionalSettings regionalSettings = new RegionalSettings(context.ApplicationInstance.Context.Request, CultureInfo.GetCultureInfo("en-us"));
			applicationId = val?.Application.ToApplicationString() ?? string.Empty;
			hostName = ((object)System.Runtime.CompilerServices.Unsafe.As<HostName, HostName>(ref val?.HostName)/*cast due to .constrained prefix*/).ToString() ?? string.Empty;
			uiCulture = regionalSettings?.UICulture?.Name;
			NameValueCollection nameValueCollection = MsoSpHttpUtility.ParseQueryStringNoDecode(context.ApplicationInstance.Context.Request.RawUrl.Substring(checked(context.ApplicationInstance.Context.Request.RawUrl.IndexOf('?') + 1)));
			userId = GetLoggableUserIdFromFrameRequest(context.Request, hostName);
			ownerId = GetLoggableOwnerIdFromFrameRequest(context.Request, hostName);
			allowEarlyFeatures = MsoSpHttpUtility.UrlKeyValueDecode(nameValueCollection["wdFR"]);
			testFlightId = MsoSpHttpUtility.UrlKeyValueDecode(nameValueCollection["wdtf"]);
		}
	}

	public static string WordAppName = "word";

	public static string PowerPointAppName = "powerpoint";

	public static string ExcelAppName = "excel";

	public static string OneNoteAppName = "onenote";

	public static string VisioAppName = "visio";

	private static UserIdFieldType GetUserIdFieldTypeFromHost(string hostName)
	{
		UserIdFieldType result = UserIdFieldType.UserId;
		if (Config.GetValue("CanonicalUserId", new Dictionary<string, string>()).TryGetValue(hostName, out var value))
		{
			if (Enum.TryParse<UserIdFieldType>(value.ToUpperInvariant(), ignoreCase: true, out var result2))
			{
				return result2;
			}
			Log.TraceTag(24933531u, (LogCategory)670, Log.Level.Warning, "Invalid UserId field specified in config: {0}, and FileSource: {1}.", value, hostName);
		}
		return result;
	}

	public static bool DoesHostSupportPreCheckFileFlighting(string hostName)
	{
		return ConfigSettingsUtil.ListValueContainsEntry("PreCheckFileFlightingSupportHostList", hostName);
	}

	public static string GetLoggableUserIdFromFrameRequest(HttpRequestBase request, string hostName)
	{
		string userIdFromRequest = WopiOM.GetUserIdFromRequest(request);
		if (!string.IsNullOrEmpty(userIdFromRequest))
		{
			return Scrubber.ScrubIdIfNecessary(UserIdNamespaceHelper.GetIdNamespace(GetUserIdFieldTypeFromHost(hostName), hostName), userIdFromRequest) ?? string.Empty;
		}
		return WopiOM.GetLoggableUserIdFromRequest(request);
	}

	public static string GetLoggableOwnerIdFromFrameRequest(HttpRequestBase request, string hostName)
	{
		string ownerIdFromRequest = WopiOM.GetOwnerIdFromRequest(request);
		if (!string.IsNullOrEmpty(ownerIdFromRequest))
		{
			return Scrubber.ScrubIdIfNecessary(UserIdNamespaceHelper.GetIdNamespace(UserIdFieldType.OwnerId, hostName), ownerIdFromRequest) ?? string.Empty;
		}
		return WopiOM.GetLoggableOwnerIdFromRequest(request);
	}

	private static bool DoesHostSupportAllowEarlyFeatures(string hostName, string allowEarlyFeatures)
	{
		if (!ConfigSettingsUtil.ListValueContainsEntry("AllowEarlyFeaturesSupportHostsList", hostName))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(allowEarlyFeatures))
		{
			return string.Equals(allowEarlyFeatures.Trim(), "1");
		}
		return false;
	}

	public static bool IsPreCheckFlightingForInstantEditEnabled(HttpContextBase context)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string text = ((object)System.Runtime.CompilerServices.Unsafe.As<HostName, HostName>(ref new UrlParser(HttpHelper.GetCurrentBrowserPageUri(context).ToString()).ParseUrlToAppActionHostComponents()?.HostName)/*cast due to .constrained prefix*/).ToString() ?? string.Empty;
			string loggableUserIdFromFrameRequest = GetLoggableUserIdFromFrameRequest(context.Request, text);
			if (Config.GetValue("PreCheckFileFlightingForInstantEditIsEnabled", defaultValue: false) && Config.GetValue("PreCheckFileFlightingIsEnabled", defaultValue: false) && DoesHostSupportPreCheckFileFlighting(text) && !string.IsNullOrEmpty(loggableUserIdFromFrameRequest))
			{
				Log.TraceTag(24933535u, (LogCategory)822, Log.Level.Info, "[FlightContext] PreCheckFlightingForInstantEdit is enabled.");
				return true;
			}
			if (!((context.Items["LoggedIsPreCheckFlightingForInstantEditIsFalse"] as bool?) ?? false))
			{
				context.Items["LoggedIsPreCheckFlightingForInstantEditIsFalse"] = true;
				Log.TraceTag(24158599u, (LogCategory)822, Log.Level.Info, "[FlightContext] PreCheckFlighting For InstantEdit flow is disabled. Either PreCheckFileFlighting or PreCheckFileFlightingForInstantEdit is disabled, host:[{0}] does not support it, or userId is null", text);
			}
			return false;
		}
		catch (Exception ex)
		{
			Log.TraceTag(25797719u, (LogCategory)822, Log.Level.Warning, "[FlightContext] Exception in IsPreCheckFlightingForInstantEditEnabled - {0}", ex);
		}
		return false;
	}

	public static void DetermineFlightIdFromRequest(HttpContextBase context, out string flightId, out string testFlightId)
	{
		try
		{
			FlightData flightData = new FlightData(context);
			flightId = WacFlighting.DetermineFlightId(flightData.userId, flightData.ownerId, flightData.hostName, flightData.uiCulture, flightData.applicationId, null, flightData.testFlightId, DoesHostSupportAllowEarlyFeatures(flightData.hostName, flightData.allowEarlyFeatures));
			testFlightId = flightData.testFlightId;
			Log.TraceTag(5252045u, (LogCategory)670, Log.Level.Info, "[FlightContext][FlightId: {0}][TestFlightId: {1}]", flightId, testFlightId);
		}
		catch (Exception ex)
		{
			flightId = "";
			testFlightId = "";
			Log.TraceTag(25797720u, (LogCategory)822, Log.Level.Warning, "[FlightContext] Exception in DetermineFlightIdFromRequest - {0}", ex);
		}
	}

	public static T GetFlightedSetting<T>(string flightId, string testFlightId)
	{
		return WacFlighting.GetFlightedSetting<T>(flightId, testFlightId);
	}

	public static bool IsFlightEnabled<TIFlightingAttentdantEnableSettingsInterface>(AEnableableSettingFlightingAttendant<TIFlightingAttentdantEnableSettingsInterface> flightingAttentdantObject, BaseDocument baseDoc = null) where TIFlightingAttentdantEnableSettingsInterface : IEnableableSetting
	{
		bool result = false;
		bool flag = true;
		if (flightingAttentdantObject == null)
		{
			return false;
		}
		try
		{
			if (baseDoc != null && !string.IsNullOrEmpty(baseDoc.FlightId))
			{
				result = flightingAttentdantObject.IsFeatureEnabledAndOnFlight(baseDoc);
				flag = false;
			}
		}
		catch (CheckFileNeverCalledException)
		{
		}
		if (flag && IsPreCheckFlightingForInstantEditEnabled(new HttpContextWrapper(HttpContext.Current)))
		{
			DetermineFlightIdFromRequest(new HttpContextWrapper(HttpContext.Current), out var flightId, out var testFlightId);
			result = flightingAttentdantObject.IsFeatureEnabledAndOnFlight(flightId, testFlightId);
		}
		return result;
	}
}
