using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

public class GraphQueryActorGuidVisitor : QueryTreeNodeVisitor
{
	private List<Guid> actorGuids = new List<Guid>();

	public List<Guid> ActorGuids
	{
		get
		{
			return actorGuids.Distinct().ToList();
		}
		set
		{
			actorGuids = value;
		}
	}

	public override void Visit(ActorNode entity)
	{
		if (entity.ActorGuid != Guid.Empty)
		{
			actorGuids.Add(entity.ActorGuid);
		}
	}
}
