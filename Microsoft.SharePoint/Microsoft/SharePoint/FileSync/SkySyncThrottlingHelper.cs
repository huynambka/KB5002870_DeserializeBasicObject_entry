using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A4 RID: 13220
	internal class SkySyncThrottlingHelper
	{
		// Token: 0x0601EF4E RID: 126798 RVA: 0x00AABDB4 File Offset: 0x00AA9FB4
		internal static void AddThrottlingInfo(SyncResponseContext responseContext, SPExponentialRetrySettings retrySettings, SyncRequestContext context)
		{
			ThrottlingState xthrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(context, HeaderType.XThrottlingState);
			int num = 0;
			if (retrySettings != null)
			{
				num = retrySettings.GetRetryInterval(xthrottlingState.RetriedTimes);
			}
			else
			{
				ULS.SendTraceTag(20709453U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Invalid retrySettings");
			}
			ULS.SendTraceTag(20709454U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottlingHelper|AddThrottlingInfo: X-ThrottlingState={0}, Retry-After={1}", new object[]
			{
				xthrottlingState.Serialize(),
				num
			});
			SkySyncThrottlingHelper.AddHeaderInfo(responseContext, "X-ThrottlingState", xthrottlingState.NextThrottlingState().Serialize());
			SkySyncThrottlingHelper.AddHeaderInfo(responseContext, "Retry-After", num.ToString());
		}

		// Token: 0x0601EF4F RID: 126799 RVA: 0x00AABE4C File Offset: 0x00AAA04C
		internal static void AddHeaderInfo(SyncResponseContext responseContext, string headerKey, string headerValue)
		{
			if (responseContext == null || string.IsNullOrEmpty(headerKey) || string.IsNullOrEmpty(headerKey))
			{
				ULS.SendTraceTag(20709455U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SkySyncThrottlingHelper|AddHeaderInfo: Invalid input.");
				return;
			}
			NameValueCollection headers = responseContext.Headers;
			if (headers != null)
			{
				headers[headerKey] = headerValue;
			}
		}

		// Token: 0x0601EF50 RID: 126800 RVA: 0x00AABE98 File Offset: 0x00AAA098
		internal static string BuildRetryIntervalHeaderValue(TimeSpan retryInterval, ThrottlingType throttleType = ThrottlingType.Global)
		{
			return string.Format(CultureInfo.InvariantCulture, "Activity={0},Duration={1}", new object[] { throttleType, retryInterval.TotalSeconds });
		}

		// Token: 0x0601EF51 RID: 126801 RVA: 0x00AABED4 File Offset: 0x00AAA0D4
		internal static string BuildRetryIntervalHeaderValue(TimeSpan retryInterval, string resourceId)
		{
			return string.Format(CultureInfo.InvariantCulture, "Id={0},Duration={1}", new object[] { resourceId, retryInterval.TotalSeconds });
		}

		// Token: 0x0601EF52 RID: 126802 RVA: 0x00AABF0C File Offset: 0x00AAA10C
		internal static bool IsPreviousThrottled(HttpContext context)
		{
			ThrottlingState xthrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(context);
			return xthrottlingState.RetriedTimes != 0;
		}

		// Token: 0x0601EF53 RID: 126803 RVA: 0x00AABF2C File Offset: 0x00AAA12C
		internal static bool IsPreviousThrottled(SyncRequestContext context)
		{
			ThrottlingState xthrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(context, HeaderType.XThrottlingState);
			return xthrottlingState.RetriedTimes != 0;
		}

		// Token: 0x0601EF54 RID: 126804 RVA: 0x00AABF50 File Offset: 0x00AAA150
		internal static ThrottlingOverrideState GetThrottleOverrideState(HttpContext context)
		{
			string text = SkySyncThrottlingHelper.TryParseHeaderFromRequest(context, "X-ThrottlingOverride");
			return SkySyncThrottlingHelper.GetThrottlingOverrideStateFromString(text);
		}

		// Token: 0x0601EF55 RID: 126805 RVA: 0x00AABF70 File Offset: 0x00AAA170
		internal static ThrottlingOverrideState GetThrottleOverrideState(SyncRequestContext context, HeaderType headerType = HeaderType.XThrottlingOverride)
		{
			string empty = string.Empty;
			if (context != null && context.Headers != null)
			{
				context.Headers.TryGetValue(headerType, out empty);
			}
			return SkySyncThrottlingHelper.GetThrottlingOverrideStateFromString(empty);
		}

		// Token: 0x0601EF56 RID: 126806 RVA: 0x00AABFA3 File Offset: 0x00AAA1A3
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

		// Token: 0x0601EF57 RID: 126807 RVA: 0x00AABFCC File Offset: 0x00AAA1CC
		internal static ThrottlingState GetXThrottlingState(HttpContext context)
		{
			string text = SkySyncThrottlingHelper.TryParseHeaderFromRequest(context, "X-ThrottlingState");
			return ThrottlingState.DeserializeThrottlingState(text);
		}

		// Token: 0x0601EF58 RID: 126808 RVA: 0x00AABFEC File Offset: 0x00AAA1EC
		internal static ThrottlingState GetXThrottlingState(SyncRequestContext context, HeaderType throttleHeader = HeaderType.XThrottlingState)
		{
			string empty = string.Empty;
			if (context != null && context.Headers != null)
			{
				context.Headers.TryGetValue(throttleHeader, out empty);
			}
			return ThrottlingState.DeserializeThrottlingState(empty);
		}

		// Token: 0x0601EF59 RID: 126809 RVA: 0x00AAC01F File Offset: 0x00AAA21F
		private static string TryParseHeaderFromRequest(HttpContext context, string key)
		{
			if (context != null && context.Request.Headers[key] != null)
			{
				return context.Request.Headers[key].ToString();
			}
			return null;
		}

		// Token: 0x0601EF5A RID: 126810 RVA: 0x00AAC050 File Offset: 0x00AAA250
		internal static bool IsSyncResourceBudgetExceeded(SPSite site, ThrottlingOverrideState throttlingOverrideState)
		{
			bool flag = false;
			if (site == null)
			{
				ULS.SendTraceTag(20709456U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded: Invalid site.");
				return false;
			}
			if (throttlingOverrideState == ThrottlingOverrideState.Succeed)
			{
				ULS.SendTraceTag(20709457U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded:ThrottlingOverrideState.Succeed");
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
					ULS.SendTraceTag(20709458U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded:Exception={0}", new object[] { ex });
					throw;
				}
				flag = true;
			}
			ULS.SendTraceTag(20709459U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottlingHelper|IsSyncResourceBudgetExceeded:isBudgetExceeded={0}, OverrideState={1}, Exception={2}", new object[] { flag, throttlingOverrideState });
			return flag;
		}

		// Token: 0x0601EF5B RID: 126811 RVA: 0x00AAC114 File Offset: 0x00AAA314
		internal static bool ShouldBudgetedThrottle(SPSite site, HealthScoreThrottingState currentThrottingState, ThrottlingOverrideState throttlingOverrideState)
		{
			return (HealthScoreThrottingState.BudgetedThrottlingState == currentThrottingState && SkySyncThrottlingHelper.IsSyncResourceBudgetExceeded(site, throttlingOverrideState)) || ThrottlingOverrideState.Succeed == throttlingOverrideState;
		}

		// Token: 0x0601EF5C RID: 126812 RVA: 0x00AAC129 File Offset: 0x00AAA329
		internal static bool ShouldFullThrottle(HealthScoreThrottingState currentThrottingState, ThrottlingOverrideState throttlingOverrideState, RequestType requestType = RequestType.None)
		{
			return (requestType != RequestType.Policy || SPKillSwitch.IsActivated(SkySyncThrottlingHelper.OfficeMain3323494, "03/02/2017", "ContextStore_OfficeMain3323494")) && (HealthScoreThrottingState.FullThrottlingState == currentThrottingState || ThrottlingOverrideState.Fail == throttlingOverrideState);
		}

		// Token: 0x040198E2 RID: 104674
		private static Guid OfficeMain3323494 = new Guid("d3b23610-b811-4ce6-9b63-d4129e262952");
	}
}
