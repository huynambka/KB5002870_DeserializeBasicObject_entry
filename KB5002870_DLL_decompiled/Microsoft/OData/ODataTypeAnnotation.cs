using Microsoft.OData.Edm;

namespace Microsoft.OData;

public sealed class ODataTypeAnnotation
{
	public string TypeName { get; private set; }

	internal IEdmType Type { get; private set; }

	public ODataTypeAnnotation()
	{
	}

	public ODataTypeAnnotation(string typeName)
	{
		TypeName = typeName;
	}

	internal ODataTypeAnnotation(string typeName, IEdmType type)
		: this(typeName)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
		Type = type;
	}
}
