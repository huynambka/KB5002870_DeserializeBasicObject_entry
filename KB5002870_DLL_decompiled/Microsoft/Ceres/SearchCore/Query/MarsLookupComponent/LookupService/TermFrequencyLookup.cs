using System;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class TermFrequencyLookup : ILookup<InternalResult<TermFrequencies>>
{
	private readonly LogContext log = new LogContext(typeof(TermFrequencyLookup));

	private readonly TermFrequencyParameters parameters;

	private readonly IIndexCellSelector cellSelector;

	private readonly IQueryExecutor queryExecutor;

	private readonly RequestLoadMap loadMap;

	public TermFrequencyLookup(TermFrequencyParameters parameters, IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, RequestLoadMap loadMap)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.parameters = parameters;
		this.cellSelector = cellSelector;
		this.queryExecutor = queryExecutor;
		this.loadMap = loadMap;
	}

	public InternalResult<TermFrequencies> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IIndexCellSelector indexCellSelector = cellSelector;
		GenerationId armageddon = GenerationId.Armageddon;
		long selectedGenerationId;
		IIndexCellSelection indexCells = indexCellSelector.Select(((GenerationId)(ref armageddon)).AsInt64(), out selectedGenerationId, string.Empty, loadMap);
		DictionaryFrequencyParameters val = CreateDictionaryFrequencyParameters(parameters, timeout);
		try
		{
			TermFrequencies result = queryExecutor.TermFrequencyLookup(val, indexCells, timeout, timer, loadMap);
			return new InternalResult<TermFrequencies>(result);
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
			ULS.SendTraceTag(2401179u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Exception during trem frequency lookup: {0}", new object[1] { Logs.ExceptionInfo(ex3) }));
			return new InternalResult<TermFrequencies>(ex3);
		}
	}

	internal static DictionaryFrequencyParameters CreateDictionaryFrequencyParameters(TermFrequencyParameters termFrequencyParameters, TimeSpan timeout)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DictionaryFrequencyParameters val = new DictionaryFrequencyParameters();
		val.FullTextIndex = termFrequencyParameters.FullTextIndex;
		val.MinimumFrequency = termFrequencyParameters.MinimumFrequency;
		val.MaxCount = termFrequencyParameters.MaxCount;
		val.IndexName = "FSIndex";
		val.ReturnOccurrences = termFrequencyParameters.ReturnOccurrences;
		val.StartTerm = termFrequencyParameters.StartTerm;
		val.TenantId = termFrequencyParameters.TenantId;
		val.Terms = termFrequencyParameters.Terms;
		val.Timeout = timeout;
		val.ExtendedPropertyBag = termFrequencyParameters.ExtendedPropertyBag;
		return val;
	}

	internal static TermFrequencyParameters CreateTermFrequencyParameters(DictionaryFrequencyParameters dictionaryFrequencyParameters, string indexSystem)
	{
		return new TermFrequencyParameters(indexSystem, dictionaryFrequencyParameters.TenantId, dictionaryFrequencyParameters.FullTextIndex, dictionaryFrequencyParameters.ReturnOccurrences, dictionaryFrequencyParameters.Terms.ToList(), dictionaryFrequencyParameters.MinimumFrequency, dictionaryFrequencyParameters.StartTerm, dictionaryFrequencyParameters.MaxCount, dictionaryFrequencyParameters.ExtendedPropertyBag);
	}
}
