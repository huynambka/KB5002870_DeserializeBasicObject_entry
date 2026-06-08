using System;

namespace Microsoft.SharePoint.Linq.Rules;

internal abstract class Rule<TSource, TContext, TResult>
{
	public abstract TResult Apply(TSource src, TContext ctx);

	public static implicit operator Func<TSource, TContext, TResult>(Rule<TSource, TContext, TResult> rule)
	{
		return rule.Apply;
	}

	public static implicit operator Rule<TSource, TContext, TResult>(Func<TSource, TContext, TResult> func)
	{
		return new FuncRule<TSource, TContext, TResult>(func);
	}

	public static implicit operator GuardedRule<TSource, TContext, TResult>(Rule<TSource, TContext, TResult> rule)
	{
		return new GuardedRule<TSource, TContext, TResult>((TSource src, TContext ctx) => true, rule.Apply);
	}
}
