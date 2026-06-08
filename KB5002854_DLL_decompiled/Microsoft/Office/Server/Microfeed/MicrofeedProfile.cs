using System.Collections.Generic;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Microfeed;

internal sealed class MicrofeedProfile
{
	internal Microsoft.Office.Server.Microfeed.SPMicrofeedSocialProperties SocialProperties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MicrofeedProfile(MicroBlogEntity mbpEntity)
	{
	}

	public void Initialize(MicroBlogEntity mbpEntity)
	{
	}

	public int GetUnreadMentionsCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void IncrementUnreadMentionsCount()
	{
	}

	public void ResetUnreadMentionsCount()
	{
	}

	public string GetLastPostId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetLastPostId(string postId)
	{
	}

	public bool IsLikedPost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetLikedPost(string postId, Microsoft.Office.Server.Microfeed.SPMicrofeedLikeOperation liked)
	{
	}

	public List<string> GetAllFollowedEntities(Microsoft.Office.Server.FeedCache.FeedCacheEntityType requestedTypes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void EnsureFollowedEntityInfoLoaded(MicroBlogEntityType eType)
	{
	}

	public List<string> GetFollowedSitesWithFeeds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.SPSocialDataStore GetDataStoreInstance(bool elevate = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int GetFollowedCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
