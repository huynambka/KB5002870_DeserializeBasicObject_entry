namespace System.Web.OData;

public class ClrTypeAnnotation
{
	public Type ClrType { get; private set; }

	public ClrTypeAnnotation(Type clrType)
	{
		ClrType = clrType;
	}
}
