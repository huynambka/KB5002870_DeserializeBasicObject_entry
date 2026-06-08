using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DE9 RID: 7657
	internal class SPAggregateResourceTallyHelper
	{
		// Token: 0x06012E96 RID: 77462 RVA: 0x00746EE0 File Offset: 0x007450E0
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
						SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\", IsFarmWide=\"{3}\"", new object[]
						{
							ex.TallyType.ToString(),
							ex.Kind.ToString(),
							ex.Limit,
							ex.IsFarmWide
						});
					}
					else
					{
						SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\"", ex.TallyType.ToString(), ex.Kind.ToString(), ex.Limit);
					}
				}
				ULS.SendTraceTag(5888219U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. Exception={0}", new object[] { ex.ToString() });
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("X-SPThrottleResponseReason", throttledReason);
				SPUtilityInternal.SendThrottledResponse(context, getRetryIntervalCaller(), dictionary);
			}
		}

		// Token: 0x06012E97 RID: 77463 RVA: 0x0074703C File Offset: 0x0074523C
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
				if (!SPUtility.IsResourceThrottledPageRequest(context))
				{
					if (SPRequestUsageMonitoredScope.Local != null)
					{
						if (SPGlobal.IsSPO)
						{
							SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\", IsFarmWide=\"{3}\"", new object[]
							{
								ex.TallyType.ToString(),
								ex.Kind.ToString(),
								ex.Limit,
								ex.IsFarmWide
							});
						}
						else
						{
							SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\"", ex.TallyType.ToString(), ex.Kind.ToString(), ex.Limit);
						}
					}
					ULS.SendTraceTag(5888220U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. Exception={0}", new object[] { ex.ToString() });
					SPUtilityInternal.SendResourceThrottledResponse(context, 120, false);
				}
			}
		}

		// Token: 0x06012E98 RID: 77464 RVA: 0x00747170 File Offset: 0x00745370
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
			SPResourceTallySnapshot spresourceTallySnapshot = checkCurrentCaller();
			if (spresourceTallySnapshot != null && !SPUtility.IsResourceThrottledPageRequest(context))
			{
				string text;
				if (SPGlobal.IsSPO)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\", IsFarmWide=\"{3}\"", new object[]
					{
						spresourceTallySnapshot.TallyType.ToString(),
						spresourceTallySnapshot.Kind.ToString(),
						spresourceTallySnapshot.Limit,
						spresourceTallySnapshot.IsFarmWide
					});
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\"", new object[]
					{
						spresourceTallySnapshot.TallyType.ToString(),
						spresourceTallySnapshot.Kind.ToString(),
						spresourceTallySnapshot.Limit
					});
				}
				if (SPRequestUsageMonitoredScope.Local != null)
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
				}
				ULS.SendTraceTag(34939614U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. UsageLimitData={0}", new object[] { text });
				SPUtilityInternal.SendResourceThrottledResponse(context, 120, true);
			}
		}

		// Token: 0x0400C64C RID: 50764
		private const string ThrottleReasonHeaderName = "X-SPThrottleResponseReason";
	}
}
