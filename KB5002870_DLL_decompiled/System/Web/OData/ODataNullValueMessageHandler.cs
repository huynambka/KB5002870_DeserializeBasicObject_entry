using System.Collections.ObjectModel;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData;

public class ODataNullValueMessageHandler : DelegatingHandler
{
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
		ObjectContent content = (ObjectContent)((response == null) ? null : /*isinst with value type is only supported in some contexts*/);
		if (request.Method == HttpMethod.Get && content != null && content.Value == null && response.StatusCode == HttpStatusCode.OK)
		{
			HttpStatusCode? updatedResponseStatusCodeOrNull = GetUpdatedResponseStatusCodeOrNull(request.ODataProperties().Path);
			if (updatedResponseStatusCodeOrNull.HasValue)
			{
				response = HttpRequestMessageExtensions.CreateResponse(request, updatedResponseStatusCodeOrNull.Value);
			}
		}
		return response;
	}

	internal Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
	{
		return SendAsync(request, CancellationToken.None);
	}

	internal static HttpStatusCode? GetUpdatedResponseStatusCodeOrNull(ODataPath oDataPath)
	{
		if (oDataPath == null || oDataPath.Segments == null || oDataPath.Segments.Count == 0)
		{
			return null;
		}
		int num = oDataPath.Segments.Count - 1;
		ReadOnlyCollection<ODataPathSegment> segments = oDataPath.Segments;
		while (num >= 0 && segments[num] is TypeSegment)
		{
			num--;
		}
		if (num >= 0 && segments[num] is ValueSegment)
		{
			num--;
		}
		if (num < 0)
		{
			return null;
		}
		ODataPathSegment obj = segments[num];
		KeySegment val = (KeySegment)(object)((obj is KeySegment) ? obj : null);
		if (val != null)
		{
			num--;
			while (num >= 0 && segments[num] is TypeSegment)
			{
				num--;
			}
			if (num < 0)
			{
				return null;
			}
			if (segments[num] is EntitySetSegment)
			{
				return HttpStatusCode.NotFound;
			}
			if (segments[num] is NavigationPropertySegment)
			{
				return HttpStatusCode.NoContent;
			}
			return null;
		}
		ODataPathSegment obj2 = segments[num];
		PropertySegment val2 = (PropertySegment)(object)((obj2 is PropertySegment) ? obj2 : null);
		if (val2 != null)
		{
			return GetChangedStatusCodeForProperty(val2);
		}
		ODataPathSegment obj3 = segments[num];
		NavigationPropertySegment val3 = (NavigationPropertySegment)(object)((obj3 is NavigationPropertySegment) ? obj3 : null);
		if (val3 != null)
		{
			return GetChangedStatusCodeForNavigationProperty(val3);
		}
		ODataPathSegment obj4 = segments[num];
		SingletonSegment val4 = (SingletonSegment)(object)((obj4 is SingletonSegment) ? obj4 : null);
		if (val4 != null)
		{
			return HttpStatusCode.NotFound;
		}
		return null;
	}

	private static HttpStatusCode? GetChangedStatusCodeForNavigationProperty(NavigationPropertySegment navigation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		EdmMultiplicity val = ExtensionMethods.TargetMultiplicity(navigation.NavigationProperty);
		if ((int)val != 1 && (int)val != 2)
		{
			return null;
		}
		return HttpStatusCode.NoContent;
	}

	private static HttpStatusCode? GetChangedStatusCodeForProperty(PropertySegment propertySegment)
	{
		IEdmTypeReference type = ((IEdmProperty)propertySegment.Property).Type;
		if (!EdmTypeSemantics.IsPrimitive(type) && !EdmTypeSemantics.IsComplex(type))
		{
			return null;
		}
		return HttpStatusCode.NoContent;
	}
}
