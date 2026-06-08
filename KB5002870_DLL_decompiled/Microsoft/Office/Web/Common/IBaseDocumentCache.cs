using System.Threading.Tasks;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public interface IBaseDocumentCache
{
	void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion);

	void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion, bool useCacheLookup);

	void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary);

	void CheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool useCacheLookup);

	Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion);

	Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, bool useCacheLookup);

	Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary);

	Task CheckBaseDocumentAsync(BaseDocument baseDoc, BaseUser user, bool requiresVersion, string canary, bool useCacheLookup);

	void CacheCheckedBaseDocument(BaseDocument baseDoc);

	void MiniCheckBaseDocument(BaseDocument baseDoc, BaseUser user, bool requiresVersion);

	void UpdateCheckedBaseDocInCache(BaseDocument baseDoc, BaseUser user, bool requiresVersion);

	void Dispose();
}
