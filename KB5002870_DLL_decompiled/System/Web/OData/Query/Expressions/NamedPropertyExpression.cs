using System.Linq.Expressions;

namespace System.Web.OData.Query.Expressions;

internal class NamedPropertyExpression
{
	public Expression Name { get; private set; }

	public Expression Value { get; private set; }

	public Expression TotalCount { get; set; }

	public Expression NullCheck { get; set; }

	public int? PageSize { get; set; }

	public bool AutoSelected { get; set; }

	public bool? CountOption { get; set; }

	public NamedPropertyExpression(Expression name, Expression value)
	{
		Name = name;
		Value = value;
	}
}
