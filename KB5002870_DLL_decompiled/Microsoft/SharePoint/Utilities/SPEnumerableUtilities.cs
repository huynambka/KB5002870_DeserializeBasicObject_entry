using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal static class SPEnumerableUtilities
{
	private static IEnumerable<T> WithAutoDispose<T>(this IEnumerable<T> disposableObjects) where T : IDisposable
	{
		foreach (T disposableObject in disposableObjects)
		{
			if (disposableObject != null)
			{
				using (disposableObject)
				{
					yield return disposableObject;
				}
			}
		}
	}

	internal static IEnumerable<SPWeb> SafeEnumerateWebs(this SPSite site)
	{
		return ((IEnumerable<SPWeb>)site.AllWebs).WithAutoDispose<SPWeb>();
	}

	internal static IEnumerable<SPSite> SafeEnumerateSites(this SPSiteSubscription siteSubscription)
	{
		return ((IEnumerable<SPSite>)siteSubscription.Sites).WithAutoDispose<SPSite>();
	}

	internal static IEnumerable<SPSite> SafeEnumerateSites(this SPWebApplication webApplication)
	{
		return ((IEnumerable<SPSite>)webApplication.Sites).WithAutoDispose<SPSite>();
	}
}
