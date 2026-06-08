using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http;

namespace System.Web.OData.Builder;

internal static class NavigationPropertyExtensions
{
	public static void FindAllNavigationProperties(this ODataModelBuilder builder, StructuralTypeConfiguration configuration, IList<Tuple<StructuralTypeConfiguration, IList<MemberInfo>, NavigationPropertyConfiguration>> navigations, Stack<MemberInfo> path)
	{
		if (builder == null)
		{
			throw Error.ArgumentNull("builder");
		}
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (navigations == null)
		{
			throw Error.ArgumentNull("navigations");
		}
		if (path == null)
		{
			throw Error.ArgumentNull("path");
		}
		IEnumerable<StructuralTypeConfiguration> enumerable = configuration.ThisAndBaseTypes();
		foreach (StructuralTypeConfiguration item in enumerable)
		{
			builder.FindNavigationProperties(item, navigations, path);
		}
		IEnumerable<StructuralTypeConfiguration> enumerable2 = builder.DerivedTypes(configuration);
		foreach (StructuralTypeConfiguration item2 in enumerable2)
		{
			path.Push(item2.ClrType);
			builder.FindNavigationProperties(item2, navigations, path);
			path.Pop();
		}
	}

	private static void FindNavigationProperties(this ODataModelBuilder builder, StructuralTypeConfiguration configuration, IList<Tuple<StructuralTypeConfiguration, IList<MemberInfo>, NavigationPropertyConfiguration>> navs, Stack<MemberInfo> path)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		foreach (PropertyConfiguration property in configuration.Properties)
		{
			path.Push(property.PropertyInfo);
			NavigationPropertyConfiguration navigationPropertyConfiguration = property as NavigationPropertyConfiguration;
			ComplexPropertyConfiguration complexPropertyConfiguration = property as ComplexPropertyConfiguration;
			CollectionPropertyConfiguration collectionPropertyConfiguration = property as CollectionPropertyConfiguration;
			if (navigationPropertyConfiguration != null)
			{
				IList<MemberInfo> item = path.Reverse().ToList();
				navs.Add(new Tuple<StructuralTypeConfiguration, IList<MemberInfo>, NavigationPropertyConfiguration>(configuration, item, navigationPropertyConfiguration));
			}
			else if (complexPropertyConfiguration != null)
			{
				StructuralTypeConfiguration configuration2 = builder.GetTypeConfigurationOrNull(complexPropertyConfiguration.RelatedClrType) as StructuralTypeConfiguration;
				builder.FindAllNavigationProperties(configuration2, navs, path);
			}
			else if (collectionPropertyConfiguration != null)
			{
				IEdmTypeConfiguration typeConfigurationOrNull = builder.GetTypeConfigurationOrNull(collectionPropertyConfiguration.ElementType);
				if (typeConfigurationOrNull != null && (int)typeConfigurationOrNull.Kind == 3)
				{
					StructuralTypeConfiguration configuration3 = (StructuralTypeConfiguration)typeConfigurationOrNull;
					builder.FindAllNavigationProperties(configuration3, navs, path);
				}
			}
			path.Pop();
		}
	}
}
