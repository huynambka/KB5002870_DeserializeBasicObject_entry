using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.Azure.ActiveDirectory.GraphClient;
using Microsoft.Azure.ActiveDirectory.GraphClient.Extensions;
using Microsoft.Office.ServiceInfrastructure.Runtime.Util;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.AadGraphApi;

public class AadGraphHelper
{
	public static string BaseGraphEndpoint
	{
		get
		{
			if (!Config.IsProductionEnvironment() || DogfoodUtil.IsDogfoodEnvironment())
			{
				return Config.GetClusterSpecificValueWithFallback("AADGraphEndpointPPE", string.Empty);
			}
			return Config.GetClusterSpecificValueWithFallback("AADGraphEndpointProd", string.Empty);
		}
	}

	public static string ApplicationIdForSkuQuery => Config.GetValue("SkypeBusinessAzureADAppId", string.Empty);

	public static string ApplicationIdForAdminSettingCheck => Config.GetValue("AADAppIdFor3rdPartyIntegration", string.Empty);

	private static X509Certificate2 Certificate
	{
		get
		{
			if (!DogfoodUtil.IsDogfoodEnvironment())
			{
				return CertificateManager.GetCertificate("OAuth_Wac2Spo");
			}
			return CertificateManager.GetCertificate("OAuth_Wac2Spo_Prod");
		}
	}

	private static int GetTokenRequestTimeoutInMs => Config.GetValue("S2SAzureADAuthGetTokenRequestTimeOutInMs", 30000);

	public static async Task<GetOAuthTokenResult> GetOAuthToken(string tenantId)
	{
		return await GetOAuthToken(tenantId, ApplicationIdForSkuQuery);
	}

	public static async Task<GetOAuthTokenResult> GetOAuthToken(string tenantId, string applicationId)
	{
		DateTime getTokenStartTime = DateTime.UtcNow;
		Stopwatch getTokenTimer = Stopwatch.StartNew();
		try
		{
			ServiceToServiceAzureADAuthTokenManager serviceToServiceAzureADAuthTokenManager = new ServiceToServiceAzureADAuthTokenManager(BaseGraphEndpoint, applicationId, tenantId, Certificate);
			Task<S2SAuthToken> getTokenTask = serviceToServiceAzureADAuthTokenManager.GetToken();
			if (Config.GetValue("S2SAzureADAuthGetTokenRequestTimeOutControlIsEnabled", defaultValue: false))
			{
				Log.TraceTag(20717729u, (LogCategory)840, Log.Level.Info, "GetOAuthToken: Calling ServiceToServiceAzureADAuthTokenManager.GetToken() with timeout control.");
				await Task.WhenAny(getTokenTask, Task.Delay(GetTokenRequestTimeoutInMs));
				if (!getTokenTask.IsCompleted)
				{
					throw new TimeoutException($"Timed out waiting for ServiceToServiceAzureADAuthTokenManager.GetToken() to finish for {GetTokenRequestTimeoutInMs} ms.");
				}
			}
			string token = (await getTokenTask).Token;
			if (string.IsNullOrEmpty(token))
			{
				Log.TraceTag(20064457u, (LogCategory)840, Log.Level.Warning, "GetOAuthToken: token fetch succeeded for app {0} but no token returned", applicationId);
				return new GetOAuthTokenResult
				{
					Result = AADResult.NoValue
				};
			}
			return new GetOAuthTokenResult
			{
				Result = AADResult.Success,
				Token = token
			};
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			AADResult aADResult = AADResultFromException(ex);
			switch (aADResult)
			{
			case AADResult.TimeOut:
				Log.TraceTag(20717730u, (LogCategory)840, Log.Level.Warning, "GetOAuthToken: Timeout occurred while trying to fetch token for app {0}: {1}", applicationId, ex);
				break;
			case AADResult.NotProvisioned:
				Log.TraceTag(20064458u, (LogCategory)840, Log.Level.Warning, "GetOAuthToken: Authorization_IdentityNotFound exception during token fetch for app {0}: {1}", applicationId, ex);
				break;
			case AADResult.Disabled:
				Log.TraceTag(20064459u, (LogCategory)840, Log.Level.Warning, "GetOAuthToken: Authorization_IdentityDisabled exception during token fetch for app {0}: {1}", applicationId, ex);
				break;
			case AADResult.UnknownFailure:
				Log.TraceTag(20064460u, (LogCategory)840, Log.Level.Warning, "GetOAuthToken: Unexpected exception during token fetch for app {0}: {1}", applicationId, ex);
				break;
			default:
				Log.TraceTag(20064461u, (LogCategory)840, Log.Level.Warning, "GetOAuthToken: Unexpected AADResult {2} during token fetch for app {0}: {1}", applicationId, ex, aADResult);
				break;
			}
			return new GetOAuthTokenResult
			{
				Result = aADResult
			};
		}
		finally
		{
			getTokenTimer.Stop();
			PerfLogger.TraceOperation(Log.Level.Info, "GetOAuthToken", isSuccessful: true, string.Empty, getTokenStartTime, getTokenTimer.ElapsedMilliseconds, 0L);
		}
	}

	public static async Task<TResult> ExecuteQueryAsync<TResult>(Func<ActiveDirectoryClient, Task<TResult>> query, string tenantId) where TResult : IAadQueryResults, new()
	{
		GetOAuthTokenResult tokenSkuQuery = new GetOAuthTokenResult
		{
			Result = AADResult.UnknownFailure
		};
		try
		{
			tokenSkuQuery = await GetOAuthToken(tenantId);
			if (tokenSkuQuery.Result != AADResult.Success)
			{
				TResult result = new TResult();
				AADResult result2 = tokenSkuQuery.Result;
				result.Result = result2;
				return result;
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(20064462u, (LogCategory)840, Log.Level.Error, "AadGraphHelper.ExecuteQuery: token fetch threw exception {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		Uri graphEndpointForTenant = new Uri(BaseGraphEndpoint + OsiHttpUtility.UrlPathEncode(tenantId, allowHashParameter: false));
		return await ExecuteQueryAsync(query, graphEndpointForTenant, tokenSkuQuery.Token);
	}

	public static async Task<TResult> ExecuteQueryAsync<TResult>(Func<ActiveDirectoryClient, Task<TResult>> query, Uri graphEndpointForTenant, string token) where TResult : IAadQueryResults, new()
	{
		ActiveDirectoryClient arg = new ActiveDirectoryClient(graphEndpointForTenant, (Func<Task<string>>)(() => Task.FromResult(token)), (IEnumerable<CustomTypeMapping>)null);
		DateTime enabledStatusStartTime = DateTime.UtcNow;
		Stopwatch enabledStatusTimer = Stopwatch.StartNew();
		try
		{
			return await query(arg);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			AADResult aADResult = AADResultFromException(ex);
			switch (aADResult)
			{
			case AADResult.NotProvisioned:
				Log.TraceTag(20064463u, (LogCategory)840, Log.Level.Warning, "AadGraph.ExecuteQuery: Authorization_IdentityNotFound exception during query: {0}", ex);
				break;
			case AADResult.Disabled:
				Log.TraceTag(20064464u, (LogCategory)840, Log.Level.Warning, "AadGraph.ExecuteQuery: Authorization_IdentityDisabled exception during query: {0}", ex);
				break;
			case AADResult.UnknownFailure:
				Log.TraceTag(20064465u, (LogCategory)840, Log.Level.Warning, "AadGraph.ExecuteQuery: Unexpected exception during query: {0}", ex);
				break;
			default:
				Log.TraceTag(20064466u, (LogCategory)840, Log.Level.Warning, "AadGraph.ExecuteQuery: Unexpected AADResult {1} during query: {0}", ex, aADResult);
				break;
			}
			return new TResult
			{
				Result = aADResult
			};
		}
		finally
		{
			enabledStatusTimer.Stop();
			PerfLogger.TraceOperation(Log.Level.Info, "query", isSuccessful: true, string.Empty, enabledStatusStartTime, enabledStatusTimer.ElapsedMilliseconds, 0L);
		}
	}

	private static AADResult AADResultFromException(Exception ex)
	{
		if (ex is TimeoutException)
		{
			return AADResult.TimeOut;
		}
		string text = ex.ToString();
		if (text.Contains("Authorization_IdentityNotFound"))
		{
			return AADResult.NotProvisioned;
		}
		if (text.Contains("Authorization_IdentityDisabled"))
		{
			return AADResult.Disabled;
		}
		if (text.Contains("AADSTS70001"))
		{
			return AADResult.Disabled;
		}
		return AADResult.UnknownFailure;
	}
}
