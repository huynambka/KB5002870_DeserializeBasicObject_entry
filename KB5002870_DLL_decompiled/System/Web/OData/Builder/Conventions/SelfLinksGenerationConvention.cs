using System.Linq;
using System.Web.Http;
using System.Web.OData.Extensions;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Builder.Conventions;

internal class SelfLinksGenerationConvention : INavigationSourceConvention, IConvention
{
	public void Apply(NavigationSourceConfiguration configuration, ODataModelBuilder model)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (configuration is EntitySetConfiguration entitySetConfiguration && entitySetConfiguration.GetFeedSelfLink() == null)
		{
			entitySetConfiguration.HasFeedSelfLink(delegate(ResourceSetContext feedContext)
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Expected O, but got Unknown
				string text = feedContext.Url.CreateODataLink((ODataPathSegment)new EntitySetSegment((IEdmEntitySet)/*isinst with value type is only supported in some contexts*/));
				return (text == null) ? null : new Uri(text);
			});
		}
		if (configuration.GetIdLink() == null)
		{
			configuration.HasIdLink(new SelfLinkBuilder<Uri>((ResourceContext entityContext) => entityContext.GenerateSelfLink(includeCast: false), followsConventions: true));
		}
		if (configuration.GetEditLink() != null)
		{
			return;
		}
		if (model.DerivedTypes(configuration.EntityType).OfType<EntityTypeConfiguration>().Any((EntityTypeConfiguration e) => e.NavigationProperties.Any()))
		{
			configuration.HasEditLink(new SelfLinkBuilder<Uri>((ResourceContext entityContext) => entityContext.GenerateSelfLink(includeCast: true), followsConventions: true));
		}
		else
		{
			configuration.HasEditLink(new SelfLinkBuilder<Uri>((ResourceContext entityContext) => entityContext.GenerateSelfLink(includeCast: false), followsConventions: true));
		}
	}
}
