using Microsoft.Ceres.CoreServices.Services.Storage;

namespace Microsoft.Ceres.SearchCore.IndexStorage.Import;

internal interface IIndexImportLocator
{
	StoragePath DecideImportDirectory(StoragePath target);
}
