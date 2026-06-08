using System;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class DictionaryFrequencyLookup : ILookup<InternalResult<DictionaryFrequencyResult>>
{
	private readonly LogContext log = new LogContext(typeof(TermFrequencyLookup));

	private readonly DictionaryFrequencyParameters parameters;

	private readonly IIndexCellSelector cellSelector;

	private readonly IQueryExecutor queryExecutor;

	private readonly RequestLoadMap loadMap;

	public DictionaryFrequencyLookup(DictionaryFrequencyParameters parameters, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, RequestLoadMap loadMap)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.parameters = parameters;
		this.cellSelector = cellSelector;
		this.queryExecutor = queryExecutor;
		this.loadMap = loadMap;
	}

	public InternalResult<DictionaryFrequencyResult> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IIndexCellSelector indexCellSelector = cellSelector;
		GenerationId armageddon = GenerationId.Armageddon;
		long selectedGenerationId;
		IIndexCellSelection indexCells = indexCellSelector.Select(((GenerationId)(ref armageddon)).AsInt64(), out selectedGenerationId, string.Empty, loadMap);
		try
		{
			DictionaryFrequencyResult result = queryExecutor.DictionaryFrequencyLookup(parameters, indexCells, timeout, timer, loadMap);
			return new InternalResult<DictionaryFrequencyResult>(result);
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(9196362u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Exception during dictionary frequency lookup: {0}", new object[1] { Logs.ExceptionInfo(ex3) }));
			return new InternalResult<DictionaryFrequencyResult>(ex3);
		}
	}
}
