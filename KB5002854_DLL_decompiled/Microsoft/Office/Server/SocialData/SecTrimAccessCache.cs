using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.DistributedCaching;

namespace Microsoft.Office.Server.SocialData;

internal sealed class SecTrimAccessCache
{
	internal sealed class SecTrimAccessCacheVelocityWrapper : SPDistributedCache
	{
		internal override Type ClassType
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal SecTrimAccessCacheVelocityWrapper(TimeSpan secTrimAccessCacheTTLHours)
		{
		}
	}

	internal List<Uri> ApprovedURIs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal List<Uri> CacheMissURIs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.SocialData.SecTrimConfigMgr SecTrimConfigMgr
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SecTrimProviderCallback SecTrimProvider
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SecTrimAccessCache(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid PartitionID, string thisAccountName, string UniqueUserID, string thisKey)
	{
	}

	internal void RegisterSecurityTrimProvider(SecTrimProviderCallback.SecurityTrimProvider securityTrimProvider)
	{
	}

	internal List<Uri> InvokeSecurityTrimProviderWithCache(List<Uri> LookupURIs)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void WriteExternallyApprovedUriToCache(Uri ExternallyApprovedUri)
	{
	}

	internal bool HasCacheExpired(Microsoft.Office.Server.SocialData.SecTrimAccessCacheDataCollection cachDataCollection)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool DoThrottleProcessing()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsThrottled()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetThrottled(bool bThrottled)
	{
	}
}
