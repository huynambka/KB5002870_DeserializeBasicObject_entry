using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync;

internal class SkySyncThrottlingHelper
{
	private static Guid OfficeMain3323494 = new Guid("d3b23610-b811-4ce6-9b63-d4129e262952");

	internal static void AddThrottlingInfo(SyncResponseContext responseContext, SPExponentialRetrySettings retrySettings, SyncRequestContext context)
	{
		ThrottlingState xThrottlingState = GetXThrottlingState(context);
		int num = 0;
		if (retrySettings != null)
		{
			num = retrySettings.GetRetryInterval(xThrottlingState.RetriedTimes);
		}
		else
		{
			ULS.SendTraceTag(20709453u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Invalid retrySettings");
		}
		ULS.SendTraceTag(20709454u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottlingHelper|AddThrottlingInfo: X-ThrottlingState={0}, Retry-After={1}", xThrottlingState.Serialize(), num);
		AddHeaderInfo(responseContext, "X-ThrottlingState", xThrottlingState.NextThrottlingState().Serialize());
		AddHeaderInfo(responseContext, "Retry-After", num.ToString());
	}

	internal static void AddHeaderInfo(SyncResponseContext responseContext, string headerKey, string headerValue)
	{
		if (responseContext == null || string.IsNullOrEmpty(headerKey) || string.IsNullOrEmpty(headerKey))
		{
			ULS.SendTraceTag(20709455u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SkySyncThrottlingHelper|AddHeaderInfo: Invalid input.");
			return;
		}
		NameValueCollection headers = responseContext.Headers;
		if (headers != null)
		{
			headers[headerKey] = headerValue;
		}
	}

	internal static string BuildRetryIntervalHeaderValue(TimeSpan retryInterval, ThrottlingType throttleType = ThrottlingType.Global)
	{
		return string.Format(CultureInfo.InvariantCulture, "Activity={0},Duration={1}", new object[2] { throttleType, retryInterval.TotalSeconds });
	}

	internal static string BuildRetryIntervalHeaderValue(TimeSpan retryInterval, string resourceId)
	{
		return string.Format(CultureInfo.InvariantCulture, "Id={0},Duration={1}", new object[2] { resourceId, retryInterval.TotalSeconds });
	}

	internal static bool IsPreviousThrottled(HttpContext context)
	{
		ThrottlingState xThrottlingState = GetXThrottlingState(context);
		return xThrottlingState.RetriedTimes != 0;
	}

	internal static bool IsPreviousThrottled(SyncRequestContext context)
	{
		ThrottlingState xThrottlingState = GetXThrottlingState(context);
		return xThrottlingState.RetriedTimes != 0;
	}

	internal static ThrottlingOverrideState GetThrottleOverrideState(HttpContext context)
	{
		string input = TryParseHeaderFromRequest(context, "X-ThrottlingOverride");
		return GetThrottlingOverrideStateFromString(input);
	}

	internal static ThrottlingOverrideState GetThrottleOverrideState(SyncRequestContext context, HeaderType headerType = HeaderType.XThrottlingOverride)
	{
		string value = string.Empty;
		if (context != null && context.Headers != null)
		{
			context.Headers.TryGetValue(headerType, out value);
		}
		return GetThrottlingOverrideStateFromString(value);
	}

	internal static ThrottlingOverrideState GetThrottlingOverrideStateFromString(string input)
	{
		if (input != null)
		{
			if (string.Equals("Succeed", input, StringComparison.CurrentCultureIgnoreCase))
			{
				return ThrottlingOverrideState.Succeed;
			}
			if (string.Equals("Fail", input, StringComparison.CurrentCultureIgnoreCase))
			{
				return ThrottlingOverrideState.Fail;
			}
		}
		return ThrottlingOverrideState.None;
	}

	internal static ThrottlingState GetXThrottlingState(HttpContext context)
	{
		string src = TryParseHeaderFromRequest(context, "X-ThrottlingState");
		return ThrottlingState.DeserializeThrottlingState(src);
	}

	internal static ThrottlingState GetXThrottlingState(SyncRequestContext context, HeaderType throttleHeader = HeaderType.XThrottlingState)
	{
		string value = string.Empty;
		if (context != null && context.Headers != null)
		{
			context.Headers.TryGetValue(throttleHeader, out value);
		}
		return ThrottlingState.DeserializeThrottlingState(value);
	}

	private static string TryParseHeaderFromRequest(HttpContext context, string key)
	{
		if (context != null && context.Request.Headers[key] != null)
		{
			return context.Request.Headers[key].ToString();
		}
		return null;
	}

	internal static bool IsSyncResourceBudgetExceeded(SPSite site, ThrottlingOverrideState throttlingOverrideState)
	{
		bool flag = false;
		if (site == null)
		{
			ULS.SendTraceTag(20709456u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded: Invalid site.");
			return false;
		}
		if (throttlingOverrideState == ThrottlingOverrideState.Succeed)
		{
			ULS.SendTraceTag(20709457u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded:ThrottlingOverrideState.Succeed");
			return true;
		}
		try
		{
			SPSiteNGSCResourceTallyCache.CheckAll(site);
		}
		catch (Exception ex)
		{
			if (!(ex is SPResourceBudgetExceededException))
			{
				ULS.SendTraceTag(20709458u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded:Exception={0}", ex);
				throw;
			}
			flag = true;
		}
		ULS.SendTraceTag(20709459u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded:isBudgetExceeded={0}, OverrideState={1}, Exception={2}", flag, throttlingOverrideState);
		return flag;
	}

	internal static bool ShouldBudgetedThrottle(SPSite site, HealthScoreThrottingState currentThrottingState, ThrottlingOverrideState throttlingOverrideState)
	{
		if (HealthScoreThrottingState.BudgetedThrottlingState != currentThrottingState || !IsSyncResourceBudgetExceeded(site, throttlingOverrideState))
		{
			return ThrottlingOverrideState.Succeed == throttlingOverrideState;
		}
		return true;
	}

	internal static bool ShouldFullThrottle(HealthScoreThrottingState currentThrottingState, ThrottlingOverrideState throttlingOverrideState, RequestType requestType = RequestType.None)
	{
		if (requestType == RequestType.Policy && !SPKillSwitch.IsActivated(OfficeMain3323494, "03/02/2017", "ContextStore_OfficeMain3323494"))
		{
			return false;
		}
		if (HealthScoreThrottingState.FullThrottlingState != currentThrottingState)
		{
			return ThrottlingOverrideState.Fail == throttlingOverrideState;
		}
		return true;
	}
}
