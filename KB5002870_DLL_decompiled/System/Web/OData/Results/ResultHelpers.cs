using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Builder;
using System.Web.OData.Builder.Conventions;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Results;

internal static class ResultHelpers
{
	public const string EntityIdHeaderName = "OData-EntityId";

	public static Uri GenerateODataLink(HttpRequestMessage request, object entity, bool isEntityId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		ResourceContext resourceContext = CreateResourceContext(request, entity);
		if ((int)ExtensionMethods.NavigationSourceKind(resourceContext.NavigationSource) == 3)
		{
			return GenerateContainmentODataPathSegments(resourceContext, isEntityId);
		}
		NavigationSourceLinkBuilderAnnotation navigationSourceLinkBuilder = resourceContext.EdmModel.GetNavigationSourceLinkBuilder(resourceContext.NavigationSource);
		Uri uri = navigationSourceLinkBuilder.BuildIdLink(resourceContext);
		if (isEntityId)
		{
			if (uri == null)
			{
				throw Error.InvalidOperation(SRResources.IdLinkNullForEntityIdHeader, ((IEdmNamedElement)resourceContext.NavigationSource).Name);
			}
			return uri;
		}
		Uri uri2 = navigationSourceLinkBuilder.BuildEditLink(resourceContext);
		if (uri2 == null)
		{
			if (uri != null)
			{
				return uri;
			}
			throw Error.InvalidOperation(SRResources.EditLinkNullForLocationHeader, ((IEdmNamedElement)resourceContext.NavigationSource).Name);
		}
		return uri2;
	}

	public static void AddEntityId(HttpResponseMessage response, Func<Uri> entityId)
	{
		if (response.StatusCode == HttpStatusCode.NoContent)
		{
			response.Headers.TryAddWithoutValidation("OData-EntityId", entityId().ToString());
		}
	}

	private static Uri GenerateContainmentODataPathSegments(ResourceContext resourceContext, bool isEntityId)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		ODataPath path = resourceContext.Request.ODataProperties().Path;
		if (path == null)
		{
			throw Error.InvalidOperation(SRResources.ODataPathMissing);
		}
		path = new ContainmentPathBuilder().TryComputeCanonicalContainingPath(path);
		List<ODataPathSegment> list = path.Segments.ToList();
		IEdmNavigationSource navigationSource = resourceContext.NavigationSource;
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		if (val == null)
		{
			EdmEntityContainer val2 = new EdmEntityContainer("NS", "Default");
			val = (IEdmEntitySet)new EdmEntitySet((IEdmEntityContainer)(object)val2, ((IEdmNamedElement)resourceContext.NavigationSource).Name, ExtensionMethods.EntityType(resourceContext.NavigationSource));
		}
		list.Add((ODataPathSegment)new EntitySetSegment(val));
		IEnumerable<KeyValuePair<string, object>> entityKey = ConventionsHelpers.GetEntityKey(resourceContext);
		IEdmStructuredType structuredType = resourceContext.StructuredType;
		list.Add((ODataPathSegment)new KeySegment(entityKey, (IEdmEntityType)(object)((structuredType is IEdmEntityType) ? structuredType : null), resourceContext.NavigationSource));
		if (!isEntityId && (object)resourceContext.StructuredType != ExtensionMethods.EntityType(resourceContext.NavigationSource))
		{
			list.Add((ODataPathSegment)new TypeSegment((IEdmType)(object)resourceContext.StructuredType, resourceContext.NavigationSource));
		}
		string text = resourceContext.Url.CreateODataLink((IList<ODataPathSegment>)list);
		if (text != null)
		{
			return new Uri(text);
		}
		return null;
	}

	private static ResourceContext CreateResourceContext(HttpRequestMessage request, object entity)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		IEdmModel model = request.GetModel();
		if (model == null)
		{
			throw new InvalidOperationException(SRResources.RequestMustHaveModel);
		}
		ODataPath path = request.ODataProperties().Path;
		if (path == null)
		{
			throw new InvalidOperationException(SRResources.ODataPathMissing);
		}
		IEdmNavigationSource navigationSource = path.NavigationSource;
		if (navigationSource == null)
		{
			throw new InvalidOperationException(SRResources.NavigationSourceMissingDuringSerialization);
		}
		ODataSerializerContext oDataSerializerContext = new ODataSerializerContext();
		oDataSerializerContext.NavigationSource = navigationSource;
		oDataSerializerContext.Model = model;
		oDataSerializerContext.Url = (UrlHelper)(((object)HttpRequestMessageExtensions.GetUrlHelper(request)) ?? ((object)new UrlHelper(request)));
		oDataSerializerContext.MetadataLevel = ODataMetadataLevel.FullMetadata;
		oDataSerializerContext.Request = request;
		oDataSerializerContext.RequestContext = HttpRequestMessageExtensions.GetRequestContext(request);
		oDataSerializerContext.Path = path;
		ODataSerializerContext serializerContext = oDataSerializerContext;
		IEdmEntityTypeReference entityType = GetEntityType(model, entity);
		return new ResourceContext(serializerContext, (IEdmStructuredTypeReference)(object)entityType, entity);
	}

	private static IEdmEntityTypeReference GetEntityType(IEdmModel model, object entity)
	{
		Type type = entity.GetType();
		IEdmTypeReference edmTypeReference = model.GetEdmTypeReference(type);
		if (edmTypeReference == null)
		{
			throw Error.InvalidOperation(SRResources.ResourceTypeNotInModel, type.FullName);
		}
		if (!EdmTypeSemantics.IsEntity(edmTypeReference))
		{
			throw Error.InvalidOperation(SRResources.TypeMustBeEntity, ExtensionMethods.FullName(edmTypeReference));
		}
		return EdmTypeSemantics.AsEntity(edmTypeReference);
	}
}
