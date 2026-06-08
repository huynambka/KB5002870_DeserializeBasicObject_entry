using System.IO;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal abstract class TemplateInfo
{
	internal abstract string TemplateUrl { get; }

	internal abstract string CacheKey { get; }

	internal abstract string Hash { get; }

	internal abstract string VirtualPathProviderCacheKeyPrefix { get; }

	internal abstract Stream Open();
}
