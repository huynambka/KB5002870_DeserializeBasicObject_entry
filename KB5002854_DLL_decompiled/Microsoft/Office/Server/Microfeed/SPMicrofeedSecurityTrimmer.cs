using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class SPMicrofeedSecurityTrimmer
{
	internal static class Constants
	{
		internal const int MaxNumberOfTrimmableURIs = 24;

		internal const bool OptimizationsEnabled = true;
	}

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected Guid UserId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimMaxNumOfSocialUrls()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool SecTrimOptimizationsEnabled()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedSecurityTrimmer(MicroBlogEntity mbCurrentUser, bool SecurityTrimCacheOnly = false)
	{
	}

	internal static bool IsSecurityTrimmerEnabled(MicroBlogEntity mbCurrentUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SecurityTrimMicroFeed(List<SPMicrofeedThread> mbThreads, SPMicrofeedRetrievalOptions retrievalOptions)
	{
	}

	internal List<Uri> SecurityTrimProvider_CallBack(List<Uri> TrimmableURIs, out bool bWasThrottled)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<SPMicrofeedThread> EnqueueTrimmableThreadsToTrimProvider(List<SPMicrofeedThread> Threads)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsThreadTrimmable(SPMicrofeedThread mbThread)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AddExternallyApprovedUriToCache(Uri ExternalUri)
	{
	}

	internal static void RemoveThreadsByTIDs(List<SPMicrofeedThread> mbThreads, List<string> TrimmedTIDs)
	{
	}

	internal static void RemoveAllSecurityTrimmableThreads(ref List<SPMicrofeedThread> mbThreads)
	{
	}

	internal static void Validate_UserContext(MicroBlogEntity mbCurrentUser, string LogString)
	{
	}
}
