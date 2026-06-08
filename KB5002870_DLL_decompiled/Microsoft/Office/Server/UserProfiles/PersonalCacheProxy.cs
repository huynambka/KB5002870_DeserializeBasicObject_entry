using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class PersonalCacheProxy : Microsoft.Office.Server.UserProfiles.IClientAppInterface
{
	void Microsoft.Office.Server.UserProfiles.IClientAppInterface.SetContext(Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContextBase context)
	{
	}

	internal PersonalCacheItem[] ReadCacheOrCreate(SPResourcePath folderPath, string email, string[] requiredCacheKeys, bool provisionIfMissing, bool orderByID = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void WriteCache(string email, PersonalCacheItem[] cacheItems)
	{
	}

	internal void DeleteCacheItemsAsync(string email, PersonalCacheItem[] cacheItems)
	{
	}
}
