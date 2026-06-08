using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.FilterSchema;

namespace Microsoft.ProjectServer;

internal class QueryTranslator
{
	private Microsoft.Office.Project.Server.Library.Filter _result;

	private Options _queryOptions = new Options();

	public QueryTranslator(Microsoft.Office.Project.Server.Library.Filter referenceFilter)
	{
		if (referenceFilter == null)
		{
			throw new ArgumentNullException("referenceFilter");
		}
		_result = referenceFilter;
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator Visit(Expression exp)
	{
		if (exp == null)
		{
			return null;
		}
		switch (exp.NodeType)
		{
		case ExpressionType.Convert:
		case ExpressionType.ConvertChecked:
		case ExpressionType.Not:
		case ExpressionType.TypeAs:
			return VisitUnary((UnaryExpression)exp);
		case ExpressionType.Quote:
			return Visit(StripQuotes(exp));
		case ExpressionType.And:
		case ExpressionType.AndAlso:
		case ExpressionType.Equal:
		case ExpressionType.GreaterThan:
		case ExpressionType.GreaterThanOrEqual:
		case ExpressionType.LessThan:
		case ExpressionType.LessThanOrEqual:
		case ExpressionType.NotEqual:
		case ExpressionType.Or:
		case ExpressionType.OrElse:
			return VisitBinary((BinaryExpression)exp);
		case ExpressionType.Constant:
			return VisitConstant((ConstantExpression)exp);
		case ExpressionType.Parameter:
			return VisitParameter((ParameterExpression)exp);
		case ExpressionType.MemberAccess:
			return VisitMemberAccess((MemberExpression)exp);
		case ExpressionType.Call:
			return VisitMethodCall((MethodCallExpression)exp);
		case ExpressionType.Lambda:
			return VisitLambda((LambdaExpression)exp);
		default:
			throw new InvalidOperationException($"Unhandled expression type: '{exp.NodeType}'");
		}
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitMemberAccess(MemberExpression exp)
	{
		if (exp.Type == typeof(bool))
		{
			return GetFieldFilterMapping(ExpressionType.Equal, exp, Expression.Constant(true));
		}
		throw new InvalidOperationException($"Unsupported MemberAccessExpression {exp.Type}");
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator GetFieldFilterMapping(ExpressionType expressionType, MemberExpression member, Expression value)
	{
		return GetFieldFilterMapping(GetOperator(expressionType), member, GetFieldValue(value));
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator GetFieldFilterMapping(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType fieldOperatorType, MemberExpression member, object fieldValue)
	{
		if (member == null)
		{
			throw new ArgumentNullException("member");
		}
		Microsoft.Office.Project.Server.Library.Filter.IOperator filterCriteria = null;
		if (TryGetCustomFilterMappingFromField(member, fieldOperatorType, fieldValue, out filterCriteria))
		{
			return filterCriteria;
		}
		string fieldName = GetFieldName(member);
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new InvalidOperationException($"Member {member.Member.Name} doesn't have a custom mapping");
		}
		return new Microsoft.Office.Project.Server.Library.Filter.FieldOperator(fieldOperatorType, fieldName, fieldValue);
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator GetFieldFilterMapping(BinaryExpression expression)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (!(expression.Left is MemberExpression member))
		{
			throw new InvalidOperationException("Left expression is not a MemberExpression");
		}
		return GetFieldFilterMapping(expression.NodeType, member, expression.Right);
	}

	private bool TryGetCustomFilterMappingFromField(MemberExpression memberExpression, Microsoft.Office.Project.Server.Library.Filter.FieldOperationType operatorType, object fieldValue, out Microsoft.Office.Project.Server.Library.Filter.IOperator filterCriteria)
	{
		filterCriteria = null;
		if (TryGetMethodInfoFromMemberExpression(memberExpression, out var methodInfo))
		{
			filterCriteria = methodInfo.Invoke(null, new object[2] { operatorType, fieldValue }) as Microsoft.Office.Project.Server.Library.Filter.IOperator;
			return true;
		}
		return false;
	}

	private bool TryGetMethodInfoFromMemberExpression(MemberExpression memberExpression, out MethodInfo methodInfo)
	{
		string empty = string.Empty;
		string name = memberExpression.Member.Name;
		methodInfo = null;
		MemberInfo memberInfo = memberExpression.Member.DeclaringType.GetMember(name).FirstOrDefault();
		if (memberInfo == null)
		{
			return false;
		}
		FilterMapping customAttribute = memberInfo.GetCustomAttribute<FilterMapping>();
		if (customAttribute != null)
		{
			empty = customAttribute.MethodName;
			methodInfo = memberExpression.Member.DeclaringType.GetMethod(empty);
			return methodInfo != null;
		}
		return false;
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitBinary(BinaryExpression exp)
	{
		switch (exp.NodeType)
		{
		case ExpressionType.Equal:
		case ExpressionType.GreaterThan:
		case ExpressionType.GreaterThanOrEqual:
		case ExpressionType.LessThan:
		case ExpressionType.LessThanOrEqual:
		case ExpressionType.NotEqual:
			if (exp.Left.NodeType == ExpressionType.MemberAccess)
			{
				return GetFieldFilterMapping(exp);
			}
			if (exp.Right.NodeType == ExpressionType.MemberAccess)
			{
				return GetFieldFilterMapping(ChangeOperatorDirection(exp.NodeType), (MemberExpression)exp.Right, exp.Left);
			}
			if (exp.Left.NodeType == ExpressionType.Convert && exp.Right.NodeType == ExpressionType.Constant)
			{
				Expression operand = ((UnaryExpression)exp.Left).Operand;
				if (operand is MemberExpression)
				{
					return GetFieldFilterMapping(exp.NodeType, (MemberExpression)operand, exp.Right);
				}
				if (operand is MethodCallExpression)
				{
					return CustomFieldCollection.GetCustomFieldFilterMapping(GetOperator(exp.NodeType), (MethodCallExpression)operand, GetFieldValue(exp.Right));
				}
				throw new InvalidOperationException($"Unsupported expression type {exp.Left.NodeType} for expression {exp}");
			}
			if (exp.Right.NodeType == ExpressionType.Convert && exp.Left.NodeType == ExpressionType.Constant)
			{
				Expression operand2 = ((UnaryExpression)exp.Right).Operand;
				if (operand2 is MemberExpression)
				{
					return GetFieldFilterMapping(ChangeOperatorDirection(exp.NodeType), (MemberExpression)operand2, (ConstantExpression)exp.Left);
				}
				if (operand2 is MethodCallExpression)
				{
					return CustomFieldCollection.GetCustomFieldFilterMapping(GetOperator(ChangeOperatorDirection(exp.NodeType)), (MethodCallExpression)operand2, GetFieldValue((ConstantExpression)exp.Left));
				}
				throw new InvalidOperationException($"Unsupported expression type {exp.Right.NodeType} for expression {exp}");
			}
			if ((exp.Left.NodeType == ExpressionType.Call && exp.Right.NodeType == ExpressionType.Constant) || (exp.Right.NodeType == ExpressionType.Call && exp.Left.NodeType == ExpressionType.Constant))
			{
				MethodCallExpression methodCallExpression = exp.Left as MethodCallExpression;
				ConstantExpression constantExpression;
				if (methodCallExpression == null)
				{
					constantExpression = (ConstantExpression)exp.Left;
					methodCallExpression = (MethodCallExpression)exp.Right;
				}
				else
				{
					constantExpression = (ConstantExpression)exp.Right;
				}
				if (constantExpression.Type != typeof(bool))
				{
					throw new InvalidOperationException($"Unsupported constant expression type {constantExpression.Type.Name} to be evaluated with method {methodCallExpression.Method.Name} for expression {exp}");
				}
				if (methodCallExpression.Method.ReturnType != constantExpression.Type)
				{
					throw new InvalidOperationException($"Constant expression type {constantExpression.Type.Name} is incompatible with method return type {methodCallExpression.Method.ReturnType.Name} for expression {exp}");
				}
				bool operandValueForBooleanOperation = GetOperandValueForBooleanOperation(GetOperator(exp.NodeType), constantExpression.Value);
				Microsoft.Office.Project.Server.Library.Filter.IOperator obj = VisitMethodCall(methodCallExpression);
				if ((exp.NodeType == ExpressionType.Equal && !operandValueForBooleanOperation) || (exp.NodeType == ExpressionType.NotEqual && operandValueForBooleanOperation))
				{
					obj = new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.Not, obj);
				}
				return obj;
			}
			throw new InvalidOperationException($"Unsupported expression type {exp.Left.NodeType} for expression {exp}");
		case ExpressionType.OrElse:
			return new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.Or, Visit(exp.Left), Visit(exp.Right));
		case ExpressionType.AndAlso:
			return new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.And, Visit(exp.Left), Visit(exp.Right));
		default:
			throw new InvalidOperationException($"Unsupported binary expression {exp.NodeType}");
		}
	}

	private ExpressionType ChangeOperatorDirection(ExpressionType nodeType)
	{
		return nodeType switch
		{
			ExpressionType.GreaterThan => ExpressionType.LessThan, 
			ExpressionType.GreaterThanOrEqual => ExpressionType.LessThanOrEqual, 
			ExpressionType.LessThan => ExpressionType.GreaterThan, 
			ExpressionType.LessThanOrEqual => ExpressionType.GreaterThanOrEqual, 
			ExpressionType.Equal => ExpressionType.Equal, 
			ExpressionType.NotEqual => ExpressionType.NotEqual, 
			_ => throw new ArgumentException($"Unsupported direction change for operator {nodeType}"), 
		};
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitConstant(ConstantExpression exp)
	{
		return exp.Value as Microsoft.Office.Project.Server.Library.Filter.IOperator;
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitParameter(ParameterExpression exp)
	{
		throw new NotImplementedException();
	}

	public Microsoft.Office.Project.Server.Library.Filter Translate(Expression expression)
	{
		try
		{
			Microsoft.Office.Project.Server.Library.Filter.IOperator obj = Visit(expression);
			_result.Criteria = ((_result.Criteria == null) ? obj : new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.And, _result.Criteria, obj));
			_result.Options = new Microsoft.Office.Project.Server.Library.Filter.QueryOptions(_queryOptions);
			return _result;
		}
		catch (TargetInvocationException ex)
		{
			throw new PJClientCallableException($"Couldn't translate expression {expression}. See InnerException for more details.", ex.InnerException);
		}
		catch (Exception innerException)
		{
			throw new PJClientCallableException($"Couldn't translate expression {expression}. See InnerException for more details.", innerException);
		}
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitMethodCall(MethodCallExpression exp)
	{
		if (exp.Method.DeclaringType == typeof(Queryable))
		{
			if (exp.Method.Name == "Where")
			{
				LambdaExpression lambdaExpression = (LambdaExpression)StripQuotes(exp.Arguments[1]);
				return Visit(lambdaExpression.Body);
			}
			if (exp.Method.Name == "Take")
			{
				if (!(exp.Arguments[1] is ConstantExpression constantExpression))
				{
					throw new InvalidOperationException($"Unsupported method parameter for Take expression {exp.Arguments[1].ToString()}");
				}
				_queryOptions.Top = constantExpression.Value.ToInvariantString();
				return Visit(exp.Arguments[0]);
			}
			if (exp.Method.Name == "Skip")
			{
				if (!(exp.Arguments[1] is ConstantExpression constantExpression2))
				{
					throw new InvalidOperationException($"Unsupported method parameter for Skip expression {exp.Arguments[1].ToString()}");
				}
				_queryOptions.Skip = constantExpression2.Value.ToInvariantString();
				return Visit(exp.Arguments[0]);
			}
			if (exp.Method.Name == "OrderBy" || exp.Method.Name == "ThenBy")
			{
				LambdaExpression lambdaExpression2 = (LambdaExpression)StripQuotes(exp.Arguments[1]);
				ProcessOrderByExpression((MemberExpression)lambdaExpression2.Body, Microsoft.Office.Project.Server.Library.Filter.SortOrderTypeEnum.Asc);
				return Visit(exp.Arguments[0]);
			}
			if (exp.Method.Name == "OrderByDescending" || exp.Method.Name == "ThenByDescending")
			{
				LambdaExpression lambdaExpression3 = (LambdaExpression)StripQuotes(exp.Arguments[1]);
				ProcessOrderByExpression((MemberExpression)lambdaExpression3.Body, Microsoft.Office.Project.Server.Library.Filter.SortOrderTypeEnum.Desc);
				return Visit(exp.Arguments[0]);
			}
		}
		else if (exp.Method.DeclaringType == typeof(string))
		{
			ConstantExpression constantExpression3 = exp.Arguments[0] as ConstantExpression;
			if (exp.Method.Name == "StartsWith")
			{
				ValidateMethodExpressionObject(exp);
				if (constantExpression3 == null)
				{
					throw new InvalidOperationException($"Unsupported method parameter for StartsWith expression {exp.Arguments[0].ToString()}");
				}
				return GetFieldFilterMapping(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.Like, (MemberExpression)exp.Object, $"{GetFieldValue(constantExpression3)}%");
			}
			if (exp.Method.Name == "Contains")
			{
				ValidateMethodExpressionObject(exp);
				if (constantExpression3 == null)
				{
					throw new InvalidOperationException($"Unsupported method parameter for Contains expression {exp.Arguments[0].ToString()}");
				}
				return GetFieldFilterMapping(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.Like, (MemberExpression)exp.Object, $"%{GetFieldValue(constantExpression3)}%");
			}
		}
		throw new InvalidOperationException($"Unsupported method expression {exp.Method.Name}");
	}

	private void ValidateMethodExpressionObject(MethodCallExpression exp)
	{
		if (exp.Object == null)
		{
			throw new InvalidOperationException($"Unsupported static method {exp.Method.Name} for expressions {exp}");
		}
		if (exp.Object.NodeType != ExpressionType.MemberAccess)
		{
			throw new InvalidOperationException($"Unsupported method call {exp.Method.Name} on non-member for expression {exp}");
		}
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitLambda(LambdaExpression exp)
	{
		throw new NotImplementedException();
	}

	private static Expression StripQuotes(Expression expression)
	{
		while (expression.NodeType == ExpressionType.Quote)
		{
			expression = ((UnaryExpression)expression).Operand;
		}
		return expression;
	}

	private string GetFieldName(MemberExpression exp)
	{
		return GetDataSetColumnMap(exp.Member.DeclaringType)?.FirstOrDefault((KeyValuePair<string, string> item) => item.Value == exp.Member.Name).Key;
	}

	private object GetFieldValue(Expression exp)
	{
		switch (exp.NodeType)
		{
		case ExpressionType.Constant:
			return ((ConstantExpression)exp).Value;
		case ExpressionType.MemberAccess:
		{
			MemberExpression memberExpression = (MemberExpression)exp;
			return GetFieldValue(memberExpression.Member, ((ConstantExpression)memberExpression.Expression).Value);
		}
		case ExpressionType.Default:
		{
			Type type = exp.Type;
			if (type.IsValueType)
			{
				return Activator.CreateInstance(type);
			}
			return null;
		}
		default:
			throw new NotImplementedException($"can't get value for {exp.NodeType}");
		}
	}

	private Microsoft.Office.Project.Server.Library.Filter.FieldOperationType GetOperator(ExpressionType expressionType)
	{
		return expressionType switch
		{
			ExpressionType.Equal => Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.Equal, 
			ExpressionType.NotEqual => Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.NotEqual, 
			ExpressionType.GreaterThan => Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.GreaterThan, 
			ExpressionType.LessThan => Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.LessThan, 
			ExpressionType.GreaterThanOrEqual => Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.GreaterThanEqual, 
			ExpressionType.LessThanOrEqual => Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.LessThanEqual, 
			_ => throw new InvalidOperationException($"Unsupported operator {expressionType}"), 
		};
	}

	private object GetFieldValue(MemberInfo member, object instance)
	{
		return member.MemberType switch
		{
			MemberTypes.Property => ((PropertyInfo)member).GetValue(instance, null), 
			MemberTypes.Field => ((FieldInfo)member).GetValue(instance), 
			_ => throw new InvalidOperationException($"Unsupported member type {member.MemberType}"), 
		};
	}

	private Microsoft.Office.Project.Server.Library.Filter.IOperator VisitUnary(UnaryExpression exp)
	{
		switch (exp.NodeType)
		{
		case ExpressionType.Convert:
		case ExpressionType.ConvertChecked:
			return Visit(exp.Operand);
		case ExpressionType.Not:
			return new Microsoft.Office.Project.Server.Library.Filter.LogicalOperator(Microsoft.Office.Project.Server.Library.Filter.LogicalOperationType.Not, Visit(exp.Operand));
		default:
			throw new InvalidOperationException($"Unsupported unary expression {exp.NodeType}");
		}
	}

	private void ProcessOrderByExpression(MemberExpression exp, Microsoft.Office.Project.Server.Library.Filter.SortOrderTypeEnum sortOrder)
	{
		if (TryGetMethodInfoFromMemberExpression(exp, out var methodInfo) && methodInfo.Name != "GetFieldMappingForId")
		{
			throw new NotSupportedException($"Unable to order by expression or field '{exp.Member.Name}' because it is a custom mapped type.");
		}
		string fieldName = GetFieldName(exp);
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new NotSupportedException($"Unable to order by expression or field '{exp.Member.Name}' because it is a complex type.");
		}
		Microsoft.Office.Project.Server.Library.Filter.FieldBase fieldBase = _result.Fields.Where((Microsoft.Office.Project.Server.Library.Filter.FieldBase f) => f.FieldName == fieldName).FirstOrDefault();
		if (fieldBase != null)
		{
			IReadOnlyList<string> indexedOrderedFields = GetIndexedOrderedFields(exp.Member.DeclaringType);
			if (!indexedOrderedFields.Contains(fieldBase.FieldName))
			{
				ULS.SendTraceTag(19170132u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "Field '{0}' used in query sort on type '{1}' is not indexed.", fieldBase.FieldName, exp.Member.DeclaringType.Name);
			}
			fieldBase.SortOrder = sortOrder;
			return;
		}
		ULS.SendTraceTag(19170133u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "Unable to order by expression or field '{0}' because it's not supported for type '{1}'", fieldName, exp.Member.DeclaringType.Name);
		throw new NotImplementedException($"Unable to order by expression or field '{fieldName}' because it's not supported for type '{exp.Member.DeclaringType.Name}'");
	}

	private static Dictionary<string, string> GetDataSetColumnMap(Type type)
	{
		PropertyInfo property = type.GetProperty("DataSetColumnMap", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		if (property == null)
		{
			return null;
		}
		return property.GetValue(null) as Dictionary<string, string>;
	}

	private static IReadOnlyList<string> GetIndexedOrderedFields(Type type)
	{
		return type.GetProperty("IndexedOrderedFields", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).GetValue(null) as IReadOnlyList<string>;
	}

	internal static bool GetOperandValueForBooleanOperation(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType operation, object operand)
	{
		if (operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.Equal && operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		bool flag = false;
		try
		{
			return Convert.ToBoolean(operand);
		}
		catch (InvalidCastException)
		{
			throw new ArgumentException($"Invalid boolean value {operand}");
		}
		catch (FormatException)
		{
			throw new ArgumentException($"Invalid boolean value {operand}");
		}
	}

	internal static int GetOperandValueForIntOperation(Microsoft.Office.Project.Server.Library.Filter.FieldOperationType operation, object operand)
	{
		int result;
		try
		{
			result = Convert.ToInt32(operand);
		}
		catch (InvalidCastException)
		{
			throw new ArgumentException(string.Format("Invalid integer value: {} ", operand));
		}
		catch (FormatException)
		{
			throw new ArgumentException(string.Format("Invalid integer value: {} ", operand));
		}
		catch (OverflowException)
		{
			throw new ArgumentException(string.Format("Invalid value for PercentComplete: {} ", operand));
		}
		if (operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.Equal && operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.NotEqual && operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.LessThan && operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.LessThanEqual && operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.GreaterThan && operation != Microsoft.Office.Project.Server.Library.Filter.FieldOperationType.GreaterThanEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		return result;
	}
}
