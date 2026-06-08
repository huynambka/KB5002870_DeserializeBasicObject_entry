using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class FilterExpressionVisitor : ProjectServerExpressionVisitor
{
	private bool AppendTrueForBoolean = true;

	private bool IsLeftPart;

	protected FilterExpressionVisitor(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder)
		: base(context, command, itemBuilder)
	{
	}

	public static Expression VisitExpression(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder, Expression expression)
	{
		context.Error.SendTraceTag(3702811u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Start processing the filter expression: {0}", expression);
		command.AddNewFilterPart();
		FilterExpressionVisitor filterExpressionVisitor = new FilterExpressionVisitor(context, command, itemBuilder);
		return filterExpressionVisitor.Visit(expression);
	}

	protected override Expression VisitBinary(BinaryExpression node)
	{
		DecomposeBinaryExpression(node, out var expressionType, out var left, out var right);
		if (TryParseBooleanStringFunctions(node))
		{
			return node;
		}
		UpdateAppendTrueForBooleanFlag(expressionType);
		bool appendTrueForBoolean = AppendTrueForBoolean;
		IsLeftPart = true;
		command.CurrentFilterPart.AddString("(");
		left = Visit(left);
		command.CurrentFilterPart.AddString(GetAppropriateStringForBinaryExpression(expressionType, right as ConstantExpression));
		AppendTrueForBoolean = appendTrueForBoolean;
		IsLeftPart = false;
		right = Visit(right);
		command.CurrentFilterPart.AddString(")");
		return node;
	}

	protected override Expression VisitMember(MemberExpression node)
	{
		if (TryProcessDateTimeMethodReference(node, out var result) || TryProcessStringMethodReference(node, out result))
		{
			return result;
		}
		string name;
		if ((name = node.Member.Name) != null && name == "Value")
		{
			if (node.Expression.Type == typeof(bool?))
			{
				return Visit(Expression.Convert(node.Expression, typeof(bool)));
			}
			return Visit(node.Expression);
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected property access (for type '{0}') in $filter: {1}", new object[2]
		{
			node.Expression.Type.Name,
			node.Member.Name
		}));
	}

	protected override Expression VisitUnary(UnaryExpression node)
	{
		switch (node.NodeType)
		{
		case ExpressionType.Not:
			command.CurrentFilterPart.AddString("NOT");
			command.CurrentFilterPart.AddString("(");
			try
			{
				return Visit(node.Operand);
			}
			finally
			{
				command.CurrentFilterPart.AddString(")");
			}
		case ExpressionType.Quote:
			return Visit(node.Operand);
		case ExpressionType.Convert:
			return base.VisitUnary(node);
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected unary operator encountered in $filter: {0}", new object[1] { node.NodeType }));
		}
	}

	protected override Expression VisitConstant(ConstantExpression node)
	{
		if (TryProcessPrimitiveProperty(node, out var result))
		{
			return result;
		}
		if (node.Value == null)
		{
			command.CurrentFilterPart.AddString("NULL");
		}
		else if (node.Type == typeof(bool))
		{
			if (AppendTrueForBoolean && IsLeftPart)
			{
				command.CurrentFilterPart.AddString(((bool)node.Value) ? " 1 = 1 " : " 1 = 0 ");
			}
			else
			{
				command.CurrentFilterPart.AddString(((bool)node.Value) ? " 1 " : " 0 ");
			}
		}
		else
		{
			command.AddParameterToCurrentFilterPart(node.Value);
		}
		return node;
	}

	protected override Expression VisitMethodCall(MethodCallExpression node)
	{
		if (TryParseMathFunctionCall(node, out var result) || TryParseStringFunctionCall(node, out result))
		{
			return result;
		}
		return node.Method.Name switch
		{
			"TypeIs" => throw BuildLocalizedException(HttpStatusCode.InternalServerError, "ODATA_UNSUPPORTED_FUNCTION", context.LanguageCulture, node.NodeType, "$filter"), 
			"GetValue" => base.VisitMethodCall(node), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected method call expression in $filter: {0}", new object[1] { node.Method.Name })), 
		};
	}

	protected override Expression VisitConditional(ConditionalExpression node)
	{
		if (((BinaryExpression)node.Test).Right.NodeType == ExpressionType.Constant && ((ConstantExpression)((BinaryExpression)node.Test).Right).Value == null && node.IfTrue.NodeType == ExpressionType.Constant)
		{
			if (string.Equals(((ConstantExpression)node.IfTrue).Value.ToString(), "false", StringComparison.OrdinalIgnoreCase))
			{
				return Visit(node.IfFalse);
			}
			if (string.Equals(((ConstantExpression)node.IfTrue).Value.ToString(), "true", StringComparison.OrdinalIgnoreCase))
			{
				Expression node2 = Expression.MakeBinary(ExpressionType.OrElse, node.Test, node.IfFalse);
				return Visit(node2);
			}
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected conditional expression unencountered in filter part: {0}", new object[1] { node.ToString() }));
	}

	protected override Expression ProcessPrimitiveProperty(ResourceProperty property, ConstantExpression node)
	{
		SqlColumnReferenceBase colReference = command.ResolveColumnReference(property.Name);
		command.CurrentFilterPart.AddColumnReference(colReference);
		if ((property.ResourceType == ResourceType.GetPrimitiveResourceType(typeof(bool)) || property.ResourceType == ResourceType.GetPrimitiveResourceType(typeof(bool?))) && AppendTrueForBoolean)
		{
			command.CurrentFilterPart.AddString("=1");
		}
		return node;
	}

	private void UpdateAppendTrueForBooleanFlag(ExpressionType expressionType)
	{
		if (expressionType == ExpressionType.Equal || expressionType == ExpressionType.NotEqual)
		{
			AppendTrueForBoolean = false;
		}
		else
		{
			AppendTrueForBoolean = true;
		}
	}

	private void DecomposeBinaryExpression(BinaryExpression node, out ExpressionType expressionType, out Expression left, out Expression right)
	{
		if (node.Left is MethodCallExpression methodCallExpression && methodCallExpression.Method.Name.Equals("Compare", StringComparison.Ordinal))
		{
			expressionType = node.NodeType;
			EnsureNullIsOnTheRight(methodCallExpression.Arguments[0], methodCallExpression.Arguments[1], out left, out right);
		}
		else
		{
			expressionType = node.NodeType;
			EnsureNullIsOnTheRight(node.Left, node.Right, out left, out right);
		}
	}

	private bool TryParseBooleanStringFunctions(BinaryExpression node)
	{
		if (node.Left is MethodCallExpression methodCallExpression)
		{
			switch (methodCallExpression.Method.Name)
			{
			case "StartsWith":
			case "EndsWith":
			case "Contains":
				break;
			default:
				return false;
			}
			ExpressionType nodeType = node.NodeType;
			if (node.Right is ConstantExpression constantExpression && constantExpression.Type == typeof(bool))
			{
				Expression result;
				if ((nodeType == ExpressionType.Equal && (bool)constantExpression.Value) || (nodeType == ExpressionType.NotEqual && !(bool)constantExpression.Value))
				{
					TryParseStringFunctionCall(methodCallExpression, out result);
					return true;
				}
				if ((nodeType == ExpressionType.Equal && !(bool)constantExpression.Value) || (nodeType == ExpressionType.NotEqual && (bool)constantExpression.Value))
				{
					command.CurrentFilterPart.AddString("NOT( ");
					TryParseStringFunctionCall(methodCallExpression, out result);
					command.CurrentFilterPart.AddString(" )");
					return true;
				}
			}
		}
		return false;
	}

	private void VerifyRightIsNotNullConstant(ExpressionType binaryOperator, bool rightIsDBNull)
	{
		if (binaryOperator != ExpressionType.Equal && binaryOperator != ExpressionType.NotEqual && rightIsDBNull)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The binary operator '{0}' does not support a NULL operand", new object[1] { binaryOperator }));
		}
	}

	private string GetAppropriateStringForBinaryExpression(ExpressionType binaryOperator, ConstantExpression right)
	{
		bool flag = right != null && right.Value == null;
		VerifyRightIsNotNullConstant(binaryOperator, flag);
		switch (binaryOperator)
		{
		case ExpressionType.And:
			return "&";
		case ExpressionType.AndAlso:
			return "AND";
		case ExpressionType.Or:
			return "|";
		case ExpressionType.OrElse:
			return "OR";
		case ExpressionType.Equal:
			if (!flag)
			{
				return "=";
			}
			return "IS";
		case ExpressionType.NotEqual:
			if (!flag)
			{
				return "<>";
			}
			return "IS NOT";
		case ExpressionType.LessThan:
			return "<";
		case ExpressionType.LessThanOrEqual:
			return "<=";
		case ExpressionType.GreaterThan:
			return ">";
		case ExpressionType.GreaterThanOrEqual:
			return ">=";
		case ExpressionType.Add:
			return "+";
		case ExpressionType.Divide:
			return "/";
		case ExpressionType.Modulo:
			return "%";
		case ExpressionType.Subtract:
			return "-";
		case ExpressionType.Multiply:
			return "*";
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "The binary operator '{0}' is not supported", new object[1] { binaryOperator }));
		}
	}

	private void EnsureNullIsOnTheRight(Expression originalLeft, Expression originalRight, out Expression left, out Expression right)
	{
		if (originalLeft is ConstantExpression { Value: null })
		{
			left = originalRight;
			right = originalLeft;
		}
		else
		{
			left = originalLeft;
			right = originalRight;
		}
	}

	private bool TryProcessDateTimeMethodReference(MemberExpression node, out Expression result)
	{
		result = null;
		switch (node.Member.Name)
		{
		case "Year":
			command.CurrentFilterPart.AddString("YEAR(");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Month":
			command.CurrentFilterPart.AddString("MONTH(");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Day":
			command.CurrentFilterPart.AddString("DAY(");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Hour":
			command.CurrentFilterPart.AddString("DATEPART(hour,");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Minute":
			command.CurrentFilterPart.AddString("DATEPART(minute,");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Second":
			command.CurrentFilterPart.AddString("DATEPART(second, ");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		default:
			return false;
		}
	}

	private bool TryProcessStringMethodReference(MemberExpression node, out Expression result)
	{
		result = null;
		string name;
		if ((name = node.Member.Name) != null && name == "Length")
		{
			command.CurrentFilterPart.AddString("LEN(");
			result = Expression.MakeMemberAccess(Visit(node.Expression), node.Member);
			command.CurrentFilterPart.AddString(")");
			return true;
		}
		return false;
	}

	private bool TryParseMathFunctionCall(MethodCallExpression node, out Expression result)
	{
		result = null;
		switch (node.Method.Name)
		{
		case "Ceiling":
			command.CurrentFilterPart.AddString("CEILING(");
			result = Expression.Call(node.Method, Visit(node.Arguments[0]));
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Floor":
			command.CurrentFilterPart.AddString("FLOOR(");
			result = Expression.Call(node.Method, Visit(node.Arguments[0]));
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Round":
			command.CurrentFilterPart.AddString("ROUND(");
			result = Expression.Call(node.Method, Visit(node.Arguments[0]));
			command.CurrentFilterPart.AddString(",0)");
			return true;
		default:
			return false;
		}
	}

	private bool TryParseStringFunctionCall(MethodCallExpression node, out Expression result)
	{
		result = null;
		switch (node.Method.Name)
		{
		case "ToUpper":
			command.CurrentFilterPart.AddString("UPPER(");
			result = Expression.Call(Visit(node.Object), node.Method);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "ToLower":
			command.CurrentFilterPart.AddString("LOWER(");
			result = Expression.Call(Visit(node.Object), node.Method);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Trim":
			command.CurrentFilterPart.AddString("RTRIM(LTRIM(");
			result = Expression.Call(Visit(node.Object), node.Method);
			command.CurrentFilterPart.AddString("))");
			return true;
		case "Substring":
			command.CurrentFilterPart.AddString("SUBSTRING(");
			result = ((node.Arguments.Count == 2) ? Expression.Call(Visit(node.Object), node.Method, node.Arguments[0], node.Arguments[1]) : Expression.Call(Visit(node.Object), node.Method, node.Arguments[0]));
			command.CurrentFilterPart.AddString(",");
			command.AddParameterToCurrentFilterPart(long.Parse(node.Arguments[0].ToString()));
			command.CurrentFilterPart.AddString(",");
			if (node.Arguments.Count == 2)
			{
				command.AddParameterToCurrentFilterPart(long.Parse(node.Arguments[1].ToString()));
			}
			else
			{
				command.CurrentFilterPart.AddString("LEN(");
				Visit(node.Object);
				command.CurrentFilterPart.AddString(")-(");
				command.AddParameterToCurrentFilterPart(long.Parse(node.Arguments[0].ToString()) - 1);
				command.CurrentFilterPart.AddString(")");
			}
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Replace":
			command.CurrentFilterPart.AddString("REPLACE(");
			result = Expression.Call(Visit(node.Object), node.Method, node.Arguments[0], node.Arguments[1]);
			command.CurrentFilterPart.AddString(",");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString(",");
			Visit(node.Arguments[1]);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "IndexOf":
			command.CurrentFilterPart.AddString("CHARINDEX(");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString(",");
			result = Expression.Call(Visit(node.Object), node.Method, node.Arguments[0]);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Concat":
			result = Expression.Call(node.Method, node.Arguments[0], node.Arguments[1]);
			command.CurrentFilterPart.AddString("(");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString("+");
			Visit(node.Arguments[1]);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "StartsWith":
			command.CurrentFilterPart.AddString("(LEFT(");
			result = Expression.Call(Visit(node.Object), node.Method, node.Arguments[0]);
			command.CurrentFilterPart.AddString(",");
			command.CurrentFilterPart.AddString("LEN(");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString("))=");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "EndsWith":
			command.CurrentFilterPart.AddString("(RIGHT(");
			result = Expression.Call(Visit(node.Object), node.Method, node.Arguments[0]);
			command.CurrentFilterPart.AddString(",");
			command.CurrentFilterPart.AddString("LEN(");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString("))=");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString(")");
			return true;
		case "Contains":
			command.CurrentFilterPart.AddString("(CHARINDEX(");
			Visit(node.Arguments[0]);
			command.CurrentFilterPart.AddString(",");
			result = Expression.Call(Visit(node.Object), node.Method, node.Arguments[0]);
			command.CurrentFilterPart.AddString(") <> 0)");
			return true;
		default:
			return false;
		}
	}
}
