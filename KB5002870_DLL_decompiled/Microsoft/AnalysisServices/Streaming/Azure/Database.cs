using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class Database
{
	private const string DB_PREFIX = "O365";

	private const string TENANT_ID = "O365tenant";

	private const int CONNECTION_KEEPALIVE_TIMEOUT_MILLISECONDS = 30000;

	private const int CONNECTION_KEEPALIVE_INTERVAL_MILLISECONDS = 1000;

	private const string DATABASE_ID_QUERY_PARAM = "dbid";

	private Guid serviceID;

	private string fullyQualifiedDatabaseUri;

	private string databaseId;

	public string DatabaseName { get; private set; }

	public string ServerName
	{
		get
		{
			return fullyQualifiedDatabaseUri;
		}
		set
		{
			fullyQualifiedDatabaseUri = AdjustServerName(value);
			ConfigureDatabaseServicePoints();
		}
	}

	public string TenantName { get; set; }

	public string VirtualServerName { get; private set; }

	public string FullyQualifiedDbName { get; private set; }

	public string WorkbookLocation { get; private set; }

	public Stream AbfStream { get; private set; }

	public DatabaseMoniker Moniker { get; private set; }

	public Guid ImageID { get; private set; }

	public Guid ParentImageID { get; private set; }

	public bool IsReadOnly { get; private set; }

	public bool IsClone
	{
		get
		{
			if (!(ParentImageID == Guid.Empty))
			{
				return true;
			}
			return false;
		}
	}

	public Uri ManagementEndpointHostingClusterUri { get; private set; }

	public bool UnattendedRefresh { get; private set; }

	public string DatabaseId
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(databaseId))
			{
				return databaseId;
			}
			return FullyQualifiedDbName;
		}
	}

	public Database(Guid imageID, Guid parentImageID, string workbookLocation, Stream abfStream, bool isReadOnly, string tenantName, bool isUnattendedRefresh, string virtualServerName, Uri managementEndpointUrl)
		: this(imageID, parentImageID, workbookLocation, isReadOnly, tenantName, virtualServerName, isUnattendedRefresh)
	{
		AbfStream = abfStream;
		Moniker = null;
		ManagementEndpointHostingClusterUri = managementEndpointUrl;
		DetermineManagementEndpointHostingCluster();
		ConfigureDatabaseServicePoints();
		PrepareDatabaseName();
	}

	public Database(Guid imageID, Guid parentImageID, string workbookLocation, DatabaseMoniker moniker, bool isReadOnly, string tenantName)
		: this(imageID, parentImageID, workbookLocation, isReadOnly, tenantName, moniker.VirtualServer)
	{
		AbfStream = null;
		Moniker = moniker;
		DatabaseName = moniker.DatabaseName;
		DetermineManagementEndpointHostingCluster();
		moniker.ManagementEndpointUrl = ManagementEndpointHostingClusterUri.AbsoluteUri;
		ConfigureDatabaseServicePoints();
	}

	private Database(Guid imageID, Guid parentImageID, string workbookLocation, bool isReadOnly, string tenantName, string virtualServerName = "", bool isUnattendedRefresh = false)
	{
		ValidateInputs(imageID, workbookLocation);
		ImageID = imageID;
		LogInformation("Tenant ID passed = {0}", tenantName);
		if (string.IsNullOrWhiteSpace(tenantName))
		{
			tenantName = "O365tenant";
			LogInformation("Tenant ID is empty and we are taking hard coded value. Tenant ID={0}", tenantName);
		}
		TenantName = tenantName;
		WorkbookLocation = workbookLocation;
		ServerName = string.Empty;
		FullyQualifiedDbName = string.Empty;
		VirtualServerName = virtualServerName;
		serviceID = ServerPool.ServiceId;
		ParentImageID = parentImageID;
		IsReadOnly = isReadOnly;
		UnattendedRefresh = isUnattendedRefresh;
	}

	public void SetFullyQualifiedDbName(string databaseName)
	{
		FullyQualifiedDbName = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { VirtualServerName, databaseName });
	}

	private void ValidateInputs(Guid imageID, string workbookLocation)
	{
		if (imageID == Guid.Empty)
		{
			throw new ArgumentException("image id cannot be empty guid", "ImageID");
		}
		if (string.IsNullOrWhiteSpace(workbookLocation))
		{
			throw new ArgumentException("Workbook location cannot be empty");
		}
	}

	private void PrepareDatabaseName()
	{
		PrepareVirtualServerName();
		string compressedID = GetCompressedID(string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			serviceID.ToString("N"),
			ImageID.ToString("N")
		}));
		DatabaseName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { "O365", compressedID });
	}

	private string GetCompressedID(string fileID)
	{
		using SHA256 sHA = new SHA256CryptoServiceProvider();
		byte[] array = new byte[16];
		Array.Copy(sHA.ComputeHash(Encoding.UTF8.GetBytes(fileID)), array, array.Length);
		string text = BitConverter.ToString(array);
		text = text.Replace("-", "").ToLowerInvariant();
		LogInformation("Using SHA256CryptoServiceProvider to generate hash. 128 bit hash value={0}", text);
		return text;
	}

	private void PrepareVirtualServerName()
	{
		if (Moniker != null)
		{
			LogError("PrepareVirtualServerName called on moniker-based database {0}", Moniker);
			throw new ArgumentException($"PrepareVirtualServerName cannot be called on moniker-based database");
		}
		if (!string.IsNullOrWhiteSpace(VirtualServerName))
		{
			return;
		}
		try
		{
			ManagementService managementService = new ManagementService(ManagementEndpointHostingClusterUri);
			LogInformationWithoutPII("Getting VS for tenant {0} from cluster {1}", TenantName, ManagementEndpointHostingClusterUri.AbsoluteUri);
			VirtualServerName = managementService.GetVsForTenant(TenantName);
			LogInformation("Tenant ID={0}, Virtual Server={1}", TenantName, VirtualServerName);
		}
		catch (BIAzureOperationException ex)
		{
			ServerPool.Diagnostics.LogError("Error occurred while fetching Virtual Server Name. Tenant Name={0}, Reason={1}", TenantName, ex.Message);
			throw new StreamingNativeException(ErrorCode.VirtualServerFetchFailure, string.Format(CultureInfo.InvariantCulture, "Unable to get virtual server name. ClusterUri={0}", new object[1] { ManagementEndpointHostingClusterUri }), ex.IsRetryExceeded, ex);
		}
	}

	private void LogError(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { ImageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogError(messageFormat, formatParameters);
	}

	private void DetermineManagementEndpointHostingCluster()
	{
		if (ManagementEndpointHostingClusterUri != null)
		{
			return;
		}
		try
		{
			if (UnattendedRefresh)
			{
				ManagementEndpointHostingClusterUri = ClusterMapper.GetFixedClusterForTenant(TenantName, null, ClusterEndpoint.Management);
				if (ManagementEndpointHostingClusterUri == null)
				{
					ManagementEndpointHostingClusterUri = ClusterMapper.DefaultClusterRoot;
					LogInformation("Failed to resolve hosting cluster for tenant {0} in an un-attended refresh flow - using default {1}", TenantName, ManagementEndpointHostingClusterUri);
				}
				else
				{
					LogInformation("Resolved hosting cluster {0} for tenant {1} in an un-attended refresh flow.", ManagementEndpointHostingClusterUri, TenantName);
				}
			}
			else
			{
				ManagementEndpointHostingClusterUri = ClusterMapper.GetDynamicClusterForTenant(TenantName, null, ClusterEndpoint.Management);
				LogInformation("Resolved hosting cluster {0} for tenant {1}", ManagementEndpointHostingClusterUri, TenantName);
			}
		}
		catch (BaseStreamingException ex)
		{
			ManagementEndpointHostingClusterUri = ClusterMapper.DefaultClusterRoot;
			LogError("Failed to resolve hosting cluster for tenant {0} - using default {1}. Exception: {2}", TenantName, ManagementEndpointHostingClusterUri, ex);
		}
	}

	public static void ConfigureServicePoint(Uri servicePointUri)
	{
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(servicePointUri);
		lock (servicePoint)
		{
			servicePoint.SetTcpKeepAlive(enabled: true, 30000, 1000);
		}
	}

	private void ConfigureDatabaseServicePoints()
	{
		if (!string.IsNullOrEmpty(ServerName))
		{
			Uri uri = null;
			try
			{
				uri = new Uri(ServerName);
			}
			catch (UriFormatException ex)
			{
				LogError("Database server name {0} is not a valid Uri", ServerName);
				throw ex;
			}
			LogVerbose("Configuring keep-alive on database server name {0}", uri);
			ConfigureServicePoint(uri);
		}
		if (ManagementEndpointHostingClusterUri != null)
		{
			LogInformationWithoutPII("Configuring keep-alive on database hosting cluster {0}", ManagementEndpointHostingClusterUri);
			ConfigureServicePoint(ManagementEndpointHostingClusterUri);
		}
	}

	private void LogVerbose(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { ImageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogVerbose(messageFormat, formatParameters);
	}

	private void LogInformation(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { ImageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogInformation(messageFormat, formatParameters);
	}

	private void LogInformationWithoutPII(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { ImageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogInformationWithoutPII(messageFormat, formatParameters);
	}

	private string AdjustServerName(string serverName)
	{
		if (string.IsNullOrWhiteSpace(serverName))
		{
			return serverName;
		}
		try
		{
			Uri uri = new Uri(serverName);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			StringBuilder stringBuilder = new StringBuilder();
			string[] allKeys = nameValueCollection.AllKeys;
			foreach (string text in allKeys)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (text.Equals("dbid", StringComparison.OrdinalIgnoreCase))
					{
						databaseId = HttpUtility.UrlDecode(nameValueCollection[text]);
						LogVerbose("Database Id={0}", databaseId);
					}
					else
					{
						stringBuilder.Append(text).Append("=").Append(HttpUtility.UrlEncode(nameValueCollection[text]))
							.Append("&");
					}
				}
			}
			string text2 = stringBuilder.ToString();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}?{4}", uri.Scheme, Uri.SchemeDelimiter, uri.Authority, uri.AbsolutePath, text2.TrimEnd('&'));
			}
			return serverName;
		}
		catch (UriFormatException ex)
		{
			LogError("Invalid Uri passed. Uri={0}", ex);
			return serverName;
		}
	}
}
