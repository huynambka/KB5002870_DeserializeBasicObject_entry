using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

internal class SwitchRule<TSource, TContext, TResult> : Rule<TSource, TContext, TResult>
{
	public ReadOnlyCollection<GuardedRule<TSource, TContext, TResult>> Rules { get; private set; }

	public Func<TSource, TContext, TResult> Default { get; private set; }

	public SwitchRule(Func<TSource, TContext, TResult> def, params GuardedRule<TSource, TContext, TResult>[] rules)
	{
		Rules = new ReadOnlyCollection<GuardedRule<TSource, TContext, TResult>>(new List<GuardedRule<TSource, TContext, TResult>>(rules));
		Default = def;
	}

	public SwitchRule(params GuardedRule<TSource, TContext, TResult>[] rules)
	{
		Rules = new ReadOnlyCollection<GuardedRule<TSource, TContext, TResult>>(new List<GuardedRule<TSource, TContext, TResult>>(rules));
		Default = delegate
		{
			ULS.SendTraceTag(6877268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Missing rule");
			throw new InvalidOperationException(Resources.GetString("RuleMissing"));
		};
	}

	public override TResult Apply(TSource src, TContext ctx)
	{
		foreach (GuardedRule<TSource, TContext, TResult> rule in Rules)
		{
			if (rule.Pattern(src, ctx))
			{
				return rule.Action(src, ctx);
			}
		}
		return Default(src, ctx);
	}
}
