using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Management;
using System.Net;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C90 RID: 3216
	internal sealed class SPVssBackupRestore : SPBackupRestore
	{
		// Token: 0x06008A2C RID: 35372 RVA: 0x003D1E84 File Offset: 0x003D0084
		internal SPVssBackupRestore(SPBackupRestoreSettings settings)
			: base(settings, null)
		{
			this.m_List = new ArrayList();
		}

		// Token: 0x06008A2D RID: 35373 RVA: 0x003D1E9C File Offset: 0x003D009C
		internal void RecursiveCollectDb(SPBackupRestoreObject node)
		{
			if (node == null)
			{
				return;
			}
			if (node.IBackupRestore is SPDatabase && ((SPDatabase)node.IBackupRestore).IncludeInVssBackup)
			{
				this.m_List.Add((SPDatabase)node.IBackupRestore);
			}
			SPBackupRestoreObjectCollection children = node.Children;
			foreach (object obj in children)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				this.RecursiveCollectDb(spbackupRestoreObject);
			}
		}

		// Token: 0x06008A2E RID: 35374 RVA: 0x003D1F34 File Offset: 0x003D0134
		internal ArrayList CollectSearchComponents(SPFarm farm, SPWriterService service)
		{
			SPWriterServiceInstance.LogWssWriterEvents("Entering CollectSearchComponents", 0);
			ArrayList arrayList = new ArrayList();
			SPVssBackupRestore.SPSearchServiceInstanceCollection spsearchServiceInstanceCollection = new SPVssBackupRestore.SPSearchServiceInstanceCollection(farm);
			foreach (SPSearchServiceInstance spsearchServiceInstance in spsearchServiceInstanceCollection)
			{
				if (spsearchServiceInstance.Status == SPObjectStatus.Online)
				{
					SPVssComponentDefinition spvssComponentDefinition = new SPVssComponentDefinition(SPVssBackupRestore.SearchWriterId, spsearchServiceInstance.Server.Address, spsearchServiceInstance.Server.Address, SPVssBackupRestore.SearchWriterComponent, SPVssBackupRestore.SearchWriterDescription);
					arrayList.Add(spvssComponentDefinition);
				}
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving CollectSearchComponents", 0);
			return arrayList;
		}

		// Token: 0x06008A2F RID: 35375 RVA: 0x003D1FDC File Offset: 0x003D01DC
		internal ArrayList CollectExtendedVssComponents(SPFarm farm, SPWriterService service)
		{
			SPWriterServiceInstance.LogWssWriterEvents("Entering CollectExtendedVssComponents", 0);
			ArrayList arrayList = new ArrayList();
			if (service != null)
			{
				SPVssBackupRestore.SPVssDiscoveryHelperCollection spvssDiscoveryHelperCollection = new SPVssBackupRestore.SPVssDiscoveryHelperCollection(farm);
				foreach (SPVssDiscoveryHelper spvssDiscoveryHelper in spvssDiscoveryHelperCollection)
				{
					Collection<SPVssComponentDefinition> collection = spvssDiscoveryHelper.Run();
					if (collection != null)
					{
						foreach (SPVssComponentDefinition spvssComponentDefinition in collection)
						{
							arrayList.Add(spvssComponentDefinition);
						}
					}
				}
			}
			SPWriterServiceInstance.LogWssWriterEvents("Leaving CollectExtendedVssComponents", 0);
			return arrayList;
		}

		// Token: 0x06008A30 RID: 35376 RVA: 0x003D2098 File Offset: 0x003D0298
		internal object[,] CollectDb(SPWriterService service)
		{
			int num = 0;
			int num2 = 0;
			object[,] array = null;
			ArrayList arrayList = null;
			ArrayList arrayList2 = null;
			base.CreateTree(SPFarm.Local);
			this.RecursiveCollectDb(base.BackupRoot);
			arrayList = this.CollectSearchComponents(SPFarm.Local, service);
			if (arrayList != null)
			{
				num += arrayList.Count;
			}
			arrayList2 = this.CollectExtendedVssComponents(SPFarm.Local, service);
			if (arrayList2 != null)
			{
				num += arrayList2.Count;
			}
			num += this.m_List.Count;
			array = new object[num, 11];
			foreach (object obj in this.m_List)
			{
				SPDatabase spdatabase = (SPDatabase)obj;
				string address = spdatabase.Server.Address;
				string name = spdatabase.ServiceInstance.Name;
				string name2 = spdatabase.Name;
				VssObjectType vssObjectType;
				string text;
				if (spdatabase is SPConfigurationDatabase)
				{
					vssObjectType = VssObjectType.ConfigurationDatabase;
					text = SPResource.GetString("VssConfigDBCaption", new object[] { name2 });
				}
				else if (spdatabase is SPContentDatabase)
				{
					if (((SPContentDatabase)spdatabase).WebApplication is SPAdministrationWebApplication)
					{
						vssObjectType = VssObjectType.AdminContentDatabase;
					}
					else
					{
						vssObjectType = VssObjectType.ContentDatabase;
					}
					text = SPResource.GetString("VssContentDBCaption", new object[] { name2 });
				}
				else
				{
					vssObjectType = VssObjectType.GenericDatabase;
					text = SPResource.GetString("VssGenericDBCaption", new object[] { name2 });
				}
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Adding regular VSS components : {0}.", new object[] { name2 }), 0);
				bool flag = false;
				bool flag2 = false;
				string text2 = address;
				string text3 = null;
				this.QueryDatabaseProperties(spdatabase, ref flag, ref flag2, out text2, out text3);
				bool flag3 = SPVssBackupRestore.IsRemote(text2);
				array[num2, 0] = (int)(flag ? VssObjectType.Unknown : vssObjectType);
				array[num2, 1] = (flag2 ? 2 : 1);
				array[num2, 2] = flag3;
				array[num2, 3] = address;
				array[num2, 4] = name;
				array[num2, 5] = name2;
				array[num2, 6] = text;
				array[num2, 7] = (flag2 ? SPVssBackupRestore.Sql90WriterId.ToString() : SPVssBackupRestore.Sql80WriterId.ToString());
				array[num2, 8] = string.Empty;
				array[num2, 9] = text2;
				array[num2, 10] = text3;
				num2++;
			}
			if (arrayList != null)
			{
				foreach (object obj2 in arrayList)
				{
					SPVssComponentDefinition spvssComponentDefinition = (SPVssComponentDefinition)obj2;
					SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Adding search VSS components : {0}.", new object[] { spvssComponentDefinition.ComponentName }), 0);
					string serverName = spvssComponentDefinition.ServerName;
					bool flag4 = SPVssBackupRestore.IsRemote(serverName);
					array[num2, 0] = 5;
					array[num2, 1] = 0;
					array[num2, 2] = flag4;
					array[num2, 3] = serverName;
					array[num2, 4] = spvssComponentDefinition.Path;
					array[num2, 5] = spvssComponentDefinition.ComponentName;
					array[num2, 6] = spvssComponentDefinition.Description;
					array[num2, 7] = spvssComponentDefinition.WriterId.ToString();
					array[num2, 8] = spvssComponentDefinition.DependencyPath;
					array[num2, 9] = string.Empty;
					array[num2, 10] = string.Empty;
					num2++;
				}
			}
			if (arrayList2 != null)
			{
				foreach (object obj3 in arrayList2)
				{
					SPVssComponentDefinition spvssComponentDefinition2 = (SPVssComponentDefinition)obj3;
					SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Adding extended VSS components : {0}.", new object[] { spvssComponentDefinition2.ComponentName }), 0);
					string serverName2 = spvssComponentDefinition2.ServerName;
					bool flag5 = SPVssBackupRestore.IsRemote(serverName2);
					string empty;
					string text4;
					this.ResolveSqlAliasNameFromWMI(serverName2, out empty, out text4);
					if (empty.Equals(serverName2, StringComparison.OrdinalIgnoreCase))
					{
						SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "PhysicalServer is the same as strServer {0}. No need to send physicalServer value", new object[] { empty }), 0);
						empty = string.Empty;
					}
					array[num2, 0] = 5;
					array[num2, 1] = 0;
					array[num2, 2] = flag5;
					array[num2, 3] = serverName2;
					array[num2, 4] = spvssComponentDefinition2.Path;
					array[num2, 5] = spvssComponentDefinition2.ComponentName;
					array[num2, 6] = spvssComponentDefinition2.Description;
					array[num2, 7] = spvssComponentDefinition2.WriterId.ToString();
					array[num2, 8] = spvssComponentDefinition2.DependencyPath;
					array[num2, 9] = empty;
					array[num2, 10] = string.Empty;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06008A31 RID: 35377 RVA: 0x003D25FC File Offset: 0x003D07FC
		private static bool IsRemote(string s)
		{
			try
			{
				IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
				IPAddress[] hostAddresses2 = Dns.GetHostAddresses(s);
				foreach (IPAddress ipaddress in hostAddresses2)
				{
					if (IPAddress.IsLoopback(ipaddress))
					{
						return false;
					}
					foreach (IPAddress ipaddress2 in hostAddresses)
					{
						if (ipaddress2.Equals(ipaddress))
						{
							return false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error resolving the DNS host name {0}, {1}", new object[] { s, ex }), 0);
			}
			return string.Compare(s, Environment.MachineName, true, CultureInfo.InvariantCulture) != 0 && 0 != string.Compare(s, "localhost", true, CultureInfo.InvariantCulture);
		}

		// Token: 0x06008A32 RID: 35378 RVA: 0x003D26E8 File Offset: 0x003D08E8
		private string ResolveSqlAliasNameFromRegistry(string address)
		{
			string text = address;
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPVssBackupRestore.s_regkeySqlAlias))
				{
					if (registryKey != null && registryKey.ValueCount > 0)
					{
						string[] valueNames = registryKey.GetValueNames();
						if (valueNames != null)
						{
							foreach (string text2 in valueNames)
							{
								if (string.Compare(text2, address, StringComparison.InvariantCultureIgnoreCase) == 0)
								{
									string text3 = registryKey.GetValue(text2) as string;
									if (text3 != null)
									{
										string[] array2 = text3.Split(new char[] { ',', ' ', '\\' }, StringSplitOptions.RemoveEmptyEntries);
										if (array2 != null && array2.Length >= 2)
										{
											if (string.Compare(array2[0], SPVssBackupRestore.s_AliasTcpipProtocol, StringComparison.InvariantCultureIgnoreCase) == 0 && !string.IsNullOrEmpty(array2[1]))
											{
												text = array2[1];
												SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found alias [{0}] in TCP/IP protocol. Server Name = [{1}], {2}", new object[] { text2, text, text3 }), 0);
											}
											else if (string.Compare(array2[0], SPVssBackupRestore.s_AliasNamedPipeProtocol, StringComparison.InvariantCultureIgnoreCase) == 0 && !string.IsNullOrEmpty(array2[1]))
											{
												text = array2[1];
												SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found alias [{0}] in named pipe protocol. Server Name = [{1}], {2}", new object[] { text2, text, text3 }), 0);
											}
											else
											{
												SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found alias [{0}] in unrecognized protocol. {1}", new object[] { text2, text3 }), 0);
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error occurred when enumerating SQL alias registry key. {0}", new object[] { ex }), 0);
			}
			return text;
		}

		// Token: 0x06008A33 RID: 35379 RVA: 0x003D28D0 File Offset: 0x003D0AD0
		private void ResolveSqlAliasNameFromWMI(string address, out string physicalServer, out string instance)
		{
			physicalServer = address;
			instance = string.Empty;
			string text = "\\\\" + Environment.MachineName + "\\root\\Microsoft\\SqlServer\\ComputerManagement10";
			ManagementScope managementScope = new ManagementScope(text);
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("SqlServerAlias"), null);
			try
			{
				managementClass.Get();
				this.ResolveSqlAlias(managementClass, address, out physicalServer, out instance);
				return;
			}
			catch (Exception ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error occurred when querying SQL alias from WMI. {0}. scope: {1}. retrying...", new object[] { ex, text }), 0);
			}
			try
			{
				text = "\\\\" + Environment.MachineName + "\\root\\Microsoft\\SqlServer\\ComputerManagement";
				managementScope = new ManagementScope(text);
				managementClass = new ManagementClass(managementScope, new ManagementPath("SqlServerAlias"), null);
				managementClass.Get();
				this.ResolveSqlAlias(managementClass, address, out physicalServer, out instance);
			}
			catch (Exception ex2)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error occurred when querying SQL alias from WMI. {0}", new object[] { ex2 }), 0);
			}
		}

		// Token: 0x06008A34 RID: 35380 RVA: 0x003D29DC File Offset: 0x003D0BDC
		private void ResolveSqlAlias(ManagementClass clientAlias, string address, out string physicalServer, out string instance)
		{
			physicalServer = address;
			instance = string.Empty;
			foreach (ManagementBaseObject managementBaseObject in clientAlias.GetInstances())
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				if (string.Compare((string)managementObject.GetPropertyValue("AliasName"), address, StringComparison.OrdinalIgnoreCase) == 0)
				{
					string text = (string)managementObject.GetPropertyValue("ServerName");
					SPSqlConnectionString.SplitServerAndInstance(text, out physicalServer, out instance);
					SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Found physical sql server name = [{0}] with alias = [{1}]", new object[] { physicalServer, text }), 0);
					break;
				}
			}
		}

		// Token: 0x06008A35 RID: 35381 RVA: 0x003D2A90 File Offset: 0x003D0C90
		private void QueryDatabaseProperties(SPDatabase db, ref bool bSqlServerDown, ref bool bIsYukon, out string strPhysicalServer, out string strSqlDatasSource)
		{
			strSqlDatasSource = string.Empty;
			try
			{
				Version version = new Version("9.00.000");
				bSqlServerDown = false;
				bIsYukon = false;
				SqlCommand sqlCommand = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('ServerName')");
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						Version version2 = new Version(sqlDataReader.GetString(0));
						strSqlDatasSource = sqlDataReader.GetString(1);
						bIsYukon = version2 >= version;
					}
				}
			}
			catch (SqlException ex)
			{
				SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "Error querying server properties from database {0}\\{1} on {2}. {3}", new object[]
				{
					db.ServiceInstance.Name,
					db.Name,
					db.ServiceInstance.NormalizedDataSource,
					ex
				}), 0);
				bSqlServerDown = true;
				bIsYukon = false;
			}
			string text;
			this.ResolveSqlAliasNameFromWMI(db.Server.Address, out strPhysicalServer, out text);
			string text2;
			string text3;
			SPSqlConnectionString.SplitServerAndInstance(strSqlDatasSource, out text2, out text3);
			SPWriterServiceInstance.LogWssWriterEvents(string.Format(CultureInfo.InvariantCulture, "SQL server name from SharePoint = [{0}], with alias resolution = [{1}], from SQL = [{2}]", new object[]
			{
				db.Server.Address,
				strPhysicalServer,
				text2
			}), 0);
			if (string.Compare(text3, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				strPhysicalServer = text2;
				return;
			}
			IPAddress ipaddress;
			if (!IPAddress.TryParse(strPhysicalServer, out ipaddress) && !strPhysicalServer.Contains(text2))
			{
				strPhysicalServer = text2;
			}
		}

		// Token: 0x06008A36 RID: 35382 RVA: 0x003D2C04 File Offset: 0x003D0E04
		internal override bool Abort()
		{
			return true;
		}

		// Token: 0x1700294A RID: 10570
		// (get) Token: 0x06008A37 RID: 35383 RVA: 0x003D2C07 File Offset: 0x003D0E07
		internal override int NumberOfItemsCompleted
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06008A38 RID: 35384 RVA: 0x003D2C0A File Offset: 0x003D0E0A
		internal override bool Run(SPBackupRestoreObject backupItem)
		{
			return true;
		}

		// Token: 0x1700294B RID: 10571
		// (get) Token: 0x06008A39 RID: 35385 RVA: 0x003D2C0D File Offset: 0x003D0E0D
		internal override SPBackupRestorePhaseType CurrentProcess
		{
			get
			{
				return SPBackupRestorePhaseType.Starting;
			}
		}

		// Token: 0x04004DB0 RID: 19888
		internal static Guid Sql80WriterId = new Guid("f8544ac1-0611-4fa5-b04b-f7ee00b03277");

		// Token: 0x04004DB1 RID: 19889
		internal static Guid Sql90WriterId = new Guid("a65faa63-5ea8-4ebc-9dbd-a0c4db26912a");

		// Token: 0x04004DB2 RID: 19890
		internal static Guid SearchWriterId = new Guid("35500004-0201-0000-0000-000000000000");

		// Token: 0x04004DB3 RID: 19891
		internal static string SearchWriterPath = "";

		// Token: 0x04004DB4 RID: 19892
		internal static string SearchWriterComponent = "ContentIndex_SPSearch4";

		// Token: 0x04004DB5 RID: 19893
		internal static string SearchWriterDescription = "SPSearch4 Content Index Catalog";

		// Token: 0x04004DB6 RID: 19894
		private ArrayList m_List;

		// Token: 0x04004DB7 RID: 19895
		private static string s_regkeySqlAlias = "SOFTWARE\\Microsoft\\MSSQLServer\\Client\\ConnectTo";

		// Token: 0x04004DB8 RID: 19896
		private static string s_AliasTcpipProtocol = "DBMSSOCN";

		// Token: 0x04004DB9 RID: 19897
		private static string s_AliasNamedPipeProtocol = "DBNMPNTW";

		// Token: 0x02000C91 RID: 3217
		internal sealed class SPSearchServiceInstanceCollection : SPPersistedTypeCollection<SPSearchServiceInstance>
		{
			// Token: 0x06008A3B RID: 35387 RVA: 0x003D2C86 File Offset: 0x003D0E86
			internal SPSearchServiceInstanceCollection(SPFarm farm)
				: base(farm)
			{
			}
		}

		// Token: 0x02000C92 RID: 3218
		internal sealed class SPVssDiscoveryHelperCollection : SPPersistedChildCollection<SPVssDiscoveryHelper>
		{
			// Token: 0x06008A3C RID: 35388 RVA: 0x003D2C8F File Offset: 0x003D0E8F
			internal SPVssDiscoveryHelperCollection(SPFarm farm)
				: base(farm)
			{
			}
		}
	}
}
