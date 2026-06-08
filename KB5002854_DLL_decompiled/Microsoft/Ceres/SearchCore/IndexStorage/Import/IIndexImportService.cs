using Microsoft.Ceres.CoreServices.Services.Storage;

namespace Microsoft.Ceres.SearchCore.IndexStorage.Import;

public interface IIndexImportService
{
	void MaybeImportIndex(StoragePath indexCellDirectory);
}
