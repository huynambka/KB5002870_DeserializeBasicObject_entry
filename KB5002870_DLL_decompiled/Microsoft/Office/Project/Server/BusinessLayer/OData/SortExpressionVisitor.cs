using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SortExpressionVisitor : ProjectServerExpressionVisitor
{
	private bool sortAscending = true;

	protected SortExpressionVisitor(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder, bool sortAscending)
		: base(context, command, itemBuilder)
	{
		this.sortAscending = sortAscending;
	}

	public static Expression VisitExpression(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder, Expression expression, bool sortAscending)
	{
		SortExpressionVisitor sortExpressionVisitor = new SortExpressionVisitor(context, command, itemBuilder, sortAscending);
		return sortExpressionVisitor.Visit(expression);
	}

	protected override Expression VisitConstant(ConstantExpression node)
	{
		if (TryProcessPrimitiveProperty(node, out var result))
		{
			return result;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected constant type in $orderby: {0}", new object[1] { node.Value.GetType().FullName }));
	}

	protected override Expression ProcessPrimitiveProperty(ResourceProperty property, ConstantExpression node)
	{
		SqlColumnReferenceBase sqlColumnReferenceBase = command.ResolveColumnReference(property.Name);
		ValidateColumnCanBeUsedInSorting(property.Name, sqlColumnReferenceBase);
		command.AddSortByProperty(property.Name, sqlColumnReferenceBase, sortAscending);
		return node;
	}

	private void ValidateColumnCanBeUsedInSorting(string propertyName, SqlColumnReferenceBase colRefBase)
	{
		if (colRefBase is SqlColumnReference sqlColumnReference && sqlColumnReference.GetAllReferencedTables().First() is SqlTableReferenceForCustomField sqlTableReferenceForCustomField && sqlTableReferenceForCustomField.CustomFieldInfo.IsMultiValue)
		{
			throw BuildLocalizedException(HttpStatusCode.BadRequest, "ODATA_MULTIVALUE_PROPERTY_CANNOT_BE_USED", context.LanguageCulture, propertyName, "$orderby");
		}
	}
}
