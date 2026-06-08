using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Linq.Rules;

internal class RewriteRule<TNode, TContext> : Rule<TNode, TContext, TNode>
{
	public ReadOnlyCollection<GuardedRule<TNode, TContext, TNode>> Rules { get; private set; }

	public RewriteRule(params GuardedRule<TNode, TContext, TNode>[] rules)
	{
		Rules = new ReadOnlyCollection<GuardedRule<TNode, TContext, TNode>>(new List<GuardedRule<TNode, TContext, TNode>>(rules));
	}

	public override TNode Apply(TNode src, TContext ctx)
	{
		TNode val;
		while (true)
		{
			val = src;
			foreach (GuardedRule<TNode, TContext, TNode> rule in Rules)
			{
				if (rule.Pattern(val, ctx))
				{
					val = rule.Action(val, ctx);
				}
			}
			object obj = src;
			if (val.Equals(obj))
			{
				break;
			}
			src = val;
		}
		return val;
	}
}
