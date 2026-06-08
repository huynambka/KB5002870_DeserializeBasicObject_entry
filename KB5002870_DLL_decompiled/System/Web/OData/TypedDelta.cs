namespace System.Web.OData;

public abstract class TypedDelta : Delta
{
	public abstract Type EntityType { get; }

	public abstract Type ExpectedClrType { get; }
}
