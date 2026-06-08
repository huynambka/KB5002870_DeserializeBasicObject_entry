using System;
using System.Collections.Generic;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Microfeed;

internal class MicrofeedEntityDictionary
{
	internal const MicroBlogEntityType consfeedSocialDataStoreTypes = MicroBlogEntityType.Document | MicroBlogEntityType.Site;

	internal const MicroBlogEntityType pubfeedSocialDataStoreTypes = MicroBlogEntityType.Document | MicroBlogEntityType.Site | MicroBlogEntityType.Tag;

	internal const MicroBlogEntityType sitefeedSocialDataStoreTypes = MicroBlogEntityType.Tag;

	internal MicrofeedEntityDictionary(MicroBlogEntity mbCurrentUser)
	{
	}

	internal void SocialGraphToLoadFromSocialDataStore(MicroBlogEntityType types)
	{
	}

	internal void EnsureFollowingInfoLoaded(MicroBlogEntityType eType)
	{
	}

	internal static string DecodedClaimsProfileLookupName(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string DecodeClaimsAccountName(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string DecodeClaimsAccountName(string accountName, out SPOriginalIssuerType issuerType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ValidateAccountName(string accountName, MicroBlogEntity currentUser, out SPOriginalIssuerType isClaimsId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int LookupUserProfiles(SPServiceContext context = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int BulkResolveProfiles(List<Microsoft.Office.Server.UserProfiles.Cache.UserData> userDataCollection, SPServiceContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int BulkResolveProfiles(List<UserProfile> profiles)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity Resolve(UserProfile userProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity Resolve(MicroBlogEntity lookupEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity MBEntityFromEntityIdentifier(string mbeIdentifier, Microsoft.Office.Server.Microfeed.Lookup lookupNow = Microsoft.Office.Server.Microfeed.Lookup.Deferred, SPServiceContext callerContext = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity MBEntityFromPostIdentifier(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier identifier, Microsoft.Office.Server.Microfeed.Lookup lookupNow = Microsoft.Office.Server.Microfeed.Lookup.Deferred, SPServiceContext callerContext = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity LookUpEntity(Microsoft.Office.Server.Microfeed.SPMicrofeedEntityData entityData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity LookUpEntity(Guid termId, string displayText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void BulkAddSocialGraphCacheIdentifiers(List<string> followedEntities, Microsoft.Office.Server.Microfeed.Lookup lookupNow = Microsoft.Office.Server.Microfeed.Lookup.Never)
	{
	}

	internal MicroBlogEntity AddFollowedColleague(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity AddFollowedColleague(Microsoft.Office.Server.UserProfiles.Cache.UserData userData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity AddFollowedTag(Guid termID, string displayText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntity AddFollowedContent(FollowedItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
