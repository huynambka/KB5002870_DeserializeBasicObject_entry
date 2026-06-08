using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Social;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSocialFollowingManager : Microsoft.Office.Server.Social.ISocialOperationManager
{
	public Uri FollowedDocumentsUri
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri FollowedSitesUri
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialFollowingManager()
	{
	}

	public SPSocialFollowingManager(UserProfile profile)
	{
	}

	public SPSocialFollowingManager(UserProfile profile, SPServiceContext context)
	{
	}

	public SPSocialFollowResult Follow(SPSocialActorInfo actor)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool StopFollowing(SPSocialActorInfo actor)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsFollowed(SPSocialActorInfo actor)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialActor[] GetFollowed(SPSocialActorTypes types)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int GetFollowedCount(SPSocialActorTypes types)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialActor[] GetFollowers()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialActor[] GetSuggestions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPSocialFollowingManager(SPMicrofeedManager mfManager)
	{
	}
}
