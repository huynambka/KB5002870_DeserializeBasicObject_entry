using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Web;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class ManagementService
{
	private const int DB_FRIENDLY_NAME_MAX_LENGTH = 1024;

	private const string VS_CACHE_NAME = "VirtualServerNamesCache";

	private const int VS_CACHE_ITEM_EXPIRE_DURATION_IN_MINUTES = 5;

	private RestClient restClient;

	private Uri managementEndPoint;

	private string userId;

	private static readonly IInMemoryCache<string> vsNameCache = new InMemoryCache<string>("VirtualServerNamesCache", new NameValueCollection());

	public ManagementService(Uri clusterUri)
	{
		managementEndPoint = ClusterMapper.GetEndpoint(clusterUri, ClusterEndpoint.Management);
		userId = ServerPool.UserId;
		restClient = new RestClient(ServerPool.ClientCertificateThumbprint);
	}

	public DatabaseDescription CreateDatabase(string vsName, string databaseName, string dbFriendlyName, bool isReadOnly)
	{
		UriBuilder uriBuilder = ComposeCreateDatabaseUri(vsName, databaseName, dbFriendlyName, userId, null, isTempDb: true, ASDatabaseType.Ephemeral.ToString(), isReadOnly, null, null, 0L, Microsoft.AnalysisServices.Streaming.ServerPool.ServiceId.ToString("N"), 0);
		Func<Uri, DatabaseDescription> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreatePutRequest(uri);
			return AzureHttpUtility.GetResponse<DatabaseDescription>(request);
		};
		DatabaseDescription databaseDescription = restClient.HandleRequest(func, uriBuilder.Uri, "Failed to create database");
		if (databaseDescription == null)
		{
			throw new BIAzureOperationException("Failed to create database.");
		}
		return databaseDescription;
	}

	public string GetStreamedDatabaseAccessToken(string vsName, string databaseName, IIdentity user, BIServiceType serviceType, DatabaseAccess accessType)
	{
		UriBuilder uriBuilder = ComposeGetDatabaseAccessTokenUri(vsName, databaseName, user, serviceType, accessType);
		Func<Uri, string> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreatePostRequest(uri);
			return AzureHttpUtility.GetResponse<string>(request);
		};
		string text = restClient.HandleRequest(func, uriBuilder.Uri, "Failed to issue streamed DB access token");
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new BIAzureOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to issue streamed DB access token."));
		}
		ServerPool.Diagnostics.LogInformation("Successfully retrieved ASDB access token. VS={0}, DB={1}, Service Type={2}, Access={3}", vsName, databaseName, Enum.Format(typeof(BIServiceType), serviceType, "F"), Enum.Format(typeof(DatabaseAccess), accessType, "F"));
		return text;
	}

	public bool TryGetStreamedDatabaseAccessToken(string vsName, string databaseName, IIdentity user, BIServiceType serviceType, DatabaseAccess accessType, out string asdbAccessToken)
	{
		asdbAccessToken = null;
		try
		{
			asdbAccessToken = GetStreamedDatabaseAccessToken(vsName, databaseName, user, serviceType, accessType);
			return true;
		}
		catch (BIAzureOperationException ex)
		{
			ServerPool.Diagnostics.LogWarning("Failed to retrieve ASDB access token. VS={0}, DB={1}, Service Type={2}, Access={3}. {4}", vsName, databaseName, Enum.Format(typeof(BIServiceType), serviceType, "F"), Enum.Format(typeof(DatabaseAccess), accessType, "F"), ex);
			return false;
		}
	}

	public DatabaseDescription ResolveDatabase(string vsName, string databaseName)
	{
		UriBuilder databaseUri = GetDatabaseUri(vsName, databaseName);
		Func<Uri, DatabaseDescription> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreateGetRequest(uri);
			return AzureHttpUtility.GetResponse<DatabaseDescription>(request);
		};
		return restClient.HandleRequest(func, databaseUri.Uri, "Failed to resolve database");
	}

	public bool DeleteDatabase(string vsName, string databaseName, bool forceDelete)
	{
		UriBuilder databaseUri = GetDatabaseUri(vsName, databaseName);
		Func<Uri, bool> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreateDeleteRequest(ComposeDeleteDatabaseUri(uri, forceDelete).Uri);
			return AzureHttpUtility.ValidateResponse(request);
		};
		return restClient.HandleRequest(func, databaseUri.Uri, "Failed to Delete database");
	}

	public DatabaseDescription CloneDatabase(string vsName, string sourceDbName, string databaseName, bool isReadOnly)
	{
		UriBuilder uriBuilder = ComposeCreateDatabaseUri(vsName, databaseName, null, userId, sourceDbName, isTempDb: true, ASDatabaseType.Ephemeral.ToString(), isReadOnly, null, null, 0L, Microsoft.AnalysisServices.Streaming.ServerPool.ServiceId.ToString("N"), 0);
		Func<Uri, DatabaseDescription> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreatePutRequest(uri);
			return AzureHttpUtility.GetResponse<DatabaseDescription>(request);
		};
		DatabaseDescription databaseDescription = restClient.HandleRequest(func, uriBuilder.Uri, "Failed to clone database");
		if (databaseDescription == null)
		{
			throw new BIAzureOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to clone database."));
		}
		return databaseDescription;
	}

	public string GetVsForTenant(string tenant)
	{
		UriBuilder uriBuilder = ComposeCreateVsUri(tenant, VSNameGenerationMethod.BySubscriptionAndAuthority.ToString());
		Func<Uri, string> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreatePutRequest(uri);
			return AzureHttpUtility.GetResponse<string>(request);
		};
		return vsNameCache.AddOrGetExisting(tenant, () => restClient.HandleRequest(func, uriBuilder.Uri, "Failed to retrieve VS Name", ignoreBadRequest: false), TimeSpan.FromMinutes(5.0));
	}

	public DatabaseLicensingRequirements GetDbLicensingRequirements(string vsName, string databaseName, uint algorithmId, byte[] algorithmParams)
	{
		UriBuilder uriBuilder = ComposeGetLicensingRequirementsUri(vsName, databaseName, algorithmId, algorithmParams);
		Func<Uri, DatabaseLicensingRequirements> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreateGetRequest(uri);
			return AzureHttpUtility.GetResponse<DatabaseLicensingRequirements>(request);
		};
		return restClient.HandleRequest(func, uriBuilder.Uri, "Failed to retrieve Licensing Requirements", ignoreBadRequest: false);
	}

	public bool GetIsUserLicensedLargeWorkbooks(string tenantId, string puid)
	{
		UriBuilder uriBuilder = ComposeIsUserLicensedLargeWorkbooksUri(tenantId, puid);
		Func<Uri, bool> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreateGetRequest(uri);
			return AzureHttpUtility.GetResponse<bool>(request);
		};
		return restClient.HandleRequest(func, uriBuilder.Uri, string.Format(CultureInfo.InvariantCulture, "Failed to query whether the user is entitled to PowerBI. TenantID={0}, PUID={1}", new object[2] { tenantId, puid }));
	}

	public UserInfoResult GetUserInfo(string tenantId, string puid)
	{
		UriBuilder uriBuilder = ComposeGetUserInfoUri(tenantId, puid);
		Func<Uri, UserInfoResult> func = delegate(Uri uri)
		{
			HttpWebRequest request = restClient.CreateGetRequest(uri);
			return AzureHttpUtility.GetResponse<UserInfoResult>(request);
		};
		return restClient.HandleRequest(func, uriBuilder.Uri, string.Format(CultureInfo.InvariantCulture, "Failed to get the user information. TenantID={0}", new object[1] { tenantId }), ignoreBadRequest: false);
	}

	private UriBuilder ComposeCreateDatabaseUri(string vsName, string dbName, string dbFriendlyName, string adminId, string sourceDb, bool isTempDb, string dbType, bool isReadOnly, string replicationStrategy, string streamHash, long sizeHint, string serviceId, int epoch)
	{
		UriBuilder databaseUri = GetDatabaseUri(vsName, dbName);
		databaseUri.Query = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(dbFriendlyName))
		{
			if (dbFriendlyName.Length > 1024)
			{
				dbFriendlyName = dbFriendlyName.Substring(0, 1024);
			}
			dictionary.Add("dbFriendlyName", HttpUtility.UrlEncode(dbFriendlyName));
		}
		if (!string.IsNullOrEmpty(adminId))
		{
			dictionary.Add("adminid", HttpUtility.UrlEncode(adminId));
		}
		if (!string.IsNullOrEmpty(sourceDb))
		{
			dictionary.Add("sourcedb", HttpUtility.UrlEncode(sourceDb));
		}
		if (isTempDb)
		{
			dictionary.Add("istempdb", "true");
		}
		if (!string.IsNullOrEmpty(dbType))
		{
			dictionary.Add("dbType", HttpUtility.UrlEncode(dbType));
		}
		if (isReadOnly)
		{
			dictionary.Add("isreadonly", "true");
		}
		if (!string.IsNullOrEmpty(replicationStrategy))
		{
			dictionary.Add("replicationstrategy", HttpUtility.UrlEncode(replicationStrategy));
		}
		if (!string.IsNullOrEmpty(streamHash))
		{
			dictionary.Add("streamhash", HttpUtility.UrlEncode(streamHash));
		}
		if (sizeHint != 0)
		{
			dictionary.Add("sizehint", sizeHint.ToString());
		}
		if (!string.IsNullOrEmpty(serviceId))
		{
			dictionary.Add("serviceid", HttpUtility.UrlEncode(serviceId));
			dictionary.Add("epoch", epoch.ToString());
		}
		if (dictionary.Any())
		{
			databaseUri.Query = string.Join("&", dictionary.Select((KeyValuePair<string, string> kvp) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { kvp.Key, kvp.Value })));
		}
		return databaseUri;
	}

	private UriBuilder ComposeGetDatabaseAccessTokenUri(string vsName, string dbName, IIdentity user, BIServiceType serviceType, DatabaseAccess accessType)
	{
		UriBuilder dataBaseAccessTokenUri = GetDataBaseAccessTokenUri(vsName, dbName);
		dataBaseAccessTokenUri.Query = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (user != null && !string.IsNullOrWhiteSpace(user.Name))
		{
			dictionary.Add("user", HttpUtility.UrlEncode(user.Name));
		}
		dictionary.Add("servicetype", HttpUtility.UrlEncode(Enum.Format(typeof(BIServiceType), serviceType, "D")));
		string name = Enum.GetName(typeof(DatabaseAccess), accessType);
		if (!string.IsNullOrWhiteSpace(name))
		{
			dictionary.Add("access", HttpUtility.UrlEncode(name));
		}
		if (dictionary.Any())
		{
			dataBaseAccessTokenUri.Query = string.Join("&", dictionary.Select((KeyValuePair<string, string> kvp) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { kvp.Key, kvp.Value })));
		}
		return dataBaseAccessTokenUri;
	}

	private UriBuilder ComposeDeleteDatabaseUri(Uri uri, bool forceDelete)
	{
		UriBuilder uriBuilder = new UriBuilder(uri);
		if (forceDelete)
		{
			uriBuilder.Query = "Type=ForceDelete";
		}
		else
		{
			uriBuilder.Query = "Type=PendingDelete";
		}
		return uriBuilder;
	}

	private UriBuilder GetDatabaseUri(string vsName, string dbName)
	{
		UriBuilder uriBuilder = new UriBuilder(managementEndPoint);
		uriBuilder.Path += string.Format(CultureInfo.InvariantCulture, "/databases/{0}/{1}", new object[2]
		{
			HttpUtility.UrlEncode(vsName),
			HttpUtility.UrlEncode(dbName)
		});
		return uriBuilder;
	}

	private UriBuilder GetDataBaseAccessTokenUri(string vsName, string dbName)
	{
		UriBuilder uriBuilder = new UriBuilder(managementEndPoint);
		uriBuilder.Path += string.Format(CultureInfo.InvariantCulture, "/databases/{0}/{1}/asdb_access_token", new object[2]
		{
			HttpUtility.UrlEncode(vsName),
			HttpUtility.UrlEncode(dbName)
		});
		return uriBuilder;
	}

	private UriBuilder ComposeCreateVsUri(string tenant, string options)
	{
		UriBuilder uriBuilder = new UriBuilder(managementEndPoint);
		uriBuilder.Path += string.Format(CultureInfo.InvariantCulture, "/virtualservers?subscriptionid={0}&options={1}", new object[2]
		{
			HttpUtility.UrlEncode(tenant),
			HttpUtility.UrlEncode(options)
		});
		return uriBuilder;
	}

	private UriBuilder ComposeGetLicensingRequirementsUri(string vsName, string dbName, uint algorithmId, byte[] algorithmParams)
	{
		UriBuilder uriBuilder = new UriBuilder(managementEndPoint);
		uriBuilder.Path += string.Format(CultureInfo.InvariantCulture, "/databases/{0}/{1}/licensing/", new object[2]
		{
			HttpUtility.UrlEncode(vsName),
			HttpUtility.UrlEncode(dbName)
		});
		uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "algorithmId={0}", new object[1] { HttpUtility.UrlEncode(algorithmId.ToString()) });
		if (algorithmParams != null)
		{
			uriBuilder.Query += string.Format(CultureInfo.InvariantCulture, "&algorithmParams={0}", new object[1] { HttpUtility.UrlEncode(Convert.ToBase64String(algorithmParams)) });
		}
		return uriBuilder;
	}

	private UriBuilder ComposeIsUserLicensedLargeWorkbooksUri(string tenantId, string puid)
	{
		UriBuilder uriBuilder = new UriBuilder(managementEndPoint);
		uriBuilder.Path += string.Format(CultureInfo.InvariantCulture, "/licensing/largeworkbooks/{0}/{1}", new object[2]
		{
			HttpUtility.UrlEncode(tenantId),
			HttpUtility.UrlEncode(puid)
		});
		return uriBuilder;
	}

	private UriBuilder ComposeGetUserInfoUri(string tenantId, string puid)
	{
		UriBuilder uriBuilder = new UriBuilder(managementEndPoint);
		uriBuilder.Path += string.Format(CultureInfo.InvariantCulture, "/users/{0}/{1}", new object[2]
		{
			HttpUtility.UrlEncode(tenantId),
			HttpUtility.UrlEncode(puid)
		});
		return uriBuilder;
	}
}
