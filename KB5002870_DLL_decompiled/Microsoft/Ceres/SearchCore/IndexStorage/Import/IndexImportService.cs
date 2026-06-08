using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.IndexStorage.Import;

public sealed class IndexImportService : IIndexImportService
{
	private readonly ILogFront log;

	private readonly IIndexImportLocator locator;

	private readonly IIndexImporter importer;

	private bool didRunSuccessfully;

	public IndexImportService(string indexSystem, string indexCell, IStorage storage, bool importIndex, bool rethrowScanException = true)
	{
		log = LoggingUtils.GetLoggerFront((LogCategory)0, indexSystem, indexCell);
		importer = new IndexImporter(storage, indexSystem, indexCell);
		locator = new IndexImportLocator(storage, indexSystem, indexCell, importIndex, rethrowScanException);
	}

	internal IndexImportService(IIndexImportLocator locator, IIndexImporter importer)
	{
		log = LoggingUtils.GetLoggerFront((LogCategory)0, "TestSystem", "TestCell");
		this.locator = locator;
		this.importer = importer;
	}

	public void MaybeImportIndex(StoragePath indexCellDirectory)
	{
		if (!didRunSuccessfully)
		{
			StoragePath val = locator.DecideImportDirectory(indexCellDirectory);
			if (val != null)
			{
				importer.ImportDirectory(val, indexCellDirectory);
			}
			didRunSuccessfully = true;
		}
		else
		{
			log.TraceTag(6903698u, "MaybeImportIndex", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\IndexStorage\\Import\\IndexImportService.cs", 59).Edge().Medium("Ignoring call to maybe import index, {0} has already been successfully processed.", new object[1] { indexCellDirectory });
		}
	}
}
