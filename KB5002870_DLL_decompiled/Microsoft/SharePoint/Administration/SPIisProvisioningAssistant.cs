using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class SPIisProvisioningAssistant
{
	internal const string VERSION_FOLDER_STRING = "16";

	internal static readonly string WEB_CONFIG_PATH = "16\\config";

	private static readonly string StaticDeploymentSentinelFilePath = GetStaticDeploymentSentinelFilePath();

	internal static readonly bool StaticDeploymentEnabled = File.Exists(StaticDeploymentSentinelFilePath);

	internal static readonly SPAdministrationMutex ProvisioningLock = new SPAdministrationMutex("Global\\Microsoft.SharePoint.SPIisProvisioningLock");

	public static void ProvisionApplicationPool(string name, SecurityIdentifier sid, string password, SPIisApplicationPoolSettings settings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ProcessModelIdentityType identityType = GetIdentityType(sid);
		ProvisionApplicationPoolInternal(name, identityType, sid, password, settings);
	}

	private static void ProvisionApplicationPoolInternal(string name, ProcessModelIdentityType identityType, SecurityIdentifier sid, string password, SPIisApplicationPoolSettings settings)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (null == sid && (int)identityType != 4)
		{
			throw new ArgumentNullException("sid");
		}
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		NTAccount identity = null;
		if ((int)identityType != 4)
		{
			identity = (NTAccount)sid.Translate(typeof(NTAccount));
			if (null == identity)
			{
				throw new ArgumentOutOfRangeException("sid");
			}
		}
		ULS.SendTraceTag(1651340340u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning application pool '{0}' with process identity type '{1}'.", name, identityType);
		using (ProvisioningLock.Acquire())
		{
			if (SPUserUtility.VirtualAccountEnabled && (int)identityType == 4 && !settings.UpdateOnly)
			{
				ULS.SendTraceTag(25486592u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring application pool '{0}' is created with identity type '{1}'.", name, identityType);
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					bool result = false;
					ApplicationPool val = serverManager.ApplicationPools[name];
					if (val == null)
					{
						ULS.SendTraceTag(25486593u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' not found, creating it.", name);
						val = serverManager.ApplicationPools.Add(name);
						val.ProcessModel.IdentityType = (ProcessModelIdentityType)4;
						result = true;
					}
					return result;
				});
				sid = SPUserUtility.GetIisAppPoolVirtualAccountSid(name);
				identity = (NTAccount)sid.Translate(typeof(NTAccount));
			}
			SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
			{
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ad: Invalid comparison between I4 and Unknown
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b6: Invalid comparison between I4 and Unknown
				//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e2: Invalid comparison between I4 and Unknown
				//IL_021a: Unknown result type (might be due to invalid IL or missing references)
				//IL_021f: Invalid comparison between I4 and Unknown
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_0228: Invalid comparison between I4 and Unknown
				ApplicationPool val = serverManager.ApplicationPools[name];
				if (val == null)
				{
					if (settings.UpdateOnly)
					{
						ULS.SendTraceTag(1668232501u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' does not exist; skipping update.", name);
						return false;
					}
					ULS.SendTraceTag(1651340341u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating new application pool '{0}'.", name);
					val = serverManager.ApplicationPools.Add(name);
				}
				SPProvisioningAssistant.AddGroupMember(identity.Value, SPProvisioningAssistant.SPGroupsEnum.IIS_WPG);
				SPProvisioningAssistant.AddGroupMember(identity.Value, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
				if (3 == (int)identityType || 4 == (int)identityType)
				{
					SPProvisioningAssistant.AddGroupMember(identity.Value, SPProvisioningAssistant.SPGroupsEnum.PerformanceMonitorUsers);
				}
				if (!StaticDeploymentEnabled)
				{
					val.ManagedRuntimeVersion = settings.ManagedRuntimeVersion;
					val.AutoStart = settings.AutoStart;
					val.ManagedPipelineMode = (ManagedPipelineMode)0;
					val.ProcessModel.IdleTimeout = settings.IdleTimeout;
					val.ProcessModel.PingingEnabled = true;
					val.Recycling.LogEventOnRecycle = (RecyclingLogEventOnRecycle)255;
					val.Recycling.PeriodicRestart.Time = settings.PeriodicRestartTime;
					((ConfigurationElementCollectionBase<Schedule>)(object)val.Recycling.PeriodicRestart.Schedule).Clear();
					if (settings.PeriodicRestartSchedule.HasValue)
					{
						val.Recycling.PeriodicRestart.Schedule.Add(settings.PeriodicRestartSchedule.Value);
					}
				}
				else
				{
					ULS.SendTraceTag(5645654u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping configuration of application pool {0} except for identity.", name);
				}
				val.ProcessModel.IdentityType = identityType;
				if (3 == (int)identityType)
				{
					val.ProcessModel.UserName = identity.Value;
					val.ProcessModel.Password = password;
				}
				if (settings.GrantCreateProcessPrivileges && (3 == (int)identityType || 4 == (int)identityType))
				{
					SPProvisioningAssistant.AddLaunchOnBehalfOfPrivileges(identity.Value);
				}
				try
				{
					ApplyAspNet35ThrottlingWorkaround();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731737396u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to set MaxConcurrentRequestsPerCPU registry key. Exception: {0}", ex.ToString());
				}
				return true;
			});
			ULS.SendTraceTag(1651340342u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' provisioning complete.", name);
		}
	}

	private static void ApplyAspNet35ThrottlingWorkaround()
	{
		RegistryKey registryKey = null;
		try
		{
			registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\ASP.NET\\2.0.50727.0", writable: true);
			if (registryKey != null)
			{
				object value = registryKey.GetValue("MaxConcurrentRequestsPerCPU");
				if (value == null)
				{
					registryKey.SetValue("MaxConcurrentRequestsPerCPU", 5000, RegistryValueKind.DWord);
				}
			}
		}
		finally
		{
			registryKey?.Close();
		}
	}

	public static void UnprovisionApplicationPool(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		ULS.SendTraceTag(1651340343u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning application pool '{0}'.", name);
		if (StaticDeploymentEnabled)
		{
			ULS.SendTraceTag(5325579u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping removal of application pool {0}.", name);
		}
		else
		{
			using (ProvisioningLock.Acquire())
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					if (!IsApplicationPoolInUse(serverManager, name))
					{
						ApplicationPool val = serverManager.ApplicationPools[name];
						if (val != null)
						{
							ULS.SendTraceTag(1651340344u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application pool '{0}.", name);
							((ConfigurationElementCollectionBase<ApplicationPool>)(object)serverManager.ApplicationPools).Remove(val);
							return true;
						}
					}
					return false;
				});
			}
		}
		ULS.SendTraceTag(1651340345u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' unprovisioning complete.", name);
	}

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
		ULS.SendTraceTag(1651340592u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning site '{0}' at path '{1}'.", name, physicalPath);
		using (ProvisioningLock.Acquire())
		{
			SPIisBinding[] bindings = settings.Bindings.ToArray();
			if (!StaticDeploymentEnabled)
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					Site val = serverManager.Sites[name];
					if (val == null)
					{
						if (settings.UpdateOnly)
						{
							ULS.SendTraceTag(1681078066u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' does not exist; skipping update.", name);
							return false;
						}
						val = serverManager.Sites.Add(name, bindings[0].BindingInformation, bindings[0].Protocol, physicalPath);
					}
					((ConfigurationElementCollectionBase<Binding>)(object)val.Bindings).Clear();
					SPIisBinding[] array2 = bindings;
					foreach (SPIisBinding sPIisBinding2 in array2)
					{
						if (sPIisBinding2.IsSecureBinding)
						{
							ULS.SendTraceTag(1651340594u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding secure binding '{0}' with SSL certificate '{1}:{2}' in store '{3}'.", sPIisBinding2.BindingInformation, sPIisBinding2.CertificateFindType, sPIisBinding2.CertificateFindValue, sPIisBinding2.CertificateStoreName);
							val.Bindings.Add(sPIisBinding2.BindingInformation, sPIisBinding2.GetCertificateHash(), sPIisBinding2.CertificateStoreName);
						}
						else
						{
							ULS.SendTraceTag(1651340595u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding binding '{0}' for protocol '{1}'.", sPIisBinding2.BindingInformation, sPIisBinding2.Protocol);
							val.Bindings.Add(sPIisBinding2.BindingInformation, sPIisBinding2.Protocol);
						}
					}
					Application val2 = val.Applications["/"];
					if (val2 == null)
					{
						val2 = val.Applications.Add("/", physicalPath);
					}
					val2.ApplicationPoolName = applicationPoolName;
					val2.EnabledProtocols = string.Empty;
					Configuration applicationHostConfiguration = serverManager.GetApplicationHostConfiguration();
					if (applicationHostConfiguration == null)
					{
						throw new InvalidOperationException("Application host configuration not found.");
					}
					string name2 = val.Name;
					if (settings.Handlers != null)
					{
						ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/handlers", name2);
						ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
						((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
						foreach (SPIisHandler handler in settings.Handlers)
						{
							ConfigurationElement val3 = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement();
							foreach (string attributeName in handler.GetAttributeNames())
							{
								val3.SetAttributeValue(attributeName, (object)handler.GetAttributeValue(attributeName));
							}
							((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val3);
						}
					}
					if (settings.Modules != null)
					{
						ConfigurationSection section2 = applicationHostConfiguration.GetSection("system.webServer/modules", name2);
						ConfigurationElementCollection collection2 = ((ConfigurationElement)section2).GetCollection();
						((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection2).Clear();
						foreach (SPIisModule module in settings.Modules)
						{
							ConfigurationElement val4 = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection2).CreateElement();
							foreach (string attributeName2 in module.GetAttributeNames())
							{
								val4.SetAttributeValue(attributeName2, (object)module.GetAttributeValue(attributeName2));
							}
							((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection2).Add(val4);
						}
					}
					ConfigurationSection section3 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", name2);
					section3.RevertToParent();
					((ConfigurationElement)section3).SetAttributeValue("enabled", (object)false);
					section3.OverrideMode = (OverrideMode)2;
					ConfigurationSection section4 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/basicAuthentication", name2);
					section4.RevertToParent();
					((ConfigurationElement)section4).SetAttributeValue("enabled", (object)false);
					section4.OverrideMode = (OverrideMode)2;
					ConfigurationSection section5 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/clientCertificateMappingAuthentication", name2);
					section5.RevertToParent();
					((ConfigurationElement)section5).SetAttributeValue("enabled", (object)false);
					section5.OverrideMode = (OverrideMode)2;
					ConfigurationSection section6 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/digestAuthentication", name2);
					section6.RevertToParent();
					((ConfigurationElement)section6).SetAttributeValue("enabled", (object)false);
					section6.OverrideMode = (OverrideMode)2;
					ConfigurationSection section7 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/iisClientCertificateMappingAuthentication", name2);
					section7.RevertToParent();
					((ConfigurationElement)section7).SetAttributeValue("enabled", (object)false);
					section7.OverrideMode = (OverrideMode)2;
					ConfigurationSection section8 = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", name2);
					section8.RevertToParent();
					((ConfigurationElement)section8).SetAttributeValue("enabled", (object)true);
					section8.OverrideMode = (OverrideMode)2;
					return true;
				});
				ULS.SendTraceTag(1651340596u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' provisioning complete.", name);
			}
			else
			{
				ULS.SendTraceTag(4548253u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping provisioning site '{0}' at path '{1}' since IISBlast is enabled (except for bindings).", name, physicalPath);
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					Site val = serverManager.Sites[name];
					if (val == null)
					{
						if (settings.UpdateOnly)
						{
							ULS.SendTraceTag(4548254u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' does not exist; skipping update.", name);
							return false;
						}
						throw new InvalidOperationException("Site not found.");
					}
					((ConfigurationElementCollectionBase<Binding>)(object)val.Bindings).Clear();
					SPIisBinding[] array2 = bindings;
					foreach (SPIisBinding sPIisBinding2 in array2)
					{
						if (sPIisBinding2.IsSecureBinding)
						{
							ULS.SendTraceTag(4548255u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding secure binding '{0}' with SSL certificate '{1}:{2}' in store '{3}'.", sPIisBinding2.BindingInformation, sPIisBinding2.CertificateFindType, sPIisBinding2.CertificateFindValue, sPIisBinding2.CertificateStoreName);
							val.Bindings.Add(sPIisBinding2.BindingInformation, sPIisBinding2.GetCertificateHash(), sPIisBinding2.CertificateStoreName);
						}
						else
						{
							ULS.SendTraceTag(4548256u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding binding '{0}' for protocol '{1}'.", sPIisBinding2.BindingInformation, sPIisBinding2.Protocol);
							val.Bindings.Add(sPIisBinding2.BindingInformation, sPIisBinding2.Protocol);
						}
					}
					return true;
				});
			}
			List<string> addresses = new List<string>();
			List<int> list = new List<int>();
			SPIisBinding[] array = bindings;
			foreach (SPIisBinding sPIisBinding in array)
			{
				if (sPIisBinding.IsIPBinding)
				{
					list.Add(sPIisBinding.Port);
				}
			}
			SPFirewallAssistant.CreateOpenTcpPortRule(name, addresses, list, edgeTraversal: false);
		}
	}

	public static void UnprovisionSite(string name, bool removeApplicationPools)
	{
		if (string.IsNullOrEmpty("name"))
		{
			throw new ArgumentNullException("name");
		}
		ULS.SendTraceTag(1651340597u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unrovisioning site '{0}'.", name);
		using (ProvisioningLock.Acquire())
		{
			if (!StaticDeploymentEnabled)
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
				{
					HashSet<string> hashSet = new HashSet<string>();
					Site val = serverManager.Sites[name];
					if (val != null)
					{
						if (removeApplicationPools)
						{
							foreach (Application item in (ConfigurationElementCollectionBase<Application>)(object)val.Applications)
							{
								hashSet.Add(item.ApplicationPoolName);
							}
						}
						serverManager.Sites.Remove(val);
						if (removeApplicationPools)
						{
							foreach (string item2 in hashSet)
							{
								if (!IsApplicationPoolInUse(serverManager, item2))
								{
									ApplicationPool val2 = serverManager.ApplicationPools[item2];
									if (val2 != null)
									{
										ULS.SendTraceTag(1651340598u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application pool '{0}'.", val2.Name);
										((ConfigurationElementCollectionBase<ApplicationPool>)(object)serverManager.ApplicationPools).Remove(val2);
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
				ULS.SendTraceTag(4756755u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping uprovisioning site '{0}' since IISBlast is enabled.", name);
			}
			SPFirewallAssistant.DeleteRule(name);
		}
		ULS.SendTraceTag(1651340599u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Site '{0}' unprovisioning complete.", name);
	}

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
		ULS.SendTraceTag(1651340600u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning application '{1}' on site '{0}' with application pool '{2}'.", siteName, path, applicationPoolName);
		using (ProvisioningLock.Acquire())
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
			{
				Site val = serverManager.Sites[siteName];
				if (val == null)
				{
					throw new InvalidOperationException("Site not found.");
				}
				Application val2 = val.Applications[path];
				if (val2 == null)
				{
					ULS.SendTraceTag(1651340601u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding new application '{1}' on site '{0}' at physical path '{2}'.", siteName, path, physicalPath);
					val2 = val.Applications.Add(path, physicalPath);
				}
				else
				{
					val2.Path = path;
					VirtualDirectory val3 = val2.VirtualDirectories["/"];
					if (val3 == null)
					{
						ULS.SendTraceTag(1651340848u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding new root virtual directory for application '{1}' on site '{0}' at physical path '{2}'.", siteName, path, physicalPath);
						val3 = val2.VirtualDirectories.Add(path, physicalPath);
					}
					else
					{
						ULS.SendTraceTag(1651340849u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting physical path for application '{1}' on site '{0}' to '{2}'.", siteName, path, physicalPath);
						val3.PhysicalPath = physicalPath;
					}
				}
				ULS.SendTraceTag(1651340850u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool for application '{1}' on site '{0}' to '{2}'.", siteName, path, applicationPoolName);
				val2.ApplicationPoolName = applicationPoolName;
				string text = JoinStrings(",", settings.EnabledProtocols);
				ULS.SendTraceTag(1651340851u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting enabled protocols for application '{1}' on site '{0}' to '{2}'.", siteName, path, text);
				val2.EnabledProtocols = text;
				return true;
			});
			ULS.SendTraceTag(1651340852u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application '{1}' provisioning complete on site '{0}'.", siteName, path);
		}
	}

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
		ULS.SendTraceTag(1651340853u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning application '{1}' on site '{0}'.", siteName, path);
		using (ProvisioningLock.Acquire())
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager serverManager)
			{
				Site val = serverManager.Sites[siteName];
				if (val == null)
				{
					throw new InvalidOperationException();
				}
				Application val2 = val.Applications[path];
				if (val2 != null)
				{
					ApplicationPool val3 = serverManager.ApplicationPools[val2.ApplicationPoolName];
					ULS.SendTraceTag(1651340854u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application '{1}' on site '{0}'.", siteName, path);
					((ConfigurationElementCollectionBase<Application>)(object)val.Applications).Remove(val2);
					if (removeApplicationPool && val3 != null && !IsApplicationPoolInUse(serverManager, val3.Name))
					{
						if (!StaticDeploymentEnabled)
						{
							ULS.SendTraceTag(1651340855u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing application pool '{0}'.", val3.Name);
							((ConfigurationElementCollectionBase<ApplicationPool>)(object)serverManager.ApplicationPools).Remove(val3);
						}
						else
						{
							ULS.SendTraceTag(5828834u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled.  Skipping removal of application pool '{0}'.", val3.Name);
						}
					}
				}
				return true;
			});
		}
		ULS.SendTraceTag(1651340856u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application '{1}' provisioning complete on site '{0}'.", siteName, path);
	}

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
		foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)serverManager.Sites)
		{
			foreach (Application item2 in (ConfigurationElementCollectionBase<Application>)(object)item.Applications)
			{
				if (item2.ApplicationPoolName.Equals(name, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1651341109u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' is in use by application '{2}' on site '{1}'.", name, item.Name, item2.Path);
					return true;
				}
			}
		}
		return false;
	}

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
		foreach (string @string in strings)
		{
			if (flag)
			{
				stringBuilder.Append(separator);
			}
			else
			{
				flag = true;
			}
			stringBuilder.Append(@string);
		}
		return stringBuilder.ToString();
	}

	private static ProcessModelIdentityType GetIdentityType(SecurityIdentifier sid)
	{
		if (null == sid)
		{
			throw new ArgumentNullException("sid");
		}
		if (!sid.IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			if (!sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
			{
				if (!sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
				{
					return (ProcessModelIdentityType)3;
				}
				return (ProcessModelIdentityType)0;
			}
			return (ProcessModelIdentityType)1;
		}
		return (ProcessModelIdentityType)2;
	}

	private static string GetStaticDeploymentSentinelFilePath()
	{
		return Path.Combine(SPAdministrationServiceUtilities.GetRootSetupPath(WEB_CONFIG_PATH), "IISBlastEnabled.txt");
	}
}
