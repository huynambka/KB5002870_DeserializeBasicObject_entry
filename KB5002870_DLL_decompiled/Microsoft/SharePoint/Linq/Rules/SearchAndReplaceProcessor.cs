using System.Collections.Generic;
using System.Linq.Expressions;

namespace Microsoft.SharePoint.Linq.Rules;

internal class SearchAndReplaceProcessor
{
	private class Context
	{
		public Dictionary<Expression, Expression> Substitutions = new Dictionary<Expression, Expression>();

		public Context(IEnumerable<KeyValuePair<Expression, Expression>> substitutions)
		{
			foreach (KeyValuePair<Expression, Expression> substitution in substitutions)
			{
				Substitutions.Add(substitution.Key, substitution.Value);
			}
		}
	}

	private static Rule<Expression, Context, Expression> SearchAndReplaceRule = new SwitchRule<Expression, Context, Expression>(new GuardedRule<Expression, Context, Expression>((Expression e, Context ctx) => ctx.Substitutions.ContainsKey(e), (Expression e, Context ctx) => ctx.Substitutions[e]), new ChildRule<Expression, Context>(ExpressionTreeRewriter.Singleton, (Expression e, Context ctx) => (e != null) ? SearchAndReplaceRule.Apply(e, ctx) : null));

	public static Expression Process(Expression e, IEnumerable<KeyValuePair<Expression, Expression>> substitutions)
	{
		return SearchAndReplaceRule.Apply(e, new Context(substitutions));
	}
}
