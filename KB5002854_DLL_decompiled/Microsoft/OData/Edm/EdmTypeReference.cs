namespace Microsoft.OData.Edm;

public abstract class EdmTypeReference : EdmElement, IEdmTypeReference, IEdmElement
{
	private readonly IEdmType definition;

	private readonly bool isNullable;

	public bool IsNullable => isNullable;

	public IEdmType Definition => definition;

	protected EdmTypeReference(IEdmType definition, bool isNullable)
	{
		EdmUtil.CheckArgumentNull(definition, "definition");
		this.definition = definition;
		this.isNullable = isNullable;
	}

	public override string ToString()
	{
		return this.ToTraceString();
	}
}
