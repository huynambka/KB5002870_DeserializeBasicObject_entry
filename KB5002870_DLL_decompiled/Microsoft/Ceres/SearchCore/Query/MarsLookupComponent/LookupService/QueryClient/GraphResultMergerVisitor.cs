using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.GraphModel;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class GraphResultMergerVisitor<TParameter> : GraphQueryModelVisitorAdapter where TParameter : ExecuteGraphQueryParameters
{
	private List<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> graphQueryTasks;

	private int taskIdx;

	private List<List<Edge>> results;

	private Stack<int> resIdx;

	private bool inActor;

	public GraphQueryResult GraphResult
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			GraphQueryResult val = new GraphQueryResult();
			List<Edge> list = results.FirstOrDefault();
			if (list != null)
			{
				val.NumResults = list.Count;
				val.Edges = list;
			}
			return val;
		}
	}

	public GraphResultMergerVisitor(List<ExecuteQueryTask<TParameter, ExecuteGraphQueryResult>> graphQueryTasks)
	{
		this.graphQueryTasks = graphQueryTasks;
		results = new List<List<Edge>>();
		resIdx = new Stack<int>();
		inActor = false;
	}

	public override void Visit(IAndNode entity)
	{
		if (!inActor)
		{
			resIdx.Push(results.Count);
		}
	}

	public override void Exit(IAndNode entity)
	{
		if (!inActor)
		{
			List<List<Edge>> list = new List<List<Edge>>();
			int num = resIdx.Pop();
			for (int i = num; i < results.Count; i++)
			{
				list.Add(results[i]);
			}
			results[num] = GraphResultMerger.AndWith(list);
			results.RemoveRange(num + 1, results.Count - num - 1);
		}
	}

	public override void Visit(IActorNode entity)
	{
		ExecuteQueryTask<TParameter, ExecuteGraphQueryResult> executeQueryTask = graphQueryTasks[taskIdx++];
		inActor = true;
		IGraphResult val = ((executeQueryTask.Result != null) ? executeQueryTask.Result.GetGraphResult() : null);
		if (val != null)
		{
			results.Add(Enumerable.To<Edge>((IEnumerable<byte>)val.Results));
		}
	}

	public override void Exit(IActorNode entity)
	{
		inActor = false;
	}

	public override void Visit(IAndNotNode entity)
	{
		((GraphQueryModelVisitorAdapter)this).Visit(entity);
	}

	public override void Exit(IAndNotNode entity)
	{
		((GraphQueryModelVisitorAdapter)this).Exit(entity);
	}

	public override void Visit(IOrNode entity)
	{
		if (!inActor)
		{
			resIdx.Push(results.Count);
		}
	}

	public override void Exit(IOrNode entity)
	{
		if (!inActor)
		{
			List<List<Edge>> list = new List<List<Edge>>();
			int num = resIdx.Pop();
			for (int i = num; i < results.Count; i++)
			{
				list.Add(results[i]);
			}
			results[num] = GraphResultMerger.OrWith(list);
			results.RemoveRange(num + 1, results.Count - num - 1);
		}
	}

	public override void Exit(IQuery entity)
	{
		((GraphQueryModelVisitorAdapter)this).Exit(entity);
	}
}
