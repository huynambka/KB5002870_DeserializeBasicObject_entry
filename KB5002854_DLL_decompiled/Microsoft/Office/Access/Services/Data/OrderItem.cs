namespace Microsoft.Office.Access.Services.Data;

internal abstract class OrderItem
{
	protected bool ascending;

	public bool Ascending => ascending;

	public abstract SqlString OrderItemSql(string objectName);
}
