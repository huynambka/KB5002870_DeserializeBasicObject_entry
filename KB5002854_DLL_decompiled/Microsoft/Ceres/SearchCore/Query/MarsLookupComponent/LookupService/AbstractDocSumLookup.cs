using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal abstract class AbstractDocSumLookup<T> : ILookup<InternalResult<T>>
{
	private sealed class DescribeResultsMerger : ISecondPassDescription
	{
		private readonly IList<long>[] fragmentDocuments;

		private readonly long genId;

		private readonly IIndexCell[] positionToIndexCell;

		private readonly IDictionary<IIndexCell, int> indexCellToPosition;

		public IEnumerable<IIndexCell> MergeSequence { get; private set; }

		public IList<Pair<IIndexCell, long>> TargetCells { get; private set; }

		public string AggregationSpecification { get; set; }

		public IList<IList<DocSumCollapseValue>> CollapseValues => new List<IList<DocSumCollapseValue>>();

		public int IndexCellCount { get; set; }

		public IList<long> GetResultDocumentIds(IIndexCell sourceCell)
		{
			return fragmentDocuments[indexCellToPosition[sourceCell]];
		}

		public DescribeResultsMerger(IIndexCellSelection selection, List<int> involvedFragments, IEnumerable<int> mergeSequence, IList<long>[] fragmentDocuments, long genId)
		{
			this.fragmentDocuments = fragmentDocuments;
			this.genId = genId;
			int num = 0;
			List<IIndexCell> list = selection.Cells.ToList();
			positionToIndexCell = new IndexCell[fragmentDocuments.Length];
			indexCellToPosition = new Dictionary<IIndexCell, int>();
			foreach (IIndexCell item2 in list)
			{
				indexCellToPosition.Add(item2, involvedFragments[num]);
				positionToIndexCell[involvedFragments[num]] = item2;
				num++;
			}
			List<IIndexCell> list2 = new List<IIndexCell>();
			if (mergeSequence != null)
			{
				foreach (int item3 in mergeSequence)
				{
					list2.Add(positionToIndexCell[item3]);
				}
			}
			else
			{
				IIndexCell item = list.Single();
				if (fragmentDocuments.Length > 0 && fragmentDocuments[0] != null)
				{
					for (int i = 0; i < fragmentDocuments[0].Count; i++)
					{
						list2.Add(item);
					}
				}
			}
			TargetCells = list.Select((IIndexCell c) => Pair.Of<IIndexCell, long>(c, genId)).ToList();
			MergeSequence = list2;
			IndexCellCount = list.Count;
		}
	}

	private static readonly List<int> singleFragment = new List<int> { 0 };

	private readonly LogContext log;

	private readonly IIndexCellSelector cellSelector;

	private readonly IQueryExecutor queryExecutor;

	private readonly IList<long> documentIds;

	private readonly IList<FieldSpec> docSumFields;

	private readonly long generationId;

	private readonly Guid tenantId;

	private readonly Guid correlationId;

	private readonly string routingId;

	private readonly byte[] serializedQuery;

	private int[] mergeOrder;

	private IList<long>[] fragmentDocuments;

	private readonly List<int> involvedFragments;

	private readonly bool enableCompression;

	private readonly RequestLoadMap loadMap;

	private readonly IDictionary<string, object> extendedPropertyBag;

	public AbstractDocSumLookup(IIndexCellSelector cellSelector, IQueryExecutor queryExecutor, IList<long> documentIds, IList<FieldSpec> docSumFields, long generationId, Guid tenantId, Guid correlationId, string routingId, byte[] serializedQuery, bool enableCompression, RequestLoadMap loadMap, IDictionary<string, object> extendedPropertyBag, LogContext log)
	{
		this.documentIds = documentIds;
		this.docSumFields = docSumFields;
		this.generationId = generationId;
		this.tenantId = tenantId;
		this.correlationId = correlationId;
		this.routingId = routingId;
		this.serializedQuery = serializedQuery;
		this.queryExecutor = queryExecutor;
		this.cellSelector = cellSelector;
		this.enableCompression = enableCompression;
		this.loadMap = loadMap;
		this.extendedPropertyBag = extendedPropertyBag;
		this.log = log;
		involvedFragments = PrepareFragments(cellSelector.IndexSystem.FragmentCount);
	}

	private List<int> PrepareFragments(int fragmentCount)
	{
		if (fragmentCount == 1)
		{
			fragmentDocuments = new IList<long>[1];
			fragmentDocuments[0] = documentIds;
			mergeOrder = null;
			return singleFragment;
		}
		fragmentDocuments = new List<long>[fragmentCount];
		if (documentIds != null && documentIds.Count > 0)
		{
			mergeOrder = new int[documentIds.Count];
			for (int i = 0; i < documentIds.Count; i++)
			{
				int num = DocumentDistribution.FindFragmentForDocument(fragmentCount, documentIds[i]);
				if (fragmentDocuments[num] == null)
				{
					fragmentDocuments[num] = new List<long>();
				}
				fragmentDocuments[num].Add(documentIds[i]);
				mergeOrder[i] = num;
			}
			List<int> list = new List<int>();
			for (int j = 0; j < fragmentCount; j++)
			{
				if (fragmentDocuments[j] != null)
				{
					list.Add(j);
				}
			}
			return list;
		}
		List<int> list2 = new List<int>();
		mergeOrder = new int[0];
		for (int k = 0; k < fragmentCount; k++)
		{
			list2.Add(k);
		}
		return list2;
	}

	public InternalResult<T> Run(TimeSpan timeout, EventTimer timer)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		long selectedGenerationId;
		IIndexCellSelection selection = cellSelector.Select(generationId, out selectedGenerationId, routingId, loadMap, involvedFragments.ToArray());
		DescribeResultsParameters val = new DescribeResultsParameters();
		((AbstractQueryParameters)val).QueryGeneration = (GenerationId)((selectedGenerationId < 0) ? GenerationId.Last : new GenerationId(selectedGenerationId));
		((AbstractQueryParameters)val).TenantId = tenantId;
		((AbstractQueryParameters)val).CorrelationId = correlationId;
		((AbstractQueryParameters)val).RequestFields = docSumFields;
		val.DocumentIds = documentIds;
		((AbstractQueryParameters)val).Timeout = timeout;
		((AbstractQueryParameters)val).ExtendedPropertyBag = extendedPropertyBag;
		DescribeResultsParameters val2 = val;
		if (enableCompression)
		{
			((AbstractQueryParameters)val2).Query = serializedQuery;
		}
		else
		{
			((AbstractQueryParameters)val2).SerializedQuery = serializedQuery;
		}
		List<int> list = involvedFragments;
		int[] mergeSequence = mergeOrder;
		IList<long>[] array = fragmentDocuments;
		GenerationId queryGeneration = ((AbstractQueryParameters)val2).QueryGeneration;
		DescribeResultsMerger describeResultsMerger = new DescribeResultsMerger(selection, list, mergeSequence, array, ((GenerationId)(ref queryGeneration)).AsInt64());
		if (((AbstractQueryParameters)val2).ExtendedPropertyBag != null && ((AbstractQueryParameters)val2).ExtendedPropertyBag.TryGetValue("AggregationSpecification", out var value))
		{
			describeResultsMerger.AggregationSpecification = value as string;
		}
		try
		{
			T result = ExecuteDescribeResults(queryExecutor, val2, describeResultsMerger, timeout, timer, selection, loadMap, selectedGenerationId);
			return new InternalResult<T>(result);
		}
		catch (ThreadAbortException)
		{
			return null;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (TimeoutException ex3)
		{
			ULS.SendTraceTag(2741922u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Describe results timed out.", new object[1] { Logs.ExceptionInfo((Exception)ex3) }));
			throw new EvaluationException("Describe results timed out.", (Exception)ex3);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2401171u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Exception during describe results execution.", new object[1] { Logs.ExceptionInfo(ex4) }));
			return new InternalResult<T>(ex4);
		}
	}

	protected abstract T ExecuteDescribeResults(IQueryExecutor queryExecutor, DescribeResultsParameters parameters, ISecondPassDescription mergedescription, TimeSpan timeout, EventTimer timer, IIndexCellSelection selection, RequestLoadMap loadmap, long generationid);
}
