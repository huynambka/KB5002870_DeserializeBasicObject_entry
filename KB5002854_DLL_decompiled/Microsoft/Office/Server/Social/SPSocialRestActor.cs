namespace Microsoft.Office.Server.Social;

public class SPSocialRestActor
{
	public string FollowableItem
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPSocialActor FollowableItemActor
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool IsMyResource
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool ItemHasUriComponent
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPSocialActor Me
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialFeedManager SocialFeedManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialRestFeedManager SocialRestFeedManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal bool EnsureIsMyResource(string ExceptionText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ValidateFeedOptionsInputParameter(bool bTerminatingResource, SPSocialFeedOptions feedOptions)
	{
	}

	internal static bool IsNullorEmptyFeedOptions(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestActor()
	{
	}

	internal SPSocialRestActor(SPSocialRestFeedManager socialRestFeedManager)
	{
	}

	internal SPSocialRestActor(SPSocialRestFeedManager socialRestFeedManager, string followableItem, bool itemHasUriComponment)
	{
	}

	public SPSocialRestFeed Feed(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestFeed News(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestFeed TimelineFeed(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestFeed OrganizationFeed(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestFeed Likes(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialRestFeed MentionFeed(SPSocialFeedOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int UnreadMentionCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
