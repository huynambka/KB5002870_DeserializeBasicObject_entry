using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Social;

internal static class SPSocialUtil
{
	public static SPSiteSubscriptionIdentifier SafeGetSiteSubscriptionIdentifier(SPSiteSubscription subscription)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool EnforceTenantCompatibility(SPServiceContext serviceContext, SPSite targetSite, bool throwIfIncompatible)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool EnforceTenantCompatibility(SPSiteSubscriptionIdentifier siteSubscription1, SPSiteSubscriptionIdentifier siteSubscription2, bool throwIfIncompatible)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static TOut[] ConvertArray<TIn, TOut>(IEnumerable<TIn> input, Func<TIn, TOut> converter)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string FormatMessage(LocStringId stringId, params object[] args)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static T InvokeWithExceptionTranslation<T>(Microsoft.Office.Server.Social.ISocialOperationManager target, string name, Func<T> func)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static void InvokeWithExceptionTranslation(Microsoft.Office.Server.Social.ISocialOperationManager target, string name, Action action)
	{
	}
}
