using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;

namespace System.Web.Http.Batch;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class BatchHttpRequestMessageExtensions
{
	private const string HttpBatchContextKey = "MS_HttpBatchContext";

	private static readonly string[] BatchRequestPropertyExclusions = new string[6]
	{
		HttpPropertyKeys.HttpRouteDataKey,
		HttpPropertyKeys.DisposableRequestResourcesKey,
		HttpPropertyKeys.SynchronizationContextKey,
		HttpPropertyKeys.HttpConfigurationKey,
		"MS_RoutingContext",
		"MS_HttpBatchContext"
	};

	public static void CopyBatchRequestProperties(this HttpRequestMessage subRequest, HttpRequestMessage batchRequest)
	{
		if (subRequest == null)
		{
			throw new ArgumentNullException("subRequest");
		}
		if (batchRequest == null)
		{
			throw new ArgumentNullException("batchRequest");
		}
		foreach (KeyValuePair<string, object> property in batchRequest.Properties)
		{
			if (!BatchRequestPropertyExclusions.Contains(property.Key))
			{
				subRequest.Properties.Add(property);
			}
		}
		HttpRequestContext requestContext = subRequest.GetRequestContext();
		if (requestContext != null)
		{
			BatchHttpRequestContext batchHttpRequestContext = new BatchHttpRequestContext(requestContext);
			batchHttpRequestContext.Url = new UrlHelper(subRequest);
			BatchHttpRequestContext context = batchHttpRequestContext;
			subRequest.SetRequestContext(context);
		}
	}
}
