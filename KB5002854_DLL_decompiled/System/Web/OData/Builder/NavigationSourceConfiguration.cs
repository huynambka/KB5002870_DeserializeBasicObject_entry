using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public abstract class NavigationSourceConfiguration<TEntityType> where TEntityType : class
{
	private readonly NavigationSourceConfiguration _configuration;

	private readonly EntityTypeConfiguration<TEntityType> _entityType;

	private readonly ODataModelBuilder _modelBuilder;

	private readonly BindingPathConfiguration<TEntityType> _binding;

	public EntityTypeConfiguration<TEntityType> EntityType => _entityType;

	internal NavigationSourceConfiguration Configuration => _configuration;

	public BindingPathConfiguration<TEntityType> Binding => _binding;

	internal NavigationSourceConfiguration(ODataModelBuilder modelBuilder, NavigationSourceConfiguration configuration)
	{
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_configuration = configuration;
		_modelBuilder = modelBuilder;
		_entityType = new EntityTypeConfiguration<TEntityType>(modelBuilder, _configuration.EntityType);
		_binding = new BindingPathConfiguration<TEntityType>(modelBuilder, _entityType, _configuration);
	}

	public NavigationPropertyBindingConfiguration HasManyBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, IEnumerable<TTargetType>>> navigationExpression, string entitySetName) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasMany(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, _modelBuilder.EntitySet<TTargetType>(entitySetName)._configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasManyBinding<TTargetType>(Expression<Func<TEntityType, IEnumerable<TTargetType>>> navigationExpression, string entitySetName) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		return Configuration.AddBinding(EntityType.HasMany(navigationExpression), _modelBuilder.EntitySet<TTargetType>(entitySetName)._configuration);
	}

	public NavigationPropertyBindingConfiguration HasManyBinding<TTargetType>(Expression<Func<TEntityType, IEnumerable<TTargetType>>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetEntitySet) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetEntitySet == null)
		{
			throw Error.ArgumentNull("targetEntitySet");
		}
		return Configuration.AddBinding(EntityType.HasMany(navigationExpression), targetEntitySet.Configuration);
	}

	public NavigationPropertyBindingConfiguration HasManyBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, IEnumerable<TTargetType>>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetEntitySet) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetEntitySet == null)
		{
			throw Error.ArgumentNull("targetEntitySet");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasMany(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, targetEntitySet.Configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasRequiredBinding<TTargetType>(Expression<Func<TEntityType, TTargetType>> navigationExpression, string entitySetName) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		return Configuration.AddBinding(EntityType.HasRequired(navigationExpression), _modelBuilder.EntitySet<TTargetType>(entitySetName).Configuration);
	}

	public NavigationPropertyBindingConfiguration HasRequiredBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, TTargetType>> navigationExpression, string entitySetName) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasRequired(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, _modelBuilder.EntitySet<TTargetType>(entitySetName).Configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasRequiredBinding<TTargetType>(Expression<Func<TEntityType, TTargetType>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetEntitySet) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetEntitySet == null)
		{
			throw Error.ArgumentNull("targetEntitySet");
		}
		return Configuration.AddBinding(EntityType.HasRequired(navigationExpression), targetEntitySet.Configuration);
	}

	public NavigationPropertyBindingConfiguration HasRequiredBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, TTargetType>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetEntitySet) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetEntitySet == null)
		{
			throw Error.ArgumentNull("targetEntitySet");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasRequired(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, targetEntitySet.Configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasOptionalBinding<TTargetType>(Expression<Func<TEntityType, TTargetType>> navigationExpression, string entitySetName) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		return Configuration.AddBinding(EntityType.HasOptional(navigationExpression), _modelBuilder.EntitySet<TTargetType>(entitySetName).Configuration);
	}

	public NavigationPropertyBindingConfiguration HasOptionalBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, TTargetType>> navigationExpression, string entitySetName) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(entitySetName))
		{
			throw Error.ArgumentNullOrEmpty("entitySetName");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasOptional(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, _modelBuilder.EntitySet<TTargetType>(entitySetName).Configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasOptionalBinding<TTargetType>(Expression<Func<TEntityType, TTargetType>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetEntitySet) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetEntitySet == null)
		{
			throw Error.ArgumentNull("targetEntitySet");
		}
		return Configuration.AddBinding(EntityType.HasOptional(navigationExpression), targetEntitySet.Configuration);
	}

	public NavigationPropertyBindingConfiguration HasOptionalBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, TTargetType>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetEntitySet) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetEntitySet == null)
		{
			throw Error.ArgumentNull("targetEntitySet");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasOptional(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, targetEntitySet.Configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasSingletonBinding<TTargetType>(Expression<Func<TEntityType, TTargetType>> navigationExpression, string singletonName) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(singletonName))
		{
			throw Error.ArgumentNullOrEmpty("singletonName");
		}
		return Configuration.AddBinding(EntityType.HasRequired(navigationExpression), _modelBuilder.Singleton<TTargetType>(singletonName).Configuration);
	}

	public NavigationPropertyBindingConfiguration HasSingletonBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, TTargetType>> navigationExpression, string singletonName) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(singletonName))
		{
			throw Error.ArgumentNullOrEmpty("singletonName");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasRequired(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, _modelBuilder.Singleton<TTargetType>(singletonName).Configuration, bindingPath);
	}

	public NavigationPropertyBindingConfiguration HasSingletonBinding<TTargetType>(Expression<Func<TEntityType, TTargetType>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetSingleton) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetSingleton == null)
		{
			throw Error.ArgumentNull("targetSingleton");
		}
		return Configuration.AddBinding(EntityType.HasRequired(navigationExpression), targetSingleton.Configuration);
	}

	public NavigationPropertyBindingConfiguration HasSingletonBinding<TTargetType, TDerivedEntityType>(Expression<Func<TDerivedEntityType, TTargetType>> navigationExpression, NavigationSourceConfiguration<TTargetType> targetSingleton) where TTargetType : class where TDerivedEntityType : class, TEntityType
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (targetSingleton == null)
		{
			throw Error.ArgumentNull("targetSingleton");
		}
		EntityTypeConfiguration<TDerivedEntityType> entityTypeConfiguration = _modelBuilder.EntityType<TDerivedEntityType>().DerivesFrom<TEntityType>();
		NavigationPropertyConfiguration navigationPropertyConfiguration = entityTypeConfiguration.HasRequired(navigationExpression);
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(typeof(TDerivedEntityType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		IList<MemberInfo> bindingPath = list;
		return Configuration.AddBinding(navigationPropertyConfiguration, targetSingleton.Configuration, bindingPath);
	}

	public void HasEditLink(Func<ResourceContext<TEntityType>, Uri> editLinkFactory, bool followsConventions)
	{
		if (editLinkFactory == null)
		{
			throw Error.ArgumentNull("editLinkFactory");
		}
		_configuration.HasEditLink(new SelfLinkBuilder<Uri>((ResourceContext context) => editLinkFactory(UpCastEntityContext(context)), followsConventions));
	}

	public void HasReadLink(Func<ResourceContext<TEntityType>, Uri> readLinkFactory, bool followsConventions)
	{
		if (readLinkFactory == null)
		{
			throw Error.ArgumentNull("readLinkFactory");
		}
		_configuration.HasReadLink(new SelfLinkBuilder<Uri>((ResourceContext context) => readLinkFactory(UpCastEntityContext(context)), followsConventions));
	}

	public void HasIdLink(Func<ResourceContext<TEntityType>, Uri> idLinkFactory, bool followsConventions)
	{
		if (idLinkFactory == null)
		{
			throw Error.ArgumentNull("idLinkFactory");
		}
		_configuration.HasIdLink(new SelfLinkBuilder<Uri>((ResourceContext context) => idLinkFactory(UpCastEntityContext(context)), followsConventions));
	}

	public void HasNavigationPropertyLink(NavigationPropertyConfiguration navigationProperty, Func<ResourceContext<TEntityType>, IEdmNavigationProperty, Uri> navigationLinkFactory, bool followsConventions)
	{
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		if (navigationLinkFactory == null)
		{
			throw Error.ArgumentNull("navigationLinkFactory");
		}
		_configuration.HasNavigationPropertyLink(navigationProperty, new NavigationLinkBuilder((ResourceContext context, IEdmNavigationProperty property) => navigationLinkFactory(UpCastEntityContext(context), property), followsConventions));
	}

	public void HasNavigationPropertiesLink(IEnumerable<NavigationPropertyConfiguration> navigationProperties, Func<ResourceContext<TEntityType>, IEdmNavigationProperty, Uri> navigationLinkFactory, bool followsConventions)
	{
		if (navigationProperties == null)
		{
			throw Error.ArgumentNull("navigationProperties");
		}
		if (navigationLinkFactory == null)
		{
			throw Error.ArgumentNull("navigationLinkFactory");
		}
		_configuration.HasNavigationPropertiesLink(navigationProperties, new NavigationLinkBuilder((ResourceContext entity, IEdmNavigationProperty property) => navigationLinkFactory(UpCastEntityContext(entity), property), followsConventions));
	}

	public IEnumerable<NavigationPropertyBindingConfiguration> FindBindings(string propertyName)
	{
		return _configuration.FindBindings(propertyName);
	}

	public IEnumerable<NavigationPropertyBindingConfiguration> FindBinding(NavigationPropertyConfiguration navigationConfiguration)
	{
		return _configuration.FindBinding(navigationConfiguration);
	}

	public NavigationPropertyBindingConfiguration FindBinding(NavigationPropertyConfiguration navigationConfiguration, IList<MemberInfo> bindingPath)
	{
		return _configuration.FindBinding(navigationConfiguration, bindingPath);
	}

	private static ResourceContext<TEntityType> UpCastEntityContext(ResourceContext context)
	{
		ResourceContext<TEntityType> resourceContext = new ResourceContext<TEntityType>();
		resourceContext.SerializerContext = context.SerializerContext;
		resourceContext.EdmObject = context.EdmObject;
		resourceContext.StructuredType = context.StructuredType;
		return resourceContext;
	}
}
public abstract class NavigationSourceConfiguration
{
	private readonly ODataModelBuilder _modelBuilder;

	private string _url;

	private SelfLinkBuilder<Uri> _editLinkBuilder;

	private SelfLinkBuilder<Uri> _readLinkBuilder;

	private SelfLinkBuilder<Uri> _idLinkBuilder;

	private readonly Dictionary<NavigationPropertyConfiguration, Dictionary<string, NavigationPropertyBindingConfiguration>> _navigationPropertyBindings = new Dictionary<NavigationPropertyConfiguration, Dictionary<string, NavigationPropertyBindingConfiguration>>();

	private readonly Dictionary<NavigationPropertyConfiguration, NavigationLinkBuilder> _navigationPropertyLinkBuilders;

	public IEnumerable<NavigationPropertyBindingConfiguration> Bindings => _navigationPropertyBindings.Values.SelectMany((Dictionary<string, NavigationPropertyBindingConfiguration> e) => e.Values);

	public virtual EntityTypeConfiguration EntityType { get; private set; }

	public Type ClrType { get; private set; }

	public string Name { get; private set; }

	protected NavigationSourceConfiguration()
	{
	}

	protected NavigationSourceConfiguration(ODataModelBuilder modelBuilder, Type entityClrType, string name)
		: this(modelBuilder, new EntityTypeConfiguration(modelBuilder, entityClrType), name)
	{
	}

	protected NavigationSourceConfiguration(ODataModelBuilder modelBuilder, EntityTypeConfiguration entityType, string name)
	{
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (entityType == null)
		{
			throw Error.ArgumentNull("entityType");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw Error.ArgumentNullOrEmpty("name");
		}
		_modelBuilder = modelBuilder;
		Name = name;
		EntityType = entityType;
		ClrType = entityType.ClrType;
		_url = Name;
		_editLinkBuilder = null;
		_readLinkBuilder = null;
		_navigationPropertyLinkBuilders = new Dictionary<NavigationPropertyConfiguration, NavigationLinkBuilder>();
	}

	public virtual NavigationSourceConfiguration HasUrl(string url)
	{
		_url = url;
		return this;
	}

	public virtual NavigationSourceConfiguration HasEditLink(SelfLinkBuilder<Uri> editLinkBuilder)
	{
		if (editLinkBuilder == null)
		{
			throw Error.ArgumentNull("editLinkBuilder");
		}
		_editLinkBuilder = editLinkBuilder;
		return this;
	}

	public virtual NavigationSourceConfiguration HasReadLink(SelfLinkBuilder<Uri> readLinkBuilder)
	{
		if (readLinkBuilder == null)
		{
			throw Error.ArgumentNull("readLinkBuilder");
		}
		_readLinkBuilder = readLinkBuilder;
		return this;
	}

	public virtual NavigationSourceConfiguration HasIdLink(SelfLinkBuilder<Uri> idLinkBuilder)
	{
		if (idLinkBuilder == null)
		{
			throw Error.ArgumentNull("idLinkBuilder");
		}
		_idLinkBuilder = idLinkBuilder;
		return this;
	}

	public virtual NavigationSourceConfiguration HasNavigationPropertyLink(NavigationPropertyConfiguration navigationProperty, NavigationLinkBuilder navigationLinkBuilder)
	{
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		if (navigationLinkBuilder == null)
		{
			throw Error.ArgumentNull("navigationLinkBuilder");
		}
		StructuralTypeConfiguration declaringType = navigationProperty.DeclaringType;
		if (!declaringType.IsAssignableFrom(EntityType) && !EntityType.IsAssignableFrom(declaringType))
		{
			throw Error.Argument("navigationProperty", SRResources.NavigationPropertyNotInHierarchy, declaringType.FullName, EntityType.FullName, Name);
		}
		_navigationPropertyLinkBuilders[navigationProperty] = navigationLinkBuilder;
		return this;
	}

	public virtual NavigationSourceConfiguration HasNavigationPropertiesLink(IEnumerable<NavigationPropertyConfiguration> navigationProperties, NavigationLinkBuilder navigationLinkBuilder)
	{
		if (navigationProperties == null)
		{
			throw Error.ArgumentNull("navigationProperties");
		}
		if (navigationLinkBuilder == null)
		{
			throw Error.ArgumentNull("navigationLinkBuilder");
		}
		foreach (NavigationPropertyConfiguration navigationProperty in navigationProperties)
		{
			HasNavigationPropertyLink(navigationProperty, navigationLinkBuilder);
		}
		return this;
	}

	public virtual NavigationPropertyBindingConfiguration AddBinding(NavigationPropertyConfiguration navigationConfiguration, NavigationSourceConfiguration targetNavigationSource)
	{
		if (navigationConfiguration == null)
		{
			throw Error.ArgumentNull("navigationConfiguration");
		}
		if (targetNavigationSource == null)
		{
			throw Error.ArgumentNull("targetNavigationSource");
		}
		List<MemberInfo> list = new List<MemberInfo>();
		list.Add(navigationConfiguration.PropertyInfo);
		IList<MemberInfo> list2 = list;
		if (navigationConfiguration.DeclaringType != EntityType)
		{
			list2.Insert(0, navigationConfiguration.DeclaringType.ClrType);
		}
		return AddBinding(navigationConfiguration, targetNavigationSource, list2);
	}

	public virtual NavigationPropertyBindingConfiguration AddBinding(NavigationPropertyConfiguration navigationConfiguration, NavigationSourceConfiguration targetNavigationSource, IList<MemberInfo> bindingPath)
	{
		if (navigationConfiguration == null)
		{
			throw Error.ArgumentNull("navigationConfiguration");
		}
		if (targetNavigationSource == null)
		{
			throw Error.ArgumentNull("targetNavigationSource");
		}
		if (bindingPath == null || !bindingPath.Any())
		{
			throw Error.ArgumentNull("bindingPath");
		}
		VerifyBindingPath(navigationConfiguration, bindingPath);
		string key = bindingPath.ConvertBindingPath();
		NavigationPropertyBindingConfiguration value2;
		if (_navigationPropertyBindings.TryGetValue(navigationConfiguration, out var value))
		{
			if (value.TryGetValue(key, out value2))
			{
				if (value2.TargetNavigationSource != targetNavigationSource)
				{
					throw Error.NotSupported(SRResources.RebindingNotSupported);
				}
			}
			else
			{
				value2 = new NavigationPropertyBindingConfiguration(navigationConfiguration, targetNavigationSource, bindingPath);
				_navigationPropertyBindings[navigationConfiguration][key] = value2;
			}
		}
		else
		{
			_navigationPropertyBindings[navigationConfiguration] = new Dictionary<string, NavigationPropertyBindingConfiguration>();
			value2 = new NavigationPropertyBindingConfiguration(navigationConfiguration, targetNavigationSource, bindingPath);
			_navigationPropertyBindings[navigationConfiguration][key] = value2;
		}
		return value2;
	}

	public virtual void RemoveBinding(NavigationPropertyConfiguration navigationConfiguration)
	{
		if (navigationConfiguration == null)
		{
			throw Error.ArgumentNull("navigationConfiguration");
		}
		_navigationPropertyBindings.Remove(navigationConfiguration);
	}

	public virtual void RemoveBinding(NavigationPropertyConfiguration navigationConfiguration, string bindingPath)
	{
		if (navigationConfiguration == null)
		{
			throw Error.ArgumentNull("navigationConfiguration");
		}
		if (_navigationPropertyBindings.TryGetValue(navigationConfiguration, out var value))
		{
			value.Remove(bindingPath);
			if (!value.Any())
			{
				_navigationPropertyBindings.Remove(navigationConfiguration);
			}
		}
	}

	public virtual IEnumerable<NavigationPropertyBindingConfiguration> FindBinding(NavigationPropertyConfiguration navigationConfiguration)
	{
		if (navigationConfiguration == null)
		{
			throw Error.ArgumentNull("navigationConfiguration");
		}
		if (_navigationPropertyBindings.TryGetValue(navigationConfiguration, out var value))
		{
			return value.Values;
		}
		return null;
	}

	public virtual NavigationPropertyBindingConfiguration FindBinding(NavigationPropertyConfiguration navigationConfiguration, IList<MemberInfo> bindingPath)
	{
		if (navigationConfiguration == null)
		{
			throw Error.ArgumentNull("navigationConfiguration");
		}
		if (bindingPath == null)
		{
			throw Error.ArgumentNullOrEmpty("bindingPath");
		}
		string text = bindingPath.ConvertBindingPath();
		if (_navigationPropertyBindings.TryGetValue(navigationConfiguration, out var value) && value.TryGetValue(text, out var value2))
		{
			return value2;
		}
		if (_modelBuilder.BindingOptions == NavigationPropertyBindingOption.None)
		{
			return null;
		}
		bool flag = navigationConfiguration.PropertyInfo.GetCustomAttributes<SingletonAttribute>().Any();
		Type entityType = navigationConfiguration.RelatedClrType;
		NavigationSourceConfiguration[] array = ((!flag) ? ((NavigationSourceConfiguration[])_modelBuilder.EntitySets.Where((EntitySetConfiguration es) => es.EntityType.ClrType == entityType).ToArray()) : ((NavigationSourceConfiguration[])_modelBuilder.Singletons.Where((SingletonConfiguration es) => es.EntityType.ClrType == entityType).ToArray()));
		if (array.Length >= 1)
		{
			if (array.Length == 1 || _modelBuilder.BindingOptions == NavigationPropertyBindingOption.Auto)
			{
				return AddBinding(navigationConfiguration, array[0], bindingPath);
			}
			throw Error.NotSupported(SRResources.CannotAutoCreateMultipleCandidates, text, navigationConfiguration.DeclaringType.FullName, Name, string.Join(", ", array.Select((NavigationSourceConfiguration s) => s.Name)));
		}
		return null;
	}

	public virtual IEnumerable<NavigationPropertyBindingConfiguration> FindBindings(string propertyName)
	{
		foreach (KeyValuePair<NavigationPropertyConfiguration, Dictionary<string, NavigationPropertyBindingConfiguration>> navigationPropertyBinding in _navigationPropertyBindings)
		{
			if (navigationPropertyBinding.Key.Name == propertyName)
			{
				return navigationPropertyBinding.Value.Values;
			}
		}
		return Enumerable.Empty<NavigationPropertyBindingConfiguration>();
	}

	public virtual string GetUrl()
	{
		return _url;
	}

	public virtual SelfLinkBuilder<Uri> GetEditLink()
	{
		return _editLinkBuilder;
	}

	public virtual SelfLinkBuilder<Uri> GetReadLink()
	{
		return _readLinkBuilder;
	}

	public virtual SelfLinkBuilder<Uri> GetIdLink()
	{
		return _idLinkBuilder;
	}

	public virtual NavigationLinkBuilder GetNavigationPropertyLink(NavigationPropertyConfiguration navigationProperty)
	{
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		_navigationPropertyLinkBuilders.TryGetValue(navigationProperty, out var value);
		return value;
	}

	private void VerifyBindingPath(NavigationPropertyConfiguration navigationConfiguration, IList<MemberInfo> bindingPath)
	{
		PropertyInfo propertyInfo = bindingPath.Last() as PropertyInfo;
		if (propertyInfo == null || propertyInfo != navigationConfiguration.PropertyInfo)
		{
			throw Error.Argument("navigationConfiguration", SRResources.NavigationPropertyBindingPathIsNotValid, bindingPath.ConvertBindingPath(), navigationConfiguration.Name);
		}
		bindingPath.Aggregate(EntityType.ClrType, VerifyBindingSegment);
	}

	private static Type VerifyBindingSegment(Type current, MemberInfo info)
	{
		Type type = info as Type;
		if (type != null)
		{
			if (!type.IsAssignableFrom(current) && !current.IsAssignableFrom(type))
			{
				throw Error.InvalidOperation(SRResources.NavigationPropertyBindingPathNotInHierarchy, type.FullName, info.Name, current.FullName);
			}
			return type;
		}
		PropertyInfo propertyInfo = info as PropertyInfo;
		if (propertyInfo == null)
		{
			throw Error.NotSupported(SRResources.NavigationPropertyBindingPathNotSupported, info.Name, info.MemberType);
		}
		Type declaringType = propertyInfo.DeclaringType;
		if (declaringType == null || (!declaringType.IsAssignableFrom(current) && !current.IsAssignableFrom(declaringType)))
		{
			throw Error.InvalidOperation(SRResources.NavigationPropertyBindingPathNotInHierarchy, (declaringType == null) ? "Unknown Type" : declaringType.FullName, info.Name, current.FullName);
		}
		if (propertyInfo.PropertyType.IsCollection(out var elementType))
		{
			return elementType;
		}
		return propertyInfo.PropertyType;
	}
}
