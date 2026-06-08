using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Http;

internal class TopologyHttpRequestHandler : IHttpRequestHandler
{
	internal IImsService Service { get; private set; }

	internal Guid SsaId { get; private set; }

	internal string ConstellationName { get; private set; }

	public TopologyHttpRequestHandler(IImsService queryService, Guid ssaId, string constellation)
	{
		Service = queryService;
		SsaId = ssaId;
		ConstellationName = constellation;
	}

	public async Task Execute(HttpListenerContextBase context)
	{
		IQueryEndpointMethod endpointHandler = null;
		ULS.CorrelationStart(Guid.NewGuid());
		object result;
		try
		{
			string output = $"TopologyHttpRequestHandler : UserHostAddress [{context.Request.UserHostAddress}] LocalEndpoint [{context.Request.LocalEndPoint.ToString()}] RemoteEndpoint [{context.Request.RemoteEndPoint.ToString()}]";
			ULS.SendTraceTag(25261918u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
			if (!"/topology".Equals(context.Request.RawUrl) || !context.Request.RemoteEndPoint.Address.ToString().Equals(context.Request.LocalEndPoint.Address.ToString()))
			{
				throw new InvalidOperationException("Client not allowed to access resource.");
			}
			string arg = context.Request.Headers.Get("Query-Serialization");
			output = $"TopologyHttpRequestHandler : RawUrl is: [{context.Request.RawUrl}]. Serialization-Method = [{arg}]";
			ULS.SendTraceTag(25261919u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
			QueryJsonSerializer queryJsonSerializer = new QueryJsonSerializer();
			context.Response.ContentType = queryJsonSerializer.DefaultContentType;
			endpointHandler = new GetTopologyStatusMethod(Service, SsaId, queryJsonSerializer, context, ConstellationName);
			endpointHandler.ReadRequest();
			result = endpointHandler.ExecuteEndpointMethod(null, null);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(25261920u, ULSCat.msoulscat_SEARCH_Query, ex, "{0}", Logs.ExceptionInfo((Exception)ex));
			WriteStatusResponse(context.Response, 403, string.Empty);
			result = null;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(25261921u, ULSCat.msoulscat_SEARCH_Query, ex2, "{0}", Logs.ExceptionInfo(ex2));
			WriteStatusResponse(context.Response, 500, "Internal Server Error");
			result = null;
		}
		await WriteBinaryData(context, endpointHandler.PackResult(result));
		ULS.CorrelationEnd();
	}

	private void WriteStatusResponse(HttpListenerResponseBase response, int code, string description)
	{
		response.StatusCode = code;
		response.StatusDescription = description;
		response.ContentLength = 0;
	}

	private async Task WriteBinaryData(HttpListenerContextBase context, byte[] data)
	{
		if (data != null)
		{
			context.Response.ContentEncoding = Encoding.UTF8;
			context.Response.ContentLength = data.Length;
			await context.Response.OutputStream.WriteAsync(data, 0, data.Length);
		}
	}
}
