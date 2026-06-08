using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Batch;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ODataBatchHttpRequestMessageExtensions
{
	private const string BatchIdKey = "BatchId";

	private const string ChangeSetIdKey = "ChangesetId";

	private const string ContentIdKey = "ContentId";

	private const string ContentIdMappingKey = "ContentIdMapping";

	private const string BatchMediaType = "multipart/mixed";

	private const string Boundary = "boundary";

	public static Guid? GetODataBatchId(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (request.Properties.TryGetValue("BatchId", out var value))
		{
			return (Guid)value;
		}
		return null;
	}

	public static void SetODataBatchId(this HttpRequestMessage request, Guid batchId)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties["BatchId"] = batchId;
	}

	public static Guid? GetODataChangeSetId(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (request.Properties.TryGetValue("ChangesetId", out var value))
		{
			return (Guid)value;
		}
		return null;
	}

	public static void SetODataChangeSetId(this HttpRequestMessage request, Guid changeSetId)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties["ChangesetId"] = changeSetId;
	}

	public static string GetODataContentId(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (request.Properties.TryGetValue("ContentId", out var value))
		{
			return (string)value;
		}
		return null;
	}

	public static void SetODataContentId(this HttpRequestMessage request, string contentId)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties["ContentId"] = contentId;
	}

	public static IDictionary<string, string> GetODataContentIdMapping(this HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (request.Properties.TryGetValue("ContentIdMapping", out var value))
		{
			return value as IDictionary<string, string>;
		}
		return null;
	}

	public static void SetODataContentIdMapping(this HttpRequestMessage request, IDictionary<string, string> contentIdMapping)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		request.Properties["ContentIdMapping"] = contentIdMapping;
	}

	internal static Task<HttpResponseMessage> CreateODataBatchResponseAsync(this HttpRequestMessage request, IEnumerable<ODataBatchResponseItem> responses, ODataMessageQuotas messageQuotas)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ODataVersion oDataResponseVersion = ODataMediaTypeFormatter.GetODataResponseVersion(request);
		IServiceProvider requestContainer = request.GetRequestContainer();
		ODataMessageWriterSettings requiredService = ServiceProviderServiceExtensions.GetRequiredService<ODataMessageWriterSettings>(requestContainer);
		requiredService.Version = oDataResponseVersion;
		requiredService.MessageQuotas = messageQuotas;
		HttpResponseMessage httpResponseMessage = HttpRequestMessageExtensions.CreateResponse(request, HttpStatusCode.OK);
		httpResponseMessage.Content = new ODataBatchContent(responses, requestContainer);
		return Task.FromResult(httpResponseMessage);
	}

	internal static void ValidateODataBatchRequest(this HttpRequestMessage request)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (request.Content == null)
		{
			throw new HttpResponseException(HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, SRResources.BatchRequestMissingContent));
		}
		MediaTypeHeaderValue contentType = request.Content.Headers.ContentType;
		if (contentType == null)
		{
			throw new HttpResponseException(HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, SRResources.BatchRequestMissingContentType));
		}
		if (!string.Equals(contentType.MediaType, "multipart/mixed", StringComparison.OrdinalIgnoreCase))
		{
			throw new HttpResponseException(HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, Error.Format(SRResources.BatchRequestInvalidMediaType, "multipart/mixed")));
		}
		NameValueHeaderValue nameValueHeaderValue = contentType.Parameters.FirstOrDefault((NameValueHeaderValue p) => string.Equals(p.Name, "boundary", StringComparison.OrdinalIgnoreCase));
		if (nameValueHeaderValue == null || string.IsNullOrEmpty(nameValueHeaderValue.Value))
		{
			throw new HttpResponseException(HttpRequestMessageExtensions.CreateErrorResponse(request, HttpStatusCode.BadRequest, SRResources.BatchRequestMissingBoundary));
		}
	}

	internal static Uri GetODataBatchBaseUri(this HttpRequestMessage request, string oDataRouteName)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (oDataRouteName == null)
		{
			return new Uri(request.RequestUri, new Uri("/", UriKind.Relative));
		}
		UrlHelper val = (UrlHelper)(((object)HttpRequestMessageExtensions.GetUrlHelper(request)) ?? ((object)new UrlHelper(request)));
		HttpRouteValueDictionary val2 = new HttpRouteValueDictionary();
		((Dictionary<string, object>)(object)val2).Add(ODataRouteConstants.ODataPath, (object)string.Empty);
		string text = val.Link(oDataRouteName, (IDictionary<string, object>)val2);
		if (text == null)
		{
			throw new InvalidOperationException(SRResources.UnableToDetermineBaseUrl);
		}
		return new Uri(text);
	}
}
