namespace Microsoft.Office.Access.Services.Data;

internal class OrderItemField : OrderItem
{
	private string field;

	public string Field => field;

	public OrderItemField(string field, bool ascending)
	{
		this.field = field;
		base.ascending = ascending;
	}

	public override SqlString OrderItemSql(string objectName)
	{
		return SqlString.QualifiedIdentifier(objectName, field);
	}
}
