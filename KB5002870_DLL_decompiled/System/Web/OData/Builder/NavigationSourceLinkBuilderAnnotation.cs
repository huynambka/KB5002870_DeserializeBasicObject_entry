using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Serialization;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class NavigationSourceLinkBuilderAnnotation
{
	private readonly SelfLinkBuilder<Uri> _idLinkBuilder;

	private readonly SelfLinkBuilder<Uri> _editLinkBuilder;

	private readonly SelfLinkBuilder<Uri> _readLinkBuilder;

	private readonly Dictionary<IEdmNavigationProperty, NavigationLinkBuilder> _navigationPropertyLinkBuilderLookup = new Dictionary<IEdmNavigationProperty, NavigationLinkBuilder>();

	public NavigationSourceLinkBuilderAnnotation()
	{
	}

	public NavigationSourceLinkBuilderAnnotation(IEdmNavigationSource navigationSource, IEdmModel model)
	{
		if (navigationSource == null)
		{
			throw Error.ArgumentNull("navigationSource");
		}
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		IEdmEntityType val = ExtensionMethods.EntityType(navigationSource);
		IEnumerable<IEdmEntityType> enumerable = ExtensionMethods.FindAllDerivedTypes(model, (IEdmStructuredType)(object)val).Cast<IEdmEntityType>();
		foreach (IEdmNavigationProperty item in ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)val))
		{
			Func<ResourceContext, IEdmNavigationProperty, Uri> navigationLinkFactory = (ResourceContext resourceContext, IEdmNavigationProperty navProperty) => resourceContext.GenerateNavigationPropertyLink(navProperty, includeCast: false);
			AddNavigationPropertyLinkBuilder(item, new NavigationLinkBuilder(navigationLinkFactory, followsConventions: true));
		}
		bool derivedTypesDefineNavigationProperty = false;
		foreach (IEdmEntityType item2 in enumerable)
		{
			foreach (IEdmNavigationProperty item3 in ExtensionMethods.DeclaredNavigationProperties((IEdmStructuredType)(object)item2))
			{
				derivedTypesDefineNavigationProperty = true;
				Func<ResourceContext, IEdmNavigationProperty, Uri> navigationLinkFactory2 = (ResourceContext resourceContext, IEdmNavigationProperty navProperty) => resourceContext.GenerateNavigationPropertyLink(navProperty, includeCast: true);
				AddNavigationPropertyLinkBuilder(item3, new NavigationLinkBuilder(navigationLinkFactory2, followsConventions: true));
			}
		}
		Func<ResourceContext, Uri> linkFactory = (ResourceContext resourceContext) => resourceContext.GenerateSelfLink(derivedTypesDefineNavigationProperty);
		_idLinkBuilder = new SelfLinkBuilder<Uri>(linkFactory, followsConventions: true);
	}

	public NavigationSourceLinkBuilderAnnotation(IEdmNavigationSource navigationSource, SelfLinkBuilder<Uri> idLinkBuilder, SelfLinkBuilder<Uri> editLinkBuilder, SelfLinkBuilder<Uri> readLinkBuilder)
	{
		if (navigationSource == null)
		{
			throw Error.ArgumentNull("navigationSource");
		}
		_idLinkBuilder = idLinkBuilder;
		_editLinkBuilder = editLinkBuilder;
		_readLinkBuilder = readLinkBuilder;
	}

	public NavigationSourceLinkBuilderAnnotation(NavigationSourceConfiguration navigationSource)
	{
		if (navigationSource == null)
		{
			throw Error.ArgumentNull("navigationSource");
		}
		_idLinkBuilder = navigationSource.GetIdLink();
		_editLinkBuilder = navigationSource.GetEditLink();
		_readLinkBuilder = navigationSource.GetReadLink();
	}

	public void AddNavigationPropertyLinkBuilder(IEdmNavigationProperty navigationProperty, NavigationLinkBuilder linkBuilder)
	{
		_navigationPropertyLinkBuilderLookup[navigationProperty] = linkBuilder;
	}

	public virtual EntitySelfLinks BuildEntitySelfLinks(ResourceContext instanceContext, ODataMetadataLevel metadataLevel)
	{
		EntitySelfLinks entitySelfLinks = new EntitySelfLinks();
		entitySelfLinks.IdLink = BuildIdLink(instanceContext, metadataLevel);
		entitySelfLinks.EditLink = BuildEditLink(instanceContext, metadataLevel, entitySelfLinks.IdLink);
		entitySelfLinks.ReadLink = BuildReadLink(instanceContext, metadataLevel, entitySelfLinks.EditLink);
		return entitySelfLinks;
	}

	public virtual Uri BuildIdLink(ResourceContext instanceContext, ODataMetadataLevel metadataLevel)
	{
		if (instanceContext == null)
		{
			throw Error.ArgumentNull("instanceContext");
		}
		if (_idLinkBuilder != null && (metadataLevel == ODataMetadataLevel.FullMetadata || (metadataLevel == ODataMetadataLevel.MinimalMetadata && !_idLinkBuilder.FollowsConventions)))
		{
			return _idLinkBuilder.Factory(instanceContext);
		}
		return null;
	}

	internal Uri BuildIdLink(ResourceContext instanceContext)
	{
		return BuildIdLink(instanceContext, ODataMetadataLevel.FullMetadata);
	}

	public virtual Uri BuildEditLink(ResourceContext instanceContext, ODataMetadataLevel metadataLevel, Uri idLink)
	{
		if (instanceContext == null)
		{
			throw Error.ArgumentNull("instanceContext");
		}
		if (_editLinkBuilder != null && (metadataLevel == ODataMetadataLevel.FullMetadata || (metadataLevel == ODataMetadataLevel.MinimalMetadata && !_editLinkBuilder.FollowsConventions)))
		{
			return _editLinkBuilder.Factory(instanceContext);
		}
		return null;
	}

	internal Uri BuildEditLink(ResourceContext instanceContext)
	{
		return BuildEditLink(instanceContext, ODataMetadataLevel.FullMetadata, null);
	}

	public virtual Uri BuildReadLink(ResourceContext instanceContext, ODataMetadataLevel metadataLevel, Uri editLink)
	{
		if (instanceContext == null)
		{
			throw Error.ArgumentNull("instanceContext");
		}
		if (_readLinkBuilder != null && (metadataLevel == ODataMetadataLevel.FullMetadata || (metadataLevel == ODataMetadataLevel.MinimalMetadata && !_readLinkBuilder.FollowsConventions)))
		{
			return _readLinkBuilder.Factory(instanceContext);
		}
		return null;
	}

	internal Uri BuildReadLink(ResourceContext instanceContext)
	{
		return BuildReadLink(instanceContext, ODataMetadataLevel.FullMetadata, null);
	}

	public virtual Uri BuildNavigationLink(ResourceContext instanceContext, IEdmNavigationProperty navigationProperty, ODataMetadataLevel metadataLevel)
	{
		if (instanceContext == null)
		{
			throw Error.ArgumentNull("instanceContext");
		}
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		if (_navigationPropertyLinkBuilderLookup.TryGetValue(navigationProperty, out var value) && !value.FollowsConventions && (metadataLevel == ODataMetadataLevel.MinimalMetadata || metadataLevel == ODataMetadataLevel.FullMetadata))
		{
			return value.Factory(instanceContext, navigationProperty);
		}
		return null;
	}

	internal Uri BuildNavigationLink(ResourceContext instanceContext, IEdmNavigationProperty navigationProperty)
	{
		if (instanceContext == null)
		{
			throw Error.ArgumentNull("instanceContext");
		}
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		if (_navigationPropertyLinkBuilderLookup.TryGetValue(navigationProperty, out var value))
		{
			return value.Factory(instanceContext, navigationProperty);
		}
		return null;
	}
}
