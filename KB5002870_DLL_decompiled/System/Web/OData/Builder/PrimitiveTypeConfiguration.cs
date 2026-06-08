using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class PrimitiveTypeConfiguration : IEdmTypeConfiguration
{
	private Type _clrType;

	private IEdmPrimitiveType _edmType;

	private ODataModelBuilder _builder;

	public Type ClrType => _clrType;

	public string FullName => ExtensionMethods.FullName((IEdmSchemaElement)(object)_edmType);

	public string Namespace => ((IEdmSchemaElement)_edmType).Namespace;

	public string Name => ((IEdmNamedElement)_edmType).Name;

	public EdmTypeKind Kind => (EdmTypeKind)1;

	public ODataModelBuilder ModelBuilder => _builder;

	public IEdmPrimitiveType EdmPrimitiveType => _edmType;

	public PrimitiveTypeConfiguration(ODataModelBuilder builder, IEdmPrimitiveType edmType, Type clrType)
	{
		if (builder == null)
		{
			throw Error.ArgumentNull("builder");
		}
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		if (clrType == null)
		{
			throw Error.ArgumentNull("clrType");
		}
		_builder = builder;
		_clrType = clrType;
		_edmType = edmType;
	}
}
