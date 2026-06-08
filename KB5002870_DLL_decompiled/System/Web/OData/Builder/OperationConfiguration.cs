using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;

namespace System.Web.OData.Builder;

public abstract class OperationConfiguration
{
	private List<ParameterConfiguration> _parameters = new List<ParameterConfiguration>();

	private BindingParameterConfiguration _bindingParameter;

	private string _namespace;

	protected OperationLinkBuilder OperationLinkBuilder { get; set; }

	public bool FollowsConventions { get; protected set; }

	public string Name { get; protected set; }

	public string Title { get; set; }

	public abstract OperationKind Kind { get; }

	public virtual bool IsComposable { get; internal set; }

	public abstract bool IsSideEffecting { get; }

	public string FullyQualifiedName => Namespace + "." + Name;

	public string Namespace
	{
		get
		{
			return _namespace ?? ModelBuilder.Namespace;
		}
		set
		{
			_namespace = value;
		}
	}

	public IEdmTypeConfiguration ReturnType { get; set; }

	public bool OptionalReturn { get; set; }

	public NavigationSourceConfiguration NavigationSource { get; set; }

	public IEnumerable<string> EntitySetPath { get; internal set; }

	public virtual BindingParameterConfiguration BindingParameter => _bindingParameter;

	public virtual IEnumerable<ParameterConfiguration> Parameters
	{
		get
		{
			if (_bindingParameter != null)
			{
				yield return _bindingParameter;
			}
			foreach (ParameterConfiguration parameter in _parameters)
			{
				yield return parameter;
			}
		}
	}

	public virtual bool IsBindable => _bindingParameter != null;

	protected ODataModelBuilder ModelBuilder { get; set; }

	internal OperationConfiguration(ODataModelBuilder builder, string name)
	{
		Name = name;
		ModelBuilder = builder;
	}

	internal void ReturnsFromEntitySetImplementation<TEntityType>(string entitySetName) where TEntityType : class
	{
		ModelBuilder.EntitySet<TEntityType>(entitySetName);
		NavigationSource = ModelBuilder.EntitySets.Single((EntitySetConfiguration s) => s.Name == entitySetName);
		ReturnType = ModelBuilder.GetTypeConfigurationOrNull(typeof(TEntityType));
		OptionalReturn = true;
	}

	internal void ReturnsCollectionFromEntitySetImplementation<TElementEntityType>(string entitySetName) where TElementEntityType : class
	{
		Type typeFromHandle = typeof(IEnumerable<TElementEntityType>);
		ModelBuilder.EntitySet<TElementEntityType>(entitySetName);
		NavigationSource = ModelBuilder.EntitySets.Single((EntitySetConfiguration s) => s.Name == entitySetName);
		IEdmTypeConfiguration typeConfigurationOrNull = ModelBuilder.GetTypeConfigurationOrNull(typeof(TElementEntityType));
		ReturnType = new CollectionTypeConfiguration(typeConfigurationOrNull, typeFromHandle);
		OptionalReturn = true;
	}

	internal void ReturnsEntityViaEntitySetPathImplementation<TEntityType>(IEnumerable<string> entitySetPath) where TEntityType : class
	{
		ReturnType = ModelBuilder.GetTypeConfigurationOrNull(typeof(TEntityType));
		EntitySetPath = entitySetPath;
		OptionalReturn = true;
	}

	internal void ReturnsCollectionViaEntitySetPathImplementation<TElementEntityType>(IEnumerable<string> entitySetPath) where TElementEntityType : class
	{
		Type typeFromHandle = typeof(IEnumerable<TElementEntityType>);
		IEdmTypeConfiguration typeConfigurationOrNull = ModelBuilder.GetTypeConfigurationOrNull(typeof(TElementEntityType));
		ReturnType = new CollectionTypeConfiguration(typeConfigurationOrNull, typeFromHandle);
		EntitySetPath = entitySetPath;
		OptionalReturn = true;
	}

	internal void ReturnsImplementation(Type clrReturnType)
	{
		IEdmTypeConfiguration operationTypeConfiguration = GetOperationTypeConfiguration(clrReturnType);
		ReturnType = operationTypeConfiguration;
		OptionalReturn = EdmLibHelpers.IsNullable(clrReturnType);
	}

	internal void ReturnsCollectionImplementation<TReturnElementType>()
	{
		Type typeFromHandle = typeof(IEnumerable<TReturnElementType>);
		Type typeFromHandle2 = typeof(TReturnElementType);
		IEdmTypeConfiguration operationTypeConfiguration = GetOperationTypeConfiguration(typeFromHandle2);
		ReturnType = new CollectionTypeConfiguration(operationTypeConfiguration, typeFromHandle);
		OptionalReturn = EdmLibHelpers.IsNullable(typeFromHandle2);
	}

	internal void SetBindingParameterImplementation(string name, IEdmTypeConfiguration bindingParameterType)
	{
		_bindingParameter = new BindingParameterConfiguration(name, bindingParameterType);
	}

	public ParameterConfiguration AddParameter(string name, IEdmTypeConfiguration parameterType)
	{
		ParameterConfiguration parameterConfiguration = new NonbindingParameterConfiguration(name, parameterType);
		_parameters.Add(parameterConfiguration);
		return parameterConfiguration;
	}

	public ParameterConfiguration Parameter(Type clrParameterType, string name)
	{
		if (clrParameterType == null)
		{
			throw Error.ArgumentNull("clrParameterType");
		}
		IEdmTypeConfiguration operationTypeConfiguration = GetOperationTypeConfiguration(clrParameterType);
		return AddParameter(name, operationTypeConfiguration);
	}

	public ParameterConfiguration Parameter<TParameter>(string name)
	{
		return Parameter(typeof(TParameter), name);
	}

	public ParameterConfiguration CollectionParameter<TElementType>(string name)
	{
		Type typeFromHandle = typeof(TElementType);
		IEdmTypeConfiguration operationTypeConfiguration = GetOperationTypeConfiguration(typeof(TElementType));
		CollectionTypeConfiguration parameterType = new CollectionTypeConfiguration(operationTypeConfiguration, typeof(IEnumerable<>).MakeGenericType(typeFromHandle));
		return AddParameter(name, parameterType);
	}

	public ParameterConfiguration EntityParameter<TEntityType>(string name) where TEntityType : class
	{
		Type entityType = typeof(TEntityType);
		IEdmTypeConfiguration parameterType = ModelBuilder.StructuralTypes.FirstOrDefault((StructuralTypeConfiguration t) => t.ClrType == entityType) ?? ModelBuilder.AddEntityType(entityType);
		return AddParameter(name, parameterType);
	}

	public ParameterConfiguration CollectionEntityParameter<TElementEntityType>(string name) where TElementEntityType : class
	{
		Type elementType = typeof(TElementEntityType);
		IEdmTypeConfiguration elementType2 = ModelBuilder.StructuralTypes.FirstOrDefault((StructuralTypeConfiguration t) => t.ClrType == elementType) ?? ModelBuilder.AddEntityType(elementType);
		CollectionTypeConfiguration parameterType = new CollectionTypeConfiguration(elementType2, typeof(IEnumerable<>).MakeGenericType(elementType));
		return AddParameter(name, parameterType);
	}

	private IEdmTypeConfiguration GetOperationTypeConfiguration(Type clrType)
	{
		Type underlyingTypeOrSelf = TypeHelper.GetUnderlyingTypeOrSelf(clrType);
		IEdmTypeConfiguration edmTypeConfiguration;
		if (underlyingTypeOrSelf.IsEnum)
		{
			edmTypeConfiguration = ModelBuilder.GetTypeConfigurationOrNull(underlyingTypeOrSelf);
			if (edmTypeConfiguration != null && EdmLibHelpers.IsNullable(clrType))
			{
				edmTypeConfiguration = ((EnumTypeConfiguration)edmTypeConfiguration).GetNullableEnumTypeConfiguration();
			}
		}
		else
		{
			edmTypeConfiguration = ModelBuilder.GetTypeConfigurationOrNull(clrType);
		}
		if (edmTypeConfiguration == null)
		{
			if (underlyingTypeOrSelf.IsEnum)
			{
				EnumTypeConfiguration enumTypeConfiguration = ModelBuilder.AddEnumType(underlyingTypeOrSelf);
				edmTypeConfiguration = ((!EdmLibHelpers.IsNullable(clrType)) ? ((IEdmTypeConfiguration)enumTypeConfiguration) : ((IEdmTypeConfiguration)enumTypeConfiguration.GetNullableEnumTypeConfiguration()));
			}
			else
			{
				edmTypeConfiguration = ModelBuilder.AddComplexType(clrType);
			}
		}
		return edmTypeConfiguration;
	}
}
