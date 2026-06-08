using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPAggregateResourceTallyHelper
{
	private const string ThrottleReasonHeaderName = "X-SPThrottleResponseReason";

	internal static void Send503HttpResponseOnResourceBudgetExceededException(Action checkCurrentCaller, HttpContext context, Func<int> getRetryIntervalCaller, string throttledReason)
	{
		if (checkCurrentCaller == null)
		{
			throw new ArgumentNullException("checkCurrentCaller");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (getRetryIntervalCaller == null)
		{
			throw new ArgumentNullException("getRetryIntervalCaller");
		}
		if (throttledReason == null)
		{
			throw new ArgumentNullException("throttledReason");
		}
		try
		{
			checkCurrentCaller();
		}
		catch (SPResourceBudgetExceededException ex)
		{
			if (SPRequestUsageMonitoredScope.Local != null)
			{
				if (SPGlobal.IsSPO)
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = $"Type=\"{ex.TallyType.ToString()}\", Kind=\"{ex.Kind.ToString()}\", Threshold=\"{ex.Limit}\", IsFarmWide=\"{ex.IsFarmWide}\"";
				}
				else
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = $"Type=\"{ex.TallyType.ToString()}\", Kind=\"{ex.Kind.ToString()}\", Threshold=\"{ex.Limit}\"";
				}
			}
			ULS.SendTraceTag(5888219u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. Exception={0}", ex.ToString());
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("X-SPThrottleResponseReason", throttledReason);
			SPUtilityInternal.SendThrottledResponse(context, getRetryIntervalCaller(), dictionary);
		}
	}

	internal static void Send429ThrottledHttpResponseOnResourceBudgetExceededException(Action checkCurrentCaller, HttpContext context)
	{
		if (checkCurrentCaller == null)
		{
			throw new ArgumentNullException("checkCurrentCaller");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		try
		{
			checkCurrentCaller();
		}
		catch (SPResourceBudgetExceededException ex)
		{
			if (SPUtility.IsResourceThrottledPageRequest(context))
			{
				return;
			}
			if (SPRequestUsageMonitoredScope.Local != null)
			{
				if (SPGlobal.IsSPO)
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = $"Type=\"{ex.TallyType.ToString()}\", Kind=\"{ex.Kind.ToString()}\", Threshold=\"{ex.Limit}\", IsFarmWide=\"{ex.IsFarmWide}\"";
				}
				else
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = $"Type=\"{ex.TallyType.ToString()}\", Kind=\"{ex.Kind.ToString()}\", Threshold=\"{ex.Limit}\"";
				}
			}
			ULS.SendTraceTag(5888220u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. Exception={0}", ex.ToString());
			SPUtilityInternal.SendResourceThrottledResponse(context);
		}
	}

	internal static void Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(Func<SPResourceTallySnapshot> checkCurrentCaller, HttpContext context)
	{
		if (checkCurrentCaller == null)
		{
			throw new ArgumentNullException("checkCurrentCaller");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPResourceTallySnapshot sPResourceTallySnapshot = checkCurrentCaller();
		if (sPResourceTallySnapshot != null && !SPUtility.IsResourceThrottledPageRequest(context))
		{
			string text = ((!SPGlobal.IsSPO) ? string.Format(CultureInfo.InvariantCulture, "Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\"", new object[3]
			{
				sPResourceTallySnapshot.TallyType.ToString(),
				sPResourceTallySnapshot.Kind.ToString(),
				sPResourceTallySnapshot.Limit
			}) : string.Format(CultureInfo.InvariantCulture, "Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\", IsFarmWide=\"{3}\"", sPResourceTallySnapshot.TallyType.ToString(), sPResourceTallySnapshot.Kind.ToString(), sPResourceTallySnapshot.Limit, sPResourceTallySnapshot.IsFarmWide));
			if (SPRequestUsageMonitoredScope.Local != null)
			{
				SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
			}
			ULS.SendTraceTag(34939614u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. UsageLimitData={0}", text);
			SPUtilityInternal.SendResourceThrottledResponse(context, 120, allowCompleteRequest: true);
		}
	}
}
