namespace Microsoft.OData.Edm.Vocabularies;

public class EdmPropertyValueBinding : EdmElement, IEdmPropertyValueBinding, IEdmElement
{
	private readonly IEdmProperty boundProperty;

	private readonly IEdmExpression value;

	public IEdmProperty BoundProperty => boundProperty;

	public IEdmExpression Value => value;

	public EdmPropertyValueBinding(IEdmProperty boundProperty, IEdmExpression value)
	{
		EdmUtil.CheckArgumentNull(boundProperty, "boundProperty");
		EdmUtil.CheckArgumentNull(value, "value");
		this.boundProperty = boundProperty;
		this.value = value;
	}
}
