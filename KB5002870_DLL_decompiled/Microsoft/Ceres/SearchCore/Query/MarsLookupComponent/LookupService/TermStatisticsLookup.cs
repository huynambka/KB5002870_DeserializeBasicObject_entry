using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class TermStatisticsLookup : ILookup<InternalResult<IList<byte[]>>>
{
	private readonly LogContext log = new LogContext(typeof(TermStatisticsLookup));

	private readonly TermStatisticsParameters parameters;

	private readonly IQueryExecutor queryExecutor;

	private readonly IIndexCellSelector selector;

	private readonly RequestLoadMap loadMap;

	public TermStatisticsLookup(TermStatisticsParameters parameters, IIndexCellSelector selector, IQueryExecutor queryExecutor, RequestLoadMap loadMap)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.parameters = parameters;
		this.selector = selector;
		this.queryExecutor = queryExecutor;
		this.loadMap = loadMap;
	}

	public InternalResult<IList<byte[]>> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		IIndexCellSelector indexCellSelector = selector;
		GenerationId queryGeneration = ((AbstractQueryParameters)parameters).QueryGeneration;
		long selectedGenerationId;
		IIndexCellSelection indexCells = indexCellSelector.Select(((GenerationId)(ref queryGeneration)).AsInt64(), out selectedGenerationId, "", loadMap);
		((AbstractQueryParameters)parameters).QueryGeneration = GenerationId.op_Implicit(selectedGenerationId);
		((AbstractQueryParameters)parameters).Timeout = timeout;
		try
		{
			return new InternalResult<IList<byte[]>>(queryExecutor.TermStatisticsLookup(parameters, indexCells, timeout, timer, loadMap));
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
			ULS.SendTraceTag(2401180u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query execution failed: " + Logs.ExceptionInfo(ex3), new object[0]));
			return new InternalResult<IList<byte[]>>(ex3);
		}
	}
}
