using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Taxonomy.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal sealed class TaxonomyUserPrincipalNameMapper : UserPrincipalNameMapper
{
	private const string AuthEndpointProd = "login.microsoftonline.com";

	private const string AuthUrl = "https://{0}/{1}/oauth2/token";

	private const string GraphUriUserSearchFormat = "https://{0}/{1}/users/?$filter={2}&api-version=1.6&$top={3}";

	private const string GetUserRealmUrl = "https://{0}/common/UserRealm/{1}?api-version=1.0";

	private const string GraphApiEndpointProd = "graph.windows.net";

	private const string ClientId = "d3590ed6-52b3-4102-aeff-aad2292ab01c";

	private const int BatchSize = 10;

	private const int MaxRetryCount = 5;

	private const int RequestTimeOut = 180000;

	private readonly Uri localSiteUrl;

	private string tenantId;

	private string authEndpoint;

	private string graphApiEndpoint;

	private readonly Dictionary<string, string> sidToCloudUserPrincipalNameCache;

	private readonly Dictionary<string, string> cloudUserPrincipalNameToSidCache;

	private readonly Dictionary<string, string> sidToNTAccountCache;

	private readonly Dictionary<string, string> ntAccountToSidCache;

	private UserCredential userCredential;

	private string accessToken;

	internal string TenantId
	{
		get
		{
			if (userCredential != null)
			{
				if (userCredential.DomainName == null)
				{
					string userRealm = GetUserRealm(userCredential.UserName);
					userCredential.DomainName = userRealm;
				}
				return userCredential.DomainName;
			}
			if (tenantId == null)
			{
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				CommonUtilities.ConfirmNotNull(local, "securityTokenServiceManager");
				string nameIdentifier = local.NameIdentifier;
				CommonUtilities.ConfirmNotNull(nameIdentifier, "nameIdentifier");
				string[] array = nameIdentifier.Split('@');
				tenantId = array[1];
			}
			return tenantId;
		}
	}

	internal string GraphApiEndpoint
	{
		get
		{
			if (graphApiEndpoint == null)
			{
				graphApiEndpoint = "graph.windows.net";
				SPFarm local = SPFarm.Local;
				if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
				{
					TaxonomyGroupsReplicationTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<TaxonomyGroupsReplicationTimerJobDefinition>("Taxonomy Groups Replication");
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null && !string.IsNullOrEmpty(value.GraphApiEndpoint))
					{
						graphApiEndpoint = value.GraphApiEndpoint;
					}
				}
			}
			return graphApiEndpoint;
		}
	}

	internal string AuthEndpoint
	{
		get
		{
			if (string.IsNullOrEmpty(authEndpoint))
			{
				return "login.microsoftonline.com";
			}
			return authEndpoint;
		}
	}

	private string AccessToken
	{
		get
		{
			if (accessToken == null)
			{
				accessToken = GetBearerTokenForUserAuthentication();
			}
			return accessToken;
		}
	}

	internal TaxonomyUserPrincipalNameMapper(Uri localSiteUrl, UserCredential userCred = null, string authEndpoint = null, string graphApiEndpoint = null)
	{
		this.localSiteUrl = localSiteUrl;
		sidToCloudUserPrincipalNameCache = new Dictionary<string, string>();
		cloudUserPrincipalNameToSidCache = new Dictionary<string, string>();
		sidToNTAccountCache = new Dictionary<string, string>();
		ntAccountToSidCache = new Dictionary<string, string>();
		userCredential = userCred;
		this.authEndpoint = authEndpoint;
		this.graphApiEndpoint = graphApiEndpoint;
	}

	private string TryConvertSidToNtAccount(string sid)
	{
		if (string.IsNullOrEmpty(sid))
		{
			return null;
		}
		if (sidToNTAccountCache.TryGetValue(sid, out var value))
		{
			return value;
		}
		try
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(sid);
			IdentityReference identityReference = securityIdentifier.Translate(typeof(NTAccount));
			sidToNTAccountCache[sid] = identityReference.Value;
			ntAccountToSidCache[identityReference.Value] = sid;
			return identityReference.Value;
		}
		catch (Exception ex)
		{
			if (!(ex is IdentityNotMappedException))
			{
				ULS.SendExceptionTag(18994380u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Taxonomy ID mapping: get unexpected exception");
			}
			sidToNTAccountCache[sid] = null;
			return null;
		}
	}

	private string TryConvertNTAccountToSid(string account)
	{
		if (string.IsNullOrEmpty(account))
		{
			return null;
		}
		if (ntAccountToSidCache.TryGetValue(account, out var value))
		{
			return value;
		}
		try
		{
			NTAccount nTAccount = new NTAccount(account);
			IdentityReference identityReference = nTAccount.Translate(typeof(SecurityIdentifier));
			ntAccountToSidCache[account] = identityReference.Value;
			sidToNTAccountCache[identityReference.Value] = account;
			return identityReference.Value;
		}
		catch (Exception ex)
		{
			if (!(ex is IdentityNotMappedException))
			{
				ULS.SendExceptionTag(18994381u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Taxonomy ID mapping: get unexpected exception");
			}
			ntAccountToSidCache[account] = null;
			return null;
		}
	}

	private HttpWebResponse MakeHttpGetRequest(Uri uri)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(18994382u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy Id mapping: making http call");
		HttpWebResponse httpWebResponse = null;
		ICredentials credentials = null;
		if (userCredential == null)
		{
			SPSite val2 = new SPSite(localSiteUrl.AbsoluteUri);
			try
			{
				SPServiceContextScope val3 = new SPServiceContextScope(SPServiceContext.GetContext(val2));
				try
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		try
		{
			return Get(uri, delegate(HttpWebRequest request)
			{
				request.PreAuthenticate = true;
				if (credentials != null)
				{
					request.Credentials = credentials;
					request.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
				}
				else
				{
					request.Headers.Add(HttpRequestHeader.Authorization, string.Format(CultureInfo.InvariantCulture, "Bearer {0}", new object[1] { AccessToken }));
				}
			});
		}
		catch (WebException ex)
		{
			TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_IdMappingException", ex);
			ULS.SendTraceTag(18994383u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy id mapping: exception in making http request to AAD Graph API: {0}.", ex);
			if (ex.Response is HttpWebResponse httpWebResponse2)
			{
				Stream responseStream = httpWebResponse2.GetResponseStream();
				if (responseStream != null && responseStream.CanRead)
				{
					using StreamReader streamReader = new StreamReader(responseStream);
					ULS.SendTraceTag(18994384u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy id mapping: response of AAD Graph API call: {0}\n{1}", uri, streamReader.ReadToEnd());
				}
			}
			throw;
		}
	}

	private string GetBearerTokenForUserAuthentication()
	{
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/{1}/oauth2/token", new object[2] { AuthEndpoint, TenantId }));
		IntPtr intPtr = IntPtr.Zero;
		string value;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(userCredential.Password);
			value = Marshal.PtrToStringAuto(intPtr);
		}
		finally
		{
			Marshal.ZeroFreeBSTR(intPtr);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("resource", string.Format(CultureInfo.InvariantCulture, "https://{0}", new object[1] { GraphApiEndpoint }));
		dictionary.Add("client_id", "d3590ed6-52b3-4102-aeff-aad2292ab01c");
		dictionary.Add("grant_type", "password");
		dictionary.Add("username", userCredential.UserName);
		dictionary.Add("scope", "openid");
		dictionary.Add("password", value);
		Dictionary<string, string> source = dictionary;
		string data = string.Join("&", source.Select((KeyValuePair<string, string> keyValuePair) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
		{
			keyValuePair.Key,
			HttpUtility.UrlEncode(keyValuePair.Value)
		})));
		HttpWebResponse response = Post(uri, delegate(HttpWebRequest request)
		{
			request.ContentType = "application/x-www-form-urlencoded";
		}, data);
		if (userCredential.Password != null)
		{
			userCredential.Password.Clear();
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, string> dictionary2 = javaScriptSerializer.Deserialize<Dictionary<string, string>>(GetTextFromResponse(response));
		dictionary2.TryGetValue("access_token", out var value2);
		userCredential.Verified = true;
		return value2;
	}

	private string GetUserRealm(string username)
	{
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/common/UserRealm/{1}?api-version=1.0", new object[2] { AuthEndpoint, username }));
		HttpWebResponse response = Get(uri, delegate(HttpWebRequest request)
		{
			request.Accept = "application/json";
		});
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, string> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, string>>(GetTextFromResponse(response));
		dictionary.TryGetValue("domain_name", out var value);
		return value;
	}

	private HttpWebResponse Get(Uri uri, Action<HttpWebRequest> requestHandler)
	{
		HttpWebResponse response = null;
		try
		{
			RunWithRetries<WebException>(5, delegate
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
				CommonUtilities.ConfirmNotNull(httpWebRequest, "request");
				httpWebRequest.Method = "GET";
				httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
				httpWebRequest.Timeout = 180000;
				requestHandler(httpWebRequest);
				response = (HttpWebResponse)httpWebRequest.GetResponse();
				CommonUtilities.ConfirmNotNull(response, "response");
			});
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19256350u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Taxonomy id mapping: exception while request(GET): {0}", uri);
			throw;
		}
		return response;
	}

	private HttpWebResponse Post(Uri uri, Action<HttpWebRequest> requestHandler, string data)
	{
		HttpWebResponse response = null;
		try
		{
			RunWithRetries<WebException>(5, delegate
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
				CommonUtilities.ConfirmNotNull(httpWebRequest, "request");
				httpWebRequest.Method = "POST";
				httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString());
				httpWebRequest.Timeout = 180000;
				requestHandler(httpWebRequest);
				byte[] bytes = Encoding.UTF8.GetBytes(data);
				httpWebRequest.ContentLength = bytes.Length;
				using (Stream stream = httpWebRequest.GetRequestStream())
				{
					stream.Write(bytes, 0, bytes.Length);
					stream.Flush();
				}
				response = (HttpWebResponse)httpWebRequest.GetResponse();
				CommonUtilities.ConfirmNotNull(response, "response");
			});
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19256351u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Taxonomy id mapping: exception while request(POST): {0}", uri);
			throw;
		}
		return response;
	}

	private static string GetTextFromResponse(HttpWebResponse response)
	{
		Stream stream = null;
		try
		{
			stream = response.GetResponseStream();
			using StreamReader streamReader = new StreamReader(stream);
			stream = null;
			return streamReader.ReadToEnd();
		}
		finally
		{
			stream?.Dispose();
		}
	}

	private void RunWithRetries<T>(int maxAttempts, Action codeToRunWithRetries, int sleepInterval = 0) where T : Exception
	{
		int num = 0;
		checked
		{
			while (num < maxAttempts)
			{
				try
				{
					codeToRunWithRetries();
					break;
				}
				catch (Exception ex)
				{
					if (ex is T)
					{
						num++;
						if (num == maxAttempts)
						{
							throw;
						}
						Thread.Sleep(sleepInterval);
						if (sleepInterval * 2 < 1800000)
						{
							sleepInterval *= 2;
						}
						continue;
					}
					throw;
				}
			}
		}
	}

	internal override Dictionary<string, string> GetMappedUserPrincipalNamesInCloud(IEnumerable<string> onPremisesPrincipalNames)
	{
		DateTime utcNow = DateTime.UtcNow;
		Dictionary<string, string> results = new Dictionary<string, string>();
		Dictionary<string, string> currentBatch = new Dictionary<string, string>();
		Action action = delegate
		{
			RequestCloudUserPrincipalNamesFromSidsAndPutInCache(currentBatch.Values);
			foreach (KeyValuePair<string, string> item in currentBatch)
			{
				results[item.Key] = sidToCloudUserPrincipalNameCache[item.Value];
			}
			currentBatch.Clear();
		};
		foreach (string onPremisesPrincipalName in onPremisesPrincipalNames)
		{
			if (string.IsNullOrEmpty(onPremisesPrincipalName))
			{
				continue;
			}
			string text = TryConvertNTAccountToSid(TrimClaim(onPremisesPrincipalName));
			if (text == null)
			{
				results[onPremisesPrincipalName] = null;
				continue;
			}
			if (sidToCloudUserPrincipalNameCache.TryGetValue(text, out var value))
			{
				results[onPremisesPrincipalName] = value;
				continue;
			}
			currentBatch[onPremisesPrincipalName] = text;
			if (currentBatch.Count >= 10)
			{
				action();
			}
		}
		if (currentBatch.Count > 0)
		{
			action();
		}
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_IdMappingUserCountOfOnPrem", new Dictionary<string, object>
		{
			{ "userCount", results.Count },
			{
				"mappedUserCount",
				results.Count((KeyValuePair<string, string> keyValuePair) => !string.IsNullOrEmpty(keyValuePair.Value))
			}
		}, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		return results;
	}

	private void RequestCloudUserPrincipalNamesFromSidsAndPutInCache(ICollection<string> sids)
	{
		IEnumerable<string> values = sids.Select((string sid) => string.Format(CultureInfo.InvariantCulture, "onPremisesSecurityIdentifier eq '{0}'", new object[1] { sid }));
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/{1}/users/?$filter={2}&api-version=1.6&$top={3}", GraphApiEndpoint, TenantId, string.Join(" or ", values), 10));
		foreach (string sid in sids)
		{
			sidToCloudUserPrincipalNameCache[sid] = null;
		}
		using HttpWebResponse httpWebResponse = MakeHttpGetRequest(uri);
		using Stream stream = httpWebResponse.GetResponseStream();
		CommonUtilities.ConfirmNotNull(stream, "stream");
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(AADUserCollection));
		CommonUtilities.ConfirmNotNull(dataContractJsonSerializer, "serializer");
		AADUserCollection aADUserCollection;
		try
		{
			aADUserCollection = dataContractJsonSerializer.ReadObject(stream) as AADUserCollection;
		}
		catch (SerializationException)
		{
			aADUserCollection = null;
		}
		if (aADUserCollection != null && aADUserCollection.Users != null)
		{
			ULS.SendTraceTag(18994385u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy id mapping: mapped {0}/{1} users from onPremisesSecurityIdentifier to cloud user principal name", aADUserCollection.Users.Length, sids.Count);
			AADUser[] users = aADUserCollection.Users;
			foreach (AADUser aADUser in users)
			{
				sidToCloudUserPrincipalNameCache[aADUser.OnPremisesSecurityIdentifier] = aADUser.UserPrincipalName;
			}
		}
		else
		{
			ULS.SendTraceTag(18994386u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy ID mapping: bad response: {0}", uri);
		}
	}

	internal override Dictionary<string, string> GetMappedPrincipalNamesInOnPremises(IEnumerable<string> cloudUserPrincipalNames)
	{
		DateTime utcNow = DateTime.UtcNow;
		Dictionary<string, string> results = new Dictionary<string, string>();
		Dictionary<string, string> currentBatch = new Dictionary<string, string>();
		Action action = delegate
		{
			RequestSidsFromCloudUserPrincipalNamesAndPutInCache(currentBatch.Values);
			foreach (KeyValuePair<string, string> item in currentBatch)
			{
				string text2 = cloudUserPrincipalNameToSidCache[item.Value];
				if (!string.IsNullOrEmpty(text2))
				{
					results[item.Key] = TryConvertSidToNtAccount(text2);
				}
				else
				{
					results[item.Key] = null;
				}
			}
			currentBatch.Clear();
		};
		foreach (string cloudUserPrincipalName in cloudUserPrincipalNames)
		{
			if (string.IsNullOrEmpty(cloudUserPrincipalName))
			{
				continue;
			}
			string text = TrimClaim(cloudUserPrincipalName);
			if (cloudUserPrincipalNameToSidCache.TryGetValue(text, out var value))
			{
				if (!string.IsNullOrEmpty(value))
				{
					results[cloudUserPrincipalName] = TryConvertSidToNtAccount(value);
				}
				else
				{
					results[cloudUserPrincipalName] = null;
				}
				continue;
			}
			value = TryConvertNTAccountToSid(text);
			if (!string.IsNullOrEmpty(value))
			{
				cloudUserPrincipalNameToSidCache[text] = value;
				results[cloudUserPrincipalName] = TryConvertSidToNtAccount(value);
				continue;
			}
			currentBatch[cloudUserPrincipalName] = text;
			if (currentBatch.Count >= 10)
			{
				action();
			}
		}
		if (currentBatch.Count > 0)
		{
			action();
		}
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_IdMappingUserCountOfCloud", new Dictionary<string, object>
		{
			{ "userCount", results.Count },
			{
				"mappedUserCount",
				results.Count((KeyValuePair<string, string> keyValuePair) => !string.IsNullOrEmpty(keyValuePair.Value))
			}
		}, (DateTime.UtcNow - utcNow).TotalMilliseconds);
		return results;
	}

	private void RequestSidsFromCloudUserPrincipalNamesAndPutInCache(ICollection<string> cloudUserPrincipalNames)
	{
		IEnumerable<string> values = cloudUserPrincipalNames.Select((string name) => string.Format(CultureInfo.InvariantCulture, "userPrincipalName eq '{0}'", new object[1] { name }));
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/{1}/users/?$filter={2}&api-version=1.6&$top={3}", GraphApiEndpoint, TenantId, string.Join(" or ", values), 10));
		foreach (string cloudUserPrincipalName in cloudUserPrincipalNames)
		{
			cloudUserPrincipalNameToSidCache[cloudUserPrincipalName] = null;
		}
		using HttpWebResponse httpWebResponse = MakeHttpGetRequest(uri);
		using Stream stream = httpWebResponse.GetResponseStream();
		CommonUtilities.ConfirmNotNull(stream, "stream");
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(AADUserCollection));
		CommonUtilities.ConfirmNotNull(dataContractJsonSerializer, "serializer");
		AADUserCollection aADUserCollection;
		try
		{
			aADUserCollection = dataContractJsonSerializer.ReadObject(stream) as AADUserCollection;
		}
		catch (SerializationException)
		{
			aADUserCollection = null;
		}
		if (aADUserCollection != null && aADUserCollection.Users != null)
		{
			ULS.SendTraceTag(18994387u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy id mapping: mapped {0}/{1} users from cloud user principal name to onPremisesSecurityIentifier", aADUserCollection.Users.Length, cloudUserPrincipalNames.Count);
			AADUser[] users = aADUserCollection.Users;
			foreach (AADUser aADUser in users)
			{
				if (!string.IsNullOrEmpty(aADUser.OnPremisesSecurityIdentifier))
				{
					cloudUserPrincipalNameToSidCache[aADUser.UserPrincipalName] = aADUser.OnPremisesSecurityIdentifier;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(18994388u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy ID mapping: bad response: {0}", uri);
		}
	}
}
