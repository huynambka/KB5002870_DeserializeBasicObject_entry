using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Management;
using System.Net;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class SPVssBackupRestore : SPBackupRestore
{
	internal sealed class SPSearchServiceInstanceCollection : SPPersistedTypeCollection<SPSearchServiceInstance>
	{
		internal SPSearchServiceInstanceCollection(SPFarm farm)
			: base(farm)
		{
		}
	}

	internal sealed class SPVssDiscoveryHelperCollection : SPPersistedChildCollection<SPVssDiscoveryHelper>
	{
		internal SPVssDiscoveryHelperCollection(SPFarm farm)
			: base((SPPersistedObject)farm)
		{
		}
	}

	internal static Guid Sql80WriterId = new Guid("f8544ac1-0611-4fa5-b04b-f7ee00b03277");

	internal static Guid Sql90WriterId = new Guid("a65faa63-5ea8-4ebc-9dbd-a0c4db26912a");

	internal static Guid SearchWriterId = new Guid("35500004-0201-0000-0000-000000000000");

	internal static string SearchWriterPath = "";

	internal static string SearchWriterComponent = "ContentIndex_SPSearch4";

	internal static string SearchWriterDescription = "SPSearch4 Content Index Catalog";

	private ArrayList m_List;

	private static string s_regkeySqlAlias = "SOFTWARE\\Microsoft\\MSSQLServer\\Client\\ConnectTo";

	private static string s_AliasTcpipProtocol = "DBMSSOCN";

	private static string s_AliasNamedPipeProtocol = "DBNMPNTW";

	internal override int NumberOfItemsCompleted => 0;

	internal override SPBackupRestorePhaseType CurrentProcess => SPBackupRestorePhaseType.Starting;

	internal SPVssBackupRestore(SPBackupRestoreSettings settings)
		: base(settings, null)
	{
		m_List = new ArrayList();
	}

	internal void RecursiveCollectDb(SPBackupRestoreObject node)
	{
		if (node == null)
		{
			return;
		}
		if (node.IBackupRestore is SPDatabase && ((SPDatabase)node.IBackupRestore).IncludeInVssBackup)
		{
			m_List.Add((SPDatabase)node.IBackupRestore);
		}
		SPBackupRestoreObjectCollection children = node.Children;
		foreach (SPBackupRestoreObject item in children)
		{
			RecursiveCollectDb(item);
		}
	}

	internal ArrayList CollectSearchComponents(SPFarm farm, SPWriterService service)
	{
		SPWriterServiceInstance.LogWssWriterEvents("Entering CollectSearchComponents", 0);
		ArrayList arrayList = new ArrayList();
		SPSearchServiceInstanceCollection sPSearchServiceInstanceCollection = new SPSearchServiceInstanceCollection(farm);
		foreach (SPSearchServiceInstance item in sPSearchServiceInstanceCollection)
		{
			if (((SPPersistedObject)(object)item).Status == SPObjectStatus.Online)
			{
				SPVssComponentDefinition value = new SPVssComponentDefinition(SearchWriterId, ((SPServiceInstance)(object)item).Server.Address, ((SPServiceInstance)(object)item).Server.Address, SearchWriterComponent, SearchWriterDescription);
				arrayList.Add(value);
			}
		}
		SPWriterServiceInstance.LogWssWriterEvents("Leaving CollectSearchComponents", 0);
		return arrayList;
	}

	internal ArrayList CollectExtendedVssComponents(SPFarm farm, SPWriterService service)
	{
		SPWriterServiceInstance.LogWssWriterEvents("Entering CollectExtendedVssComponents", 0);
		ArrayList arrayList = new ArrayList();
		if (service != null)
		{
			SPVssDiscoveryHelperCollection sPVssDiscoveryHelperCollection = new SPVssDiscoveryHelperCollection(farm);
			foreach (SPVssDiscoveryHelper item in sPVssDiscoveryHelperCollection)
			{
				Collection<SPVssComponentDefinition> collection = item.Run();
				if (collection == null)
				{
					continue;
				}
				foreach (SPVssComponentDefinition item2 in collection)
				{
					arrayList.Add(item2);
				}
			}
		}
		SPWriterServiceInstance.LogWssWriterEvents("Leaving CollectExtendedVssComponents", 0);
		return arrayList;
	}

	internal object[,] CollectDb(SPWriterService service)
	{
		int num = 0;
		int num2 = 0;
		object[,] array = null;
		ArrayList arrayList = null;
		ArrayList arrayList2 = null;
		CreateTree(SPFarm.Local);
		RecursiveCollectDb(base.BackupRoot);
		arrayList = CollectSearchComponents(SPFarm.Local, service);
		if (arrayList != null)
		{
			num += arrayList.Count;
		}
		arrayList2 = CollectExtendedVssComponents(SPFarm.Local, service);
		if (arrayList2 != null)
		{
			num += arrayList2.Count;
		}
		num += m_List.Count;
		array = new object[num, 11];
		foreach (SPDatabase item in m_List)
		{
			VssObjectType vssObjectType = VssObjectType.GenericDatabase;
			string address = item.Server.Address;
			string name = item.ServiceInstance.Name;
			string name2 = item.Name;
			string text;
			if (item is SPConfigurationDatabase)
			{
				vssObjectType = VssObjectType.ConfigurationDatabase;
				text = SPResource.GetString("VssConfigDBCaption", name2);
			}
			else if (item is SPContentDatabase)
			{
				vssObjectType = ((!(((SPContentDatabase)item).WebApplication is SPAdministrationWebApplication)) ? VssObjectType.ContentDatabase : VssObjectType.AdminContentDatabase);
				text = SPResource.GetString("VssContentDBCaption", name2);
			}
			else
			{
				vssObjectType = VssObjectType.GenericDatabase;
				text = SPResource.GetString("VssGenericDBCaption", name2);
			}
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Adding regular VSS components : {0}.", new object[1] { name2 }), 0);
			bool bSqlServerDown = false;
			bool bIsYukon = false;
			string strPhysicalServer = address;
			string strSqlDatasSource = null;
			QueryDatabaseProperties(item, ref bSqlServerDown, ref bIsYukon, out strPhysicalServer, out strSqlDatasSource);
			bool flag = IsRemote(strPhysicalServer);
			array[num2, 0] = (int)((!bSqlServerDown) ? vssObjectType : VssObjectType.Unknown);
			array[num2, 1] = ((!bIsYukon) ? 1 : 2);
			array[num2, 2] = flag;
			array[num2, 3] = address;
			array[num2, 4] = name;
			array[num2, 5] = name2;
			array[num2, 6] = text;
			array[num2, 7] = (bIsYukon ? Sql90WriterId.ToString() : Sql80WriterId.ToString());
			array[num2, 8] = string.Empty;
			array[num2, 9] = strPhysicalServer;
			array[num2, 10] = strSqlDatasSource;
			num2++;
		}
		if (arrayList != null)
		{
			foreach (SPVssComponentDefinition item2 in arrayList)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Adding search VSS components : {0}.", new object[1] { item2.ComponentName }), 0);
				string serverName = item2.ServerName;
				bool flag2 = IsRemote(serverName);
				array[num2, 0] = 5;
				array[num2, 1] = 0;
				array[num2, 2] = flag2;
				array[num2, 3] = serverName;
				array[num2, 4] = item2.Path;
				array[num2, 5] = item2.ComponentName;
				array[num2, 6] = item2.Description;
				array[num2, 7] = item2.WriterId.ToString();
				array[num2, 8] = item2.DependencyPath;
				array[num2, 9] = string.Empty;
				array[num2, 10] = string.Empty;
				num2++;
			}
		}
		if (arrayList2 != null)
		{
			foreach (SPVssComponentDefinition item3 in arrayList2)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Adding extended VSS components : {0}.", new object[1] { item3.ComponentName }), 0);
				string serverName2 = item3.ServerName;
				bool flag3 = IsRemote(serverName2);
				ResolveSqlAliasNameFromWMI(serverName2, out var physicalServer, out var _);
				if (physicalServer.Equals(serverName2, StringComparison.OrdinalIgnoreCase))
				{
					SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "PhysicalServer is the same as strServer {0}. No need to send physicalServer value", new object[1] { physicalServer }), 0);
					physicalServer = string.Empty;
				}
				array[num2, 0] = 5;
				array[num2, 1] = 0;
				array[num2, 2] = flag3;
				array[num2, 3] = serverName2;
				array[num2, 4] = item3.Path;
				array[num2, 5] = item3.ComponentName;
				array[num2, 6] = item3.Description;
				array[num2, 7] = item3.WriterId.ToString();
				array[num2, 8] = item3.DependencyPath;
				array[num2, 9] = physicalServer;
				array[num2, 10] = string.Empty;
				num2++;
			}
		}
		return array;
	}

	private static bool IsRemote(string s)
	{
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
			IPAddress[] hostAddresses2 = Dns.GetHostAddresses(s);
			IPAddress[] array = hostAddresses2;
			foreach (IPAddress iPAddress in array)
			{
				if (IPAddress.IsLoopback(iPAddress))
				{
					return false;
				}
				IPAddress[] array2 = hostAddresses;
				foreach (IPAddress iPAddress2 in array2)
				{
					if (iPAddress2.Equals(iPAddress))
					{
						return false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error resolving the DNS host name {0}, {1}", new object[2] { s, ex }), 0);
		}
		if (string.Compare(s, Environment.MachineName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			return 0 != string.Compare(s, "localhost", ignoreCase: true, CultureInfo.InvariantCulture);
		}
		return false;
	}

	private string ResolveSqlAliasNameFromRegistry(string address)
	{
		string text = address;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(s_regkeySqlAlias);
			if (registryKey != null && registryKey.ValueCount > 0)
			{
				string[] valueNames = registryKey.GetValueNames();
				if (valueNames != null)
				{
					string[] array = valueNames;
					foreach (string text2 in array)
					{
						if (string.Compare(text2, address, StringComparison.InvariantCultureIgnoreCase) != 0 || !(registryKey.GetValue(text2) is string text3))
						{
							continue;
						}
						string[] array2 = text3.Split(new char[3] { ',', ' ', '\\' }, StringSplitOptions.RemoveEmptyEntries);
						if (array2 != null && array2.Length >= 2)
						{
							if (string.Compare(array2[0], s_AliasTcpipProtocol, StringComparison.InvariantCultureIgnoreCase) == 0 && !string.IsNullOrEmpty(array2[1]))
							{
								text = array2[1];
								SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found alias [{0}] in TCP/IP protocol. Server Name = [{1}], {2}", new object[3] { text2, text, text3 }), 0);
							}
							else if (string.Compare(array2[0], s_AliasNamedPipeProtocol, StringComparison.InvariantCultureIgnoreCase) == 0 && !string.IsNullOrEmpty(array2[1]))
							{
								text = array2[1];
								SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found alias [{0}] in named pipe protocol. Server Name = [{1}], {2}", new object[3] { text2, text, text3 }), 0);
							}
							else
							{
								SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found alias [{0}] in unrecognized protocol. {1}", new object[2] { text2, text3 }), 0);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error occurred when enumerating SQL alias registry key. {0}", new object[1] { ex }), 0);
		}
		return text;
	}

	private void ResolveSqlAliasNameFromWMI(string address, out string physicalServer, out string instance)
	{
		physicalServer = address;
		instance = string.Empty;
		string text = "\\\\" + Environment.MachineName + "\\root\\Microsoft\\SqlServer\\ComputerManagement10";
		ManagementScope scope = new ManagementScope(text);
		ManagementClass managementClass = new ManagementClass(scope, new ManagementPath("SqlServerAlias"), null);
		try
		{
			managementClass.Get();
			ResolveSqlAlias(managementClass, address, out physicalServer, out instance);
			return;
		}
		catch (Exception ex)
		{
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error occurred when querying SQL alias from WMI. {0}. scope: {1}. retrying...", new object[2] { ex, text }), 0);
		}
		try
		{
			text = "\\\\" + Environment.MachineName + "\\root\\Microsoft\\SqlServer\\ComputerManagement";
			scope = new ManagementScope(text);
			managementClass = new ManagementClass(scope, new ManagementPath("SqlServerAlias"), null);
			managementClass.Get();
			ResolveSqlAlias(managementClass, address, out physicalServer, out instance);
		}
		catch (Exception ex2)
		{
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error occurred when querying SQL alias from WMI. {0}", new object[1] { ex2 }), 0);
		}
	}

	private void ResolveSqlAlias(ManagementClass clientAlias, string address, out string physicalServer, out string instance)
	{
		physicalServer = address;
		instance = string.Empty;
		foreach (ManagementObject instance2 in clientAlias.GetInstances())
		{
			if (string.Compare((string)instance2.GetPropertyValue("AliasName"), address, StringComparison.OrdinalIgnoreCase) == 0)
			{
				string text = (string)instance2.GetPropertyValue("ServerName");
				SPSqlConnectionString.SplitServerAndInstance(text, out physicalServer, out instance);
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found physical sql server name = [{0}] with alias = [{1}]", new object[2] { physicalServer, text }), 0);
				break;
			}
		}
	}

	private void QueryDatabaseProperties(SPDatabase db, ref bool bSqlServerDown, ref bool bIsYukon, out string strPhysicalServer, out string strSqlDatasSource)
	{
		strSqlDatasSource = string.Empty;
		try
		{
			Version version = new Version("9.00.000");
			bSqlServerDown = false;
			bIsYukon = false;
			Version version2 = null;
			SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('ServerName')");
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				version2 = new Version(sqlDataReader.GetString(0));
				strSqlDatasSource = sqlDataReader.GetString(1);
				bIsYukon = version2 >= version;
			}
		}
		catch (SqlException ex)
		{
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error querying server properties from database {0}\\{1} on {2}. {3}", db.ServiceInstance.Name, db.Name, db.ServiceInstance.NormalizedDataSource, ex), 0);
			bSqlServerDown = true;
			bIsYukon = false;
		}
		ResolveSqlAliasNameFromWMI(db.Server.Address, out strPhysicalServer, out var instance);
		SPSqlConnectionString.SplitServerAndInstance(strSqlDatasSource, out var server, out var instance2);
		SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "SQL server name from SharePoint = [{0}], with alias resolution = [{1}], from SQL = [{2}]", new object[3]
		{
			db.Server.Address,
			strPhysicalServer,
			server
		}), 0);
		IPAddress address;
		if (string.Compare(instance2, instance, StringComparison.OrdinalIgnoreCase) != 0)
		{
			strPhysicalServer = server;
		}
		else if (!IPAddress.TryParse(strPhysicalServer, out address) && !strPhysicalServer.Contains(server))
		{
			strPhysicalServer = server;
		}
	}

	internal override bool Abort()
	{
		return true;
	}

	internal override bool Run(SPBackupRestoreObject backupItem)
	{
		return true;
	}
}
