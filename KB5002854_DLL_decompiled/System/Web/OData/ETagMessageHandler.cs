using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData;

public class ETagMessageHandler : DelegatingHandler
{
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(request);
		if (configuration == null)
		{
			throw Error.InvalidOperation(SRResources.RequestMustContainConfiguration);
		}
		HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
		if (response == null || !response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NoContent)
		{
			return response;
		}
		ODataPath path = request.ODataProperties().Path;
		IEdmModel model = request.GetModel();
		IEdmEntityType edmType = GetSingleEntityEntityType(path);
		object value = GetSingleEntityObject(response);
		IEdmEntityTypeReference typeReference = GetTypeReference(model, edmType, value);
		if (typeReference != null)
		{
			ResourceContext resourceContext = CreateInstanceContext(typeReference, value);
			resourceContext.EdmModel = model;
			resourceContext.NavigationSource = path.NavigationSource;
			IETagHandler eTagHandler = configuration.GetETagHandler();
			EntityTagHeaderValue entityTagHeaderValue = CreateETag(resourceContext, eTagHandler);
			if (entityTagHeaderValue != null)
			{
				response.Headers.ETag = entityTagHeaderValue;
			}
		}
		return response;
	}

	private static IEdmEntityTypeReference GetTypeReference(IEdmModel model, IEdmEntityType edmType, object value)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (model == null || edmType == null || value == null)
		{
			return null;
		}
		IEdmObject edmObject = value as IEdmEntityObject;
		if (edmObject != null)
		{
			IEdmTypeReference edmType2 = edmObject.GetEdmType();
			return EdmTypeSemantics.AsEntity(edmType2);
		}
		IEdmTypeReference edmTypeReference = model.GetEdmTypeReference(value.GetType());
		if (edmTypeReference != null && EdmTypeSemantics.IsOrInheritsFrom(edmTypeReference.Definition, (IEdmType)(object)edmType))
		{
			return (IEdmEntityTypeReference)edmTypeReference;
		}
		return null;
	}

	internal Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
	{
		return SendAsync(request, CancellationToken.None);
	}

	private static EntityTagHeaderValue CreateETag(ResourceContext resourceContext, IETagHandler handler)
	{
		IEdmModel edmModel = resourceContext.EdmModel;
		IEdmNavigationSource navigationSource = resourceContext.NavigationSource;
		IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
		IEnumerable<IEdmStructuralProperty> enumerable = ((edmModel == null || val == null) ? Enumerable.Empty<IEdmStructuralProperty>() : (from c in edmModel.GetConcurrencyProperties(val)
			orderby ((IEdmNamedElement)c).Name
			select c));
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (IEdmStructuralProperty item in enumerable)
		{
			dictionary.Add(((IEdmNamedElement)item).Name, resourceContext.GetPropertyValue(((IEdmNamedElement)item).Name));
		}
		return handler.CreateETag(dictionary);
	}

	private static object GetSingleEntityObject(HttpResponseMessage response)
	{
		HttpContent content = response.Content;
		ObjectContent val = (ObjectContent)(object)((content is ObjectContent) ? content : null);
		if (val != null)
		{
			return val.Value;
		}
		return null;
	}

	private static ResourceContext CreateInstanceContext(IEdmEntityTypeReference reference, object value)
	{
		ODataSerializerContext serializerContext = new ODataSerializerContext();
		return new ResourceContext(serializerContext, (IEdmStructuredTypeReference)(object)reference, value);
	}

	internal static IEdmEntityType GetSingleEntityEntityType(ODataPath path)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		if (path == null || path.Segments.Count == 0)
		{
			return null;
		}
		int num = path.Segments.Count - 1;
		while (num >= 0 && path.Segments[num] is TypeSegment)
		{
			num--;
		}
		if (num < 0)
		{
			return null;
		}
		ODataPathSegment val = path.Segments[num];
		if (val is SingletonSegment || val is KeySegment)
		{
			return (IEdmEntityType)path.EdmType;
		}
		NavigationPropertySegment val2 = (NavigationPropertySegment)(object)((val is NavigationPropertySegment) ? val : null);
		if (val2 != null && ((int)ExtensionMethods.TargetMultiplicity(val2.NavigationProperty) == 1 || (int)ExtensionMethods.TargetMultiplicity(val2.NavigationProperty) == 2))
		{
			return (IEdmEntityType)path.EdmType;
		}
		return null;
	}
}
