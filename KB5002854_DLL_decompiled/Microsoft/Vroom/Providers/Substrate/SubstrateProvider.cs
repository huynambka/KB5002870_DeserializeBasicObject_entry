using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Wrappers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Providers.Substrate;

internal class SubstrateProvider : ISubstrateProvider
{
	internal class SubstrateProviderShim : ISubstrateProviderShim
	{
		public SubstrateApiResponse GetWebResponse(HttpWebRequest request, ITrace trace)
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			ObjectExtensions.ThrowIfArgumentNull((object)trace, "trace");
			SubstrateApiResponse substrateApiResponse = new SubstrateApiResponse();
			using (HttpWebResponse httpWebResponse = request.GetResponse() as HttpWebResponse)
			{
				if (httpWebResponse == null)
				{
					trace.AddParameter("GetWebResponse", (object)"Null response");
					throw new GeneralVroomException((ErrorType)1, "Response from Substrate call was null.");
				}
				trace.AddParameter("GetWebResponse", (object)"Success");
				using Stream stream = httpWebResponse.GetResponseStream();
				string text = httpWebResponse.Headers["request-id"];
				string text2 = httpWebResponse.Headers["Preference-Applied"];
				trace.AddParameter("ExoWebResponse_RequestId", (object)text);
				trace.AddParameter("ExoWebResponse_Preference-Applied", (object)text2);
				substrateApiResponse.ResponseHeaders = httpWebResponse.Headers;
				if (stream != null)
				{
					using StreamReader streamReader = new StreamReader(stream);
					substrateApiResponse.Result = streamReader.ReadToEnd();
				}
			}
			return substrateApiResponse;
		}
	}

	internal const string OfficeInsightsApiPath = "api/beta/me/officegraphinsights/shared";

	private readonly ISPEnvironment spEnvironment;

	private IFeatureHelper featureHelper;

	private readonly ISelma selma;

	private IOwinContext owinContext;

	private ITracer tracer;

	internal SPComponentId CurrentComponentId { get; set; }

	internal SPOperationId CurrentOperationId { get; set; }

	internal SPFeatureId CurrentFeatureId { get; set; }

	public SubstrateProvider(ISelma selma, IOwinContext owinContext, ITracer tracer, IFeatureHelper featureHelper, ISPEnvironment spEnvironment)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)owinContext, "owinContext");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)spEnvironment, "spEnvironment");
		this.selma = selma;
		this.owinContext = owinContext;
		this.tracer = tracer;
		this.featureHelper = featureHelper;
		this.spEnvironment = spEnvironment;
	}

	public List<SubstrateItem> GetOfficeInsights(SubstrateRequestOptions requestOptions)
	{
		try
		{
			return ExecuteSubstrateApi(requestOptions, "api/beta/me/officegraphinsights/shared");
		}
		catch (Exception currentException)
		{
			throw TranslateToVroomException(currentException);
		}
	}

	public List<SubstrateItem> ExecuteSubstrateApi(SubstrateRequestOptions requestOptions, string apiRelativePath)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SubstrateApiResponse substrateApiResponse = null;
		ParseRequestOptions(requestOptions);
		tracer.LogCustomProperty("Component", ((object)CurrentComponentId).ToString());
		tracer.LogCustomProperty("Feature", ((object)CurrentFeatureId).ToString());
		tracer.LogCustomProperty("Operation", ((object)CurrentOperationId).ToString());
		ITrace val = tracer.CreateTrace($"SubstrateProvider_{CurrentFeatureId}");
		val.ID(TaggingUtilities.ReserveTag(36808223u));
		val.AddParameter("Path", (object)apiRelativePath);
		requestOptions = requestOptions ?? new SubstrateRequestOptions();
		HttpWebRequest httpWebRequest = null;
		try
		{
			httpWebRequest = GenerateHttpWebRequest(requestOptions, apiRelativePath);
			httpWebRequest.ServicePoint.Expect100Continue = false;
			httpWebRequest.ServicePoint.UseNagleAlgorithm = false;
			httpWebRequest.ServicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
			httpWebRequest.ServicePoint.MaxIdleTime = 60000;
			substrateApiResponse = selma.Get<ISubstrateProviderShim>().GetWebResponse(httpWebRequest, val);
			if (substrateApiResponse == null || string.IsNullOrEmpty(substrateApiResponse.Result))
			{
				throw new GeneralVroomException((ErrorType)1, "Unexpected response.");
			}
			JObject val2 = JObject.Parse(substrateApiResponse.Result);
			if (val2 == null || val2["value"] == null)
			{
				throw new GeneralVroomException((ErrorType)1, (Exception)null, "Invalid JSON response returned from Substate");
			}
			List<SubstrateItem> result = JsonConvert.DeserializeObject<List<SubstrateItem>>(((object)val2["value"]).ToString());
			flag = true;
			return result;
		}
		catch (Exception ex)
		{
			val.RecordException(ex);
			if (ex is WebException ex2)
			{
				tracer.LogProperty((RequestProperty)31, "WebException");
				switch (ex2.Status)
				{
				case WebExceptionStatus.ProtocolError:
				{
					using (HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse)
					{
						tracer.LogProperty((RequestProperty)31, (httpWebResponse != null) ? httpWebResponse.StatusCode.ToString() : "ProtocolError - Null response");
					}
					break;
				}
				case WebExceptionStatus.Timeout:
					tracer.LogProperty((RequestProperty)31, "Timeout");
					break;
				}
				if (ex2.Response != null && substrateApiResponse != null && substrateApiResponse.ResponseHeaders != null && substrateApiResponse.ResponseHeaders.AllKeys.Contains("request-id"))
				{
					val.AddParameter("request-id", (object)substrateApiResponse.ResponseHeaders["request-id"]);
				}
			}
			val.RecordException(ex);
			tracer.Error($"ExecuteSubstrateApi::Exception: {ex};").ID(TaggingUtilities.ReserveTag(36808224u));
			throw;
		}
		finally
		{
			val.AddParameter("AuthLatency", (object)GetAndLogAuthenticationLatency(httpWebRequest));
			val.Success((SuccessType)(flag ? 1 : 0));
			tracer.FinalizeLogs();
		}
	}

	private HttpWebRequest GenerateHttpWebRequest(SubstrateRequestOptions requestOptions, string path)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)requestOptions, "requestOptions");
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		uriBuilder.Host = spEnvironment.SubstrateEndpointHost;
		uriBuilder.Path = path;
		uriBuilder.Query = requestOptions.GetQueryString();
		UriBuilder uriBuilder2 = uriBuilder;
		StringBuilder stringBuilder = new StringBuilder("Files.Read.All");
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uriBuilder2.Uri);
		if (requestOptions.RequestOptions.HasFlag(RequestOptions.SkipFileSecurityTrimming))
		{
			stringBuilder = stringBuilder.AppendFormat(" {0}", "Privilege.SkipFileSecurityTrimming");
		}
		string text = stringBuilder.ToString();
		tracer.LogCustomProperty("Scopes", text);
		httpWebRequest.Credentials = selma.Get<IExchangeCredentials>().GetExchangeCredentials(text);
		tracer.LogCustomProperty("Credentials", "Success");
		if (httpWebRequest.Credentials == null)
		{
			tracer.LogCustomProperty("Credentials", "null");
			throw new InternalAuthErrorVroomException((ErrorType)1, "Could not get exchange credentials");
		}
		httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		httpWebRequest.PreAuthenticate = true;
		httpWebRequest.Method = "GET";
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.UserAgent = (string.IsNullOrEmpty(requestOptions.UserAgent) ? null : requestOptions.UserAgent);
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		StringBuilder stringBuilder2 = new StringBuilder(string.Format("exchange.behavior=\"{0}\"", "wopireference,FilesRead,FilesWrite,officegraphinsights,FileAnalytics,ExtensionsAsCVT"));
		if (requestOptions.CustomRequestHeaders != null)
		{
			if (!string.IsNullOrEmpty(requestOptions.CustomRequestHeaders.TimeZoneOverride))
			{
				stringBuilder2.AppendFormat(",outlook.timezone=\"{0}\"", requestOptions.CustomRequestHeaders.TimeZoneOverride);
			}
			if (!string.IsNullOrEmpty(requestOptions.CustomRequestHeaders.AnchorMailbox))
			{
				httpWebRequest.Headers.Add("X-AnchorMailbox", requestOptions.CustomRequestHeaders.AnchorMailbox);
			}
		}
		if (requestOptions.RequestOptions.HasFlag(RequestOptions.SkipFileSecurityTrimming))
		{
			stringBuilder2.AppendFormat(",{0}", "substrate.skip-file-security-trimming");
		}
		httpWebRequest.AllowAutoRedirect = requestOptions.RequestOptions.HasFlag(RequestOptions.AllowAutoRedirect);
		httpWebRequest.Headers.Add("Prefer", stringBuilder2.ToString());
		if (featureHelper.IsEnabled(ExpFeatureId.VroomServerCertificateValidationCallback))
		{
			httpWebRequest.ServerCertificateValidationCallback = delegate
			{
				tracer.Error("ServerCertificateValidationCallback bypass").ID(TaggingUtilities.ReserveTag(36808225u));
				return true;
			};
		}
		SetDebugSpecificRequestInfo(httpWebRequest);
		tracer.LogCustomProperty("ExchangeRestUrl", uriBuilder2.Uri.ToString());
		return httpWebRequest;
	}

	private Exception TranslateToVroomException(Exception currentException)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		Exception result = (Exception)new GeneralVroomException((ErrorType)1, currentException.Message);
		if (currentException is WebException { Response: HttpWebResponse { StatusCode: var statusCode } })
		{
			switch (statusCode)
			{
			case HttpStatusCode.Unauthorized:
				result = (Exception)new UnauthenticatedVroomException((ErrorType)1, currentException.Message);
				break;
			case HttpStatusCode.Forbidden:
				result = (Exception)new AccessDeniedVroomException((ErrorType)1, currentException.Message);
				break;
			case HttpStatusCode.NotFound:
				result = (Exception)new ItemNotFoundVroomException((ErrorType)0, currentException.Message);
				break;
			case HttpStatusCode.NotImplemented:
				result = (Exception)new NotSupportedVroomException((ErrorType)1, currentException.Message);
				break;
			case HttpStatusCode.ServiceUnavailable:
				result = (Exception)new ServiceNotAvailableVroomException((ErrorType)1, (long?)null, currentException.Message);
				break;
			}
		}
		return result;
	}

	private void ParseRequestOptions(SubstrateRequestOptions requestOptions)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		CurrentOperationId = (SPOperationId)1232;
		CurrentComponentId = (SPComponentId)51;
		CurrentFeatureId = (SPFeatureId)152;
		if (requestOptions != null && requestOptions.LoggingOptions != null)
		{
			if ((int)requestOptions.LoggingOptions.OperationId != 0)
			{
				CurrentOperationId = requestOptions.LoggingOptions.OperationId;
			}
			if ((int)requestOptions.LoggingOptions.ComponentId != 0)
			{
				CurrentComponentId = requestOptions.LoggingOptions.ComponentId;
			}
			if ((int)requestOptions.LoggingOptions.FeatureId != 0)
			{
				CurrentFeatureId = requestOptions.LoggingOptions.FeatureId;
			}
		}
	}

	private void SetDebugSpecificRequestInfo(HttpWebRequest request)
	{
	}

	private int GetAndLogAuthenticationLatency(HttpWebRequest request)
	{
		int result = 0;
		string text = "KillSwitchActivated";
		if (request == null)
		{
			text = "NullOrMissingHeaders";
		}
		else if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.ExtractAuthHeaderFromRequestKillSwitch, "9/26/2017", "Extract Latency headers for Auth from Request"))
		{
			text = "FailedLatencyRetrieve";
			if (request.Headers.AllKeys.Contains("Auth-Token-Time") && request.Headers["Auth-Token-Time"] != null && int.TryParse(request.Headers["Auth-Token-Time"], out result))
			{
				text = $"Success:{result}";
			}
		}
		tracer.LogCustomProperty("AuthLatencyInRequest", text);
		return result;
	}
}
