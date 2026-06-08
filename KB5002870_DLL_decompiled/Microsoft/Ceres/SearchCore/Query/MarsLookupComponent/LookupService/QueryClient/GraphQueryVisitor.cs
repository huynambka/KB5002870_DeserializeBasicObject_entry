using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;
using no.fast.cheetah;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class GraphQueryVisitor<TParameter> : GraphQueryModelVisitorAdapter where TParameter : ExecuteGraphQueryParameters
{
	public delegate ExecuteQueryTask<TParameter, ExecuteGraphQueryResult> CreateGraphQueryTask(QuerySession querySession, ExecuteGraphQueryParameters queryParameters, IIndexCell indexCell, IIndexCellSelection indexCellSelection, string indexName, ResourcePool<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> tasks, IQueryTask failoverSourceTask);

	private sealed class VisitorState
	{
		private List<Tuple<IQueryNode, IQueryNode>> replacementList;

		public IQueryNode Node { get; private set; }

		public IEnumerable<Tuple<IQueryNode, IQueryNode>> ReplacementList => replacementList;

		public VisitorState(IQueryNode node)
		{
			Node = node;
		}

		public void AddReplacement(IQueryNode original, IQueryNode replacement)
		{
			if (replacementList == null)
			{
				replacementList = new List<Tuple<IQueryNode, IQueryNode>>();
			}
			replacementList.Add(Tuple.Create<IQueryNode, IQueryNode>(original, replacement));
		}
	}

	private int fragmentCount;

	private long queryGenerationId;

	private CreateGraphQueryTask queryTaskCreator;

	private QuerySession querySession;

	private TParameter graphQueryParameters;

	private ResourcePool<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> tasks;

	private long selectedGenerationId;

	private IIndexCellSelector indexCellSelector;

	private IQuery query;

	private readonly LogContext log = new LogContext("[ GraphQueryVisitor ] ");

	private List<long> validActorIds;

	private readonly RequestLoadMap loadMap;

	private readonly bool createActorQuery;

	private readonly Stack<VisitorState> visitorStates;

	public IDictionary<Guid, int> QueryTasksMap { get; private set; }

	public List<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> QueryTasks { get; private set; }

	public GraphQueryVisitor(CreateGraphQueryTask queryTaskCreator, QuerySession querySession, IIndexCellSelector indexCellSelector, TParameter graphQueryParameters, IQuery query, ResourcePool<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> tasks, List<long> validActorIds, RequestLoadMap loadMap)
		: this(queryTaskCreator, querySession, indexCellSelector, graphQueryParameters, query, tasks, validActorIds, loadMap, createActorQuery: true)
	{
	}

	public GraphQueryVisitor(CreateGraphQueryTask queryTaskCreator, QuerySession querySession, IIndexCellSelector indexCellSelector, TParameter graphQueryParameters, IQuery query, ResourcePool<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> tasks, List<long> validActorIds, RequestLoadMap loadMap, bool createActorQuery)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		this.queryTaskCreator = queryTaskCreator;
		this.querySession = querySession;
		this.indexCellSelector = indexCellSelector;
		fragmentCount = indexCellSelector.IndexSystem.FragmentCount;
		this.graphQueryParameters = graphQueryParameters;
		GenerationId queryGeneration = ((AbstractQueryParameters)graphQueryParameters).QueryGeneration;
		queryGenerationId = ((GenerationId)(ref queryGeneration)).AsInt64();
		this.query = query;
		this.tasks = tasks;
		this.validActorIds = validActorIds;
		this.loadMap = loadMap;
		this.createActorQuery = createActorQuery;
		QueryTasksMap = new Dictionary<Guid, int>();
		QueryTasks = new List<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>>();
		visitorStates = new Stack<VisitorState>();
	}

	public override void Visit(IOperatorNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IOperatorNode entity)
	{
		ExitOperatorNode();
	}

	public override void Visit(IUnaryNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IUnaryNode entity)
	{
		ExitUnaryNode();
	}

	public override void Visit(IFilterNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IFilterNode entity)
	{
		ExitUnaryNode();
	}

	public override void Visit(INotNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(INotNode entity)
	{
		ExitUnaryNode();
	}

	public override void Visit(IScopeNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IScopeNode entity)
	{
		ExitUnaryNode();
	}

	public override void Visit(IAndNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IAndNode entity)
	{
		ExitOperatorNode();
	}

	public override void Visit(IAnyNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IAnyNode entity)
	{
		ExitOperatorNode();
	}

	public override void Visit(IOrNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IOrNode entity)
	{
		ExitOperatorNode();
	}

	public override void Visit(IAndNotNode entity)
	{
		visitorStates.Push(new VisitorState((IQueryNode)(object)entity));
	}

	public override void Exit(IAndNotNode entity)
	{
		ExitOperatorNode();
	}

	public override void Visit(IActorNode entity)
	{
	}

	public override void Exit(IActorNode entity)
	{
		if (entity == null)
		{
			return;
		}
		bool isPublic = entity.ActorId != ((ExecuteGraphQueryParameters)graphQueryParameters).UserId;
		TParameter queryParameters = CreateGraphQueryParameters(query, graphQueryParameters, entity, createActorQuery, isPublic);
		int num = DocumentDistribution.FindFragmentForDocument(fragmentCount, entity.ActorId);
		IIndexCellSelection indexCellSelection = indexCellSelector.Select(queryGenerationId, out selectedGenerationId, entity.ActorId.ToString(CultureInfo.InvariantCulture), loadMap, num);
		if (indexCellSelection.Cells.Count == 1)
		{
			CreateTask(entity, queryParameters, indexCellSelection.Cells.Single(), indexCellSelection, isPublic);
			return;
		}
		IOrNode val = GraphQueryModelMessageFactory.CreateOrNode();
		foreach (IIndexCell cell in indexCellSelection.Cells)
		{
			((IOperatorNode)val).Children.Add((IQueryNode)(object)entity);
			CreateTask(entity, queryParameters, cell, indexCellSelection, isPublic);
		}
		if (visitorStates.Count > 0)
		{
			VisitorState visitorState = visitorStates.Peek();
			visitorState.AddReplacement((IQueryNode)(object)entity, (IQueryNode)(object)val);
		}
		else
		{
			query.Tree = (IQueryNode)(object)val;
		}
	}

	private void ExitOperatorNode()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		VisitorState visitorState = visitorStates.Pop();
		if (visitorState.ReplacementList == null)
		{
			return;
		}
		IOperatorNode val = (IOperatorNode)visitorState.Node;
		foreach (Tuple<IQueryNode, IQueryNode> replacement in visitorState.ReplacementList)
		{
			for (int i = 0; i < val.Children.Count; i++)
			{
				if (((object)val.Children[i]).Equals((object)replacement.Item1))
				{
					val.Children[i] = replacement.Item2;
					break;
				}
			}
		}
	}

	private void ExitUnaryNode()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		VisitorState visitorState = visitorStates.Pop();
		if (visitorState.ReplacementList != null)
		{
			IUnaryNode val = (IUnaryNode)visitorState.Node;
			val.Child = visitorState.ReplacementList.Single().Item2;
		}
	}

	private void CreateTask(IActorNode entity, TParameter queryParameters, IIndexCell cell, IIndexCellSelection indexCellSelection, bool isPublic)
	{
		ExecuteQueryTask<TParameter, ExecuteGraphQueryResult> executeQueryTask = queryTaskCreator(querySession, (ExecuteGraphQueryParameters)(object)queryParameters, cell, indexCellSelection, "GraphIndex", tasks, null);
		if (!validActorIds.Contains(entity.ActorId))
		{
			executeQueryTask.SkipTask = true;
		}
		QueryTasks.Add(executeQueryTask);
		QueryTasksMap[executeQueryTask.QueryRequestId] = QueryTasks.Count - 1;
		if (executeQueryTask.SkipTask)
		{
			ULS.SendTraceTag(6411035u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Empty Query task created - actor id - <name>{0}</name>", new object[1] { entity.ActorId }));
			return;
		}
		ULS.SendTraceTag(5022867u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Query task created - actor id - <name>{0}</name>, include private edges - <name>{1}</name>, index cell - {2}, task id - {3}", new object[4]
		{
			entity.ActorId,
			!isPublic,
			cell.Name,
			executeQueryTask.QueryRequestId
		}));
	}

	internal static TParameter CreateGraphQueryParameters(IQuery query, TParameter parameters, IActorNode queryNode, bool createActorQuery, bool isPublic)
	{
		TParameter result = (TParameter)(object)((ExecuteGraphQueryParameters)parameters/*cast due to .constrained prefix*/).Copy();
		if (createActorQuery)
		{
			byte[] array = Packer.Pack((ICheetahMessage)(object)GraphQueryModelMessageFactory.CreateActorQuery(query.CorrelationId, query.TenantId, queryNode.ActorId, queryNode.Importance, ((IUnaryNode)queryNode).Child, isPublic));
			((AbstractQueryParameters)result).Query = array;
		}
		else
		{
			byte[] array2 = Packer.Pack((ICheetahMessage)(object)GraphQueryModelMessageFactory.CreateQuery(query.CorrelationId, query.TenantId, (IQueryNode)(object)queryNode, query.ActorId));
			((AbstractQueryParameters)result).Query = array2;
		}
		return result;
	}
}
