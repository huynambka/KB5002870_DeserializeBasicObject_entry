using System;
using Microsoft.Office.Server.Microfeed;
using Microsoft.SharePoint.Client.Social;

namespace Microsoft.Office.Server.Social;

public class SPSocialFeed : Microsoft.Office.Server.Social.ISocialOperationResult
{
	public SPSocialFeedAttributes Attributes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal bool IsWritableByCurrentUser
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public DateTime NewestProcessed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public DateTime OldestProcessed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPSocialThread[] Threads
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public int UnreadMentionCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal SPSocialFeed()
	{
	}

	internal SPSocialFeed(SPMicrofeedThreadCollection mfFeed, bool createReferenceTargetDigests)
	{
	}

	internal static SPSocialFeed FromClient(SocialFeed feed)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ProcessCrossDomainImages()
	{
	}

	void Microsoft.Office.Server.Social.ISocialOperationResult.PostProcess()
	{
	}
}
