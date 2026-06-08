namespace Microsoft.OData.Edm;

public abstract class EdmType : EdmElement, IEdmType, IEdmElement
{
	public abstract EdmTypeKind TypeKind { get; }

	public override string ToString()
	{
		return this.ToTraceString();
	}
}
