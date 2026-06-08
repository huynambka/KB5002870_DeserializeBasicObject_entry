using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Search.EmailDigest.Common;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class EmailDigestTenantCache : TenantCacheBase
{
	internal Dictionary<string, Person> PersonsCache { get; set; }

	internal Dictionary<string, UserPicture> UserPicturesCache { get; set; }

	internal Stream CachedDefaultUserProfilePictureStream { get; set; }

	public EmailDigestTenantCache()
	{
		PersonsCache = new Dictionary<string, Person>();
		UserPicturesCache = new Dictionary<string, UserPicture>();
	}

	public new void Dispose()
	{
		base.Dispose();
		if (UserPicturesCache != null)
		{
			foreach (KeyValuePair<string, UserPicture> item in UserPicturesCache.Where((KeyValuePair<string, UserPicture> picture) => picture.Value.Data != null))
			{
				item.Value.Data.Dispose();
			}
		}
		if (CachedDefaultUserProfilePictureStream != null)
		{
			CachedDefaultUserProfilePictureStream.Dispose();
		}
	}
}
