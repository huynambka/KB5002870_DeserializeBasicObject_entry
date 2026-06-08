namespace Microsoft.OData.Edm.Vocabularies;

public abstract class EdmValue : IEdmValue, IEdmElement, IEdmDelayedValue
{
	private readonly IEdmTypeReference type;

	public IEdmTypeReference Type => type;

	public abstract EdmValueKind ValueKind { get; }

	IEdmValue IEdmDelayedValue.Value => this;

	protected EdmValue(IEdmTypeReference type)
	{
		this.type = type;
	}
}
