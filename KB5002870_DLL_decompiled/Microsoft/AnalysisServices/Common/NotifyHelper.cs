using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace Microsoft.AnalysisServices.Common;

public static class NotifyHelper
{
	public static string Name<T>(Expression<Func<T>> expression)
	{
		return GetMemberName(expression.Body);
	}

	[Conditional("DEBUG")]
	public static void Assert<T>(Expression<Func<T>> expression, string name)
	{
	}

	private static string GetMemberName(Expression expression)
	{
		switch (expression.NodeType)
		{
		case ExpressionType.MemberAccess:
		{
			MemberExpression memberExpression = (MemberExpression)expression;
			return memberExpression.Member.Name;
		}
		case ExpressionType.Convert:
		{
			UnaryExpression unaryExpression = (UnaryExpression)expression;
			return GetMemberName(unaryExpression.Operand);
		}
		default:
			return string.Empty;
		}
	}
}
