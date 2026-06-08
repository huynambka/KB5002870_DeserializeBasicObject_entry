using System;

namespace Microsoft.SharePoint.Linq.Rules;

internal class FuncRule<TSource, TContext, TResult> : Rule<TSource, TContext, TResult>
{
	public Func<TSource, TContext, TResult> Func { get; private set; }

	public FuncRule(Func<TSource, TContext, TResult> func)
	{
		Func = func;
	}

	public override TResult Apply(TSource src, TContext ctx)
	{
		return Func(src, ctx);
	}
}
