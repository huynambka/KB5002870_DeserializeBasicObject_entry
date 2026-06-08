using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ProxyAssemblyCache
{
	public const string WsdlFetchUrlPropertyName = "WsdlFetchUrl";

	public const string WsdlFetchAuthenticationModePropertyName = "WsdlFetchAuthenticationMode";

	public const string WsdlFetchSsoProviderImplementationPropertyName = "WsdlFetchSsoProviderImplementation";

	public const string WsdlFetchSsoApplicationIdPropertyName = "WsdlFetchSsoApplicationId";

	private const int LockTimeout = 100000;

	private const string GetSystemDataBySystemNameStoredProcName = "proc_ar_GetSystemDataBySystemName";

	private const string SetSystemDataBySystemNameStoredProcName = "proc_ar_SetSystemDataBySystemName";

	private const string ColNameName = "Name";

	private const string ColNameLength = "Length";

	private const string ColNameData = "Data";

	private const int ColIndexData = 1;

	private static ProxyAssemblyCache value = new ProxyAssemblyCache();

	private IDictionary<string, Assembly> systemProxyAssemblyDictionary = new Dictionary<string, Assembly>();

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	public static ProxyAssemblyCache Value => value;

	private ProxyAssemblyCache()
	{
		BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(OnObjectCacheInvalidation);
	}

	public Assembly GetProxyAssembly(string lobSystemName)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8821), "lobSystemName");
		}
		Assembly assembly = null;
		rwLock.AcquireReaderLock(100000);
		try
		{
			if (!systemProxyAssemblyDictionary.ContainsKey(lobSystemName))
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988152u, ULSCat.msoulscat_SPS_BusinessData, "Proxy assembly not found in cache. Attempting Materialization.");
				}
				Assembly assembly2 = MaterializeAssembly(lobSystemName);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988153u, ULSCat.msoulscat_SPS_BusinessData, "Upgrading cache RW lock");
				}
				LockCookie? lockCookie = rwLock.UpgradeToWriterLock(100000);
				try
				{
					systemProxyAssemblyDictionary[lobSystemName] = assembly2;
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925988193u, ULSCat.msoulscat_SPS_BusinessData, "Inserting materialized assembly into cache");
					}
				}
				finally
				{
					LockCookie lockCookie2 = lockCookie.Value;
					rwLock.DowngradeFromWriterLock(ref lockCookie2);
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925988194u, ULSCat.msoulscat_SPS_BusinessData, "Downgrading cache RW lock");
					}
				}
			}
			return systemProxyAssemblyDictionary[lobSystemName];
		}
		catch (Exception ex)
		{
			ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventSpsBdcWebServiceProxyGenerationException, lobSystemName, lobSystemName, AppDomain.CurrentDomain.FriendlyName, ex.Message, (ex.InnerException != null) ? ex.InnerException.Message : "");
			throw;
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}

	internal void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
	{
		if (metadataObjectType.Equals(typeof(LobSystem)))
		{
			systemProxyAssemblyDictionary.Clear();
		}
	}

	protected virtual Assembly MaterializeAssembly(string lobSystemName)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetSystemDataBySystemName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@SystemName", lobSystemName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		Assembly assembly = null;
		try
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925988195u, ULSCat.msoulscat_SPS_BusinessData, "Materializing Proxy Assembly from Database");
			}
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				byte[] array = new byte[(int)sqlDataReader["Length"]];
				sqlDataReader.GetBytes(1, 0L, array, 0, array.Length);
				assembly = Assembly.Load(array);
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		if (assembly == null)
		{
			assembly = GenerateProxyAssembly(lobSystemName);
		}
		return assembly;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	protected virtual Assembly GenerateProxyAssembly(string lobSystemName)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected O, but got Unknown
		NamedPropertyDictionary properties = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.ApplicationRegistry.GetLobSystems()[lobSystemName].GetProperties();
		Type webServiceProxyType = WebServiceSystemPropertyParser.GetWebServiceProxyType(properties);
		if (webServiceProxyType != null)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925988196u, ULSCat.msoulscat_SPS_BusinessData, "Discovering user supplied Proxy assembly");
			}
			return webServiceProxyType.Assembly;
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988197u, ULSCat.msoulscat_SPS_BusinessData, "Generating Web Service Proxy Assembly in a parallel App Domain");
		}
		AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
		PermissionSet grantSet = new PermissionSet(PermissionState.Unrestricted);
		AppDomain appDomain = AppDomain.CreateDomain(lobSystemName, new Evidence(new object[1]
		{
			new Zone(SecurityZone.MyComputer)
		}, new object[0]), setupInformation, grantSet);
		object dynamicProxyGenerator = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			dynamicProxyGenerator = appDomain.CreateInstanceAndUnwrap(GetType().Assembly.FullName, "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.DynamicProxyGenerator", ignoreCase: false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
		});
		Uri uri = WebServiceSystemPropertyParser.GetUri(properties, "WsdlFetchUrl");
		string webServiceProxyNamespace = WebServiceSystemPropertyParser.GetWebServiceProxyNamespace(properties);
		string webServiceProxyProtocol = WebServiceSystemPropertyParser.GetWebServiceProxyProtocol(properties);
		WebProxy webProxy = WebServiceSystemPropertyParser.GetWebProxy(properties);
		HttpAuthenticationMode httpAuthenticationMode = WebServiceSystemPropertyParser.GetHttpAuthenticationMode(properties, "WsdlFetchAuthenticationMode");
		string text = null;
		string text2 = null;
		if (httpAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials) || httpAuthenticationMode.Equals(HttpAuthenticationMode.Credentials))
		{
			text = LobSystemInstancePropertyParser.GetSsoProviderTypeName(properties, "WsdlFetchSsoProviderImplementation");
			text2 = LobSystemInstancePropertyParser.GetSsoApplicationId(properties, "WsdlFetchSsoApplicationId");
		}
		object[] array = null;
		try
		{
			array = (object[])dynamicProxyGenerator.GetType().GetMethod("GenerateProxyAssemblyInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(dynamicProxyGenerator, new object[7] { uri, webServiceProxyNamespace, webServiceProxyProtocol, webProxy, httpAuthenticationMode, text, text2 });
		}
		catch (TargetInvocationException ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925988198u, ULSCat.msoulscat_SPS_BusinessData, "Error while generating proxy assembly in parallel AppDomain: ");
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					PortalLog.LogStringTag(925988199u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(925988200u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
					ex2 = ex2.InnerException;
					num = checked(num + 1);
				}
			}
			throw ex.InnerException;
		}
		byte[] array2 = (byte[])array[0];
		string proxyAssemblyLocation = (string)array[1];
		AppDomain.Unload(appDomain);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			File.Delete(proxyAssemblyLocation);
		});
		Assembly assembly = Assembly.Load(array2);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988201u, ULSCat.msoulscat_SPS_BusinessData, "Unloaded App Domain and deleted generated proxy assembly on filesystem");
		}
		PersistProxyAssembly(array2, assembly.FullName, lobSystemName);
		return assembly;
	}

	protected virtual void PersistProxyAssembly(byte[] proxyAssemblyBytes, string proxyAssemblyName, string lobSystemName)
	{
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988202u, ULSCat.msoulscat_SPS_BusinessData, "Persisting Proxy Assembly binary to Database");
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_SetSystemDataBySystemName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@SystemName", lobSystemName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@AssemblyName", proxyAssemblyName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Length", proxyAssemblyBytes.Length);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Data", proxyAssemblyBytes);
		sqlParameter.SqlDbType = SqlDbType.Image;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Result", SqlDbType.BigInt);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@Result"].Value != 1)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8822));
		}
	}
}
