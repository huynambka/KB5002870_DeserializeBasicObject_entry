using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class ComplexTypeConfiguration : StructuralTypeConfiguration
{
	public override EdmTypeKind Kind => (EdmTypeKind)3;

	public virtual ComplexTypeConfiguration BaseType
	{
		get
		{
			return BaseTypeInternal as ComplexTypeConfiguration;
		}
		set
		{
			DerivesFrom(value);
		}
	}

	public ComplexTypeConfiguration()
	{
	}

	public ComplexTypeConfiguration(ODataModelBuilder modelBuilder, Type clrType)
		: base(modelBuilder, clrType)
	{
	}

	public virtual ComplexTypeConfiguration Abstract()
	{
		AbstractImpl();
		return this;
	}

	public virtual ComplexTypeConfiguration DerivesFromNothing()
	{
		DerivesFromNothingImpl();
		return this;
	}

	public virtual ComplexTypeConfiguration DerivesFrom(ComplexTypeConfiguration baseType)
	{
		DerivesFromImpl(baseType);
		return this;
	}
}
public class ComplexTypeConfiguration<TComplexType> : StructuralTypeConfiguration<TComplexType> where TComplexType : class
{
	private ComplexTypeConfiguration _configuration;

	private ODataModelBuilder _modelBuilder;

	public ComplexTypeConfiguration BaseType => _configuration.BaseType;

	internal ComplexTypeConfiguration(ComplexTypeConfiguration configuration)
		: base((StructuralTypeConfiguration)configuration)
	{
	}

	internal ComplexTypeConfiguration(ODataModelBuilder modelBuilder)
		: this(modelBuilder, new ComplexTypeConfiguration(modelBuilder, typeof(TComplexType)))
	{
	}

	internal ComplexTypeConfiguration(ODataModelBuilder modelBuilder, ComplexTypeConfiguration configuration)
		: base((StructuralTypeConfiguration)configuration)
	{
		_modelBuilder = modelBuilder;
		_configuration = configuration;
	}

	public ComplexTypeConfiguration<TComplexType> Abstract()
	{
		_configuration.IsAbstract = true;
		return this;
	}

	public ComplexTypeConfiguration<TComplexType> DerivesFromNothing()
	{
		_configuration.DerivesFromNothing();
		return this;
	}

	public ComplexTypeConfiguration<TComplexType> DerivesFrom<TBaseType>() where TBaseType : class
	{
		ComplexTypeConfiguration<TBaseType> complexTypeConfiguration = _modelBuilder.ComplexType<TBaseType>();
		_configuration.DerivesFrom(complexTypeConfiguration._configuration);
		return this;
	}
}
