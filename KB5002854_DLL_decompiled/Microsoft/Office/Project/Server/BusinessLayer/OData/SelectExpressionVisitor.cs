using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SelectExpressionVisitor : CustomItemExpressionVisitor
{
	protected SelectExpressionVisitor(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder)
		: base(context, command, itemBuilder)
	{
	}

	public static bool TryVisitExpression(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder, ref MemberInitExpression expression)
	{
		if (!expression.Type.Name.StartsWith("ProjectedWrapper", StringComparison.Ordinal))
		{
			return false;
		}
		SelectExpressionVisitor visitor = new SelectExpressionVisitor(context, command, itemBuilder);
		expression = Expression.MemberInit(expression.NewExpression, expression.Bindings.Select((MemberBinding binding) => visitor.VisitMemberBinding(binding)));
		return true;
	}

	protected override Expression VisitMethodCall(MethodCallExpression node)
	{
		return node.Method.Name switch
		{
			"GetValue" => Visit(node.Arguments[1]), 
			"Select" => base.VisitMethodCall(node), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected method call expression in $select: {0}", new object[1] { node.Method.Name })), 
		};
	}

	protected override Expression ProcessPrimitiveProperty(ResourceProperty property, ConstantExpression node)
	{
		command.AddSelectProperty(property.Name);
		itemBuilder.CurrentOdataResultItemParameterReferenceEncountered();
		return Expression.Call(itemBuilder.CurrentOdataResultItemParameter, typeof(OdataResultItem).GetProperty("Item").GetGetMethod(), Expression.Constant(property.Name));
	}
}
