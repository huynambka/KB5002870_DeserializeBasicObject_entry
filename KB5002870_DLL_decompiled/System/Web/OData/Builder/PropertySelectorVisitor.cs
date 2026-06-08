using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder;

internal class PropertySelectorVisitor : ExpressionVisitor
{
	private List<PropertyInfo> _properties = new List<PropertyInfo>();

	public PropertyInfo Property => _properties.SingleOrDefault();

	public ICollection<PropertyInfo> Properties => _properties;

	internal PropertySelectorVisitor(Expression exp)
	{
		Visit(exp);
	}

	protected override Expression VisitMember(MemberExpression node)
	{
		if (node == null)
		{
			throw Error.ArgumentNull("node");
		}
		PropertyInfo propertyInfo = node.Member as PropertyInfo;
		if (propertyInfo == null)
		{
			throw Error.InvalidOperation(SRResources.MemberExpressionsMustBeProperties, node.Member.ReflectedType.FullName, node.Member.Name);
		}
		if (node.Expression.NodeType != ExpressionType.Parameter)
		{
			throw Error.InvalidOperation(SRResources.MemberExpressionsMustBeBoundToLambdaParameter);
		}
		_properties.Add(propertyInfo);
		return node;
	}

	public static PropertyInfo GetSelectedProperty(Expression exp)
	{
		return new PropertySelectorVisitor(exp).Property;
	}

	public static ICollection<PropertyInfo> GetSelectedProperties(Expression exp)
	{
		return new PropertySelectorVisitor(exp).Properties;
	}

	public override Expression Visit(Expression exp)
	{
		if (exp == null)
		{
			return exp;
		}
		ExpressionType nodeType = exp.NodeType;
		if (nodeType == ExpressionType.Lambda || nodeType == ExpressionType.MemberAccess || nodeType == ExpressionType.New)
		{
			return base.Visit(exp);
		}
		throw Error.NotSupported(SRResources.UnsupportedExpressionNodeType);
	}

	protected override Expression VisitLambda<T>(Expression<T> lambda)
	{
		if (lambda == null)
		{
			throw Error.ArgumentNull("lambda");
		}
		if (lambda.Parameters.Count != 1)
		{
			throw Error.InvalidOperation(SRResources.LambdaExpressionMustHaveExactlyOneParameter);
		}
		Expression expression = Visit(lambda.Body);
		if (expression != lambda.Body)
		{
			return Expression.Lambda(lambda.Type, expression, lambda.Parameters);
		}
		return lambda;
	}
}
