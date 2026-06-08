using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PersonalCache
{
	public PersonalCache()
	{
	}

	public PersonalCache(UserProfile profile)
	{
	}

	public PersonalCache(UserProfile profile, SPServiceContext serviceContext)
	{
	}

	public PersonalCache(UserProfile profile, SPServiceContext serviceContext, SPUserToken userToken)
	{
	}

	public PersonalCacheItem[] ReadCache(string folderPathDecoded)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PersonalCacheItem[] ReadCacheOrCreate(SPResourcePath folderPath, string[] requiredCacheKeys, bool createIfMissing)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PersonalCacheItem[] ReadCacheOrCreateOrderById(SPResourcePath folderPath, string[] requiredCacheKeys, bool createIfMissing)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void WriteCache(PersonalCacheItem[] cacheItems)
	{
	}

	public void DeleteCacheItemsAsync(PersonalCacheItem[] cacheItems)
	{
	}

	public void LoadUserProfile(string email)
	{
	}

	public void LoadLocalUserProfile(string email, bool isAppOnlyRequest)
	{
	}
}
