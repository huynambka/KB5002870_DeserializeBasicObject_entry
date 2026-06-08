using System;
using System.Web.Caching;

namespace Microsoft.Office.Project.Server.Utility;

internal interface IPJCache
{
	object this[string key] { get; }

	void Clear();

	void Insert(string key, object value, CacheDependency dependencies, DateTime absoluteExpiration, TimeSpan slidingExpiration, CacheItemPriority priority, CacheItemRemovedCallback onRemoveCallback);

	object Remove(string key);
}
