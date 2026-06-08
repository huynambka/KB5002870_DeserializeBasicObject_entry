using System.Web;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICacheProfile
{
	string Title { get; }

	bool SafeForAuthenticatedUse { get; }

	int ID { get; }

	string Description { get; }

	bool CacheForEditRights { get; }

	bool VaryByRights { get; }

	bool EnableCache { get; }

	int Duration { get; }

	string VaryByParam { get; }

	bool CheckForUpdates { get; }

	HttpCacheability Cacheability { get; }

	string VaryByHeader { get; }

	bool CheckForRights { get; }

	string VaryByCustom { get; }

	string Url { get; }
}
