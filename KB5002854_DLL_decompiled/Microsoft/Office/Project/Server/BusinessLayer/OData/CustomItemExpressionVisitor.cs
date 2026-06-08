using System.Linq.Expressions;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal abstract class CustomItemExpressionVisitor : ProjectServerExpressionVisitor
{
	protected CustomItemExpressionVisitor(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder)
		: base(context, command, itemBuilder)
	{
	}

	protected override Expression VisitConstant(ConstantExpression node)
	{
		if (TryProcessPrimitiveProperty(node, out var result))
		{
			return result;
		}
		return node;
	}

	protected override Expression VisitParameter(ParameterExpression node)
	{
		itemBuilder.CurrentOdataResultItemParameterReferenceEncountered();
		return itemBuilder.CurrentOdataResultItemParameter;
	}
}
