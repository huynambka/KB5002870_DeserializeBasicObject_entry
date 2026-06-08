using System.Globalization;
using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class CollectionTypeConfiguration : IEdmTypeConfiguration
{
	private IEdmTypeConfiguration _elementType;

	private Type _clrType;

	public IEdmTypeConfiguration ElementType => _elementType;

	public Type ClrType => _clrType;

	public string FullName => Name;

	public string Namespace => "Edm";

	public string Name => string.Format(CultureInfo.InvariantCulture, "Collection({0})", new object[1] { ElementType.FullName });

	public EdmTypeKind Kind => (EdmTypeKind)4;

	public ODataModelBuilder ModelBuilder => _elementType.ModelBuilder;

	public CollectionTypeConfiguration(IEdmTypeConfiguration elementType, Type clrType)
	{
		if (elementType == null)
		{
			throw Error.ArgumentNull("elementType");
		}
		if (clrType == null)
		{
			throw Error.ArgumentNull("clrType");
		}
		_elementType = elementType;
		_clrType = clrType;
	}
}
