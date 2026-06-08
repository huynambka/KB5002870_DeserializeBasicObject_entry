using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.GraphQueryModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

public class GraphQueryActorVisitor : GraphQueryModelVisitorAdapter
{
	private List<long> actorIds = new List<long>();

	public List<long> ActorIds
	{
		get
		{
			return actorIds.Distinct().ToList();
		}
		set
		{
			actorIds = value;
		}
	}

	public override void Exit(IActorNode entity)
	{
		actorIds.Add(entity.ActorId);
	}
}
