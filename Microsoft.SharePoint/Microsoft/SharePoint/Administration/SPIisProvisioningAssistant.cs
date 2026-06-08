using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C78 RID: 3192
	internal static class SPIisProvisioningAssistant
	{
		// Token: 0x060088D7 RID: 35031 RVA: 0x003C59C0 File Offset: 0x003C3BC0
		public static void ProvisionApplicationPool(string name, SecurityIdentifier sid, string password, SPIisApplicationPoolSettings settings)
		{
			ProcessModelIdentityType identityType = SPIisProvisioningAssistant.GetIdentityType(sid);
			SPIisProvisioningAssistant.ProvisionApplicationPoolInternal(name, identityType, sid, password, settings);
		}

		// Token: 0x060088D8 RID: 35032 RVA: 0x003C5CE0 File Offset: 0x003C3EE0
		private static void ProvisionApplicationPoolInternal(string name, ProcessModelIdentityType identityType, SecurityIdentifier sid, string password, SPIisApplicationPoolSettings settings)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (null == sid && identityType != ProcessModelIdentityType.ApplicationPoolIdentity)
			{
				throw new ArgumentNullException("sid");
			}
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			NTAccount identity = null;
			if (identityType != ProcessModelIdentityType.ApplicationPoolIdentity)
			{
				identity = (NTAccount)sid.Translate(typeof(NTAccount));
				if (null == identity)
				{
					throw new ArgumentOutOfRangeException("sid");
				}
			}
			ULS.SendTraceTag(1651340340U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning application pool '{0}' with process identity type '{1}'.", new object[] { name, identityType });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				if (SPUserUtility.VirtualAccountEnabled && identityType == ProcessModelIdentityType.ApplicationPoolIdentity && !settings.UpdateOnly)
				{
					ULS.SendTraceTag(25486592U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring application pool '{0}' is created with identity type '{1}'.", new object[] { name, identityType });
					SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
					{
						bool flag = false;
						if (serverManager.ApplicationPools[name] == null)
						{
							ULS.SendTraceTag(25486593U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' not found, creating it.", new object[] { name });
							ApplicationPool applicationPool = serverManager.ApplicationPools.Add(name);
							applicationPool.ProcessModel.IdentityType = ProcessModelIdentityType.ApplicationPoolIdentity;
							flag = true;
						}
						return flag;
					});
					sid = SPUserUtility.GetIisAppPoolVirtualAccountSid(name);
					identity = (NTAccount)sid.Translate(typeof(NTAccount));
				}
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					ApplicationPool applicationPool2 = serverManager.ApplicationPools[name];
					if (applicationPool2 == null)
					{
						if (settings.UpdateOnly)
						{
							ULS.SendTraceTag(1668232501U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' does not exist; skipping update.", new object[] { name });
							return false;
						}
						ULS.SendTraceTag(1651340341U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating new application pool '{0}'.", new object[] { name });
						applicationPool2 = serverManager.ApplicationPools.Add(name);
					}
					SPProvisioningAssistant.AddGroupMember(identity.Value, SPProvisioningAssistant.SPGroupsEnum.IIS_WPG);
					SPProvisioningAssistant.AddGroupMember(identity.Value, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
					if (ProcessModelIdentityType.SpecificUser == identityType || ProcessModelIdentityType.ApplicationPoolIdentity == identityType)
					{
						SPProvisioningAssistant.AddGroupMember(identity.Value, SPProvisioningAssistant.SPGroupsEnum.PerformanceMonitorUsers);
					}
					if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						applicationPool2.ManagedRuntimeVersion = settings.ManagedRuntimeVersion;
						applicationPool2.AutoStart = settings.AutoStart;
						applicationPool2.ManagedPipelineMode = ManagedPipelineMode.Integrated;
						applicationPool2.ProcessModel.IdleTimeout = settings.IdleTimeout;
						applicationPool2.ProcessModel.PingingEnabled = true;
						applicationPool2.Recycling.LogEventOnRecycle = RecyclingLogEventOnRecycle.Time | RecyclingLogEventOnRecycle.Requests | RecyclingLogEventOnRecycle.Schedule | RecyclingLogEventOnRecycle.Memory | RecyclingLogEventOnRecycle.IsapiUnhealthy | RecyclingLogEventOnRecycle.OnDemand | RecyclingLogEventOnRecycle.ConfigChange | RecyclingLogEventOnRecycle.PrivateMemory;
						applicationPool2.Recycling.PeriodicRestart.Time = settings.PeriodicRestartTime;
						applicationPool2.Recycling.PeriodicRestart.Schedule.Clear();
						if (settings.PeriodicRestartSchedule != null)
						{
							applicationPool2.Recycling.PeriodicRestart.Schedule.Add(settings.PeriodicRestartSchedule.Value);
						}
					}
					else
					{
						ULS.SendTraceTag(5645654U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping configuration of application pool {0} except for identity.", new object[] { name });
					}
					applicationPool2.ProcessModel.IdentityType = identityType;
					if (ProcessModelIdentityType.SpecificUser == identityType)
					{
						applicationPool2.ProcessModel.UserName = identity.Value;
						applicationPool2.ProcessModel.Password = password;
					}
					if (settings.GrantCreateProcessPrivileges && (ProcessModelIdentityType.SpecificUser == identityType || ProcessModelIdentityType.ApplicationPoolIdentity == identityType))
					{
						SPProvisioningAssistant.AddLaunchOnBehalfOfPrivileges(identity.Value);
					}
					try
					{
						SPIisProvisioningAssistant.ApplyAspNet35ThrottlingWorkaround();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1731737396U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to set MaxConcurrentRequestsPerCPU registry key. Exception: {0}", new object[] { ex.ToString() });
					}
					return true;
				});
				ULS.SendTraceTag(1651340342U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' provisioning complete.", new object[] { name });
			}
		}

		// Token: 0x060088D9 RID: 35033 RVA: 0x003C5EDC File Offset: 0x003C40DC
		private static void ApplyAspNet35ThrottlingWorkaround()
		{
			RegistryKey registryKey = null;
			try
			{
				registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\ASP.NET\\2.0.50727.0", true);
				if (registryKey != null && registryKey.GetValue("MaxConcurrentRequestsPerCPU") == null)
				{
					registryKey.SetValue("MaxConcurrentRequestsPerCPU", 5000, RegistryValueKind.DWord);
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
			}
		}

		// Token: 0x060088DA RID: 35034 RVA: 0x003C5FB0 File Offset: 0x003C41B0
		public static void UnprovisionApplicationPool(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ULS.SendTraceTag(1651340343U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning application pool '{0}'.", new object[] { name });
			if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				ULS.SendTraceTag(5325579U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping removal of application pool {0}.", new object[] { name });
			}
			else
			{
				using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
				{
					SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
					{
						if (!SPIisProvisioningAssistant.IsApplicationPoolInUse(serverManager, name))
						{
							ApplicationPool applicationPool = serverManager.ApplicationPools[name];
							if (applicationPool != null)
							{
								ULS.SendTraceTag(1651340344U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application pool '{0}.", new object[] { name });
								serverManager.ApplicationPools.Remove(applicationPool);
								return true;
							}
						}
						return false;
					});
				}
			}
			ULS.SendTraceTag(1651340345U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' unprovisioning complete.", new object[] { name });
		}

		// Token: 0x060088DB RID: 35035 RVA: 0x003C66FC File Offset: 0x003C48FC
		public static void ProvisionSite(string name, string physicalPath, string applicationPoolName, SPIisSiteSettings settings)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (physicalPath == null)
			{
				throw new ArgumentNullException("physicalPath");
			}
			if (applicationPoolName == null)
			{
				throw new ArgumentNullException("applicationPoolName");
			}
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			if (settings.Bindings == null || settings.Bindings.Count == 0)
			{
				throw new ArgumentOutOfRangeException("settings");
			}
			ULS.SendTraceTag(1651340592U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning site '{0}' at path '{1}'.", new object[] { name, physicalPath });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				SPIisBinding[] bindings = settings.Bindings.ToArray();
				if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
					{
						Site site = serverManager.Sites[name];
						if (site == null)
						{
							if (settings.UpdateOnly)
							{
								ULS.SendTraceTag(1681078066U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' does not exist; skipping update.", new object[] { name });
								return false;
							}
							site = serverManager.Sites.Add(name, bindings[0].BindingInformation, bindings[0].Protocol, physicalPath);
						}
						site.Bindings.Clear();
						foreach (SPIisBinding spiisBinding2 in bindings)
						{
							if (spiisBinding2.IsSecureBinding)
							{
								ULS.SendTraceTag(1651340594U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding secure binding '{0}' with SSL certificate '{1}:{2}' in store '{3}'.", new object[] { spiisBinding2.BindingInformation, spiisBinding2.CertificateFindType, spiisBinding2.CertificateFindValue, spiisBinding2.CertificateStoreName });
								site.Bindings.Add(spiisBinding2.BindingInformation, spiisBinding2.GetCertificateHash(), spiisBinding2.CertificateStoreName);
							}
							else
							{
								ULS.SendTraceTag(1651340595U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding binding '{0}' for protocol '{1}'.", new object[] { spiisBinding2.BindingInformation, spiisBinding2.Protocol });
								site.Bindings.Add(spiisBinding2.BindingInformation, spiisBinding2.Protocol);
							}
						}
						Application application = site.Applications["/"];
						if (application == null)
						{
							application = site.Applications.Add("/", physicalPath);
						}
						application.ApplicationPoolName = applicationPoolName;
						application.EnabledProtocols = string.Empty;
						Configuration applicationHostConfiguration = serverManager.GetApplicationHostConfiguration();
						if (applicationHostConfiguration == null)
						{
							throw new InvalidOperationException("Application host configuration not found.");
						}
						string name2 = site.Name;
						if (settings.Handlers != null)
						{
							ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/handlers", name2);
							ConfigurationElementCollection collection = section.GetCollection();
							collection.Clear();
							foreach (SPIisHandler spiisHandler in settings.Handlers)
							{
								ConfigurationElement configurationElement = collection.CreateElement();
								foreach (string text in spiisHandler.GetAttributeNames())
								{
									configurationElement.SetAttributeValue(text, spiisHandler.GetAttributeValue(text));
								}
								collection.Add(configurationElement);
							}
						}
						if (settings.Modules != null)
						{
							ConfigurationSection section2 = applicationHostConfiguration.GetSection("system.webServer/modules", name2);
							ConfigurationElementCollection collection2 = section2.GetCollection();
							collection2.Clear();
							foreach (SPIisModule spiisModule in settings.Modules)
							{
								ConfigurationElement configurationElement2 = collection2.CreateElement();
								foreach (string text2 in spiisModule.GetAttributeNames())
								{
									configurationElement2.SetAttributeValue(text2, spiisModule.GetAttributeValue(text2));
								}
								collection2.Add(configurationElement2);
							}
						}
						ConfigurationSection section3 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", name2);
						section3.RevertToParent();
						section3.SetAttributeValue("enabled", false);
						section3.OverrideMode = OverrideMode.Allow;
						ConfigurationSection section4 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/basicAuthentication", name2);
						section4.RevertToParent();
						section4.SetAttributeValue("enabled", false);
						section4.OverrideMode = OverrideMode.Allow;
						ConfigurationSection section5 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/clientCertificateMappingAuthentication", name2);
						section5.RevertToParent();
						section5.SetAttributeValue("enabled", false);
						section5.OverrideMode = OverrideMode.Allow;
						ConfigurationSection section6 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/digestAuthentication", name2);
						section6.RevertToParent();
						section6.SetAttributeValue("enabled", false);
						section6.OverrideMode = OverrideMode.Allow;
						ConfigurationSection section7 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/iisClientCertificateMappingAuthentication", name2);
						section7.RevertToParent();
						section7.SetAttributeValue("enabled", false);
						section7.OverrideMode = OverrideMode.Allow;
						ConfigurationSection section8 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", name2);
						section8.RevertToParent();
						section8.SetAttributeValue("enabled", true);
						section8.OverrideMode = OverrideMode.Allow;
						return true;
					});
					ULS.SendTraceTag(1651340596U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' provisioning complete.", new object[] { name });
				}
				else
				{
					ULS.SendTraceTag(4548253U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping provisioning site '{0}' at path '{1}' since IISBlast is enabled (except for bindings).", new object[] { name, physicalPath });
					SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
					{
						Site site2 = serverManager.Sites[name];
						if (site2 != null)
						{
							site2.Bindings.Clear();
							foreach (SPIisBinding spiisBinding3 in bindings)
							{
								if (spiisBinding3.IsSecureBinding)
								{
									ULS.SendTraceTag(4548255U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding secure binding '{0}' with SSL certificate '{1}:{2}' in store '{3}'.", new object[] { spiisBinding3.BindingInformation, spiisBinding3.CertificateFindType, spiisBinding3.CertificateFindValue, spiisBinding3.CertificateStoreName });
									site2.Bindings.Add(spiisBinding3.BindingInformation, spiisBinding3.GetCertificateHash(), spiisBinding3.CertificateStoreName);
								}
								else
								{
									ULS.SendTraceTag(4548256U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding binding '{0}' for protocol '{1}'.", new object[] { spiisBinding3.BindingInformation, spiisBinding3.Protocol });
									site2.Bindings.Add(spiisBinding3.BindingInformation, spiisBinding3.Protocol);
								}
							}
							return true;
						}
						if (settings.UpdateOnly)
						{
							ULS.SendTraceTag(4548254U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' does not exist; skipping update.", new object[] { name });
							return false;
						}
						throw new InvalidOperationException("Site not found.");
					});
				}
				List<string> list = new List<string>();
				List<int> list2 = new List<int>();
				foreach (SPIisBinding spiisBinding in bindings)
				{
					if (spiisBinding.IsIPBinding)
					{
						list2.Add(spiisBinding.Port);
					}
				}
				SPFirewallAssistant.CreateOpenTcpPortRule(name, list, list2, false);
			}
		}

		// Token: 0x060088DC RID: 35036 RVA: 0x003C6A5C File Offset: 0x003C4C5C
		public static void UnprovisionSite(string name, bool removeApplicationPools)
		{
			if (string.IsNullOrEmpty("name"))
			{
				throw new ArgumentNullException("name");
			}
			ULS.SendTraceTag(1651340597U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unrovisioning site '{0}'.", new object[] { name });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
					{
						HashSet<string> hashSet = new HashSet<string>();
						Site site = serverManager.Sites[name];
						if (site != null)
						{
							if (removeApplicationPools)
							{
								foreach (Application application in site.Applications)
								{
									hashSet.Add(application.ApplicationPoolName);
								}
							}
							serverManager.Sites.Remove(site);
							if (removeApplicationPools)
							{
								foreach (string text in hashSet)
								{
									if (!SPIisProvisioningAssistant.IsApplicationPoolInUse(serverManager, text))
									{
										ApplicationPool applicationPool = serverManager.ApplicationPools[text];
										if (applicationPool != null)
										{
											ULS.SendTraceTag(1651340598U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application pool '{0}'.", new object[] { applicationPool.Name });
											serverManager.ApplicationPools.Remove(applicationPool);
										}
									}
								}
							}
							return true;
						}
						return false;
					});
				}
				else
				{
					ULS.SendTraceTag(4756755U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping uprovisioning site '{0}' since IISBlast is enabled.", new object[] { name });
				}
				SPFirewallAssistant.DeleteRule(name);
			}
			ULS.SendTraceTag(1651340599U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' unprovisioning complete.", new object[] { name });
		}

		// Token: 0x060088DD RID: 35037 RVA: 0x003C6D6C File Offset: 0x003C4F6C
		public static void ProvisionApplication(string siteName, string path, string physicalPath, string applicationPoolName, SPIisApplicationSettings settings)
		{
			if (string.IsNullOrEmpty(siteName))
			{
				throw new ArgumentNullException("siteName");
			}
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			if (string.IsNullOrEmpty(physicalPath))
			{
				throw new ArgumentNullException("physicalPath");
			}
			if (string.IsNullOrEmpty(applicationPoolName))
			{
				throw new ArgumentNullException("applicationPoolName");
			}
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			ULS.SendTraceTag(1651340600U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning application '{1}' on site '{0}' with application pool '{2}'.", new object[] { siteName, path, applicationPoolName });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					Site site = serverManager.Sites[siteName];
					if (site == null)
					{
						throw new InvalidOperationException("Site not found.");
					}
					Application application = site.Applications[path];
					if (application == null)
					{
						ULS.SendTraceTag(1651340601U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding new application '{1}' on site '{0}' at physical path '{2}'.", new object[] { siteName, path, physicalPath });
						application = site.Applications.Add(path, physicalPath);
					}
					else
					{
						application.Path = path;
						VirtualDirectory virtualDirectory = application.VirtualDirectories["/"];
						if (virtualDirectory == null)
						{
							ULS.SendTraceTag(1651340848U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding new root virtual directory for application '{1}' on site '{0}' at physical path '{2}'.", new object[] { siteName, path, physicalPath });
							virtualDirectory = application.VirtualDirectories.Add(path, physicalPath);
						}
						else
						{
							ULS.SendTraceTag(1651340849U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting physical path for application '{1}' on site '{0}' to '{2}'.", new object[] { siteName, path, physicalPath });
							virtualDirectory.PhysicalPath = physicalPath;
						}
					}
					ULS.SendTraceTag(1651340850U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool for application '{1}' on site '{0}' to '{2}'.", new object[] { siteName, path, applicationPoolName });
					application.ApplicationPoolName = applicationPoolName;
					string text = SPIisProvisioningAssistant.JoinStrings(",", settings.EnabledProtocols);
					ULS.SendTraceTag(1651340851U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting enabled protocols for application '{1}' on site '{0}' to '{2}'.", new object[] { siteName, path, text });
					application.EnabledProtocols = text;
					return true;
				});
				ULS.SendTraceTag(1651340852U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application '{1}' provisioning complete on site '{0}'.", new object[] { siteName, path });
			}
		}

		// Token: 0x060088DE RID: 35038 RVA: 0x003C6FE0 File Offset: 0x003C51E0
		public static void UnprovisionApplication(string siteName, string path, bool removeApplicationPool)
		{
			if (string.IsNullOrEmpty(siteName))
			{
				throw new ArgumentNullException("siteName");
			}
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			ULS.SendTraceTag(1651340853U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning application '{1}' on site '{0}'.", new object[] { siteName, path });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					Site site = serverManager.Sites[siteName];
					if (site == null)
					{
						throw new InvalidOperationException();
					}
					Application application = site.Applications[path];
					if (application != null)
					{
						ApplicationPool applicationPool = serverManager.ApplicationPools[application.ApplicationPoolName];
						ULS.SendTraceTag(1651340854U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application '{1}' on site '{0}'.", new object[] { siteName, path });
						site.Applications.Remove(application);
						if (removeApplicationPool && applicationPool != null && !SPIisProvisioningAssistant.IsApplicationPoolInUse(serverManager, applicationPool.Name))
						{
							if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
							{
								ULS.SendTraceTag(1651340855U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application pool '{0}'.", new object[] { applicationPool.Name });
								serverManager.ApplicationPools.Remove(applicationPool);
							}
							else
							{
								ULS.SendTraceTag(5828834U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled.  Skipping removal of application pool '{0}'.", new object[] { applicationPool.Name });
							}
						}
					}
					return true;
				});
			}
			ULS.SendTraceTag(1651340856U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application '{1}' provisioning complete on site '{0}'.", new object[] { siteName, path });
		}

		// Token: 0x060088DF RID: 35039 RVA: 0x003C70DC File Offset: 0x003C52DC
		private static bool IsApplicationPoolInUse(ServerManager serverManager, string name)
		{
			if (serverManager == null)
			{
				throw new ArgumentNullException("serverManager");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			foreach (Site site in serverManager.Sites)
			{
				foreach (Application application in site.Applications)
				{
					if (application.ApplicationPoolName.Equals(name, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1651341109U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' is in use by application '{2}' on site '{1}'.", new object[] { name, site.Name, application.Path });
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060088E0 RID: 35040 RVA: 0x003C71D4 File Offset: 0x003C53D4
		private static string JoinStrings(string separator, IEnumerable<string> strings)
		{
			if (separator == null)
			{
				throw new ArgumentNullException("separator");
			}
			if (strings == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			foreach (string text in strings)
			{
				if (flag)
				{
					stringBuilder.Append(separator);
				}
				else
				{
					flag = true;
				}
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060088E1 RID: 35041 RVA: 0x003C7250 File Offset: 0x003C5450
		private static ProcessModelIdentityType GetIdentityType(SecurityIdentifier sid)
		{
			if (null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			if (sid.IsWellKnown(WellKnownSidType.NetworkServiceSid))
			{
				return ProcessModelIdentityType.NetworkService;
			}
			if (sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
			{
				return ProcessModelIdentityType.LocalService;
			}
			if (sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
			{
				return ProcessModelIdentityType.LocalSystem;
			}
			return ProcessModelIdentityType.SpecificUser;
		}

		// Token: 0x060088E2 RID: 35042 RVA: 0x003C728B File Offset: 0x003C548B
		private static string GetStaticDeploymentSentinelFilePath()
		{
			return Path.Combine(SPAdministrationServiceUtilities.GetRootSetupPath(SPIisProvisioningAssistant.WEB_CONFIG_PATH), "IISBlastEnabled.txt");
		}

		// Token: 0x04004CCD RID: 19661
		internal const string VERSION_FOLDER_STRING = "16";

		// Token: 0x04004CCE RID: 19662
		internal static readonly string WEB_CONFIG_PATH = "16\\config";

		// Token: 0x04004CCF RID: 19663
		private static readonly string StaticDeploymentSentinelFilePath = SPIisProvisioningAssistant.GetStaticDeploymentSentinelFilePath();

		// Token: 0x04004CD0 RID: 19664
		internal static readonly bool StaticDeploymentEnabled = File.Exists(SPIisProvisioningAssistant.StaticDeploymentSentinelFilePath);

		// Token: 0x04004CD1 RID: 19665
		internal static readonly SPAdministrationMutex ProvisioningLock = new SPAdministrationMutex("Global\\Microsoft.SharePoint.SPIisProvisioningLock");
	}
}
