using System;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Ims.Http;

namespace Microsoft.Office.Server.Search.WebServices;

[RoutePrefix("api/chameleon")]
public class ChameleonController : ApiController
{
	private ISearchServiceApplication instance;

	private HttpResponseMessage response;

	private HttpRequestMessage request;

	private void SetCorrelationId()
	{
		Guid guid = ChameleonCredentialHelper.GetGuidHeader(request.Headers, "SPResponseGuid");
		if (guid == Guid.Empty)
		{
			ULS.SendTraceTag(36275021u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Could not parse correlation header");
			guid = Guid.NewGuid();
		}
		ULS.CorrelationStart(guid);
		response.Headers.Add("SPResponseGuid", guid.ToString());
	}

	private void ReadClientServerHeader()
	{
		string header = ChameleonCredentialHelper.GetHeader(request.Headers, "X-SP-ClientMachine");
		if (!string.IsNullOrWhiteSpace(header))
		{
			ULS.SendTraceTag(36275022u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Got request from [{0}]", header);
		}
		response.Headers.Add("X-SP-ClientMachine", Environment.MachineName);
	}

	private async Task<object> ExecuteRequest<T>(ChameleonRequest request, Guid realm, QueryTimer timer)
	{
		Guid siteSubscription = ChameleonCredentialHelper.GetGuidHeader(((ApiController)this).Request.Headers, "X-SP-SubscriptionId");
		object returnObject = ChameleonDependencyResolver.IElevatedExecutor.Execute(realm, siteSubscription, () => ChameleonExecutor<T>.Execute(request, (object)instance, timer));
		ULS.SendTraceTag(25186898u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Successfully executed {0}", request.Method);
		return await Task.FromResult(returnObject);
	}

	private static object HandleExecutionException(Exception e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ULS.SendTraceTag(25186899u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Chameleon: Encountered exception while executing");
		ULS.SendExceptionTag(25186900u, ULSCat.msoulscat_SEARCH_Query, e, "{0}", e.Message);
		ChameleonResponse val = new ChameleonResponse();
		val.ReturnObject = (IChameleonParameter)new ChameleonParameter((object)e);
		return val;
	}

	private byte[] HandleSerializationException(Exception e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ULS.SendTraceTag(25186901u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Chameleon: Encountered exception while serializing");
		ULS.SendExceptionTag(25186902u, ULSCat.msoulscat_SEARCH_Query, e, "{0}", e.Message);
		ChameleonResponse val = new ChameleonResponse();
		val.ReturnObject = (IChameleonParameter)new ChameleonParameter((object)e);
		return ChameleonTools.Serialize<ChameleonResponse>(val);
	}

	private void LogResult(string methodName)
	{
		ULS.SendTraceTag(25186905u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Returning status code: [{0}] for method [{1}]", (int)response.StatusCode, methodName);
		if (response.StatusCode != HttpStatusCode.OK)
		{
			ULS.SendTraceTag(36275023u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Non-OK reponse. Returning status code: [{0}] for method [{1}]", (int)response.StatusCode, methodName);
		}
	}

	[HttpPost]
	[SPAppOnlyAuthorization]
	public async Task<HttpResponseMessage> Execute([FromUri] Guid realm)
	{
		ULS.SendTraceTag(36230725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Executing refactored server code");
		request = ((ApiController)this).Request;
		response = HttpRequestMessageExtensions.CreateResponse(request);
		instance = ChameleonDependencyResolver.ISearchServerApplicationInstance;
		string methodName = "Not parsed";
		if (request.Properties["AuthenticatedPrincipal"] is IPrincipal principal)
		{
			ClaimsUtils.SetAuthenticatedPrincipal(principal);
		}
		QueryTimer timer = new QueryTimer();
		SetCorrelationId();
		ReadClientServerHeader();
		object returnObject;
		try
		{
			response.StatusCode = HttpStatusCode.BadRequest;
			object obj = request.Properties["X-Chameleon-Request"];
			ChameleonRequest chameleonRequest = (ChameleonRequest)((obj is ChameleonRequest) ? obj : null);
			if (chameleonRequest == null)
			{
				throw new ArgumentException("Chameleon request is missing in properties");
			}
			timer.Sample("ParseRequest");
			methodName = chameleonRequest.Method;
			response.StatusCode = HttpStatusCode.InternalServerError;
			returnObject = await ExecuteRequest<ISearchServiceApplication>(chameleonRequest, realm, timer);
			response.StatusCode = HttpStatusCode.OK;
		}
		catch (Exception e)
		{
			returnObject = HandleExecutionException(e);
			timer.Sample("SerializeException");
		}
		try
		{
			byte[] content = ChameleonTools.DataContractSerialize<object>(returnObject, ChameleonTools.GetKnownTypes(methodName));
			response.Content = new ByteArrayContent(content);
			timer.Sample("SerializeObject");
		}
		catch (Exception e2)
		{
			response.StatusCode = HttpStatusCode.InternalServerError;
			response.Content = new ByteArrayContent(HandleSerializationException(e2));
			timer.Sample("SerializeException");
		}
		string timing = timer.GetResults();
		response.Headers.Add("Endpoint-Timings", timing);
		LogResult(methodName);
		ULS.CorrelationEnd();
		return response;
	}
}
