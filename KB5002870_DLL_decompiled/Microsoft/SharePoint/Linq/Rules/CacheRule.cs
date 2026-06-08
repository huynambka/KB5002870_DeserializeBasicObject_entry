using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq.Rules;

internal class CacheRule<TSource, TContext, TResult> : Rule<TSource, TContext, TResult>
{
	public Rule<TSource, TContext, TResult> Rule { get; private set; }

	public Func<TContext, Dictionary<KeyValuePair<TSource, TContext>, TResult>> GetCache { get; private set; }

	public CacheRule(Func<TContext, Dictionary<KeyValuePair<TSource, TContext>, TResult>> getCache, Rule<TSource, TContext, TResult> rule)
	{
		GetCache = getCache;
		Rule = rule;
	}

	public override TResult Apply(TSource src, TContext ctx)
	{
		Dictionary<KeyValuePair<TSource, TContext>, TResult> dictionary = GetCache(ctx);
		if (!dictionary.TryGetValue(new KeyValuePair<TSource, TContext>(src, ctx), out var value))
		{
			value = Rule.Apply(src, ctx);
			dictionary.Add(new KeyValuePair<TSource, TContext>(src, ctx), value);
		}
		return value;
	}
}
