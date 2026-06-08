using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class ASAzureUtility
{
	[DataContract]
	private class NameResolutionRequest
	{
		[DataMember(Name = "serverName")]
		public string ServerName { get; set; }
	}

	[DataContract]
	private class NameResolutionResult
	{
		[DataMember(Name = "clusterFQDN")]
		public string ClusterFqdn { get; set; }
	}

	internal class ClustersCache
	{
		private const string AppDomainClusterCacheLockName = "MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE_USAGE_LOCK";

		private const string AsDataSourceClusterUrisCacheKey = "MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE";

		internal static void AddCluster(Uri dataSourceUri, string asAzureServerName, Uri clusterUri)
		{
			lock (GetAppDomainLock("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE_USAGE_LOCK"))
			{
				string key = getKey(dataSourceUri, asAzureServerName);
				if (AppDomain.CurrentDomain.GetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE") == null)
				{
					AppDomain.CurrentDomain.SetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE", new Dictionary<string, Uri>());
				}
				((Dictionary<string, Uri>)AppDomain.CurrentDomain.GetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE"))[key] = clusterUri;
			}
		}

		internal static Uri GetCluster(Uri dataSourceUri, string asAzureServerName)
		{
			lock (GetAppDomainLock("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE_USAGE_LOCK"))
			{
				string key = getKey(dataSourceUri, asAzureServerName);
				Dictionary<string, Uri> dictionary = (Dictionary<string, Uri>)AppDomain.CurrentDomain.GetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE");
				return (dictionary == null) ? null : (dictionary.ContainsKey(key) ? dictionary[key] : null);
			}
		}

		internal static void Invalidate()
		{
			lock (GetAppDomainLock("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE_USAGE_LOCK"))
			{
				((Dictionary<string, Uri>)AppDomain.CurrentDomain.GetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_DATA_SOURCE_CLUSTER_URIS_CACHE"))?.Clear();
			}
		}

		private static string getKey(Uri dataSourceUri, string asAzureServerName)
		{
			return $"{dataSourceUri} + {asAzureServerName}";
		}
	}

	private const string AsAzureProtocolScheme = "asazure://";

	private const string HttpAuthorizationHeaderName = "Authorization";

	private const string HttpAuthenticationBearerSchemeName = "Bearer";

	private const string XmlaExecutionUriPath = "/webapi/xmla";

	private const string NameResolutionUriPath = "/webapi/clusterResolve";

	private static readonly object getAppDomainLockObj = new object();

	internal static bool IsAsAzureInstance(string dataSourceUri)
	{
		return dataSourceUri?.StartsWith("asazure://", StringComparison.InvariantCultureIgnoreCase) ?? false;
	}

	internal static bool DataSourceUriWithOnlyServerName(string dataSourceUri, out string serverName)
	{
		Uri uri = new Uri(dataSourceUri);
		if (string.IsNullOrEmpty(uri.AbsolutePath) || !uri.AbsolutePath.StartsWith("/") || uri.AbsolutePath.Length == 1 || uri.AbsolutePath.IndexOf("/", 1, StringComparison.InvariantCulture) != -1)
		{
			serverName = null;
			return false;
		}
		serverName = uri.AbsolutePath.Substring(1);
		return true;
	}

	internal static string ConstructAsAzureSecureServerConnUri(string dataSourceUri)
	{
		UriBuilder uriBuilder = new UriBuilder(dataSourceUri);
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		uriBuilder.Path = "/webapi/xmla";
		return uriBuilder.ToString();
	}

	internal static Uri ResolveActualClusterUri(Uri dataSourceUri, string asAzureServerName, string bearerAuthToken, ref TimeoutUtils.TimeLeft timeLeft, TimeoutUtils.OnTimoutAction timeoutAction)
	{
		Uri cluster = ClustersCache.GetCluster(dataSourceUri, asAzureServerName);
		if (cluster != null)
		{
			return cluster;
		}
		using (new TimeoutUtils.TimeRestrictedMonitor(timeLeft, timeoutAction))
		{
			UriBuilder uriBuilder = new UriBuilder(dataSourceUri);
			uriBuilder.Path = "/webapi/clusterResolve";
			Uri uri = uriBuilder.Uri;
			NameResolutionRequest nameResolutionRequest = new NameResolutionRequest();
			nameResolutionRequest.ServerName = asAzureServerName;
			NameResolutionRequest requestObject = nameResolutionRequest;
			NameResolutionResult nameResolutionResult = PostHttpJsonData<NameResolutionRequest, NameResolutionResult>(uri, requestObject, bearerAuthToken, timeLeft.TimeMs);
			UriBuilder uriBuilder2 = new UriBuilder(dataSourceUri);
			uriBuilder2.Host = nameResolutionResult.ClusterFqdn;
			cluster = uriBuilder2.Uri;
			ClustersCache.AddCluster(dataSourceUri, asAzureServerName, cluster);
			return cluster;
		}
	}

	internal static TResult PostHttpJsonData<TRequest, TResult>(Uri uri, TRequest requestObject, string bearerAuthToken, int timeoutMs)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.Method = "POST";
		httpWebRequest.Timeout = timeoutMs;
		using (Stream stream = httpWebRequest.GetRequestStream())
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(TRequest));
			dataContractJsonSerializer.WriteObject(stream, requestObject);
		}
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		using Stream stream2 = httpWebResponse.GetResponseStream();
		DataContractJsonSerializer dataContractJsonSerializer2 = new DataContractJsonSerializer(typeof(TResult));
		return (TResult)dataContractJsonSerializer2.ReadObject(stream2);
	}

	private static Stream GenerateStreamFromString(string str)
	{
		return new MemoryStream(Encoding.UTF8.GetBytes(str));
	}

	internal static object GetAppDomainLock(string name)
	{
		lock (getAppDomainLockObj)
		{
			object data = AppDomain.CurrentDomain.GetData(name);
			if (data == null)
			{
				AppDomain.CurrentDomain.SetData(name, new object());
			}
			return AppDomain.CurrentDomain.GetData(name);
		}
	}
}
