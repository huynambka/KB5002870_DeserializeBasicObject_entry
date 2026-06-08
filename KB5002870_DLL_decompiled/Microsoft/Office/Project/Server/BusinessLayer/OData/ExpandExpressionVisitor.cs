using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ExpandExpressionVisitor : CustomItemExpressionVisitor
{
	protected ExpandExpressionVisitor(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder)
		: base(context, command, itemBuilder)
	{
	}

	public static bool TryVisitExpression(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder, ref MemberInitExpression expression)
	{
		if (!expression.Type.Name.StartsWith("ExpandedWrapper", StringComparison.Ordinal))
		{
			return false;
		}
		ExpandExpressionVisitor visitor = new ExpandExpressionVisitor(context, command, itemBuilder);
		expression = Expression.MemberInit(expression.NewExpression, expression.Bindings.Select((MemberBinding binding) => visitor.VisitMemberBinding(binding)));
		return true;
	}

	protected override Expression VisitMethodCall(MethodCallExpression node)
	{
		if (node.Method.Name.Equals("GetValue"))
		{
			return Visit(node.Arguments[1]);
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected method call in expand visitor: {0}", new object[1] { node.Method.Name }));
	}

	protected override Expression ProcessPrimitiveProperty(ResourceProperty property, ConstantExpression node)
	{
		itemBuilder.CurrentOdataResultItemParameterReferenceEncountered();
		return Expression.Call(itemBuilder.CurrentOdataResultItemParameter, typeof(OdataResultItem).GetProperty("Item").GetGetMethod(), Expression.Constant(property.Name));
	}
}
