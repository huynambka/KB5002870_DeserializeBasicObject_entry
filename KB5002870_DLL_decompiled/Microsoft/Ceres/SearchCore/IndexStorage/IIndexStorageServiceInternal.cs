using Microsoft.Ceres.SearchCore.Services.IndexStorage;

namespace Microsoft.Ceres.SearchCore.IndexStorage;

internal interface IIndexStorageServiceInternal : IIndexStorageService
{
	void PrepareStorage();
}
