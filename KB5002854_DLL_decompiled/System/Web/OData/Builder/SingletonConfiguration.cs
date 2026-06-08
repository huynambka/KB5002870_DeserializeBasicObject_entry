namespace System.Web.OData.Builder;

public class SingletonConfiguration<TEntityType> : NavigationSourceConfiguration<TEntityType> where TEntityType : class
{
	internal SingletonConfiguration(ODataModelBuilder modelBuilder, string name)
		: base(modelBuilder, (NavigationSourceConfiguration)new SingletonConfiguration(modelBuilder, typeof(TEntityType), name))
	{
	}

	internal SingletonConfiguration(ODataModelBuilder modelBuilder, SingletonConfiguration configuration)
		: base(modelBuilder, (NavigationSourceConfiguration)configuration)
	{
	}
}
public class SingletonConfiguration : NavigationSourceConfiguration
{
	public SingletonConfiguration()
	{
	}

	public SingletonConfiguration(ODataModelBuilder modelBuilder, Type entityClrType, string name)
		: base(modelBuilder, entityClrType, name)
	{
	}

	public SingletonConfiguration(ODataModelBuilder modelBuilder, EntityTypeConfiguration entityType, string name)
		: base(modelBuilder, entityType, name)
	{
	}
}
