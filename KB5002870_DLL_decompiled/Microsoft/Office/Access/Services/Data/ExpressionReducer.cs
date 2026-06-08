using System.Linq.Expressions;

namespace Microsoft.Office.Access.Services.Data;

internal static class ExpressionReducer
{
	private class ReductionVisitor : ExpressionVisitor
	{
		protected override Expression VisitBinary(BinaryExpression node)
		{
			Expression newLeft = Visit(node.Left);
			Expression newRight = Visit(node.Right);
			switch (node.NodeType)
			{
			case ExpressionType.Equal:
			case ExpressionType.GreaterThan:
			case ExpressionType.GreaterThanOrEqual:
			case ExpressionType.LessThan:
			case ExpressionType.LessThanOrEqual:
			case ExpressionType.NotEqual:
				return VisitComparison(node, newLeft, newRight);
			case ExpressionType.Or:
			case ExpressionType.OrElse:
				return VisitOr(node, newLeft, newRight);
			case ExpressionType.And:
			case ExpressionType.AndAlso:
				return VisitAnd(node, newLeft, newRight);
			default:
				return DefaultBinaryVisit(node, newLeft, newRight);
			}
		}

		private static bool IsDBNullExpression(Expression expr)
		{
			return expr.Type.Name.Equals("DBNull");
		}

		private static bool IsBoolExpressionValue(Expression expr, bool testValue)
		{
			if (expr is ConstantExpression { Value: var value } && value is bool)
			{
				return (bool)value == testValue;
			}
			return false;
		}

		private Expression VisitComparison(BinaryExpression node, Expression newLeft, Expression newRight)
		{
			if (IsDBNullExpression(newLeft) || IsDBNullExpression(newRight))
			{
				return Expression.Constant(false);
			}
			return DefaultBinaryVisit(node, newLeft, newRight);
		}

		private Expression VisitOr(BinaryExpression node, Expression newLeft, Expression newRight)
		{
			if (IsBoolExpressionValue(newLeft, testValue: false))
			{
				return newRight;
			}
			if (IsBoolExpressionValue(newRight, testValue: false))
			{
				return newLeft;
			}
			return DefaultBinaryVisit(node, newLeft, newRight);
		}

		private Expression VisitAnd(BinaryExpression node, Expression newLeft, Expression newRight)
		{
			if (IsBoolExpressionValue(newLeft, testValue: false))
			{
				return Expression.Constant(false);
			}
			if (IsBoolExpressionValue(newRight, testValue: false))
			{
				return Expression.Constant(false);
			}
			return DefaultBinaryVisit(node, newLeft, newRight);
		}

		private Expression DefaultBinaryVisit(BinaryExpression node, Expression newLeft, Expression newRight)
		{
			return node.Update(newLeft, VisitAndConvert(node.Conversion, "VisitBinary"), newRight);
		}
	}

	public static Expression Reduce(Expression whereExpr)
	{
		ExpressionVisitor expressionVisitor = new ReductionVisitor();
		return expressionVisitor.Visit(whereExpr);
	}

	public static bool GetDeterministicPredicate(Expression expr, out bool result)
	{
		if (expr is LambdaExpression { Body: ConstantExpression { Value: var value } } && value is bool)
		{
			result = (bool)value;
			return true;
		}
		result = false;
		return false;
	}
}
