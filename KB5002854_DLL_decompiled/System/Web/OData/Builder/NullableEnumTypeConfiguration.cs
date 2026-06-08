using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

internal class NullableEnumTypeConfiguration : IEdmTypeConfiguration
{
	public Type ClrType { get; private set; }

	public string FullName { get; private set; }

	public string Namespace { get; private set; }

	public string Name { get; private set; }

	public EdmTypeKind Kind { get; private set; }

	public ODataModelBuilder ModelBuilder { get; private set; }

	internal EnumTypeConfiguration EnumTypeConfiguration { get; private set; }

	internal NullableEnumTypeConfiguration(EnumTypeConfiguration enumTypeConfiguration)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		ClrType = typeof(Nullable<>).MakeGenericType(enumTypeConfiguration.ClrType);
		FullName = enumTypeConfiguration.FullName;
		Namespace = enumTypeConfiguration.Namespace;
		Name = enumTypeConfiguration.Name;
		Kind = enumTypeConfiguration.Kind;
		ModelBuilder = enumTypeConfiguration.ModelBuilder;
		EnumTypeConfiguration = enumTypeConfiguration;
	}
}
