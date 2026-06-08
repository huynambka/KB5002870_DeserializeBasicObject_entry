using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder.Conventions;

internal class AssociationSetDiscoveryConvention : INavigationSourceConvention, IConvention
{
	public void Apply(NavigationSourceConfiguration configuration, ODataModelBuilder model)
	{
		IList<Tuple<StructuralTypeConfiguration, IList<MemberInfo>, NavigationPropertyConfiguration>> list = new List<Tuple<StructuralTypeConfiguration, IList<MemberInfo>, NavigationPropertyConfiguration>>();
		Stack<MemberInfo> path = new Stack<MemberInfo>();
		model.FindAllNavigationProperties(configuration.EntityType, list, path);
		foreach (Tuple<StructuralTypeConfiguration, IList<MemberInfo>, NavigationPropertyConfiguration> item in list)
		{
			NavigationSourceConfiguration targetNavigationSource = GetTargetNavigationSource(item.Item3, model);
			if (targetNavigationSource != null)
			{
				configuration.AddBinding(item.Item3, targetNavigationSource, item.Item2);
			}
		}
	}

	internal static NavigationSourceConfiguration GetTargetNavigationSource(NavigationPropertyConfiguration navigationProperty, ODataModelBuilder model)
	{
		EntityTypeConfiguration entityTypeConfiguration = model.StructuralTypes.OfType<EntityTypeConfiguration>().SingleOrDefault((EntityTypeConfiguration e) => e.ClrType == navigationProperty.RelatedClrType);
		if (entityTypeConfiguration == null)
		{
			throw Error.InvalidOperation(SRResources.TargetEntityTypeMissing, navigationProperty.Name, navigationProperty.PropertyInfo.ReflectedType.FullName);
		}
		bool isSingleton = navigationProperty.PropertyInfo.GetCustomAttributes<SingletonAttribute>().Any();
		return GetDefaultNavigationSource(entityTypeConfiguration, model, isSingleton);
	}

	private static NavigationSourceConfiguration GetDefaultNavigationSource(EntityTypeConfiguration targetEntityType, ODataModelBuilder model, bool isSingleton)
	{
		if (targetEntityType == null)
		{
			return null;
		}
		NavigationSourceConfiguration[] array = null;
		array = ((!isSingleton) ? ((NavigationSourceConfiguration[])model.EntitySets.Where((EntitySetConfiguration e) => e.EntityType == targetEntityType).ToArray()) : ((NavigationSourceConfiguration[])model.Singletons.Where((SingletonConfiguration e) => e.EntityType == targetEntityType).ToArray()));
		if (array.Length > 1)
		{
			if (model.BindingOptions == NavigationPropertyBindingOption.Auto)
			{
				return array[0];
			}
			return null;
		}
		if (array.Length == 1)
		{
			return array[0];
		}
		return GetDefaultNavigationSource(targetEntityType.BaseType, model, isSingleton);
	}
}
