namespace Microsoft.OData.Edm.Vocabularies;

public class EdmPropertyConstructor : EdmElement, IEdmPropertyConstructor, IEdmElement
{
	private readonly string name;

	private readonly IEdmExpression value;

	public string Name => name;

	public IEdmExpression Value => value;

	public EdmPropertyConstructor(string name, IEdmExpression value)
	{
		EdmUtil.CheckArgumentNull(name, "name");
		EdmUtil.CheckArgumentNull(value, "value");
		this.name = name;
		this.value = value;
	}
}
