using System;
using System.Collections.Generic;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.GraphQueryModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;

public class GraphLookupUtils
{
	public static TreeNode CreateGraphNode(long objectId, double rank)
	{
		GraphNode<long> val = new GraphNode<long>();
		val.Value = objectId;
		val.Weight = rank;
		return (TreeNode)(object)val;
	}

	public static IQuery CreateCheetahQuery(TreeNode tree, Guid corrId, Guid tenantId, long userId, IDictionary<Guid?, long?> actorGuidTable = null)
	{
		if (tree == null)
		{
			throw new ArgumentException("not a tree node!");
		}
		return GraphQueryTreeSerializer.ToCheetah(tree, corrId, tenantId, userId, actorGuidTable);
	}
}
