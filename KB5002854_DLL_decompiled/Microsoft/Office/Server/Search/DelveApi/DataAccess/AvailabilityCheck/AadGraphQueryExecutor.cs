using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal sealed class AadGraphQueryExecutor : IAadGraphQueryExecutor
{
	private const string GraphApiUserUriFormat = "https://{0}/{1}/users/{2}?api-version=1.5";

	private readonly IHttpClient aadGraphHttpClient;

	private readonly SharePointOmUtilities serviceFabricUtilities;

	public AadGraphQueryExecutor(IHttpClient httpClient)
	{
		aadGraphHttpClient = httpClient;
		serviceFabricUtilities = new SharePointOmUtilities();
	}

	public Task<AadGraphUser> GetUserProfileAsync(CancellationToken cancellationToken)
	{
		HttpWebRequest userProfileWebRequest = GetUserProfileWebRequest();
		return GetUserProfileAsync(userProfileWebRequest, cancellationToken);
	}

	public async Task<AadGraphUser> GetUserProfileAsync(HttpWebRequest httpWebRequest, CancellationToken cancellationToken = default(CancellationToken))
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Action callback = delegate
		{
			CancelGraphQueryAsync(httpWebRequest);
		};
		using (cancellationToken.Register(callback, useSynchronizationContext: false))
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				_ = num;
				_ = 0;
				try
				{
					ULS.SendTraceTag(7444512u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AadGraphQueryExecutor.GetUserProfile: Started.");
					AadGraphUser user = await ExecuteGraphQueryAsync<AadGraphUser>(httpWebRequest).ConfigureAwait(continueOnCapturedContext: false);
					cancellationToken.ThrowIfCancellationRequested();
					return user;
				}
				catch (Exception ex)
				{
					if (ex is WebException)
					{
						if (cancellationToken.IsCancellationRequested)
						{
							ULS.SendTraceTag(17044800u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "AadGraphQueryExecutor.GetUserProfileAsync: Aborted. Exception: [{0}]", ex);
							throw new OperationCanceledException(ex.Message, ex, cancellationToken);
						}
						WebException ex2 = ex as WebException;
						if (ex2.Response is HttpWebResponse { StatusCode: HttpStatusCode.Unauthorized })
						{
							ULS.SendTraceTag(17885005u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "AadGraphQueryExecutor.GetUserProfileAsync: AAD returns 401 for an authorized user. Exception: [{0}]", ex2);
							throw new AadUnexpectedException();
						}
					}
					else if (ex is MiddleTierException)
					{
						throw;
					}
					ULS.SendTraceTag(7444513u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AadGraphQueryExecutor.GetUserProfileAsync: Failed. Exception: msg[{0}] stackTrace=[{1}]", ex.Message, ex.StackTrace);
					string message = $"Failed to execute AAD query: {ex.Message}";
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.AadQueryFailed, message);
				}
			}
			finally
			{
				stopwatch.Stop();
				string output = string.Format(CultureInfo.InvariantCulture, "AadGraphQueryExecutor.GetUserProfileAsync: Ended. RunningTime: [{0}]", new object[1] { stopwatch.ElapsedMilliseconds });
				ULS.SendTraceTag(7444514u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, output);
			}
		}
	}

	public HttpWebRequest GetUserProfileWebRequest()
	{
		string graphQueryUrl;
		string authenticationRealm = BuildGraphQuery(out graphQueryUrl);
		return AadGraphHttpClient.GetHttpWebRequest("GET", graphQueryUrl, authenticationRealm, null);
	}

	public static void CancelGraphQueryAsync(HttpWebRequest request)
	{
		try
		{
			request?.Abort();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17044801u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AadGraphQueryExecutor.CancelGraphQueryAsync: Aborting HttpWebRequest failed. Exception: [{0}]", ex);
		}
	}

	private string BuildGraphQuery(out string graphQueryUrl)
	{
		string authenticationRealm = serviceFabricUtilities.AuthenticationRealm;
		string userPrincipalName = serviceFabricUtilities.UserPrincipalName;
		string aadGraphEndpoint = serviceFabricUtilities.GetAadGraphEndpoint();
		graphQueryUrl = string.Format(CultureInfo.InvariantCulture, "https://{0}/{1}/users/{2}?api-version=1.5", new object[3] { aadGraphEndpoint, authenticationRealm, userPrincipalName });
		return authenticationRealm;
	}

	private async Task<T> ExecuteGraphQueryAsync<T>(HttpWebRequest webRequest)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				ULS.SendTraceTag(7444515u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AadGraphQueryExecutor.ExecuteGraphQuery: Started.");
				Guid originalCorrelationId = ULS.CorrelationGet();
				try
				{
					using Stream stream = await ((AadGraphHttpClient)aadGraphHttpClient).SendAsync(webRequest).ConfigureAwait(continueOnCapturedContext: false);
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
					return (T)dataContractJsonSerializer.ReadObject(stream);
				}
				finally
				{
					ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(output: string.Format(CultureInfo.InvariantCulture, "AadGraphQueryExecutor.ExecuteGraphQuery: Failed. QueryURL: [{0}], Exception: msg[{1}] stackTrace=[{2}]", new object[3] { webRequest.RequestUri, ex.Message, ex.StackTrace }), tagID: 7444544u, categoryID: ULSCat.msoulscat_SEARCH_DelveMiddleTier, level: ULSTraceLevel.Medium);
				throw;
			}
		}
		finally
		{
			ULS.SendTraceTag(output: string.Format(CultureInfo.InvariantCulture, "AadGraphQueryExecutor.ExecuteGraphQuery: Ended. RunningTime: [{0}]", new object[1] { stopwatch.ElapsedMilliseconds }), tagID: 7444545u, categoryID: ULSCat.msoulscat_SEARCH_DelveMiddleTier, level: ULSTraceLevel.Medium);
		}
	}
}
