using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmEnumObject : IEdmEnumObject, IEdmObject
{
	private readonly IEdmType _edmType;

	public string Value { get; set; }

	public bool IsNullable { get; set; }

	public EdmEnumObject(IEdmEnumType edmType, string value)
		: this(edmType, value, isNullable: false)
	{
	}

	public EdmEnumObject(IEdmEnumTypeReference edmType, string value)
		: this(ExtensionMethods.EnumDefinition(edmType), value, ((IEdmTypeReference)edmType).IsNullable)
	{
	}

	public EdmEnumObject(IEdmEnumType edmType, string value, bool isNullable)
	{
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		_edmType = (IEdmType)(object)edmType;
		Value = value;
		IsNullable = isNullable;
	}

	public IEdmTypeReference GetEdmType()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		IEdmType edmType = _edmType;
		return (IEdmTypeReference)new EdmEnumTypeReference((IEdmEnumType)(object)((edmType is IEdmEnumType) ? edmType : null), IsNullable);
	}
}
