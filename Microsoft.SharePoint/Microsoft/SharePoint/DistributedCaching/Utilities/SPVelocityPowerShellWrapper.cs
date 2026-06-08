using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Security.Permissions;
using System.Threading;
using Microsoft.ApplicationServer.Caching;
using Microsoft.ApplicationServer.Caching.AdminApi;
using Microsoft.ApplicationServer.Caching.Commands;
using Microsoft.ApplicationServer.Caching.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A4F RID: 6735
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SPVelocityPowerShellWrapper
	{
		// Token: 0x06010DF1 RID: 69105 RVA: 0x006851A0 File Offset: 0x006833A0
		private static Runspace CreatePSRunSpace()
		{
			Runspace runspace2;
			try
			{
				InitialSessionState initialSessionState = InitialSessionState.CreateDefault();
				string text = SPVelocityPowerShellWrapper.DistributedCacheModulePath + "DistributedCacheAdministration";
				string text2 = SPVelocityPowerShellWrapper.DistributedCacheModulePath + "DistributedCacheConfiguration";
				initialSessionState.ImportPSModule(new string[] { text, text2 });
				initialSessionState.ThrowOnRunspaceOpenError = true;
				Runspace runspace = RunspaceFactory.CreateRunspace(initialSessionState);
				runspace.Open();
				ULS.SendTraceTag(83341U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully imported DistributedCacheAdministration & DistributedCacheConfiguration modules.");
				runspace2 = runspace;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83342U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while importing DistributedCacheAdministration & DistributedCacheConfiguration modules. Exception: '{0}'.", new object[] { ex.ToString() });
				throw;
			}
			return runspace2;
		}

		// Token: 0x06010DF2 RID: 69106 RVA: 0x00685260 File Offset: 0x00683460
		private static Pipeline GetPipeLine(string provider, string connectionString)
		{
			Pipeline pipeline2;
			try
			{
				ULS.SendTraceTag(83343U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetPipeLine with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				Runspace runspace = SPVelocityPowerShellWrapper.CreatePSRunSpace();
				Pipeline pipeline = runspace.CreatePipeline();
				if (!SPVelocityPowerShellWrapper.s_IsPipeLineInitialized)
				{
					Command command = new Command("Use-CacheCluster");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					pipeline.Commands.Add(command);
					SPVelocityPowerShellWrapper.s_IsPipeLineInitialized = true;
				}
				ULS.SendTraceTag(83344U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetPipeLine with parameters provider: '{0}' , connectionString: '{1}'", new object[] { provider, connectionString });
				pipeline2 = pipeline;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83345U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetPipeLine with paramaters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return pipeline2;
		}

		// Token: 0x17005364 RID: 21348
		// (get) Token: 0x06010DF3 RID: 69107 RVA: 0x00685364 File Offset: 0x00683564
		private static string DistributedCacheModulePath
		{
			get
			{
				string text2;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\AppFabric\\V1.0\\"))
						{
							if (registryKey == null)
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "AppFabric caching components is not installed", new object[0]));
							}
							string text = registryKey.GetValue("InstallPath").ToString();
							text += "PowershellModules\\";
							ULS.SendTraceTag(1442080U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "DistributedCacheModulePath '{0}'", new object[] { text });
							text2 = text;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1442081U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while reading DistributedCacheModulePath, exception '{0}'", new object[] { ex.ToString() });
					throw;
				}
				return text2;
			}
		}

		// Token: 0x06010DF4 RID: 69108 RVA: 0x00685458 File Offset: 0x00683658
		internal static Collection<ClusterInfo> GetCacheClusterInfo(string provider, string connectionString)
		{
			Collection<ClusterInfo> collection3;
			try
			{
				ULS.SendTraceTag(83346U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheClusterInfo with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheClusterInfo");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<ClusterInfo> collection2 = ConvertResultsHelper<ClusterInfo>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(83347U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheClusterInfo with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83348U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetCacheClusterInfo with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010DF5 RID: 69109 RVA: 0x00685574 File Offset: 0x00683774
		internal static bool IsCacheClusterIntialized(string provider, string connectionString)
		{
			bool flag;
			try
			{
				Collection<ClusterInfo> cacheClusterInfo = SPVelocityPowerShellWrapper.GetCacheClusterInfo(provider, connectionString);
				if (cacheClusterInfo != null && cacheClusterInfo.Count > 0)
				{
					flag = cacheClusterInfo[0].IsInitialized;
				}
				else
				{
					ULS.SendTraceTag(528737U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache Cluster is not intialized yet.");
					flag = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83349U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing IsCacheClusterIntialized with parameters provider: '{0}' , and connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return flag;
		}

		// Token: 0x06010DF6 RID: 69110 RVA: 0x00685604 File Offset: 0x00683804
		internal static void CreateNewCacheCluster(string provider, string connectionString, string size)
		{
			try
			{
				ULS.SendTraceTag(83350U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling CreateNewCacheCluster with parameters provider: '{0}' , connectionString: '{1}' , Size: '{2}'", new object[] { provider, connectionString, size });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("New-CacheCluster");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					command.Parameters.Add("Size", size);
					command.Parameters.Add("Offloading", "true");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83351U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed CreateNewCacheCluster with parameters provider: '{0}' , connectionString: '{1}' , Size: '{2}'.", new object[] { provider, connectionString, size });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83352U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing CreateNewCacheCluster with parameters provider: '{0}' , connectionString: '{1}', Size: '{2}'. Exception: '{3}'. ", new object[]
				{
					provider,
					connectionString,
					size,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DF7 RID: 69111 RVA: 0x00685740 File Offset: 0x00683940
		internal static void RemoveCacheCluster(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(83353U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling RemoveCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Remove-CacheCluster");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					command.Parameters.Add("Force");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83354U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed RemoveCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83355U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing RemoveCacheCluster with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DF8 RID: 69112 RVA: 0x00685858 File Offset: 0x00683A58
		internal static void UseCacheCluster(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(83356U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling UseCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				using (SPVelocityPowerShellWrapper.CreatePSRunSpace())
				{
					using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
					{
						Command command = new Command("Use-CacheCluster");
						command.Parameters.Add("Provider", provider);
						command.Parameters.Add("ConnectionString", connectionString);
						pipeLine.Commands.Add(command);
						pipeLine.Invoke();
					}
				}
				ULS.SendTraceTag(83357U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed with parameters provider '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83358U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing UseCacheCluster with parameters provider '{0}' , connectionString '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DF9 RID: 69113 RVA: 0x00685980 File Offset: 0x00683B80
		internal static void RegisterCacheHost(string provider, string connectionString, string serviceAccount, int cachePort, int clusterPort, int arbitrationPort, int replicationPort, string hostName, uint cacheSizeInMB)
		{
			try
			{
				ULS.SendTraceTag(83359U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling RegisterCacheHost with parameters provider: '{0}' , connectionString: '{1}' , serviceAccount: '{2}',\r\n                                cachePort: '{3}' , clusterPort: '{4}' , arbitrationPort: '{5}' , replicationPort: '{6}', hostName: '{7}'.", new object[] { provider, connectionString, serviceAccount, cachePort, clusterPort, arbitrationPort, replicationPort, hostName });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Register-CacheHost");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					command.Parameters.Add("Account", serviceAccount);
					command.Parameters.Add("CachePort", cachePort);
					command.Parameters.Add("ClusterPort", clusterPort);
					command.Parameters.Add("ArbitrationPort", arbitrationPort);
					command.Parameters.Add("ReplicationPort", replicationPort);
					command.Parameters.Add("HostName", hostName);
					command.Parameters.Add("CacheSize", (int)cacheSizeInMB);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83360U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed  RegisterCacheHost with parameters provider: '{0}' ,connectionString: '{1}' , serviceAccount: '{2}' ,\r\n                                cachePort: '{3}' , clusterPort: '{4}' , arbitrationPort: '{5}' , replicationPort: '{6}' , hostName: '{7}'.", new object[] { provider, connectionString, serviceAccount, cachePort, clusterPort, arbitrationPort, replicationPort, hostName });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83361U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing RegisterCacheHost with parameters provider: '{0}' ,connectionString: '{1}' , serviceAccount: '{2}' ,\r\n                                cachePort: '{3}' , clusterPort: '{4}' , arbitrationPort: '{5}' , replicationPort: '{6}' , hostName: '{7}'. Exception: '{8}'.", new object[]
				{
					provider,
					connectionString,
					serviceAccount,
					cachePort,
					clusterPort,
					arbitrationPort,
					replicationPort,
					hostName,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DFA RID: 69114 RVA: 0x00685BD0 File Offset: 0x00683DD0
		internal static void AddCacheHost(string provider, string connectionString, string serviceAccount)
		{
			try
			{
				ULS.SendTraceTag(83362U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling AddCacheHost with parameters provider: '{0}' , connectionString: '{1}' ,serviceAccount: '{2}'.", new object[] { provider, connectionString, serviceAccount });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Add-CacheHost");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					command.Parameters.Add("Account", serviceAccount);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83363U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed AddCacheHost with parameters provider: '{0}' , connectionString: '{1}' ,serviceAccount: '{2}'.", new object[] { provider, connectionString, serviceAccount });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83392U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing AddCacheHost with parameters provider: '{0}' , connectionString: '{1}' , serviceAccount: '{2}'. Exception: '{3}' ", new object[]
				{
					provider,
					connectionString,
					serviceAccount,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DFB RID: 69115 RVA: 0x00685CF8 File Offset: 0x00683EF8
		internal static void AddCacheAdmin(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(83393U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling AddCacheAdmin with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Add-CacheAdmin");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83394U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed  AddCacheAdmin with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83395U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing AddCacheAdmin with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DFC RID: 69116 RVA: 0x00685E00 File Offset: 0x00684000
		internal static void StopCacheHost(string provider, string connectionString, string hostName, int cachePort)
		{
			SPVelocityPowerShellWrapper.StopCacheHost(provider, connectionString, hostName, cachePort, true);
		}

		// Token: 0x06010DFD RID: 69117 RVA: 0x00685E0C File Offset: 0x0068400C
		internal static void StopCacheHost(string provider, string connectionString, string hostName, int cachePort, bool bGraceFul)
		{
			try
			{
				ULS.SendTraceTag(83396U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling StopCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'.", new object[] { provider, connectionString, hostName, cachePort });
				ServiceStatus cacheHostStatus = SPVelocityPowerShellWrapper.GetCacheHostStatus(provider, connectionString, hostName, cachePort);
				if (cacheHostStatus == ServiceStatus.Down || cacheHostStatus == ServiceStatus.Stopping)
				{
					ULS.SendTraceTag(262983U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache host '{0}' : is already stopped ...", new object[] { hostName });
				}
				else
				{
					int countOfRunningCacheHosts = SPVelocityPowerShellWrapper.GetCountOfRunningCacheHosts(provider, connectionString);
					using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
					{
						Command command = new Command("Stop-CacheHost");
						command.Parameters.Add("HostName", hostName);
						command.Parameters.Add("CachePort", cachePort);
						if (countOfRunningCacheHosts > 1 && bGraceFul)
						{
							command.Parameters.Add("Graceful");
						}
						pipeLine.Commands.Add(command);
						pipeLine.Invoke();
					}
					ULS.SendTraceTag(83397U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed StopCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}', cachePort: '{3}'.", new object[] { provider, connectionString, hostName, cachePort });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83398U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing StopCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'. Exception: '{4}'.", new object[]
				{
					provider,
					connectionString,
					hostName,
					cachePort,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DFE RID: 69118 RVA: 0x00685FC0 File Offset: 0x006841C0
		internal static void UnregisterCacheHost(string provider, string connectionString, string hostName)
		{
			try
			{
				ULS.SendTraceTag(83399U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling UnregisterCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}'.", new object[] { provider, connectionString, hostName });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Unregister-CacheHost");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					command.Parameters.Add("HostName", hostName);
					command.Parameters.Add("RemoveServicePermissions");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83400U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed UnregisterCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}'.", new object[] { provider, connectionString, hostName });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83401U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing UnregisterCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}'.Exception: '{3}'.", new object[]
				{
					provider,
					connectionString,
					hostName,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010DFF RID: 69119 RVA: 0x006860F8 File Offset: 0x006842F8
		internal static void RemoveCacheHost(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(83402U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling RemoveCacheHost with parameters provider: '{0}' , connectionString: '{1}'", new object[] { provider, connectionString });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Remove-CacheHost");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83403U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed RemoveCacheHost with parameters provider: '{0}' , connectionString: '{1}'", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83404U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing RemoveCacheHost with parameters provider: '{0}' , connectionString: '{1}'. Exception '{2}'", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E00 RID: 69120 RVA: 0x006861DC File Offset: 0x006843DC
		internal static void RemoveCacheAdmin(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(83405U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling RemoveCacheAdmin with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Remove-CacheAdmin");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83406U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed  RemoveCacheAdmin with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83407U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing RemoveCacheAdmin with parameters provider: '{0}' , connectionString: '{1}'. Exception '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E01 RID: 69121 RVA: 0x006862C0 File Offset: 0x006844C0
		internal static void StartCacheHost(string provider, string connectionString, string hostName, int cachePort)
		{
			try
			{
				ULS.SendTraceTag(83408U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling StartCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}', cachePort: '{3}'.", new object[] { provider, connectionString, hostName, cachePort });
				ServiceStatus cacheHostStatus = SPVelocityPowerShellWrapper.GetCacheHostStatus(provider, connectionString, hostName, cachePort);
				if (cacheHostStatus == ServiceStatus.Up || cacheHostStatus == ServiceStatus.Starting)
				{
					ULS.SendTraceTag(262984U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Cache host '{0}' : is already running ...", new object[] { hostName });
				}
				else
				{
					using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
					{
						Command command = new Command("Start-CacheHost");
						command.Parameters.Add("HostName", hostName);
						command.Parameters.Add("CachePort", cachePort);
						pipeLine.Commands.Add(command);
						pipeLine.Invoke();
					}
					ULS.SendTraceTag(83409U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed StartCacheHost with parameters provider '{0}' , connectionString '{1}' , hostName '{2}' , cachePort '{3}' ", new object[] { provider, connectionString, hostName, cachePort });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83410U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing StartCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'. Exception: '{4}'.", new object[]
				{
					provider,
					connectionString,
					hostName,
					cachePort,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E02 RID: 69122 RVA: 0x00686450 File Offset: 0x00684650
		private static Collection<HostInfo> GetCacheHost(string provider, string connectionString, string hostName, int cachePort)
		{
			Collection<HostInfo> collection3;
			try
			{
				ULS.SendTraceTag(83411U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheHost with parameters provider: '{0}' , connectionString: '{1}', hostName: '{2}' , cachePort: '{3}'.", new object[] { provider, connectionString, hostName, cachePort });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheHost");
					command.Parameters.Add("HostName", hostName);
					command.Parameters.Add("CachePort", cachePort);
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<HostInfo> collection2 = ConvertResultsHelper<HostInfo>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(83412U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'.", new object[] { provider, connectionString, hostName, cachePort });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83413U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while  executing GetCacheHost with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'. Exception '{4}'.", new object[]
				{
					provider,
					connectionString,
					hostName,
					cachePort,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E03 RID: 69123 RVA: 0x0068659C File Offset: 0x0068479C
		internal static ServiceStatus GetCacheHostStatus(string provider, string connectionString, string hostName, int cachePort)
		{
			ServiceStatus serviceStatus;
			try
			{
				ULS.SendTraceTag(83414U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheHostStatus with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}' ", new object[] { provider, connectionString, hostName, cachePort });
				Collection<HostInfo> cacheHost = SPVelocityPowerShellWrapper.GetCacheHost(provider, connectionString, hostName, cachePort);
				if (cacheHost != null && cacheHost.Count > 0)
				{
					ULS.SendTraceTag(83415U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheHostStatus with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'. The service staus is '{4}' ", new object[]
					{
						provider,
						connectionString,
						hostName,
						cachePort,
						cacheHost[0].Status
					});
					serviceStatus = cacheHost[0].Status;
				}
				else
				{
					ULS.SendTraceTag(83416U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheHostStatus with parameters provider '{0}' ,connectionString '{1}' , hostName '{2}' , cachePort '{3}'. The service staus is '{4}'. ", new object[]
					{
						provider,
						connectionString,
						hostName,
						cachePort,
						ServiceStatus.Unknown.ToString()
					});
					serviceStatus = ServiceStatus.Unknown;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83417U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing GetCacheHostStatuswith parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'. Exception: '{4}'. ", new object[]
				{
					provider,
					connectionString,
					hostName,
					cachePort,
					ex.ToString()
				});
				throw;
			}
			return serviceStatus;
		}

		// Token: 0x06010E04 RID: 69124 RVA: 0x006866F8 File Offset: 0x006848F8
		private static Collection<HostInfo> GetAllCacheHost(string provider, string connectionString)
		{
			Collection<HostInfo> collection3;
			try
			{
				ULS.SendTraceTag(83418U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetAllCacheHost with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheHost");
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<HostInfo> collection2 = ConvertResultsHelper<HostInfo>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(83419U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed GetAllCacheHost with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83420U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetAllCacheHost with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E05 RID: 69125 RVA: 0x006867F0 File Offset: 0x006849F0
		internal static int GetCountOfRunningCacheHosts(string provider, string connectionString)
		{
			int num2;
			try
			{
				ULS.SendTraceTag(83421U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCountOfRunningCacheHosts with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				int num = 0;
				Collection<HostInfo> allCacheHost = SPVelocityPowerShellWrapper.GetAllCacheHost(provider, connectionString);
				foreach (HostInfo hostInfo in allCacheHost)
				{
					if (hostInfo.Status == ServiceStatus.Up)
					{
						num++;
					}
				}
				ULS.SendTraceTag(83422U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCountOfRunningCacheHosts with parameters provider: '{0}' , connectionString: '{1}'. Number of Cache hosts running '{2}'.", new object[] { provider, connectionString, num });
				num2 = num;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83423U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetCountOfRunningCacheHosts with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return num2;
		}

		// Token: 0x06010E06 RID: 69126 RVA: 0x00686AF0 File Offset: 0x00684CF0
		internal static void CreateSPDistributedItemContainer(string provider, string connectionString, string cacheName, SPDistributedItemsContainerAttributes attribs, bool enableHA)
		{
			SPVelocityPowerShellWrapper.RunWithExceptionRetries(delegate
			{
				try
				{
					ULS.SendTraceTag(83424U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling CreateSPDistributedItemContainer with parameters provider: '{0}' , connectionString: '{1}', cacheName: '{2}'. ", new object[] { provider, connectionString, cacheName });
					using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
					{
						Command command = new Command("New-Cache");
						int num = 0;
						string text = "false";
						if ((attribs & SPDistributedItemsContainerAttributes.HAEnabled) == SPDistributedItemsContainerAttributes.HAEnabled && enableHA)
						{
							num = 1;
							command.Parameters.Add("Force");
						}
						if ((attribs & SPDistributedItemsContainerAttributes.NotificationsEnabled) == SPDistributedItemsContainerAttributes.NotificationsEnabled)
						{
							text = "true";
						}
						if ((attribs & SPDistributedItemsContainerAttributes.NoEviction) == SPDistributedItemsContainerAttributes.NoEviction)
						{
							command.Parameters.Add("Eviction", "None");
						}
						command.Parameters.Add("CacheName", cacheName);
						command.Parameters.Add("Secondaries", num);
						command.Parameters.Add("NotificationsEnabled", text);
						command.Parameters.Add("Force");
						pipeLine.Commands.Add(command);
						pipeLine.Invoke();
					}
					ULS.SendTraceTag(83425U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed CreateSPDistributedItemContainer with parameters provider: '{0}' , connectionString: '{1}', cacheName: '{2}'. ", new object[] { provider, connectionString, cacheName });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(83426U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while  executing CreateSPDistributedItemContainer with parameters provider: '{0}' , connectionString: '{1}', cacheName: '{2}'. Exception: '{3}'.", new object[]
					{
						provider,
						connectionString,
						cacheName,
						ex.ToString()
					});
					throw;
				}
			});
		}

		// Token: 0x06010E07 RID: 69127 RVA: 0x00686D40 File Offset: 0x00684F40
		internal static void EnsureSPDistributedItemContainer(string provider, string connectionString, string cacheName, SPDistributedItemsContainerAttributes attribs, bool enableHA)
		{
			SPVelocityPowerShellWrapper.RunWithExceptionRetries(delegate
			{
				try
				{
					ULS.SendTraceTag(20063497U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling EnsureSPDistributedItemContainer for CacheName: '{0}'. ", new object[] { cacheName });
					if (SPVelocityPowerShellWrapper.DoesCacheExist(provider, connectionString, cacheName))
					{
						ULS.SendTraceTag(20063498U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "CacheName: '{0}' already exists. Skipping the creation.", new object[] { cacheName });
					}
					else
					{
						using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
						{
							Command command = new Command("New-Cache");
							int num = 0;
							string text = "false";
							if ((attribs & SPDistributedItemsContainerAttributes.HAEnabled) == SPDistributedItemsContainerAttributes.HAEnabled && enableHA)
							{
								num = 1;
								command.Parameters.Add("Force");
							}
							if ((attribs & SPDistributedItemsContainerAttributes.NotificationsEnabled) == SPDistributedItemsContainerAttributes.NotificationsEnabled)
							{
								text = "true";
							}
							if ((attribs & SPDistributedItemsContainerAttributes.NoEviction) == SPDistributedItemsContainerAttributes.NoEviction)
							{
								command.Parameters.Add("Eviction", "None");
							}
							command.Parameters.Add("CacheName", cacheName);
							command.Parameters.Add("Secondaries", num);
							command.Parameters.Add("NotificationsEnabled", text);
							command.Parameters.Add("Force");
							pipeLine.Commands.Add(command);
							pipeLine.Invoke();
						}
						ULS.SendTraceTag(20063499U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed EnsureSPDistributedItemContainer for CacheName: '{0}'. ", new object[] { cacheName });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20063500U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while  executing EnsureSPDistributedItemContainer for CacheName: '{0}'. Exception: '{1}'.", new object[]
					{
						cacheName,
						ex.ToString()
					});
					throw;
				}
			});
		}

		// Token: 0x06010E08 RID: 69128 RVA: 0x00686D88 File Offset: 0x00684F88
		internal static void RemoveSPDistributedItemContainer(string provider, string connectionString, string cacheName)
		{
			try
			{
				ULS.SendTraceTag(83427U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling RemoveSPDistributedItemContainer with parameters provider: '{0}' , connectionString: '{1}', cacheName: '{2}'. ", new object[] { provider, connectionString, cacheName });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Remove-Cache");
					command.Parameters.Add("Provider", provider);
					command.Parameters.Add("ConnectionString", connectionString);
					command.Parameters.Add("CacheName", cacheName);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(83456U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed  RemoveSPDistributedItemContainer with parameters provider: '{0}' , connectionString: '{1}', cacheName: '{2}'. ", new object[] { provider, connectionString, cacheName });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83457U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Unexpected error while executing  RemoveSPDistributedItemContainer with parameters provider: '{0}' , connectionString: '{1}', cacheName: '{2}'. Exception '{3}'. ", new object[]
				{
					provider,
					connectionString,
					cacheName,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E09 RID: 69129 RVA: 0x00686EB0 File Offset: 0x006850B0
		internal static Collection<CacheInfo> GetAllCaches(string provider, string connectionString)
		{
			Collection<CacheInfo> collection3;
			try
			{
				ULS.SendTraceTag(83458U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetAllCaches with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-Cache");
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<CacheInfo> collection2 = ConvertResultsHelper<CacheInfo>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(83459U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed GetAllCaches with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(83460U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetAllCaches with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E0A RID: 69130 RVA: 0x00686FA8 File Offset: 0x006851A8
		internal static bool DoesCacheExist(string provider, string connectionString, string cacheName)
		{
			try
			{
				ULS.SendTraceTag(20063501U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Checking if cacheName: '{0}' exists.", new object[] { cacheName });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheConfig");
					command.Parameters.Add("CacheName", cacheName);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(20063502U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "CacheName: '{0}' exists .", new object[] { cacheName });
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20063503U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "DoesCacheExist failed because CacheName: '{0}' does not exist. Exception: '{1}'.", new object[]
				{
					cacheName,
					ex.ToString()
				});
			}
			ULS.SendTraceTag(20063504U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "CacheName: '{0}' does not exist.", new object[] { cacheName });
			return false;
		}

		// Token: 0x06010E0B RID: 69131 RVA: 0x006870BC File Offset: 0x006852BC
		private static bool CheckIfAccountAlreadyHasAccess(string provider, string connectionString, string accountToCheck)
		{
			Collection<string> cacheAllowedClientAccounts = SPVelocityPowerShellWrapper.GetCacheAllowedClientAccounts(provider, connectionString);
			if (cacheAllowedClientAccounts == null || cacheAllowedClientAccounts.Count == 0)
			{
				return false;
			}
			foreach (string text in cacheAllowedClientAccounts)
			{
				if (string.Compare(text, accountToCheck, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06010E0C RID: 69132 RVA: 0x00687124 File Offset: 0x00685324
		internal static Collection<string> GetCacheAllowedClientAccounts(string provider, string connectionString)
		{
			Collection<string> collection3;
			try
			{
				ULS.SendTraceTag(131340U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheAllowedClientAccounts with parameters provider: '{0}' , connectionString: '{1}' .", new object[] { provider, connectionString });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheAllowedClientAccounts");
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<string> collection2 = ConvertResultsHelper<string>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(131341U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheAllowedClientAccounts with parameters provider: '{0}' , connectionString: '{1}' .", new object[] { provider, connectionString });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131342U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetCacheAllowedClientAccounts with parameters provider: '{0}' , connectionString: '{1}' . Exception: '{2}' ", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E0D RID: 69133 RVA: 0x0068721C File Offset: 0x0068541C
		internal static void GrantAccessToClientAccount(string provider, string connectionString, string account)
		{
			try
			{
				ULS.SendTraceTag(131343U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GrantCacheAllowedClientAccount with parameters provider: '{0}' , connectionString: '{1}' , account: '{2}'.", new object[] { provider, connectionString, account });
				if (SPVelocityPowerShellWrapper.CheckIfAccountAlreadyHasAccess(provider, connectionString, account))
				{
					ULS.SendTraceTag(131344U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "GrantCacheAllowedClientAccount:: Account: '{0}'. is already present.", new object[] { account });
				}
				else
				{
					using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
					{
						Command command = new Command("Grant-CacheAllowedClientAccount");
						command.Parameters.Add("Account", account);
						command.Parameters.Add("Force");
						pipeLine.Commands.Add(command);
						pipeLine.Invoke();
					}
					ULS.SendTraceTag(131345U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GrantCacheAllowedClientAccount with parameters provider: '{0}' , connectionString: '{1}' , account: '{2}'.", new object[] { provider, connectionString, account });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131346U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GrantCacheAllowedClientAccount with parameters provider: '{0}' , connectionString: '{1}' , account: '{2}'. Exception: '{3}' ", new object[]
				{
					provider,
					connectionString,
					account,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E0E RID: 69134 RVA: 0x00687364 File Offset: 0x00685564
		internal static void RevokeAccessToClientAccount(string provider, string connectionString, string account)
		{
			try
			{
				ULS.SendTraceTag(131347U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling RevokeAccessToClientAccount with parameters provider: '{0}' , connectionString: '{1}' , account: '{2}'.", new object[] { provider, connectionString, account });
				if (!SPVelocityPowerShellWrapper.CheckIfAccountAlreadyHasAccess(provider, connectionString, account))
				{
					ULS.SendTraceTag(131348U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "RevokeAccessToClientAccount:: Account: '{0}'. is not present.", new object[] { account });
				}
				else
				{
					using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
					{
						Command command = new Command("Revoke-CacheAllowedClientAccount");
						command.Parameters.Add("Account", account);
						pipeLine.Commands.Add(command);
						pipeLine.Invoke();
					}
					ULS.SendTraceTag(131349U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed RevokeAccessToClientAccount with parameters provider: '{0}' , connectionString: '{1}' ,account: '{2}'.", new object[] { provider, connectionString, account });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131350U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing RevokeAccessToClientAccount with parameters provider: '{0}' , connectionString: '{1}' , account: '{2}'. Exception: '{3}' ", new object[]
				{
					provider,
					connectionString,
					account,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E0F RID: 69135 RVA: 0x0068749C File Offset: 0x0068569C
		internal static void SetCacheClusterSecurity(string provider, string connectionString, string securityMode, string protectionLevel)
		{
			try
			{
				ULS.SendTraceTag(131351U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling SetCacheClusterSecurity with parameters provider: '{0}' , connectionString: '{1}' , securityMode: '{2}'  , protectionLevel: '{3}'  ", new object[] { provider, connectionString, securityMode, protectionLevel });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Set-CacheClusterSecurity");
					command.Parameters.Add("SecurityMode", securityMode);
					command.Parameters.Add("ProtectionLevel", protectionLevel);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(131352U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed SetCacheClusterSecurity with parameters provider: '{0}' , connectionString: '{1}' , securityMode: '{2}' , protectionLevel: '{3}'", new object[] { provider, connectionString, securityMode, protectionLevel });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(131353U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing SetCacheClusterSecurity with parameters provider: '{0}' , connectionString: '{1}' , securityMode: '{2}' , protectionLevel: '{3}' Exception: '{4}' ", new object[]
				{
					provider,
					connectionString,
					securityMode,
					protectionLevel,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E10 RID: 69136 RVA: 0x006875C0 File Offset: 0x006857C0
		internal static void UpdateCacheHostAllowedVersions(string provider, string connectionString, string version)
		{
			try
			{
				ULS.SendTraceTag(909974U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling UpdateCacheHostAllowedVersions with parameters version: '{0}'.", new object[] { version });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Update-CacheHostAllowedVersions");
					command.Parameters.Add("EndClientVersion", version);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(909975U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed UpdateCacheHostAllowedVersions with parameters version: '{0}'.", new object[] { version });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909976U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while  executing UpdateCacheHostAllowedVersions with parameters version: '{0}'. Exception '{1}'.", new object[]
				{
					version,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E11 RID: 69137 RVA: 0x006876A8 File Offset: 0x006858A8
		internal static void StartCacheCluster(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(1442082U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling StartCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Start-CacheCluster");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(1442083U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed StartCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442112U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing StartCacheCluster with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E12 RID: 69138 RVA: 0x0068778C File Offset: 0x0068598C
		internal static void EnsureCacheHostStart(string provider, string connectionString, string hostName, int cachePort)
		{
			try
			{
				ULS.SendTraceTag(1442113U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling EnsureCacheHostStart with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				if (SPVelocityPowerShellWrapper.GetCountOfRunningCacheHosts(provider, connectionString) == 0)
				{
					try
					{
						SPVelocityPowerShellWrapper.StartCacheCluster(provider, connectionString);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1442114U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing EnsureCacheHostStart with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
						{
							provider,
							connectionString,
							ex.ToString()
						});
						throw;
					}
				}
				if (SPVelocityPowerShellWrapper.GetCacheHostStatus(provider, connectionString, hostName, cachePort) == ServiceStatus.Down)
				{
					SPVelocityPowerShellWrapper.StartCacheHost(provider, connectionString, hostName, cachePort);
				}
				ULS.SendTraceTag(1442115U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed EnsureCacheHostStart with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1442116U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing EnsureCacheHostStart with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex2.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E13 RID: 69139 RVA: 0x006878A0 File Offset: 0x00685AA0
		internal static void StopCacheCluster(string provider, string connectionString)
		{
			try
			{
				ULS.SendTraceTag(578163650U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling StopCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Stop-CacheCluster");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(578163649U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed StopCacheCluster with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(578163648U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing StopCacheCluster with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E14 RID: 69140 RVA: 0x00687984 File Offset: 0x00685B84
		internal static void ImportCacheClusterConfig(string provider, string connectionString, string path)
		{
			try
			{
				ULS.SendTraceTag(578163619U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling ImportCacheClusterConfig with parameters provider: '{0}' , connectionString: '{1}' , path: '{2}'.", new object[] { provider, connectionString, path });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Import-CacheClusterConfig");
					command.Parameters.Add("Path", path);
					command.Parameters.Add("Force");
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(578163618U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed ImportCacheClusterConfig with parameters provider: '{0}' , connectionString: '{1}' , path: '{2}'.", new object[] { provider, connectionString, path });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(578163617U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ImportCacheClusterConfig with parameters provider: '{0}' , connectionString: '{1}' , path: '{2}'. Exception: '{3}'.", new object[]
				{
					provider,
					connectionString,
					path,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E15 RID: 69141 RVA: 0x00687A98 File Offset: 0x00685C98
		public static void ExportCacheClusterConfig(string provider, string connectionString, string path)
		{
			try
			{
				ULS.SendTraceTag(578163616U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling ExportCacheClusterConfig with parameters provider: '{0}' , connectionString: '{1}' , path: '{2}'.", new object[] { provider, connectionString, path });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Export-CacheClusterConfig");
					command.Parameters.Add("Path", path);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(578163615U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Succeessfully executed ExportCacheClusterConfig with parameters provider: '{0}' , connectionString: '{1}' , path: '{2}'.", new object[] { provider, connectionString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(578163614U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing ExportCacheClusterConfig with parameters provider: '{0}' , connectionString: '{1}' , path: '{2}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E16 RID: 69142 RVA: 0x00687B94 File Offset: 0x00685D94
		internal static Collection<HostConfig> GetCacheHostConfig(string provider, string connectionString, string hostName, int cachePort)
		{
			Collection<HostConfig> collection3;
			try
			{
				ULS.SendTraceTag(1878179U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheHostConfig with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}' ", new object[] { provider, connectionString, hostName, cachePort });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheHostConfig");
					command.Parameters.Add("HostName", hostName);
					command.Parameters.Add("CachePort", cachePort);
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<HostConfig> collection2 = ConvertResultsHelper<HostConfig>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(1878208U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheHostConfig with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'.", new object[] { provider, connectionString, hostName, cachePort });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878209U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing GetCacheHostConfig with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}'. Exception: '{4}'. ", new object[]
				{
					provider,
					connectionString,
					hostName,
					cachePort,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E17 RID: 69143 RVA: 0x00687CE0 File Offset: 0x00685EE0
		internal static void SetCacheHostConfig(string provider, string connectionString, string hostName, int cachePort, uint cacheSize)
		{
			try
			{
				ULS.SendTraceTag(2451661U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling SetCacheHostConfig with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}', cacheSize: '{4}'.", new object[] { provider, connectionString, hostName, cachePort, cacheSize });
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Set-CacheHostConfig");
					command.Parameters.Add("HostName", hostName);
					command.Parameters.Add("CachePort", cachePort);
					command.Parameters.Add("CacheSize", cacheSize);
					pipeLine.Commands.Add(command);
					pipeLine.Invoke();
				}
				ULS.SendTraceTag(2451662U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed SetCacheHostConfig with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}', cacheSize: '{4}'.", new object[] { provider, connectionString, hostName, cachePort, cacheSize });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2451663U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing SetCacheHostConfig with parameters provider: '{0}' , connectionString: '{1}' , hostName: '{2}' , cachePort: '{3}', cacheSize: '{4}'. Exception: '{5}'. ", new object[]
				{
					provider,
					connectionString,
					hostName,
					cachePort,
					cacheSize,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06010E18 RID: 69144 RVA: 0x00687E50 File Offset: 0x00686050
		internal static Collection<CacheConfig> GetCacheConfig(string provider, string connectionString, string cacheName)
		{
			Collection<CacheConfig> collection3;
			try
			{
				ULS.SendTraceTag(1878210U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheConfig with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' .", new object[] { provider, connectionString, cacheName });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheConfig");
					command.Parameters.Add("CacheName", cacheName);
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<CacheConfig> collection2 = ConvertResultsHelper<CacheConfig>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(1878211U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheConfig with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' .", new object[] { provider, connectionString, cacheName });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878212U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing GetCacheConfig with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' . Exception: '{3}'. ", new object[]
				{
					provider,
					connectionString,
					cacheName,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E19 RID: 69145 RVA: 0x00687F68 File Offset: 0x00686168
		internal static Collection<NamedCacheStats> GetCacheStatistics(string provider, string connectionString, string cacheName)
		{
			Collection<NamedCacheStats> collection3;
			try
			{
				ULS.SendTraceTag(1878213U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheStatistics with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' .", new object[] { provider, connectionString, cacheName });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheStatistics");
					command.Parameters.Add("CacheName", cacheName);
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<NamedCacheStats> collection2 = ConvertResultsHelper<NamedCacheStats>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(1878214U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheStatistics with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' .", new object[] { provider, connectionString, cacheName });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878215U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing GetCacheStatistics with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' . Exception: '{3}'. ", new object[]
				{
					provider,
					connectionString,
					cacheName,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E1A RID: 69146 RVA: 0x00688080 File Offset: 0x00686280
		internal static Collection<ClusterHealth> GetCacheClusterHealth(string provider, string connectionString)
		{
			Collection<ClusterHealth> collection3;
			try
			{
				ULS.SendTraceTag(1878216U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheClusterHealth with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheClusterHealth");
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<ClusterHealth> collection2 = ConvertResultsHelper<ClusterHealth>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(1878217U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheClusterHealth with parameters provider: '{0}' , connectionString: '{1}'.", new object[] { provider, connectionString });
				collection3 = collection2;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1878218U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error while executing GetCacheClusterHealth with parameters provider: '{0}' , connectionString: '{1}'. Exception: '{2}'.", new object[]
				{
					provider,
					connectionString,
					ex.ToString()
				});
				throw;
			}
			return collection3;
		}

		// Token: 0x06010E1B RID: 69147 RVA: 0x00688178 File Offset: 0x00686378
		internal static List<string> GetCacheRegions(string provider, string connectionString, string cacheName)
		{
			List<string> list2;
			try
			{
				ULS.SendTraceTag(2171478U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Calling GetCacheRegions with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' .", new object[] { provider, connectionString, cacheName });
				Collection<PSObject> collection = null;
				using (Pipeline pipeLine = SPVelocityPowerShellWrapper.GetPipeLine(provider, connectionString))
				{
					Command command = new Command("Get-CacheRegion");
					command.Parameters.Add("CacheName", cacheName);
					pipeLine.Commands.Add(command);
					collection = pipeLine.Invoke();
				}
				Collection<Microsoft.ApplicationServer.Caching.AdminApi.RegionInfo> collection2 = ConvertResultsHelper<Microsoft.ApplicationServer.Caching.AdminApi.RegionInfo>.ConvertResultsToVelocityObject(collection);
				ULS.SendTraceTag(2171479U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully executed GetCacheRegions with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' .", new object[] { provider, connectionString, cacheName });
				List<string> list = new List<string>();
				foreach (Microsoft.ApplicationServer.Caching.AdminApi.RegionInfo regionInfo in collection2)
				{
					list.Add(regionInfo.RegionName);
				}
				list2 = list;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2171480U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error While  executing GetCacheRegions with parameters provider: '{0}' , connectionString: '{1}' , cacheName: '{2}' . Exception: '{3}'. ", new object[]
				{
					provider,
					connectionString,
					cacheName,
					ex.ToString()
				});
				throw;
			}
			return list2;
		}

		// Token: 0x06010E1C RID: 69148 RVA: 0x006882DC File Offset: 0x006864DC
		private static void RunWithExceptionRetries(SPVelocityPowerShellWrapper.CodeToRunWithRetries codeToRunWithExceptionRetries)
		{
			SPVelocityPowerShellWrapper.RunWithExceptionRetries(5, codeToRunWithExceptionRetries);
		}

		// Token: 0x06010E1D RID: 69149 RVA: 0x006882E5 File Offset: 0x006864E5
		private static void RunWithExceptionRetries(int maxAttempts, SPVelocityPowerShellWrapper.CodeToRunWithRetries codeToRunWithRetries)
		{
			SPVelocityPowerShellWrapper.RunWithRetries<Exception>(maxAttempts, codeToRunWithRetries);
		}

		// Token: 0x06010E1E RID: 69150 RVA: 0x006882F0 File Offset: 0x006864F0
		private static void RunWithRetries<T>(int maxAttempts, SPVelocityPowerShellWrapper.CodeToRunWithRetries codeToRunWithRetries)
		{
			if (maxAttempts < 1)
			{
				throw new ArgumentOutOfRangeException("maxAttempts");
			}
			int num = 1;
			try
			{
				IL_0011:
				codeToRunWithRetries();
			}
			catch (RuntimeException ex)
			{
				if (ex.InnerException is T && num++ < maxAttempts)
				{
					Thread.Sleep(5000);
					goto IL_0011;
				}
				throw;
			}
			catch (Exception ex2)
			{
				if (ex2 is T && num++ < maxAttempts)
				{
					Thread.Sleep(5000);
					goto IL_0011;
				}
				throw;
			}
		}

		// Token: 0x0400AD63 RID: 44387
		private static bool s_IsPipeLineInitialized;

		// Token: 0x02001A50 RID: 6736
		// (Invoke) Token: 0x06010E22 RID: 69154
		private delegate void CodeToRunWithRetries();
	}
}
