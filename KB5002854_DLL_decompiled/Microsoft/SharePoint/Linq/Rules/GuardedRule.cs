using System;

namespace Microsoft.SharePoint.Linq.Rules;

internal class GuardedRule<TSource, TContext, TResult>
{
	public Func<TSource, TContext, bool> Pattern { get; private set; }

	public Func<TSource, TContext, TResult> Action { get; private set; }

	public GuardedRule(Func<TSource, TContext, bool> pattern, Func<TSource, TContext, TResult> action)
	{
		Pattern = pattern;
		Action = action;
	}
}
internal class GuardedRule<TSource, TSourceBase, TContext, TResult> : GuardedRule<TSourceBase, TContext, TResult> where TSource : TSourceBase
{
	public GuardedRule(Func<TSource, TContext, TResult> action)
		: base((Func<TSourceBase, TContext, bool>)((TSourceBase src, TContext ctx) => src is TSource), (Func<TSourceBase, TContext, TResult>)((TSourceBase src, TContext ctx) => action((TSource)(object)src, ctx)))
	{
	}

	public GuardedRule(Func<TSource, TContext, bool> pattern, Func<TSource, TContext, TResult> action)
		: base((Func<TSourceBase, TContext, bool>)((TSourceBase src, TContext ctx) => src is TSource && pattern((TSource)(object)src, ctx)), (Func<TSourceBase, TContext, TResult>)((TSourceBase src, TContext ctx) => action((TSource)(object)src, ctx)))
	{
	}
}
