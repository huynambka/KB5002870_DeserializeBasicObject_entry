using Microsoft.Ceres.CoreServices.Services.Storage;

namespace Microsoft.Ceres.SearchCore.IndexStorage.Import;

internal interface IIndexImporter
{
	void ImportDirectory(StoragePath source, StoragePath target);
}
