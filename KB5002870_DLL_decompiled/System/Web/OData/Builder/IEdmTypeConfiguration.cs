using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public interface IEdmTypeConfiguration
{
	Type ClrType { get; }

	string FullName { get; }

	string Namespace { get; }

	string Name { get; }

	EdmTypeKind Kind { get; }

	ODataModelBuilder ModelBuilder { get; }
}
