using System;
using System.Data.Common;
using System.Data.Odbc;
using System.IO;
using System.Net;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.Win32;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class DataConnectionService
{
	private enum DataConnectionFileType
	{
		Odc
	}

	internal const string OdbcRegistryKey = "SOFTWARE\\ODBC\\ODBC.INI\\ODBC Data Sources";

	private const string OleDbProviderKey = "Provider";

	private const string DataSourceKey = "Data Source";

	private const string OdbcDriverKey = "Driver";

	private const string OdbcDsnKey = "DSN";

	private const string WssListKey = "List";

	private const string DataModuleKey = "DataModule";

	private const string WssProviderID = "WSSList";

	private const string ExtendedPropertiesKey = "Extended Properties";

	private const string ExtendedPropertiesRegexPattern = "Extended\\s*Properties\\s*=\\s*\"(?'ExtendedProperties'.*)\"|Extended\\s*Properties\\s*=\\s*'(?'ExtendedProperties'.*)'";

	private const string ExtendedPropertiesRegexNamedGroup = "ExtendedProperties";

	private const RegexOptions RegularExpressionOptions = RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline;

	internal static DataConnectionSettings GetDataConnectionFile(Uri dataConnectionFileUrl, string visioFilePath)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		ULS.SendTraceTag(1647601523u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataConnectionService.GetDataConnectionFile");
		string odcCacheKey = dataConnectionFileUrl.ToString() + Credentials.GetCurrent().UserName;
		ODCCacheItem odcCacheItem = ODCCacheManager.Get(odcCacheKey);
		if (odcCacheItem != null)
		{
			return new DataConnectionSettings(odcCacheItem.ConnectionSettings.ConnectionString, odcCacheItem.ConnectionSettings.CommandText, odcCacheItem.ConnectionSettings.CredentialsMethod, odcCacheItem.ConnectionSettings.SecureStoreTargetApplicationId);
		}
		if (dataConnectionFileUrl.IsFile)
		{
			return null;
		}
		if (!SecurityUtility.CheckDomainCompatability(visioFilePath, dataConnectionFileUrl.ToString()))
		{
			ULS.SendTraceTag(1651927093u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Domain compatibility check for data connection file failed.");
			return null;
		}
		DataConnectionSettings dataConnectionSettings = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			try
			{
				SPSite val = new SPSite(dataConnectionFileUrl.AbsoluteUri, SecurityUtility.GetUserTokenFromClaimsIdentity(dataConnectionFileUrl));
				try
				{
					SPWeb val2 = val.OpenWeb();
					SPFile file = val2.GetFile(dataConnectionFileUrl.AbsoluteUri);
					if (!file.Exists)
					{
						ULS.SendTraceTag(1651927094u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Data connection file could not be found.");
						return;
					}
					using Stream stream = file.OpenBinaryStream();
					DataConnectionFileParser dataConnectionFileParser = CreateDataConnectionFileParser();
					dataConnectionSettings = dataConnectionFileParser.Parse(stream);
					odcCacheItem = new ODCCacheItem();
					odcCacheItem.ConnectionSettings = new DataConnectionSettings(dataConnectionSettings.ConnectionString, dataConnectionSettings.CommandText, dataConnectionSettings.CredentialsMethod, dataConnectionSettings.SecureStoreTargetApplicationId);
					ODCCacheManager.Add(odcCacheKey, odcCacheItem);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(1651927095u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Data connection file could not be found.");
			}
		});
		return dataConnectionSettings;
	}

	internal static DataConnectionSettings GetDataConnectionFile(Uri dataConnectionFileUrl)
	{
		ULS.SendTraceTag(1647601524u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataConnectionService.GetDataConnectionFile");
		WebRequest webRequest = WebRequest.Create(dataConnectionFileUrl);
		webRequest.Credentials = CredentialCache.DefaultCredentials;
		try
		{
			using WebResponse webResponse = webRequest.GetResponse();
			using Stream stream = webResponse.GetResponseStream();
			DataConnectionFileParser dataConnectionFileParser = CreateDataConnectionFileParser();
			return dataConnectionFileParser.Parse(stream);
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(909206893u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Exception while trying to open the external data connection (ODC) file: {0}", ex.ToString());
			return null;
		}
	}

	internal static DataConnectionFileParser CreateDataConnectionFileParser()
	{
		ULS.SendTraceTag(1647601525u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataConnectionService.GetDataConnectionFileParser");
		if (DetermineConnectionFileType() == DataConnectionFileType.Odc)
		{
			return new OdcFileParser();
		}
		ULS.SendTraceTag(909206889u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "We currently only support ODC data connection file besides using embedded connection string");
		throw new InvalidOperationException();
	}

	internal static bool TryGetOdbcConnectionString(string connectionString, out string odbcConnectionString)
	{
		ULS.SendTraceTag(1647601526u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataConnectionService.TryGetOdbcConnectionString");
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
		dbConnectionStringBuilder.ConnectionString = connectionString;
		if (dbConnectionStringBuilder.ContainsKey("Extended Properties"))
		{
			Regex regex = new Regex("Extended\\s*Properties\\s*=\\s*\"(?'ExtendedProperties'.*)\"|Extended\\s*Properties\\s*=\\s*'(?'ExtendedProperties'.*)'", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline);
			Match match = regex.Match(connectionString);
			if (match.Success)
			{
				string value = match.Groups["ExtendedProperties"].Value;
				if (!string.IsNullOrEmpty(value))
				{
					OdbcConnectionStringBuilder odbcConnectionStringBuilder = new OdbcConnectionStringBuilder(value);
					if ((odbcConnectionStringBuilder.ContainsKey("DSN") && !string.IsNullOrEmpty(odbcConnectionStringBuilder.Dsn)) || (odbcConnectionStringBuilder.ContainsKey("Driver") && !string.IsNullOrEmpty(odbcConnectionStringBuilder.Driver)))
					{
						odbcConnectionString = value;
						return true;
					}
				}
			}
		}
		odbcConnectionString = connectionString;
		return false;
	}

	internal static DataProviderType ParseConnectionString(string connectionString, out string providerId, out string dataSource)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1647601527u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataConnectionService.ParseConnectionString");
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
		DataProviderType val = (DataProviderType)0;
		providerId = "";
		object value = null;
		object value2 = null;
		dbConnectionStringBuilder.ConnectionString = connectionString;
		if (dbConnectionStringBuilder.TryGetValue("Data Source", out value2) && value2 != null)
		{
			dataSource = value2.ToString();
		}
		else
		{
			dataSource = null;
		}
		object value3;
		object value4;
		object value5;
		object value6;
		if (dbConnectionStringBuilder.TryGetValue("DataModule", out value) && value != null)
		{
			val = (DataProviderType)6;
			providerId = value.ToString();
		}
		else if (dbConnectionStringBuilder.TryGetValue("List", out value3))
		{
			val = (DataProviderType)5;
			providerId = "WSSList";
		}
		else if (dbConnectionStringBuilder.TryGetValue("Provider", out value4))
		{
			val = (DataProviderType)1;
			providerId = value4.ToString();
			if (TryGetOdbcConnectionString(connectionString, out var odbcConnectionString))
			{
				OdbcConnectionStringBuilder odbcConnectionStringBuilder = new OdbcConnectionStringBuilder(odbcConnectionString);
				if (odbcConnectionStringBuilder.ContainsKey("DSN") && !string.IsNullOrEmpty(odbcConnectionStringBuilder.Dsn))
				{
					val = (DataProviderType)4;
				}
				else if (odbcConnectionStringBuilder.ContainsKey("Driver") && !string.IsNullOrEmpty(odbcConnectionStringBuilder.Driver))
				{
					val = (DataProviderType)3;
				}
			}
		}
		else if (dbConnectionStringBuilder.TryGetValue("Driver", out value5))
		{
			val = (DataProviderType)3;
			providerId = value5.ToString();
		}
		else if (dbConnectionStringBuilder.TryGetValue("DSN", out value6))
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\ODBC\\ODBC.INI\\ODBC Data Sources");
				string[] valueNames = registryKey.GetValueNames();
				foreach (string text in valueNames)
				{
					if (text.Equals(value6.ToString(), StringComparison.OrdinalIgnoreCase))
					{
						val = (DataProviderType)4;
						providerId = registryKey.GetValue(text).ToString();
						break;
					}
				}
			}
			catch (SecurityException)
			{
				ULS.SendTraceTag(963523954u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Security exception while searching the local machine registry for ODBC system-wide DSN");
			}
			catch (IOException)
			{
				ULS.SendTraceTag(909206894u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "System IO exception while searching the local machine registry for ODBC system-wide DSN");
			}
		}
		if ((int)val == 0)
		{
			ULS.SendTraceTag(909206895u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Can't connect to data source since we don't know the connection type");
			throw new InvalidOperationException();
		}
		return val;
	}

	private static DataConnectionFileType DetermineConnectionFileType()
	{
		return DataConnectionFileType.Odc;
	}
}
