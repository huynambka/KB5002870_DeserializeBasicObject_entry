using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class PersonalCacheDataManager
{
	internal const string PersonalCacheFieldHashCode = "HashCode";

	internal const string PersonalCacheFieldTitle = "Title";

	internal const string PersonalCacheFieldValue = "Value";

	internal const string PersonalCacheFieldVersion = "CacheVersion";

	internal const string PersonalCacheListName = "SharePointHomeCacheList";

	internal const string StrContentType = "ContentType";

	internal const string StrFileLeafRef = "FileLeafRef";

	internal bool CreateIfMissing
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SPResourcePath FolderPath
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SPSite PersonalSite
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserProfile Profile
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal PersonalCacheDataManager(UserProfile profile, SPResourcePath folderPath, bool createIfMissing)
	{
	}

	internal List<PersonalCacheItem> ReadCacheOrCreate(string[] requiredCacheKeys, bool orderByID = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void WriteCache(PersonalCacheItem[] cacheItems)
	{
	}

	internal void DeleteCacheItemsAsync(PersonalCacheItem[] cacheItems)
	{
	}
}
