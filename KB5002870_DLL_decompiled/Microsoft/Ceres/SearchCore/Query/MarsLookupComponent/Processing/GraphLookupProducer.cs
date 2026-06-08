using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.GraphModel;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class GraphLookupProducer : SingleOutputProducer<GraphLookupOperator>
{
	private readonly IMarsLookupService lookupService;

	private readonly LogContext log = GraphLookupOperator.LogContext;

	private int inputFieldCount;

	private readonly IUpdateableRecord holder;

	private int regularEdgesOutputFieldPos;

	private int selfContainedEdgesOutputFieldPos;

	private int selfContainedEdgesRanksOutputFieldPos;

	private IUpdateableBlobField regularEdgesOutputField;

	private IUpdateableBlobField selfContainedEdgesOutputField;

	private IUpdateableListField<double?> selfContainedEdgesRanksOutputField;

	public GraphLookupProducer(IMarsLookupService lookupService, Func<ISchemaCatalog> schemaCatalog, IQueryHealthMonitoringService queryHealthMonitoringService, IRecordSetTypeDescriptor outputType)
	{
		this.lookupService = lookupService;
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType.RecordType);
		holder = val.CreateUpdatableRecord();
	}

	protected override void Initialize()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		((RecordProducerBase<GraphLookupOperator>)(object)this).Initialize();
		IRecordTypeDescriptor recordType = ((RecordProducerBase<GraphLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		inputFieldCount = recordType.Count;
		((RecordProducerBase<GraphLookupOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<GraphLookupOperator>)(object)this).OutputType, (IRecord)(object)holder);
		regularEdgesOutputFieldPos = ((RecordProducerBase<GraphLookupOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.RegularEdgesOutputFieldName);
		regularEdgesOutputField = (IUpdateableBlobField)holder[regularEdgesOutputFieldPos];
		selfContainedEdgesOutputFieldPos = ((RecordProducerBase<GraphLookupOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.SelfContainedEdgesOutputFieldName);
		selfContainedEdgesOutputField = (IUpdateableBlobField)holder[selfContainedEdgesOutputFieldPos];
		selfContainedEdgesRanksOutputFieldPos = ((RecordProducerBase<GraphLookupOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.SelfContainedEdgesRanksOutputFieldName);
		selfContainedEdgesRanksOutputField = (IUpdateableListField<double?>)(object)holder[selfContainedEdgesRanksOutputFieldPos];
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected O, but got Unknown
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Expected O, but got Unknown
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Expected O, but got Unknown
		if (record == null)
		{
			return;
		}
		Guid correlationId = GetCorrelationId(record);
		Guid tenantId = GetTenantId(record);
		int rowLimit = GetRowLimit(record);
		string indexSystemName = GetIndexSystemName(record);
		GenerationId generationId = GetGenerationId(record);
		string graphQuery = GetGraphQuery(record);
		TreeNode graphQueryTree = GetGraphQueryTree(record);
		TreeNode queryTree = GetQueryTree(record);
		long userId = GetUserId(record);
		TimeSpan timeout = GetTimeout(record);
		IGraphRankingModel graphRankingModel = GetGraphRankingModel(record);
		bool graphRestrictionMode = GetGraphRestrictionMode(record);
		List<long> validActorIds = GetValidActorIds(record);
		bool flag = LogCorrelationId(correlationId);
		IDictionary<Guid?, long?> actorGuidTable = GetActorGuidTable(record);
		if (validActorIds.Count < 1)
		{
			ULS.SendTraceTag(6411072u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Valid actor id list is empty", new object[0]));
		}
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(6411073u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Valid Actor Id Count '{0}'. Valid ActorIds = <name>'{1}'</name>", new object[2]
			{
				validActorIds.Count,
				string.Join(",", validActorIds)
			}));
		}
		try
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			ULS.SendTraceTag(6324288u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Graph query - {0}.", new object[2]
			{
				GetLoggableGraphQuery(graphQuery),
				generationId
			}));
			List<Edge> list = QueryGraph(indexSystemName, graphQueryTree, generationId, tenantId, correlationId, userId, null, timeout, validActorIds, actorGuidTable);
			if (log.IsVerboseExEnabled())
			{
				ULS.SendTraceTag(3678350u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Edge Count='{0}', GenerationId='{1}'.", new object[2] { list.Count, generationId }));
			}
			int num = 0;
			int num2 = 0;
			List<Edge> list2 = new List<Edge>();
			List<Edge> selfContainedEdges = new List<Edge>();
			List<double?> ranks = new List<double?>();
			int num3 = 0;
			Dictionary<ObjectSourceEnum, List<Edge>> dictionary = list.GroupBy(delegate(Edge edge)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				EdgeProperties properties2 = ((Edge)(ref edge)).Properties;
				return (ObjectSourceEnum)((EdgeProperties)(ref properties2)).ObjectSource;
			}).ToDictionary((IGrouping<ObjectSourceEnum, Edge> g) => g.Key, (IGrouping<ObjectSourceEnum, Edge> g) => g.ToList());
			list2 = (dictionary.ContainsKey((ObjectSourceEnum)1) ? dictionary[(ObjectSourceEnum)1] : list2);
			if (rowLimit > 0)
			{
				selfContainedEdges = (dictionary.ContainsKey((ObjectSourceEnum)2) ? dictionary[(ObjectSourceEnum)2] : selfContainedEdges);
				selfContainedEdges = selfContainedEdges.Where(delegate(Edge edge)
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					EdgeProperties properties2 = ((Edge)(ref edge)).Properties;
					return ((EdgeProperties)(ref properties2)).GetBlobAsDictionary() != null;
				}).Distinct(new EdgeComparer()).ToList();
				RankAndSortEdges(ref selfContainedEdges, graphRankingModel, out ranks);
				if (selfContainedEdges.Count > rowLimit)
				{
					selfContainedEdges.RemoveRange(rowLimit - 1, selfContainedEdges.Count - rowLimit);
					ranks.RemoveRange(rowLimit - 1, ranks.Count - rowLimit);
				}
			}
			if (list2 != null && list2.Count > 0)
			{
				OrNode val = new OrNode();
				ScopeNode val2 = new ScopeNode("IndexDocId");
				((UnaryNode)val2).Node = (TreeNode)(object)val;
				ScopeNode val3 = val2;
				long num4;
				if (list2.Count != 0)
				{
					Edge val4 = list2[0];
					num4 = ((Edge)(ref val4)).ObjectId;
				}
				else
				{
					num4 = -1L;
				}
				long num5 = num4;
				List<Edge> list3 = new List<Edge>();
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					Edge val5 = list2[num6];
					long objectId = ((Edge)(ref val5)).ObjectId;
					if (objectId != num5)
					{
						double num7 = graphRankingModel.Rank(list3);
						if (log.IsVerboseExEnabled())
						{
							ULS.SendTraceTag(6100544u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("DocumentId ='{0}' , Rank = '{1}', EdgeCount = '{2}'", new object[3] { num5, num7, list3.Count }));
						}
						((GroupNode)val).AddNode(GraphLookupUtils.CreateGraphNode(num5, num7));
						list3.Clear();
						num5 = objectId;
					}
					list3.Add(list2[num6]);
					Edge val6 = list2[num6];
					EdgeProperties properties = ((Edge)(ref val6)).Properties;
					if (((EdgeProperties)(ref properties)).IsPublic)
					{
						num2++;
					}
					else
					{
						num++;
					}
				}
				if (list3.Count != 0)
				{
					double num8 = graphRankingModel.Rank(list3);
					if (log.IsVerboseExEnabled())
					{
						ULS.SendTraceTag(6100545u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("DocumentId ='{0}' , Rank = '{1}', EdgeCount = '{2}'", new object[3] { num5, num8, list3.Count }));
					}
					((GroupNode)val).AddNode(GraphLookupUtils.CreateGraphNode(num5, num8));
					list3.Clear();
				}
				if (log.IsVerboseExEnabled())
				{
					ULS.SendTraceTag(3678351u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Graph docId OrNode='{0}'", new object[2] { val, generationId }));
				}
				AndNode val7 = new AndNode();
				((GroupNode)val7).AddNode(queryTree);
				if (graphRestrictionMode)
				{
					((GroupNode)val7).AddNode((TreeNode)(object)val3);
				}
				else
				{
					RankNode val8 = new RankNode();
					((OrderedGroupNode)val8).PrimaryNode = (TreeNode)(object)val3;
					((GroupNode)val7).AddNode((TreeNode)(object)val8);
				}
				SetQueryTree(record, (TreeNode)(object)val7);
			}
			else if (graphRestrictionMode)
			{
				AndNode val9 = new AndNode();
				((GroupNode)val9).AddNode(queryTree);
				((GroupNode)val9).AddNode((TreeNode)new TokenNode(""));
				SetQueryTree(record, (TreeNode)(object)val9);
			}
			ULS.SendTraceTag(6650077u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Lookup results, public fast index edge count - {0}, private fast index edge count - {1}, self contained edges total - {2}, self contained edges after cut off - {3}, total edges - {4}", new object[5]
			{
				num2,
				num,
				num3,
				selfContainedEdges.Count,
				num2 + num + selfContainedEdges.Count
			}));
			holder.UpdateFrom(record, inputFieldCount);
			regularEdgesOutputField.BlobValue = Enumerable.ToBytes<Edge>((IEnumerable<Edge>)list2);
			selfContainedEdgesOutputField.BlobValue = Enumerable.ToBytes<Edge>((IEnumerable<Edge>)selfContainedEdges);
			selfContainedEdgesRanksOutputField.List = ranks;
			base.SetNextRecord((IRecord)(object)holder);
			stopwatch.Stop();
			ULS.SendTraceTag(5022871u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}

	private static void RankAndSortEdges(ref List<Edge> selfContainedEdges, IGraphRankingModel rankingModel, out List<double?> ranks)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ranks = new List<double?>(selfContainedEdges.Count);
		for (int i = 0; i < selfContainedEdges.Count; i++)
		{
			ranks.Add(rankingModel.Rank(new List<Edge> { selfContainedEdges[i] }));
		}
		var source = from v in selfContainedEdges.Zip(ranks, (Edge e, double? r) => new
			{
				Edge = e,
				Rank = r
			})
			orderby v.Rank descending
			select v;
		selfContainedEdges = source.Select(re => re.Edge).ToList();
		ranks = source.Select(re => re.Rank).ToList();
	}

	private List<Edge> QueryGraph(string indexSystemName, TreeNode tree, GenerationId generationId, Guid tenantId, Guid correlationId, long userId, string routingId, TimeSpan timeout, List<long> validActorIds, IDictionary<Guid?, long?> actorGuidTable = null)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(3678352u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Executing graph query, IndexSystemName='{0}', GenerationId='{1}'. Valid actor Ids <name> '{2}' </name>", new object[3]
			{
				indexSystemName,
				generationId,
				string.Join(",", validActorIds)
			}));
		}
		IQuery val = GraphLookupUtils.CreateCheetahQuery(tree, correlationId, tenantId, userId, actorGuidTable);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, (IDictionary<string, object>)dictionary, tenantId);
		GraphQueryResult val2 = lookupService.ExecuteGraphQueryWithPropertyBag(Packer.Pack((ICheetahMessage)(object)val), (long?)((GenerationId)(ref generationId)).AsInt64(), tenantId, Guid.Empty, correlationId, indexSystemName, userId, routingId, timeout, validActorIds, (IDictionary<string, object>)dictionary);
		stopwatch.Stop();
		return val2.Edges ?? new List<Edge>();
	}

	internal static string GetLoggableGraphQuery(string graphQuery)
	{
		string pattern = "([aA][cC][tT][oO][rR]\\(\\s*)(\\d+|[Mm][Ee])";
		string replacement = "$1<name>$2</name>";
		Regex regex = new Regex(pattern);
		return regex.Replace(graphQuery, replacement);
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.CorrelationIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.CorrelationIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private string GetIndexSystemName(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.IndexSystemFieldName))
		{
			text = ((IStringField)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.IndexSystemFieldName]).StringValue;
		}
		ULS.SendTraceTag(4333898u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator using Index System : {0} ", new object[1] { text }));
		return text;
	}

	private Guid GetTenantId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.TenantIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.TenantIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private int GetRowLimit(IRecord record)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.RowLimitFieldName))
		{
			result = ((IInt32Field)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.RowLimitFieldName]).Int32Value;
		}
		return result;
	}

	private GenerationId GetGenerationId(IRecord record)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		GenerationId last = GenerationId.Last;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GenerationIdFieldName))
		{
			long int64Value = ((IInt64Field)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GenerationIdFieldName]).Int64Value;
			((GenerationId)(ref last))._002Ector(int64Value);
		}
		return last;
	}

	private string GetGraphQuery(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphQueryFieldName))
		{
			result = ((IStringField)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphQueryFieldName]).StringValue;
		}
		return result;
	}

	private TreeNode GetGraphQueryTree(IRecord record)
	{
		TreeNode result = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphQueryTreeFieldName))
		{
			IField obj = record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphQueryTreeFieldName];
			ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			result = val.TreeNode;
		}
		return result;
	}

	private TreeNode GetQueryTree(IRecord record)
	{
		TreeNode result = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.QueryTreeFieldName))
		{
			IField obj = record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.QueryTreeFieldName];
			ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			result = val.TreeNode;
		}
		return result;
	}

	private void SetQueryTree(IRecord record, TreeNode tree)
	{
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.QueryTreeFieldName))
		{
			IField obj = record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.QueryTreeFieldName];
			IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)(object)((obj is IUpdateableTreeNodeField) ? obj : null);
			val.TreeNode = tree;
		}
	}

	private long GetUserId(IRecord record)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		long result = -1L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.UserIdFieldName))
		{
			result = ((IInt64Field)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.UserIdFieldName]).Int64Value;
		}
		return result;
	}

	private List<long> GetValidActorIds(IRecord record)
	{
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.ValidActorIdsFieldName))
		{
			IList<long?> list = ((IListField<long?>)(object)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.ValidActorIdsFieldName]).List;
			if (list != null)
			{
				return list.Select((long? id) => id.Value).ToList();
			}
		}
		return new List<long>();
	}

	private IDictionary<Guid?, long?> GetActorGuidTable(IRecord record)
	{
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.ActorGuidTableFieldName))
		{
			IDictionary<Guid?, long?> dictionary = ((IDictionaryField<Guid?, long?>)(object)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.ActorGuidTableFieldName]).Dictionary;
			if (dictionary != null)
			{
				return dictionary;
			}
		}
		return new Dictionary<Guid?, long?>();
	}

	private TimeSpan GetTimeout(IRecord record)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.TimeoutFieldName))
		{
			int num2 = record.Descriptor.Type.Position(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.TimeoutFieldName);
			if (num2 > -1)
			{
				num = ((IInt32Field)((IFieldTuple)record)[num2]).Int32Value;
			}
		}
		return (num < 1) ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(num);
	}

	private IGraphRankingModel GetGraphRankingModel(IRecord record)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		string graphRankingModelString = null;
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphRankingModelFieldName))
		{
			graphRankingModelString = ((IStringField)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphRankingModelFieldName]).StringValue;
		}
		return GraphRankingUtils.GetGraphRankingModel(graphRankingModelString);
	}

	private bool GetGraphRestrictionMode(IRecord record)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsFieldNameSet(((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphRestrictionModeFieldName))
		{
			string stringValue = ((IStringField)record[((RecordProducerBase<GraphLookupOperator>)(object)this).Operator.GraphRestrictionModeFieldName]).StringValue;
			if (stringValue != null)
			{
				return !stringValue.Equals("false", StringComparison.InvariantCultureIgnoreCase);
			}
			return true;
		}
		return true;
	}

	private bool LogCorrelationId(Guid correlationIdToSet)
	{
		bool result = false;
		if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
		{
			ULS.CorrelationStart(correlationIdToSet);
			result = true;
		}
		else if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(3678354u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("CorrelationStart, Not starting a correlation\r\n                        as either the id for correlation is already set or its value is Guid.Empty", new object[0]));
		}
		return result;
	}
}
