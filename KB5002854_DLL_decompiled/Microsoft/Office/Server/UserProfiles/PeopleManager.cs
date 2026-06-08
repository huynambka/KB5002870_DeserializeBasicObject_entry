using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PeopleManager
{
	public string EditProfileLink
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsMyPeopleListPublic
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int MyFollowingCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string[] GetFollowedTags(int cTagsToFetch)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static HashTagCollection GetTrendingTags()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void LoadMyData(PeopleDataTypes dataTypes)
	{
	}

	public void LoadData(string accountName, PeopleDataTypes dataTypes)
	{
	}

	public PersonProperties GetMyProperties()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfile(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfile(string accountName, bool createIfNotExist)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PersonProperties GetPropertiesFor(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal PersonProperties GetPropertiesFor(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetUserProfilePropertyFor(string accountName, string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IEnumerable<string> GetUserProfilePropertiesFor(UserProfilePropertiesForUser propertiesForUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<PersonProperties> GetMySuggestions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void HideSuggestion(string accountName)
	{
	}

	public void Follow(string accountName)
	{
	}

	public void StopFollowing(string accountName)
	{
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public void FollowTag(Guid value)
	{
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public void StopFollowingTag(Guid value)
	{
	}

	internal static void LogFollowingEngagementData(string followingType, string targetObjectType, string targetObjectId, string resultType)
	{
	}

	public bool AmIFollowing(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool IsFollowing(string possibleFollowerAccountName, string possibleFolloweeAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<PersonProperties> GetPeopleFollowedByMe()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<PersonProperties> GetPeopleFollowedBy(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<PersonProperties> GetMyFollowers()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<PersonProperties> GetFollowersFor(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool AmIFollowedBy(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetSingleValueProfileProperty(string accountName, string propertyName, string propertyValue)
	{
	}

	public void SetMultiValuedProfileProperty(string accountName, string propertyName, IList<string> propertyValues)
	{
	}

	public void SetMyProfilePicture(Stream picture)
	{
	}

	public string GetDefaultDocumentLibrary(string accountName, bool createSiteIfNotExists, PersonalSiteCreationPriority siteCreationPriority)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SetUsersPicture(Stream picture, string userName, Hashtable properties, bool allowUnsafeUpdates)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SetUsersPicture(Stream picture, Stream largePicture, string userName, Hashtable properties, bool allowUnsafeUpdates)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsPersonCurrentUser(UserProfile person)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
