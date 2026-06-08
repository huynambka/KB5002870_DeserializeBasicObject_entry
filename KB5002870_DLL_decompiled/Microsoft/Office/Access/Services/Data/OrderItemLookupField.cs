namespace Microsoft.Office.Access.Services.Data;

internal class OrderItemLookupField : OrderItem
{
	private SqlString lookupFieldSql;

	public OrderItemLookupField(string lookupFieldSource, string lookupFieldDisplayColumn, bool ascending)
	{
		lookupFieldSql = SqlString.QualifiedIdentifier(lookupFieldSource, lookupFieldDisplayColumn);
		base.ascending = ascending;
	}

	public SqlString OrderItemSql()
	{
		return lookupFieldSql;
	}

	public override SqlString OrderItemSql(string objectName)
	{
		return lookupFieldSql;
	}
}
