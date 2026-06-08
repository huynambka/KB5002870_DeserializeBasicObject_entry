using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder;

internal class PropertyPairSelectorVisitor : ExpressionVisitor
{
	private readonly IDictionary<PropertyInfo, PropertyInfo> _properties = new Dictionary<PropertyInfo, PropertyInfo>();

	public IDictionary<PropertyInfo, PropertyInfo> Properties => _properties;

	public static IDictionary<PropertyInfo, PropertyInfo> GetSelectedProperty(Expression exp)
	{
		PropertyPairSelectorVisitor propertyPairSelectorVisitor = new PropertyPairSelectorVisitor();
		propertyPairSelectorVisitor.Visit(exp);
		return propertyPairSelectorVisitor.Properties;
	}

	public override Expression Visit(Expression exp)
	{
		if (exp == null)
		{
			return null;
		}
		switch (exp.NodeType)
		{
		case ExpressionType.Lambda:
			return base.Visit(exp);
		case ExpressionType.And:
		case ExpressionType.AndAlso:
		{
			BinaryExpression binaryExpression = (BinaryExpression)exp;
			Visit(binaryExpression.Left);
			return Visit(binaryExpression.Right);
		}
		case ExpressionType.Equal:
			return VisitEqual(exp);
		default:
			throw Error.NotSupported(SRResources.UnsupportedExpressionNodeTypeWithName, exp.NodeType);
		}
	}

	protected override Expression VisitLambda<T>(Expression<T> lambda)
	{
		if (lambda == null)
		{
			throw Error.ArgumentNull("lambda");
		}
		if (lambda.Parameters.Count != 2)
		{
			throw Error.InvalidOperation(SRResources.LambdaExpressionMustHaveExactlyTwoParameters);
		}
		Expression expression = Visit(lambda.Body);
		if (expression != lambda.Body)
		{
			return Expression.Lambda(lambda.Type, expression, lambda.Parameters);
		}
		return lambda;
	}

	private Expression VisitEqual(Expression exp)
	{
		BinaryExpression binaryExpression = (BinaryExpression)exp;
		PropertyInfo propertyInfo = VisitMemberProperty(binaryExpression.Left);
		PropertyInfo propertyInfo2 = VisitMemberProperty(binaryExpression.Right);
		if (propertyInfo != null && propertyInfo2 != null)
		{
			Type type = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;
			Type type2 = Nullable.GetUnderlyingType(propertyInfo2.PropertyType) ?? propertyInfo2.PropertyType;
			if (type != type2)
			{
				throw Error.InvalidOperation(SRResources.EqualExpressionsMustHaveSameTypes, propertyInfo.ReflectedType.FullName, propertyInfo.Name, propertyInfo.PropertyType.FullName, propertyInfo2.ReflectedType.FullName, propertyInfo2.Name, propertyInfo2.PropertyType.FullName);
			}
			_properties.Add(propertyInfo, propertyInfo2);
		}
		return exp;
	}

	private PropertyInfo VisitMemberProperty(Expression node)
	{
		return node.NodeType switch
		{
			ExpressionType.MemberAccess => GetPropertyInfo((MemberExpression)node), 
			ExpressionType.Convert => VisitMemberProperty(((UnaryExpression)node).Operand), 
			_ => null, 
		};
	}

	private static PropertyInfo GetPropertyInfo(MemberExpression memberNode)
	{
		PropertyInfo propertyInfo = memberNode.Member as PropertyInfo;
		if (propertyInfo == null)
		{
			throw Error.InvalidOperation(SRResources.MemberExpressionsMustBeProperties, memberNode.Member.ReflectedType.FullName, memberNode.Member.Name);
		}
		if (memberNode.Expression.NodeType != ExpressionType.Parameter)
		{
			throw Error.InvalidOperation(SRResources.MemberExpressionsMustBeBoundToLambdaParameter);
		}
		return propertyInfo;
	}
}
