using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Web.Http;

namespace System.Web.OData.Builder;

public class BindingPathConfiguration<TStructuralType> where TStructuralType : class
{
	private readonly NavigationSourceConfiguration _navigationSource;

	private readonly StructuralTypeConfiguration<TStructuralType> _structuralType;

	private readonly ODataModelBuilder _modelBuilder;

	private readonly IList<MemberInfo> _bindingPath;

	public IList<MemberInfo> Path => _bindingPath;

	public string BindingPath => _bindingPath.ConvertBindingPath();

	public BindingPathConfiguration(ODataModelBuilder modelBuilder, StructuralTypeConfiguration<TStructuralType> structuralType, NavigationSourceConfiguration navigationSource)
		: this(modelBuilder, structuralType, navigationSource, (IList<MemberInfo>)new List<MemberInfo>())
	{
	}

	public BindingPathConfiguration(ODataModelBuilder modelBuilder, StructuralTypeConfiguration<TStructuralType> structuralType, NavigationSourceConfiguration navigationSource, IList<MemberInfo> bindingPath)
	{
		if (modelBuilder == null)
		{
			throw Error.ArgumentNull("modelBuilder");
		}
		if (structuralType == null)
		{
			throw Error.ArgumentNull("structuralType");
		}
		if (navigationSource == null)
		{
			throw Error.ArgumentNull("navigationSource");
		}
		if (bindingPath == null)
		{
			throw Error.ArgumentNull("bindingPath");
		}
		_modelBuilder = modelBuilder;
		_navigationSource = navigationSource;
		_structuralType = structuralType;
		_bindingPath = bindingPath;
	}

	public BindingPathConfiguration<TTargetType> HasManyPath<TTargetType>(Expression<Func<TStructuralType, IEnumerable<TTargetType>>> pathExpression) where TTargetType : class
	{
		return this.HasManyPath<TTargetType>(pathExpression, contained: false);
	}

	public BindingPathConfiguration<TTargetType> HasManyPath<TTargetType>(Expression<Func<TStructuralType, IEnumerable<TTargetType>>> pathExpression, bool contained) where TTargetType : class
	{
		if (pathExpression == null)
		{
			throw Error.ArgumentNull("pathExpression");
		}
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(pathExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(selectedProperty);
		StructuralTypeConfiguration<TTargetType> structuralType;
		if (contained)
		{
			structuralType = _modelBuilder.EntityType<TTargetType>();
			_structuralType.ContainsMany(pathExpression);
		}
		else
		{
			structuralType = _modelBuilder.ComplexType<TTargetType>();
			_structuralType.CollectionProperty(pathExpression);
		}
		return new BindingPathConfiguration<TTargetType>(_modelBuilder, structuralType, _navigationSource, list);
	}

	public BindingPathConfiguration<TTargetType> HasManyPath<TTargetType, TDerivedType>(Expression<Func<TDerivedType, IEnumerable<TTargetType>>> pathExpression) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		return HasManyPath(pathExpression, contained: false);
	}

	public BindingPathConfiguration<TTargetType> HasManyPath<TTargetType, TDerivedType>(Expression<Func<TDerivedType, IEnumerable<TTargetType>>> pathExpression, bool contained) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (pathExpression == null)
		{
			throw Error.ArgumentNull("pathExpression");
		}
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(pathExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(typeof(TDerivedType));
		list.Add(selectedProperty);
		StructuralTypeConfiguration<TDerivedType> structuralTypeConfiguration = (((int)_structuralType.Configuration.Kind != 2) ? ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.ComplexType<TDerivedType>().DerivesFrom<TStructuralType>()) : ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.EntityType<TDerivedType>().DerivesFrom<TStructuralType>()));
		StructuralTypeConfiguration<TTargetType> structuralType;
		if (contained)
		{
			structuralType = _modelBuilder.EntityType<TTargetType>();
			structuralTypeConfiguration.ContainsMany(pathExpression);
		}
		else
		{
			structuralType = _modelBuilder.ComplexType<TTargetType>();
			structuralTypeConfiguration.CollectionProperty(pathExpression);
		}
		return new BindingPathConfiguration<TTargetType>(_modelBuilder, structuralType, _navigationSource, list);
	}

	public BindingPathConfiguration<TTargetType> HasSinglePath<TTargetType>(Expression<Func<TStructuralType, TTargetType>> pathExpression) where TTargetType : class
	{
		return this.HasSinglePath<TTargetType>(pathExpression, required: false, contained: false);
	}

	public BindingPathConfiguration<TTargetType> HasSinglePath<TTargetType>(Expression<Func<TStructuralType, TTargetType>> pathExpression, bool required, bool contained) where TTargetType : class
	{
		if (pathExpression == null)
		{
			throw Error.ArgumentNull("pathExpression");
		}
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(pathExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(selectedProperty);
		StructuralTypeConfiguration<TTargetType> structuralType;
		if (contained)
		{
			structuralType = _modelBuilder.EntityType<TTargetType>();
			if (required)
			{
				_structuralType.ContainsRequired(pathExpression);
			}
			else
			{
				_structuralType.ContainsOptional(pathExpression);
			}
		}
		else
		{
			structuralType = _modelBuilder.ComplexType<TTargetType>();
			_structuralType.ComplexProperty(pathExpression).OptionalProperty = !required;
		}
		return new BindingPathConfiguration<TTargetType>(_modelBuilder, structuralType, _navigationSource, list);
	}

	public BindingPathConfiguration<TTargetType> HasSinglePath<TTargetType, TDerivedType>(Expression<Func<TDerivedType, TTargetType>> pathExpression) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		return HasSinglePath(pathExpression, required: false, contained: false);
	}

	public BindingPathConfiguration<TTargetType> HasSinglePath<TTargetType, TDerivedType>(Expression<Func<TDerivedType, TTargetType>> pathExpression, bool required, bool contained) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (pathExpression == null)
		{
			throw Error.ArgumentNull("pathExpression");
		}
		PropertyInfo selectedProperty = PropertySelectorVisitor.GetSelectedProperty(pathExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(typeof(TDerivedType));
		list.Add(selectedProperty);
		StructuralTypeConfiguration<TDerivedType> structuralTypeConfiguration = (((int)_structuralType.Configuration.Kind != 2) ? ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.ComplexType<TDerivedType>().DerivesFrom<TStructuralType>()) : ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.EntityType<TDerivedType>().DerivesFrom<TStructuralType>()));
		StructuralTypeConfiguration<TTargetType> structuralType;
		if (contained)
		{
			structuralType = _modelBuilder.EntityType<TTargetType>();
			if (required)
			{
				structuralTypeConfiguration.ContainsRequired(pathExpression);
			}
			else
			{
				structuralTypeConfiguration.ContainsOptional(pathExpression);
			}
		}
		else
		{
			structuralType = _modelBuilder.ComplexType<TTargetType>();
			structuralTypeConfiguration.ComplexProperty(pathExpression).OptionalProperty = !required;
		}
		return new BindingPathConfiguration<TTargetType>(_modelBuilder, structuralType, _navigationSource, list);
	}

	public NavigationPropertyBindingConfiguration HasManyBinding<TTargetType>(Expression<Func<TStructuralType, IEnumerable<TTargetType>>> navigationExpression, string targetEntitySet) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(targetEntitySet))
		{
			throw Error.ArgumentNullOrEmpty("targetEntitySet");
		}
		NavigationPropertyConfiguration navigationPropertyConfiguration = _structuralType.HasMany(navigationExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		NavigationSourceConfiguration configuration = _modelBuilder.EntitySet<TTargetType>(targetEntitySet).Configuration;
		return _navigationSource.AddBinding(navigationPropertyConfiguration, configuration, list);
	}

	public NavigationPropertyBindingConfiguration HasManyBinding<TTargetType, TDerivedType>(Expression<Func<TDerivedType, IEnumerable<TTargetType>>> navigationExpression, string targetEntitySet) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(targetEntitySet))
		{
			throw Error.ArgumentNullOrEmpty("targetEntitySet");
		}
		StructuralTypeConfiguration<TDerivedType> structuralTypeConfiguration = (((int)_structuralType.Configuration.Kind != 2) ? ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.ComplexType<TDerivedType>().DerivesFrom<TStructuralType>()) : ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.EntityType<TDerivedType>().DerivesFrom<TStructuralType>()));
		NavigationPropertyConfiguration navigationPropertyConfiguration = structuralTypeConfiguration.HasMany(navigationExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(typeof(TDerivedType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		NavigationSourceConfiguration configuration = _modelBuilder.EntitySet<TTargetType>(targetEntitySet).Configuration;
		return _navigationSource.AddBinding(navigationPropertyConfiguration, configuration, list);
	}

	public NavigationPropertyBindingConfiguration HasRequiredBinding<TTargetType>(Expression<Func<TStructuralType, TTargetType>> navigationExpression, string targetEntitySet) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(targetEntitySet))
		{
			throw Error.ArgumentNullOrEmpty("targetEntitySet");
		}
		NavigationPropertyConfiguration navigationPropertyConfiguration = _structuralType.HasRequired(navigationExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		NavigationSourceConfiguration configuration = _modelBuilder.EntitySet<TTargetType>(targetEntitySet).Configuration;
		return _navigationSource.AddBinding(navigationPropertyConfiguration, configuration, list);
	}

	public NavigationPropertyBindingConfiguration HasRequiredBinding<TTargetType, TDerivedType>(Expression<Func<TDerivedType, TTargetType>> navigationExpression, string targetEntitySet) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(targetEntitySet))
		{
			throw Error.ArgumentNullOrEmpty("targetEntitySet");
		}
		StructuralTypeConfiguration<TDerivedType> structuralTypeConfiguration = (((int)_structuralType.Configuration.Kind != 2) ? ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.ComplexType<TDerivedType>().DerivesFrom<TStructuralType>()) : ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.EntityType<TDerivedType>().DerivesFrom<TStructuralType>()));
		NavigationPropertyConfiguration navigationPropertyConfiguration = structuralTypeConfiguration.HasRequired(navigationExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(typeof(TDerivedType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		NavigationSourceConfiguration configuration = _modelBuilder.EntitySet<TTargetType>(targetEntitySet).Configuration;
		return _navigationSource.AddBinding(navigationPropertyConfiguration, configuration, list);
	}

	public NavigationPropertyBindingConfiguration HasOptionalBinding<TTargetType>(Expression<Func<TStructuralType, TTargetType>> navigationExpression, string targetEntitySet) where TTargetType : class
	{
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(targetEntitySet))
		{
			throw Error.ArgumentNullOrEmpty("targetEntitySet");
		}
		NavigationPropertyConfiguration navigationPropertyConfiguration = _structuralType.HasOptional(navigationExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		NavigationSourceConfiguration configuration = _modelBuilder.EntitySet<TTargetType>(targetEntitySet).Configuration;
		return _navigationSource.AddBinding(navigationPropertyConfiguration, configuration, list);
	}

	public NavigationPropertyBindingConfiguration HasOptionalBinding<TTargetType, TDerivedType>(Expression<Func<TDerivedType, TTargetType>> navigationExpression, string targetEntitySet) where TTargetType : class where TDerivedType : class, TStructuralType
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if (navigationExpression == null)
		{
			throw Error.ArgumentNull("navigationExpression");
		}
		if (string.IsNullOrEmpty(targetEntitySet))
		{
			throw Error.ArgumentNullOrEmpty("targetEntitySet");
		}
		StructuralTypeConfiguration<TDerivedType> structuralTypeConfiguration = (((int)_structuralType.Configuration.Kind != 2) ? ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.ComplexType<TDerivedType>().DerivesFrom<TStructuralType>()) : ((StructuralTypeConfiguration<TDerivedType>)_modelBuilder.EntityType<TDerivedType>().DerivesFrom<TStructuralType>()));
		NavigationPropertyConfiguration navigationPropertyConfiguration = structuralTypeConfiguration.HasOptional(navigationExpression);
		IList<MemberInfo> list = new List<MemberInfo>(_bindingPath);
		list.Add(typeof(TDerivedType));
		list.Add(navigationPropertyConfiguration.PropertyInfo);
		NavigationSourceConfiguration configuration = _modelBuilder.EntitySet<TTargetType>(targetEntitySet).Configuration;
		return _navigationSource.AddBinding(navigationPropertyConfiguration, configuration, list);
	}
}
