using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder.Conventions;

internal class NavigationLinksGenerationConvention : INavigationSourceConvention, IConvention
{
	public void Apply(NavigationSourceConfiguration configuration, ODataModelBuilder model)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		foreach (EntityTypeConfiguration item in configuration.EntityType.ThisAndBaseTypes())
		{
			foreach (NavigationPropertyConfiguration navigationProperty in item.NavigationProperties)
			{
				if (configuration.GetNavigationPropertyLink(navigationProperty) == null)
				{
					configuration.HasNavigationPropertyLink(navigationProperty, new NavigationLinkBuilder((ResourceContext entityContext, IEdmNavigationProperty navigationProperty) => entityContext.GenerateNavigationPropertyLink(navigationProperty, includeCast: false), followsConventions: true));
				}
			}
		}
		foreach (EntityTypeConfiguration item2 in model.DerivedTypes(configuration.EntityType))
		{
			foreach (NavigationPropertyConfiguration navigationProperty2 in item2.NavigationProperties)
			{
				if (configuration.GetNavigationPropertyLink(navigationProperty2) == null)
				{
					configuration.HasNavigationPropertyLink(navigationProperty2, new NavigationLinkBuilder((ResourceContext entityContext, IEdmNavigationProperty navigationProperty) => entityContext.GenerateNavigationPropertyLink(navigationProperty, includeCast: true), followsConventions: true));
				}
			}
		}
	}
}
