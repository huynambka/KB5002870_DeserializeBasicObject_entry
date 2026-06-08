using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Linq.Rules;

internal class ChildRule<TNode, TContext> : Rule<TNode, TContext, TNode>
{
	public ITreeRewriter<TNode> Rewriter { get; private set; }

	public Func<TNode, TContext, TNode> Rule { get; private set; }

	public ChildRule(ITreeRewriter<TNode> rewriter, Func<TNode, TContext, TNode> rule)
	{
		Rewriter = rewriter;
		Rule = rule;
	}

	public override TNode Apply(TNode src, TContext ctx)
	{
		int unChanged = 0;
		IEnumerable<KeyValuePair<object, TNode>> enumerable = Rewriter.GetChildren(src).ToArray();
		foreach (KeyValuePair<object, TNode> item in enumerable)
		{
			TNode value = item.Value;
			TNode nchild = Rule(value, ctx);
			if (!value.Equals(nchild))
			{
				return Rewriter.CopyNode(src, enumerable.Select((KeyValuePair<object, TNode> cc, int i) => new KeyValuePair<object, TNode>(cc.Key, (i < unChanged) ? cc.Value : ((i == unChanged) ? nchild : Rule(cc.Value, ctx)))));
			}
			unChanged++;
		}
		return src;
	}
}
