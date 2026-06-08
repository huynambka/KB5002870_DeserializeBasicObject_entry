using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Xml;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Metabase;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Web.Administration;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C7A RID: 3194
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal static class SPProvisioningAssistant
	{
		// Token: 0x060088E4 RID: 35044 RVA: 0x003C72D5 File Offset: 0x003C54D5
		internal static Version GetBuildVersion()
		{
			return new Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);
		}

		// Token: 0x060088E5 RID: 35045 RVA: 0x003C72F0 File Offset: 0x003C54F0
		internal static Version GetBinaryVersion(Version buildVersion)
		{
			return new Version(buildVersion.Major, 0, 0, buildVersion.Build);
		}

		// Token: 0x060088E6 RID: 35046 RVA: 0x003C7308 File Offset: 0x003C5508
		public static void ProvisionApplicationPool(string applicationPoolId, int identityType, string username, SecureString secStrPassword)
		{
			ULS.SendTraceTag(959865716U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionApplicationPool({0},{1},{2},****)", new object[] { applicationPoolId, identityType, username }) });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				if (SPUserUtility.VirtualAccountEnabled && identityType == 4)
				{
					ULS.SendTraceTag(25486594U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring IIS application pool '{0}' is created with identity type '{1}' before configuring it.", new object[] { applicationPoolId, identityType });
					using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolId))
					{
						spiisApplicationPool.Provision();
						spiisApplicationPool.CurrentIdentityType = (IdentityType)identityType;
						spiisApplicationPool.Update();
					}
				}
				SPProvisioningAssistant.AddGroupMember(username, SPProvisioningAssistant.SPGroupsEnum.IIS_WPG);
				if (identityType == 3 || identityType == 4)
				{
					SPProvisioningAssistant.AddGroupMember(username, SPProvisioningAssistant.SPGroupsEnum.PerformanceMonitorUsers);
				}
				ULS.SendTraceTag(959865717U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Adding the application pool, {0}, to the metabase.", new object[] { applicationPoolId });
				using (SPIisApplicationPool spiisApplicationPool2 = new SPIisApplicationPool(applicationPoolId))
				{
					spiisApplicationPool2.Provision();
					ULS.SendTraceTag(959865718U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting application pool defaults in the metabase.", new object[] { applicationPoolId });
					spiisApplicationPool2.CurrentIdentityType = (IdentityType)identityType;
					if (identityType == 3)
					{
						spiisApplicationPool2.Username = username;
						spiisApplicationPool2.Password = secStrPassword;
					}
					if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						spiisApplicationPool2.IdleTimeout = new TimeSpan(0L);
						spiisApplicationPool2.PeriodicRestartTime = 0U;
						spiisApplicationPool2.LogEventOnRecycle = true;
						spiisApplicationPool2.RapidFailProtectionMaxCrashes = 10;
						spiisApplicationPool2.ManagedRuntimeVersion = "v4.0";
						Random random = new Random();
						int num = random.Next(1, 3);
						int num2 = random.Next(0, 59);
						spiisApplicationPool2.PeriodicRestartSchedule = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
						{
							num.ToString("00", CultureInfo.InvariantCulture),
							num2.ToString("00", CultureInfo.InvariantCulture)
						});
						ULS.SendTraceTag(959865720U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to set the managed pipeline mode for the application pool.", new object[] { applicationPoolId });
						spiisApplicationPool2.ManagedPipelineMode = PipelineMode.Integrated;
					}
					else
					{
						ULS.SendTraceTag(5645655U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping configuration of application pool {0} except for identity.", new object[] { applicationPoolId });
					}
					ULS.SendTraceTag(959865719U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Committing application property changes.", new object[] { applicationPoolId });
					spiisApplicationPool2.Update();
					ULS.SendTraceTag(959865721U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The managed pipeline mode was set successfully.", new object[] { applicationPoolId });
				}
				SPIisApplicationPool.EnableLoadUserProfile(applicationPoolId);
				if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					ULS.SendTraceTag(1668166263U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding the application pool ({0}) from the SharePoint global module precondition list.", new object[] { applicationPoolId });
					SPApplicationHostConfiguration.EnsureGlobalModuleAppPool(applicationPoolId);
				}
				else
				{
					ULS.SendTraceTag(5645656U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping global module configuration for application pool {0}.", new object[] { applicationPoolId });
				}
			}
			ULS.SendTraceTag(959865904U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.ProvisionApplicationPool" });
		}

		// Token: 0x060088E7 RID: 35047 RVA: 0x003C7688 File Offset: 0x003C5888
		private static bool ApplicationPoolIsInUse(string applicationPoolId)
		{
			try
			{
				using (ServerManager serverManager = new ServerManager())
				{
					foreach (Site site in serverManager.Sites)
					{
						foreach (Application application in site.Applications)
						{
							if (application.ApplicationPoolName.Equals(applicationPoolId, StringComparison.InvariantCultureIgnoreCase))
							{
								return true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959865905U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error occured while attempting to determine if the application pool {0} is in use.  Delete the application pool manually if it is unused. {1}", new object[]
				{
					applicationPoolId,
					ex.ToString()
				});
			}
			return false;
		}

		// Token: 0x060088E8 RID: 35048 RVA: 0x003C7784 File Offset: 0x003C5984
		public static void UnprovisionApplicationPool(string applicationPoolId)
		{
			ULS.SendTraceTag(959865906U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionApplicationPool({0})", new object[] { applicationPoolId }) });
			if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				ULS.SendTraceTag(5325580U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping removal of application pool {0}.", new object[] { applicationPoolId });
			}
			else
			{
				using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
				{
					if (SPProvisioningAssistant.ApplicationPoolIsInUse(applicationPoolId))
					{
						ULS.SendTraceTag(959865907U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The application pool, {0}, is in use and cannot be deleted.", new object[] { applicationPoolId });
					}
					else
					{
						ULS.SendTraceTag(1668166264U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing the application pool ({0}) from the SharePoint global module precondition list.", new object[] { applicationPoolId });
						SPApplicationHostConfiguration.RemoveGlobalModuleAppPool(applicationPoolId);
						try
						{
							using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolId))
							{
								spiisApplicationPool.Unprovision();
							}
						}
						catch (COMException)
						{
						}
					}
				}
			}
			ULS.SendTraceTag(959865908U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.UnprovisionApplicationPool" });
		}

		// Token: 0x060088E9 RID: 35049 RVA: 0x003C78E0 File Offset: 0x003C5AE0
		public static void EnableIisIntegratedMode(string applicationPoolId)
		{
			ULS.SendTraceTag(963472230U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.EnableIisIntegratedMode({0})", new object[] { applicationPoolId }) });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolId))
				{
					spiisApplicationPool.ManagedPipelineMode = PipelineMode.Integrated;
					spiisApplicationPool.Update();
				}
			}
			ULS.SendTraceTag(963472231U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.EnableIisIntegratedMode" });
		}

		// Token: 0x060088EA RID: 35050 RVA: 0x003C79A8 File Offset: 0x003C5BA8
		public static void SetManagedRuntimeVersion(string applicationPoolId)
		{
			ULS.SendTraceTag(1802057333U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.SetManagedRuntimeVersion({0})", new object[] { applicationPoolId }) });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(applicationPoolId))
				{
					spiisApplicationPool.ManagedRuntimeVersion = "v4.0";
					spiisApplicationPool.Update();
				}
			}
			ULS.SendTraceTag(1802057334U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.SetManagedRuntimeVersion" });
		}

		// Token: 0x060088EB RID: 35051 RVA: 0x003C7A74 File Offset: 0x003C5C74
		public static void AddCertificateToStore(int certSystemStoreType, string storeName, SecureString certData, SecureString certPassword)
		{
			SPProvisioningAssistant.AddCertificateToStore(certSystemStoreType, storeName, certData, certPassword, null);
		}

		// Token: 0x060088EC RID: 35052 RVA: 0x003C7A80 File Offset: 0x003C5C80
		public static void AddCertificateToStore(int certSystemStoreType, string storeName, SecureString certData, SecureString certPassword, CryptoKeySecurity certKeySecurity)
		{
			X509Store x509Store = null;
			bool flag = false;
			IntPtr intPtr = IntPtr.Zero;
			X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet;
			try
			{
				if (certSystemStoreType == 131072)
				{
					x509Store = new X509Store(storeName, StoreLocation.LocalMachine);
					x509KeyStorageFlags |= X509KeyStorageFlags.MachineKeySet;
				}
				else
				{
					intPtr = SPProvisioningAssistant.UnsafeNativeMethods.CertOpenStore(10, 0, 0, certSystemStoreType, storeName);
					x509Store = new X509Store(intPtr);
				}
				byte[] array = Convert.FromBase64String(SPSecureString.ToString(certData));
				X509Certificate2 x509Certificate = new X509Certificate2();
				if (certPassword == null)
				{
					x509Certificate.Import(array);
				}
				else
				{
					x509Certificate.Import(array, certPassword, x509KeyStorageFlags);
				}
				x509Store.Open(OpenFlags.ReadWrite | OpenFlags.OpenExistingOnly);
				flag = true;
				if (!x509Store.Certificates.Contains(x509Certificate))
				{
					if (certKeySecurity != null && x509Certificate.HasPrivateKey)
					{
						Microsoft.SharePoint.Utilities.CertificateManager.SetKeyContainerSecurity(x509Certificate, certKeySecurity);
					}
					x509Store.Add(x509Certificate);
				}
			}
			finally
			{
				if (flag)
				{
					x509Store.Close();
				}
				if (IntPtr.Zero != intPtr)
				{
					SPProvisioningAssistant.UnsafeNativeMethods.CertCloseStore(intPtr, 0);
				}
			}
		}

		// Token: 0x060088ED RID: 35053 RVA: 0x003C7B5C File Offset: 0x003C5D5C
		public static void ProvisionProcessIdentity(string strUserName, SecureString secStrPassword, IdentityType identityType, bool isAdminProcess, bool isWindowsService, bool needsLaunchOnBehalfOfPrivileges, string strServiceName, bool delayRestartTimer)
		{
			ULS.SendTraceTag(959865909U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionProcessIdentity({0},{1},{2},{3},{4},{5})", new object[] { strUserName, identityType, isAdminProcess, isWindowsService, strServiceName, delayRestartTimer }) });
			if (isAdminProcess)
			{
				SPProvisioningAssistant.AddGroupMember(strUserName, SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG);
				SPProvisioningAssistant.AddGroupMember(strUserName, SPProvisioningAssistant.SPGroupsEnum.IIS_WPG);
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(strUserName))
				{
					SPProvisioningAssistant.AddGroupMember(strUserName, SPProvisioningAssistant.SPGroupsEnum.WSS_RESTRICTED_WPG);
				}
				else
				{
					SPProvisioningAssistant.SetGroupMember(strUserName, SPProvisioningAssistant.SPGroupsEnum.WSS_RESTRICTED_WPG);
				}
			}
			else
			{
				SPProvisioningAssistant.AddGroupMember(strUserName, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
			}
			if (needsLaunchOnBehalfOfPrivileges)
			{
				SPProvisioningAssistant.AddLaunchOnBehalfOfPrivileges(strUserName);
			}
			if (isWindowsService)
			{
				SPAdvApi32.ChangeServiceConfiguration(strServiceName, strUserName, secStrPassword, identityType, delayRestartTimer);
			}
			if (delayRestartTimer)
			{
				Thread thread = new Thread(new ThreadStart(SPAdministrationOperation.DelayRestartTimerThreadProc));
				thread.Start();
			}
			ULS.SendTraceTag(959865910U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.ProvisionProcessIdentity" });
		}

		// Token: 0x060088EE RID: 35054 RVA: 0x003C7C68 File Offset: 0x003C5E68
		public static void ProvisionWebApplication(string webApplicationName, string applicationPoolName, SPIisSettings[] settings, bool adminWebApp)
		{
			ULS.SendTraceTag(959865911U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionApplicationPool({0}, {1}, <iisSettings>)", new object[] { webApplicationName, applicationPoolName }) });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				foreach (SPIisSettings spiisSettings in settings)
				{
					string serverComment = spiisSettings.ServerComment;
					SPIisWebSite spiisWebSite = null;
					int unusedInstanceId;
					try
					{
						ULS.SendTraceTag(959865912U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning Iis Web Site {0}", new object[] { serverComment }) });
						if (!SPProvisioningAssistant.IsNtfs(spiisSettings.Path))
						{
							bool flag = false;
							string wwwrootPath = SPAdministrationServiceUtilities.WWWRootPath;
							if (!string.IsNullOrEmpty(wwwrootPath))
							{
								string text = spiisSettings.Path.ToString();
								int num = text.IndexOf(wwwrootPath.Substring(1));
								if (num != -1)
								{
									text = wwwrootPath + text.Substring(num + wwwrootPath.Length - 1);
									DirectoryInfo directoryInfo = new DirectoryInfo(text);
									if (SPProvisioningAssistant.IsNtfs(directoryInfo))
									{
										spiisSettings.Path = directoryInfo;
										flag = true;
									}
								}
							}
							if (!flag)
							{
								throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The filesystem path for the IIS web site does not point to an NTFS drive.  SharePoint requires all web servers in the farm to be configured identically.  This requirement extends to drive letter names.", new object[0]));
							}
						}
						if (SPIisWebSite.LookupByServerComment(serverComment, out unusedInstanceId))
						{
							ULS.SendTraceTag(959865913U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Found an iis web site named {0}", new object[] { serverComment }) });
							SPProvisioningAssistant.StopSitesWithMatchingBindings(spiisSettings);
							spiisWebSite = new SPIisWebSite(unusedInstanceId);
						}
						else
						{
							ULS.SendTraceTag(959865953U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Did not find iis web site named {0}", new object[] { serverComment }) });
							SPProvisioningAssistant.StopSitesWithMatchingBindings(spiisSettings);
							unusedInstanceId = SPIisWebSite.GetUnusedInstanceId(spiisSettings.PreferredInstanceId);
							if (!SPIisProvisioningAssistant.StaticDeploymentEnabled && Directory.Exists(spiisSettings.Path.FullName))
							{
								string text2 = spiisSettings.Path.FullName + ".backup." + Guid.NewGuid();
								ULS.SendTraceTag(4334471U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPProvisioningAssistant.ProvisionWebApplication: Directory '{0}' exists, renaming to '{1}' and will use directory '{0}'.", new object[] { spiisSettings.Path, text2 });
								Directory.Move(spiisSettings.Path.FullName, text2);
							}
							string fullName = spiisSettings.Path.FullName;
							spiisWebSite = new SPIisWebSite(unusedInstanceId, serverComment, fullName);
							if (spiisSettings.PreferredInstanceId != unusedInstanceId)
							{
								ULS.SendMappedEventTag(959865954U, ULSEvent.eventWSS_IisInstanceIdInUse, new object[] { string.Format(CultureInfo.InvariantCulture, "When provisioning the IIS Web Site {0}, SharePoint was unable to use the preferred instance id, {1}.A new random id, {2}, was used instead.  This may break load-balanced scenarios which require the instance id to be consistent accross all web front end machines.  To fix this, you will need to change the instance id of the web site using id {1} to use a new id using IIS management tools.  Then, you will need to change the id of the SharePoint web site from {2} to {1}.", new object[] { spiisSettings.ServerComment, spiisSettings.PreferredInstanceId, unusedInstanceId }) });
							}
						}
						SPProvisioningAssistant.ApplySettingsToSite(spiisWebSite, spiisSettings, applicationPoolName, adminWebApp);
					}
					finally
					{
						if (spiisWebSite != null)
						{
							spiisWebSite.Dispose();
						}
					}
					using (SPIisWebSite spiisWebSite2 = new SPIisWebSite(unusedInstanceId))
					{
						spiisWebSite2.Start();
					}
					using (SPIisWebSite spiisWebSite3 = new SPIisWebSite(unusedInstanceId))
					{
						try
						{
							ULS.SendTraceTag(959865955U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to set the HttpErrorsExistingResponse for the iis web site, {0}.", new object[] { spiisSettings.ServerComment });
							spiisWebSite3.HttpErrorsExistingResponse = HttpErrorsExistingResponseOptions.PassThrough;
							spiisWebSite3.Update();
							ULS.SendTraceTag(959865956U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "HttpErrorsExistingResponse was set successfully.");
						}
						catch
						{
							ULS.SendTraceTag(959865957U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "HttpErrorsExistingResponse could not be set successfully.  This may be expected for some versions of IIS.");
						}
					}
					List<string> list = new List<string>();
					List<int> list2 = new List<int>();
					foreach (SPServerBinding spserverBinding in spiisSettings.ServerBindings)
					{
						list2.Add(spserverBinding.Port);
					}
					foreach (SPSecureBinding spsecureBinding in spiisSettings.SecureBindings)
					{
						list2.Add(spsecureBinding.Port);
					}
					SPFirewallAssistant.CreateOpenTcpPortRule(spiisSettings.ServerComment, list, list2, !adminWebApp);
				}
				SPProvisioningAssistant.EnsureMimeMap();
			}
			ULS.SendTraceTag(959865958U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.ProvisionWebApplication" });
		}

		// Token: 0x060088EF RID: 35055 RVA: 0x003C81B0 File Offset: 0x003C63B0
		public static void UnprovisionWebApplication(bool deleteWebSites, string[] serverComments)
		{
			ULS.SendTraceTag(959865959U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Entered SPProvisioningAssistant.UnprovisionWebApplication" });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				foreach (string text in serverComments)
				{
					ULS.SendTraceTag(959865960U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unprovisioning Iis Web Site {0}", new object[] { text }) });
					int num;
					if (SPIisWebSite.LookupByServerComment(text, out num))
					{
						ULS.SendTraceTag(959865961U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "{0} exists on the local box.  Unprovisioning will continue.", new object[] { text }) });
						SPIisWebSite spiisWebSite2;
						SPIisWebSite spiisWebSite = (spiisWebSite2 = new SPIisWebSite(num));
						try
						{
							DirectoryInfo directoryInfo = null;
							try
							{
								using (SPIisVirtualDirectory rootVirtualDirectory = spiisWebSite.RootVirtualDirectory)
								{
									directoryInfo = rootVirtualDirectory.Path;
									using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(rootVirtualDirectory.ApplicationPoolId))
									{
										spiisApplicationPool.Recycle();
									}
								}
							}
							catch
							{
							}
							try
							{
								spiisWebSite.Stop();
							}
							catch
							{
							}
							if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
							{
								ULS.SendTraceTag(4781852U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping removal of site {0}.", new object[] { text });
							}
							else
							{
								if (deleteWebSites)
								{
									ULS.SendTraceTag(959865962U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The administrator has chosen to completely delete {0}.", new object[] { text });
									spiisWebSite.Unprovision();
									try
									{
										if (directoryInfo != null)
										{
											SPProvisioningAssistant.DeleteFileOrDirectory(directoryInfo);
										}
										goto IL_0543;
									}
									catch
									{
										goto IL_0543;
									}
								}
								ULS.SendTraceTag(959865963U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The administrator has chosen to partially unprovision {0}.", new object[] { text });
								ULS.SendTraceTag(959865964U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting SharePoint virtual directories under {0}.", new object[] { text });
								try
								{
									SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_VirtualDirectories);
									SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_VirtualDirectoriesCurrentVersion);
									SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_VirtualDirectoriesClaimsAuth);
									SPProvisioningAssistant.DeleteStaticVirtualDirectories(spiisWebSite);
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(959865965U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while deleting SharePoint virtual directories under {0}.  This error will be ignored and unprovisioning will continue: {1}", new object[]
									{
										text,
										ex.ToString()
									});
								}
								using (SPIisVirtualDirectory rootVirtualDirectory2 = spiisWebSite.RootVirtualDirectory)
								{
									ULS.SendTraceTag(959865966U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing the asp.net *script map from {0}.", new object[] { text });
									try
									{
										SPProvisioningAssistant.RemoveAspNetAsWildCardScriptMap(rootVirtualDirectory2, false);
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(959865967U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing the asp.net *script map from {0}. This error will be ignored and unprovisioning will continue: {1}", new object[]
										{
											text,
											ex2.ToString()
										});
									}
									ULS.SendTraceTag(959865968U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing core web.config settings from {0}.", new object[] { text });
									try
									{
										SPProvisioningAssistant.CleanupWebConfig(rootVirtualDirectory2);
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(959865969U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing core web.config settings from {0}. This error will be ignored and unprovisioning will continue: {1}", new object[]
										{
											text,
											ex3.ToString()
										});
									}
									ULS.SendTraceTag(959865970U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing services.cnf from virtual directory of {0}.", new object[] { text });
									try
									{
										SPProvisioningAssistant.DeleteFileOrDirectory(new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\services.cnf"));
									}
									catch (Exception ex4)
									{
										ULS.SendTraceTag(959865971U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing services.cnf from {0}. This IIS site cannot be re-used until it is removed: {1}", new object[]
										{
											text,
											ex4.ToString()
										});
									}
									ULS.SendTraceTag(959865972U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing version information from service.cnf in virtual directory of {0}.", new object[] { text });
									try
									{
										FileInfo fileInfo = new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\service.cnf");
										FileInfo fileInfo2 = new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\service.cnf.temp");
										using (StreamReader streamReader = new StreamReader(fileInfo.FullName))
										{
											using (StreamWriter streamWriter = fileInfo2.CreateText())
											{
												string text2 = string.Format(CultureInfo.InvariantCulture, SPConstants.vtiMetadictFormat, new object[] { SPProvisioningAssistant.CurrentBinaryVersion });
												string text3;
												while ((text3 = streamReader.ReadLine()) != null)
												{
													if (!Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(text3, SPConstants.vtiEncoding) && !Microsoft.SharePoint.Utilities.SPUtilityInternal.StsCompareStrings(text3, text2))
													{
														streamWriter.WriteLine(text3);
													}
												}
											}
										}
										File.Replace(fileInfo2.FullName, fileInfo.FullName, null);
									}
									catch (Exception ex5)
									{
										ULS.SendTraceTag(959865973U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing version information from service.cnf in virtual directory of {0}. This IIS site cannot be re-used until it is removed: {1}", new object[]
										{
											text,
											ex5.ToString()
										});
									}
									ULS.SendTraceTag(1668166265U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing buildversion.cnf from virtual directory of {0}.", new object[] { text });
									try
									{
										SPProvisioningAssistant.DeleteFileOrDirectory(new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\buildversion.cnf"));
									}
									catch (Exception ex6)
									{
										ULS.SendTraceTag(1668166266U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing buildversion.cnf from {0}. This IIS site cannot be re-used until it is removed: {1}", new object[]
										{
											text,
											ex6.ToString()
										});
									}
									rootVirtualDirectory2.Update();
								}
							}
							IL_0543:;
						}
						finally
						{
							if (spiisWebSite2 != null)
							{
								((IDisposable)spiisWebSite2).Dispose();
							}
						}
						SPFirewallAssistant.DeleteRule(text);
					}
				}
			}
			ULS.SendTraceTag(959865974U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.UnprovisionWebApplication" });
		}

		// Token: 0x060088F0 RID: 35056 RVA: 0x003C88E0 File Offset: 0x003C6AE0
		public static void ChangeSiteBindings(string fromServerComment, int fromPort, string fromHost, int toPort, string toHost, bool bSecure)
		{
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				int num;
				if (!SPIisWebSite.LookupByServerComment(fromServerComment, out num))
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "CantFindIISInstanceFromName", new object[] { fromServerComment }));
				}
				using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
				{
					string[] array;
					if (bSecure)
					{
						array = spiisWebSite.SecureBindings;
					}
					else
					{
						array = spiisWebSite.ServerBindings;
					}
					for (int i = 0; i < array.Length; i++)
					{
						string text;
						int num2;
						string text2;
						if (!SPServerBinding.TryParseBinding(array[i], out text, out num2, out text2))
						{
							ULS.SendTraceTag(24499106U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", new object[] { array[i] });
						}
						else if (num2 == fromPort && string.Compare(text2, fromHost, true, CultureInfo.InvariantCulture) == 0)
						{
							array[i] = string.Concat(new string[]
							{
								text,
								":",
								toPort.ToString(CultureInfo.InvariantCulture),
								":",
								toHost.Trim()
							});
							if (bSecure)
							{
								spiisWebSite.SecureBindings = array;
							}
							else
							{
								spiisWebSite.ServerBindings = array;
							}
							spiisWebSite.Update();
							spiisWebSite.Restart();
							return;
						}
					}
				}
			}
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "CantFindIISBindingFromUrl", new object[]
			{
				fromServerComment,
				fromHost,
				fromPort.ToString(CultureInfo.InvariantCulture),
				CultureInfo.CurrentCulture
			}));
		}

		// Token: 0x060088F1 RID: 35057 RVA: 0x003C8A9C File Offset: 0x003C6C9C
		internal static void DeleteFileOrDirectory(FileSystemInfo fi)
		{
			try
			{
				if (fi.Exists)
				{
					string text = fi.FullName;
					text = text.TrimEnd(new char[] { '\\' });
					text += string.Format(CultureInfo.InvariantCulture, ".{0}.tmp", new object[] { Guid.NewGuid() });
					try
					{
						SPProvisioningAssistant.MoveFileOrDirectory(fi, text, true);
					}
					finally
					{
						if (fi is DirectoryInfo)
						{
							Directory.Delete(text, true);
						}
						else
						{
							File.Delete(text);
						}
					}
				}
			}
			catch (DirectoryNotFoundException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		}

		// Token: 0x060088F2 RID: 35058 RVA: 0x003C8B4C File Offset: 0x003C6D4C
		private static void EmptyFileOrDirectory(FileSystemInfo fi, string emptyToPath)
		{
			try
			{
				ULS.SendTraceTag(6693140U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Emptying {0} to {1}", new object[] { fi.FullName, emptyToPath }) });
				if (fi.Exists)
				{
					DirectoryInfo directoryInfo = fi as DirectoryInfo;
					if (directoryInfo != null)
					{
						List<Exception> list = new List<Exception>();
						if (!Directory.Exists(emptyToPath))
						{
							Directory.CreateDirectory(emptyToPath);
						}
						try
						{
							foreach (FileInfo fileInfo in directoryInfo.EnumerateFiles())
							{
								try
								{
									string text = Path.Combine(emptyToPath, string.Format(CultureInfo.InvariantCulture, "{0}.{1}.empty.tmp", new object[]
									{
										fileInfo.Name,
										Guid.NewGuid()
									}));
									SPProvisioningAssistant.MoveFileOrDirectory(fileInfo, text, false);
								}
								catch (IOException ex)
								{
									list.Add(ex);
									ULS.SendTraceTag(6693141U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Moving file '{0}' to '{1}' failed: {2}", new object[] { fileInfo.FullName, emptyToPath, ex }) });
								}
							}
							foreach (DirectoryInfo directoryInfo2 in directoryInfo.EnumerateDirectories())
							{
								string text2 = Path.Combine(emptyToPath, string.Format(CultureInfo.InvariantCulture, "{0}.{1}.empty.tmp", new object[]
								{
									directoryInfo2.Name,
									Guid.NewGuid()
								}));
								try
								{
									SPProvisioningAssistant.MoveFileOrDirectory(directoryInfo2, text2, false);
								}
								catch (IOException ex2)
								{
									list.Add(ex2);
									string text3 = Path.Combine(emptyToPath, string.Format(CultureInfo.InvariantCulture, "{0}.{1}.rec.tmp", new object[]
									{
										directoryInfo2.Name,
										Guid.NewGuid()
									}));
									ULS.SendTraceTag(6693142U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Emptying '{0}' to '{1}' failed, trying to empty that directory to '{2}': {3}", new object[] { directoryInfo2.FullName, text2, text3, ex2 }) });
									SPProvisioningAssistant.EmptyFileOrDirectory(directoryInfo2, text3);
								}
							}
							if (list.Count != 0)
							{
								throw new AggregateException(string.Format(CultureInfo.InvariantCulture, "Failed to empty '{0}'", new object[] { fi.FullName }), list);
							}
							goto IL_0390;
						}
						finally
						{
							ULS.SendTraceTag(6693143U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Trying to delete the target path '{0}'", new object[] { emptyToPath }) });
							try
							{
								Directory.Delete(emptyToPath, true);
							}
							catch (IOException ex3)
							{
								ULS.SendTraceTag(6693144U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to delete the target path '{0}': {1}", new object[] { emptyToPath, ex3 }) });
							}
						}
					}
					ULS.SendTraceTag(6693145U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Trying to delete the file to empty path '{0}'", new object[] { fi.FullName }) });
					fi.Delete();
				}
				IL_0390:;
			}
			catch (DirectoryNotFoundException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		}

		// Token: 0x060088F3 RID: 35059 RVA: 0x003C8FB8 File Offset: 0x003C71B8
		internal static void EmptyFileOrDirectory(FileSystemInfo fi)
		{
			if (fi.Exists)
			{
				string text = fi.FullName;
				text = text.TrimEnd(new char[] { '\\' });
				text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.tmp", new object[]
				{
					text,
					Guid.NewGuid()
				});
				SPProvisioningAssistant.EmptyFileOrDirectory(fi, text);
			}
		}

		// Token: 0x060088F4 RID: 35060 RVA: 0x003C9018 File Offset: 0x003C7218
		internal static void MoveFileOrDirectory(FileSystemInfo fi, string newPath, bool ignoreNotFound = false)
		{
			int num = 0;
			string fullName = fi.FullName;
			Exception ex;
			for (;;)
			{
				ex = null;
				try
				{
					DirectoryInfo directoryInfo = fi as DirectoryInfo;
					if (directoryInfo != null)
					{
						DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();
						if (!directorySecurity.AreAccessRulesCanonical)
						{
							directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
						}
						directoryInfo.MoveTo(newPath);
						directoryInfo.SetAccessControl(directorySecurity);
					}
					else
					{
						FileInfo fileInfo = fi as FileInfo;
						FileSecurity fileSecurity = fileInfo.GetAccessControl();
						if (!fileSecurity.AreAccessRulesCanonical)
						{
							fileSecurity = SPProvisioningAssistant.CreateDuplicateAcl<FileSecurity>(fileSecurity);
						}
						fileInfo.MoveTo(newPath);
						fileInfo.SetAccessControl(fileSecurity);
					}
					return;
				}
				catch (FileNotFoundException ex2)
				{
					ex = ex2;
					if (ignoreNotFound)
					{
						num = SPConstants.MaxFileAccessAttempts + 1;
					}
				}
				catch (IOException ex3)
				{
					ex = ex3;
				}
				catch (SecurityException ex4)
				{
					ex = ex4;
				}
				catch (UnauthorizedAccessException ex5)
				{
					ex = ex5;
				}
				ULS.SendTraceTag(6693146U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception during move {0} => {1}, attempt {2}/{3} retrying in {4}: {5}", new object[]
				{
					fullName,
					newPath,
					num,
					SPConstants.MaxFileAccessAttempts,
					SPProvisioningAssistant.GetDelay(num),
					ex
				}) });
				if (num > SPConstants.MaxFileAccessAttempts)
				{
					break;
				}
				Thread.Sleep(SPProvisioningAssistant.GetDelay(num));
				num++;
			}
			throw ex;
		}

		// Token: 0x060088F5 RID: 35061 RVA: 0x003C918C File Offset: 0x003C738C
		public static void DoAdditionalWssWebApplicationProvisioning(SPIisSettings[] settingsCollection, bool adminSite)
		{
			ULS.SendTraceTag(959865975U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Entered SPProvisioningAssistant.DoAdditionalWssWebApplicationProvisioning" });
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				SPProvisioningAssistant.AddIsapiExtensionRestriction();
				foreach (SPIisSettings spiisSettings in settingsCollection)
				{
					ULS.SendTraceTag(2172998U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Performing initial cleanup for {0}", new object[] { spiisSettings.ServerComment }) });
					if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						ULS.SendTraceTag(4318923U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping delete of _forms and _trust directories for site {0}.", new object[] { spiisSettings.ServerComment });
					}
					else
					{
						SPProvisioningAssistant.DeleteFileOrDirectory(new DirectoryInfo(spiisSettings.Path.ToString() + "\\_forms"));
						SPProvisioningAssistant.DeleteFileOrDirectory(new DirectoryInfo(spiisSettings.Path.ToString() + "\\_trust"));
					}
					int num;
					if (!SPIisWebSite.LookupByServerComment(spiisSettings.ServerComment, out num))
					{
						throw new InvalidOperationException();
					}
					using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
					{
						SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_ClaimsAuthWindowsVirtualDirectories);
						SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_ClaimsAuthFormsVirtualDirectories);
						SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_ClaimsAuthVirtualDirectories);
					}
				}
				foreach (SPIisSettings spiisSettings2 in settingsCollection)
				{
					if (spiisSettings2.IsAnonymousOnly)
					{
						ULS.SendTraceTag(2238107U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Skipping IisSetting", new object[] { spiisSettings2.ServerComment }) });
					}
					else
					{
						ULS.SendTraceTag(959865976U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Performing additional provisioning for {0}", new object[] { spiisSettings2.ServerComment }) });
						int num2;
						if (!SPIisWebSite.LookupByServerComment(spiisSettings2.ServerComment, out num2))
						{
							throw new InvalidOperationException();
						}
						using (SPIisWebSite spiisWebSite2 = new SPIisWebSite(num2))
						{
							SPProvisioningAssistant.CreateVirtualDirectories(spiisSettings2.ServerComment, adminSite);
							SPProvisioningAssistant.SetupClaimsAuthDirectories(spiisSettings2);
							SPProvisioningAssistant.SetupClaimsAuthVirtualDirectories(spiisWebSite2, spiisSettings2);
							using (SPIisVirtualDirectory rootVirtualDirectory = spiisWebSite2.RootVirtualDirectory)
							{
								SPProvisioningAssistant.AddCustomHeaders(rootVirtualDirectory, spiisSettings2.EnableClientIntegration);
								if (spiisSettings2.AuthenticationMode == AuthenticationMode.Windows || spiisSettings2.UseClaimsAuthentication)
								{
									SPProvisioningAssistant.SetAuthenticationProviders(rootVirtualDirectory, spiisSettings2.DisableKerberos);
								}
								SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = rootVirtualDirectory.AuthorizationProtocols & (SPIisVirtualDirectory.AuthorizationFlags.MD5 | SPIisVirtualDirectory.AuthorizationFlags.Passport);
								rootVirtualDirectory.AuthorizationProtocols = spiisSettings2.AuthorizationFlags | authorizationFlags;
								spiisWebSite2.Update();
								rootVirtualDirectory.Update();
							}
						}
						SPProvisioningAssistant.EnsureAnonAccessSettings(spiisSettings2.ServerComment);
					}
				}
			}
			ULS.SendTraceTag(959865977U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.DoAdditionalWssWebApplicationProvisioning" });
		}

		// Token: 0x060088F6 RID: 35062 RVA: 0x003C950C File Offset: 0x003C770C
		internal static void UpgradeVirtualDirectorySettings(int instanceId, bool isAdminSite)
		{
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(instanceId))
			{
				SPProvisioningAssistant.DeleteStaticVirtualDirectories(spiisWebSite);
				SPProvisioningAssistant.DeleteVirtualDirectories(spiisWebSite, SPProvisioningAssistant.s_AnonymousLayoutsDirectorySettings);
			}
			string siteName = SPApplicationHostConfiguration.GetSiteName((long)instanceId);
			SPProvisioningAssistant.CreateVirtualDirectories(siteName, isAdminSite);
			SPProvisioningAssistant.EnsureAnonAccessSettings(siteName);
			SPProvisioningAssistant.EnsureAnonymousAuthorizationSettings(siteName);
		}

		// Token: 0x060088F7 RID: 35063 RVA: 0x003C983C File Offset: 0x003C7A3C
		internal static void EnsureAnonAccessSettings(string serverComment)
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				Site site = manager.Sites[serverComment];
				Application application = site.Applications["/"];
				string physicalPath = application.VirtualDirectories["/"].PhysicalPath;
				SPProvisioningAssistant.SetAccessPolicy(applicationHostConfiguration, serverComment, Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT);
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", serverComment);
				section.SetAttributeValue("useKernelMode", false);
				SPProvisioningAssistant.EnsureAnonAccessWebConfig(serverComment, physicalPath, SPProvisioningAssistant.s_AnonymousLayoutsDirectorySettings);
				foreach (SPProvisioningAssistant.VirtualDirectorySettings virtualDirectorySettings in SPProvisioningAssistant.s_AnonymousLayoutsDirectorySettings)
				{
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, virtualDirectorySettings.GetLocation(serverComment));
				}
				foreach (string text in SPProvisioningAssistant.s_AnonymousLayoutsRequests)
				{
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, serverComment + text);
				}
				SPProvisioningAssistant.VirtualDirectorySettings[] array3 = SPProvisioningAssistant.DiscoverLcidNamedDirectories().ToArray();
				SPProvisioningAssistant.EnsureAnonAccessWebConfig(serverComment, physicalPath, array3);
				foreach (SPProvisioningAssistant.VirtualDirectorySettings virtualDirectorySettings2 in array3)
				{
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, virtualDirectorySettings2.GetLocation(serverComment));
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("16\\template\\layouts"));
				if (directoryInfo.Exists)
				{
					foreach (FileInfo fileInfo in directoryInfo.GetFiles("*.js"))
					{
						SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, serverComment + "/_layouts/15/" + fileInfo.Name);
					}
				}
				DirectoryInfo directoryInfo2 = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("14\\template\\layouts"));
				if (directoryInfo2.Exists)
				{
					foreach (FileInfo fileInfo2 in directoryInfo.GetFiles("*.js"))
					{
						SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, serverComment + "/_layouts/" + fileInfo2.Name);
					}
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, serverComment + "/_layouts/15/start.aspx");
				}
				foreach (string text2 in SPProvisioningAssistant.s_AnonymousRootRequests)
				{
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, serverComment + text2);
				}
				SPProvisioningAssistant.EnsureAnonAccessWebConfig(serverComment, physicalPath, SPProvisioningAssistant.s_AnonymousVtiBinDirectorySettings);
				foreach (SPProvisioningAssistant.VirtualDirectorySettings virtualDirectorySettings3 in SPProvisioningAssistant.s_AnonymousVtiBinDirectorySettings)
				{
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, virtualDirectorySettings3.GetLocation(serverComment));
				}
				foreach (string text3 in SPProvisioningAssistant.s_AnonymousVtiBinRequests)
				{
					SPProvisioningAssistant.EnsureAnonAccess(applicationHostConfiguration, serverComment + text3);
				}
				return true;
			});
		}

		// Token: 0x060088F8 RID: 35064 RVA: 0x003C9868 File Offset: 0x003C7A68
		public static void ProvisionIisApplicationPool(string name, ApplicationPoolIdentityType identityType, string userName, SecureString password, TimeSpan idleTimeout, TimeSpan periodicRestartTime)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ApplicationPoolIdentityType.Configurable == identityType && userName == null)
			{
				throw new ArgumentNullException("userName");
			}
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				if (userName != null)
				{
					SPProvisioningAssistant.AddGroupMember(userName, SPProvisioningAssistant.SPGroupsEnum.IIS_WPG);
					SPProvisioningAssistant.AddGroupMember(userName, SPProvisioningAssistant.SPGroupsEnum.WSS_WPG);
					if (ApplicationPoolIdentityType.Configurable == identityType)
					{
						SPProvisioningAssistant.AddGroupMember(userName, SPProvisioningAssistant.SPGroupsEnum.PerformanceMonitorUsers);
					}
				}
				WebService webService = null;
				try
				{
					webService = Metabase.Local.WebService;
					Microsoft.SharePoint.Metabase.ApplicationPoolCollection applicationPools = webService.ApplicationPools;
					Microsoft.SharePoint.Metabase.ApplicationPool applicationPool = applicationPools[name];
					if (applicationPool == null)
					{
						ULS.SendTraceTag(959865978U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating application pool '{0}'.", new object[] { name });
						applicationPool = applicationPools.Add(name);
						if (ApplicationPoolIdentityType.Configurable == identityType)
						{
							ULS.SendTraceTag(959866160U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool identity to '{0}'.", new object[] { userName });
							applicationPool.UserName = userName;
							applicationPool.Password = SPSecureString.ToString(password);
						}
						else
						{
							ULS.SendTraceTag(959866161U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool identity type to '{0}'.", new object[] { identityType.ToString() });
							applicationPool.IdentityType = identityType;
						}
						ULS.SendTraceTag(959866162U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool '{0}' properties.", new object[] { name });
						applicationPool.IdleTimeout = idleTimeout;
						applicationPool.PeriodicRestartTime = periodicRestartTime;
						applicationPool.LogEventOnRecycle = ApplicationPoolRecycleReason.Any;
						ULS.SendTraceTag(959866163U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Committing application pool '{0}' settings.", new object[] { name });
						applicationPool.Update();
						ULS.SendTraceTag(959866164U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' created.", new object[] { name });
					}
					else if (ApplicationPoolIdentityType.Configurable == identityType)
					{
						if (identityType != applicationPool.IdentityType || string.Compare(applicationPool.UserName, userName, StringComparison.OrdinalIgnoreCase) != 0 || string.Compare(applicationPool.Password, (password == null) ? null : SPSecureString.ToString(password), StringComparison.Ordinal) != 0)
						{
							ULS.SendTraceTag(959866165U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating identity for application pool '{0}' to '{1}'.", new object[] { name, userName });
							applicationPool.UserName = userName;
							applicationPool.Password = SPSecureString.ToString(password);
							applicationPool.Update();
							ULS.SendTraceTag(959866166U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Identity for application pool '{0}' updated to '{1}'.", new object[] { name, userName });
						}
					}
					else if (identityType != applicationPool.IdentityType)
					{
						ULS.SendTraceTag(959866167U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating identity type for application pool '{0}' to '{1}'.", new object[]
						{
							name,
							identityType.ToString()
						});
						applicationPool.IdentityType = identityType;
						applicationPool.Update();
						ULS.SendTraceTag(959866168U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Identity type for application pool '{0}' updated to '{1}'.", new object[]
						{
							name,
							identityType.ToString()
						});
					}
					if (ApplicationPoolIdentityType.Configurable == identityType)
					{
						SPProvisioningAssistant.AddLaunchOnBehalfOfPrivileges(userName);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(959866169U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					if (webService != null)
					{
						webService.Dispose();
					}
				}
			}
		}

		// Token: 0x060088F9 RID: 35065 RVA: 0x003C9BE0 File Offset: 0x003C7DE0
		internal static void AddLaunchOnBehalfOfPrivileges(string userName)
		{
			ULS.SendTraceTag(963864947U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to give SE_ASSIGNPRIMARYTOKEN_NAME privilege to application pool user {0}", new object[] { userName });
			SPAdvApi32.LsaAddAccountRights(userName, "SeAssignPrimaryTokenPrivilege");
			ULS.SendTraceTag(963864948U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to give SE_INCREASE_QUOTA_NAME privilege to application pool user {0}", new object[] { userName });
			SPAdvApi32.LsaAddAccountRights(userName, "SeIncreaseQuotaPrivilege");
		}

		// Token: 0x060088FA RID: 35066 RVA: 0x003C9C47 File Offset: 0x003C7E47
		public static void ProvisionIisWebSite(string serverComment, string[] serverBindings, string[] secureBindings, AuthenticationMethods authenticationMethods, string[] authenticationProviders, string path, Microsoft.SharePoint.Metabase.AccessFlags accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps, string sslCertificateSubjectName)
		{
		}

		// Token: 0x060088FB RID: 35067 RVA: 0x003C9C49 File Offset: 0x003C7E49
		public static void UnprovisionIisWebSite(string serverComment, bool removeApplicationPools)
		{
		}

		// Token: 0x060088FC RID: 35068 RVA: 0x003C9C4B File Offset: 0x003C7E4B
		public static void ProvisionIisVirtualDirectory(string serverComment, string virtualPath, string name, string path, Microsoft.SharePoint.Metabase.AccessFlags accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps)
		{
		}

		// Token: 0x060088FD RID: 35069 RVA: 0x003C9C4D File Offset: 0x003C7E4D
		public static void UnprovisionAllIisVirtualDirectories(string serverComment, string virtualPath, string[] exceptions, bool removeApplicationPools)
		{
		}

		// Token: 0x060088FE RID: 35070 RVA: 0x003C9C4F File Offset: 0x003C7E4F
		public static void UnprovisionIisVirtualDirectory(string serverComment, string virtualPath, string name, bool removeApplicationPool)
		{
		}

		// Token: 0x060088FF RID: 35071 RVA: 0x003C9C54 File Offset: 0x003C7E54
		internal static int GetDelay(int attempt)
		{
			attempt += 3;
			if (attempt < 30)
			{
				int num = 1 << attempt;
				if (num < SPConstants.MaxFileAccessDelay)
				{
					return num;
				}
			}
			return SPConstants.MaxFileAccessDelay;
		}

		// Token: 0x06008900 RID: 35072 RVA: 0x003C9C84 File Offset: 0x003C7E84
		public static bool IsFileOlder(string file1, string file2)
		{
			if (!File.Exists(file1))
			{
				return true;
			}
			if (!File.Exists(file2))
			{
				return false;
			}
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(file1);
			FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(file2);
			if (!string.IsNullOrEmpty(versionInfo.FileVersion) && !string.IsNullOrEmpty(versionInfo2.FileVersion))
			{
				Version version = null;
				Version version2 = null;
				bool flag = true;
				try
				{
					version = new Version(versionInfo.FileVersion);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1647933556U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The file '{0}' has an invalid version number '{1}'. Exception: {2}", new object[] { file1, versionInfo.FileVersion, ex.Message });
					flag = false;
				}
				try
				{
					version2 = new Version(versionInfo2.FileVersion);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1647933557U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The file '{0}' has an invalid version number '{1}'. Exception: {2}", new object[] { file2, versionInfo2.FileVersion, ex2.Message });
					flag = false;
				}
				if (flag && version != null && version2 != null && version != version2)
				{
					return version < version2;
				}
			}
			FileInfo fileInfo = new FileInfo(file1);
			FileInfo fileInfo2 = new FileInfo(file2);
			fileInfo.Refresh();
			fileInfo2.Refresh();
			return fileInfo.LastWriteTimeUtc < fileInfo2.LastWriteTimeUtc;
		}

		// Token: 0x06008901 RID: 35073 RVA: 0x003C9DEC File Offset: 0x003C7FEC
		public static void ReplaceFile(FileInfo fi, string newPath, string newPathBackup, bool ignoreMetadataErrors)
		{
			ULS.SendTraceTag(18429696U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ReplaceFile({0}, {1}, {2}, {3})", new object[]
			{
				fi.ToString(),
				newPath,
				newPathBackup,
				ignoreMetadataErrors.ToString(CultureInfo.InvariantCulture)
			}) });
			int num = 0;
			for (;;)
			{
				try
				{
					FileInfo fileInfo = null;
					if (!string.IsNullOrEmpty(newPathBackup))
					{
						fileInfo = new FileInfo(newPathBackup);
						SPProvisioningAssistant.DeleteFileOrDirectory(fileInfo);
					}
					FileInfo fileInfo2 = new FileInfo(newPath);
					if (fileInfo2.Exists)
					{
						File.Replace(fi.FullName, newPath, newPathBackup, ignoreMetadataErrors);
					}
					else
					{
						FileInfo fileInfo3 = new FileInfo(fi.FullName);
						SPProvisioningAssistant.MoveFileOrDirectory(fileInfo3, newPath, false);
					}
					if (fileInfo != null)
					{
						fileInfo.Refresh();
						SPProvisioningAssistant.DeleteFileOrDirectory(fileInfo);
					}
					break;
				}
				catch (IOException ex)
				{
					if (num > SPConstants.MaxFileAccessAttempts)
					{
						ULS.SendTraceTag(18429697U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "File replace from {0} to {1} failed: {2}", new object[]
						{
							fi.ToString(),
							newPath,
							ex.ToString()
						}) });
						throw;
					}
					Thread.Sleep(SPProvisioningAssistant.GetDelay(num));
				}
				num++;
			}
		}

		// Token: 0x06008902 RID: 35074 RVA: 0x003C9F40 File Offset: 0x003C8140
		public static void CopyFile(FileInfo fi, string newPath, bool overwrite)
		{
			ULS.SendTraceTag(959866476U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.CopyFile({0}, {1}, {2})", new object[]
			{
				fi.ToString(),
				newPath,
				overwrite.ToString(CultureInfo.InvariantCulture)
			}) });
			int num = 0;
			for (;;)
			{
				try
				{
					fi.CopyTo(newPath, overwrite);
					break;
				}
				catch (IOException ex)
				{
					if (num > SPConstants.MaxFileAccessAttempts)
					{
						ULS.SendTraceTag(959866477U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "File copy from {0} to {1} failed: {2}", new object[]
						{
							fi.ToString(),
							newPath,
							ex.ToString()
						}) });
						throw;
					}
					Thread.Sleep(SPProvisioningAssistant.GetDelay(num));
				}
				catch (UnauthorizedAccessException ex2)
				{
					try
					{
						if (overwrite)
						{
							FileAttributes attributes = File.GetAttributes(newPath);
							if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
							{
								File.SetAttributes(newPath, attributes & ~FileAttributes.ReadOnly);
								fi.CopyTo(newPath, overwrite);
								break;
							}
						}
						throw ex2;
					}
					catch
					{
						throw ex2;
					}
				}
				num++;
			}
		}

		// Token: 0x06008903 RID: 35075 RVA: 0x003CA084 File Offset: 0x003C8284
		public static void CopyDirectory(DirectoryInfo di, string newPath, SPAclGroupAccessLevel accessLevel, bool recursive, SPProvisioningAssistant.OverwriteSetting over)
		{
			ULS.SendTraceTag(959866478U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.CopyDirectory({0}, {1}, {2})", new object[]
			{
				di.ToString(),
				newPath,
				recursive.ToString(CultureInfo.InvariantCulture)
			}) });
			SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(newPath), accessLevel);
			newPath += "\\";
			foreach (FileInfo fileInfo in di.GetFiles())
			{
				bool flag = File.Exists(newPath + fileInfo.Name);
				bool flag2 = over == SPProvisioningAssistant.OverwriteSetting.Always || (over == SPProvisioningAssistant.OverwriteSetting.IfOlder && flag && SPProvisioningAssistant.IsFileOlder(newPath + fileInfo.Name, fileInfo.FullName));
				if (over == SPProvisioningAssistant.OverwriteSetting.FileHash && flag)
				{
					flag2 = SPProvisioningAssistant.IsFileHashDifference(fileInfo.FullName, newPath + fileInfo.Name);
				}
				if (!flag || flag2)
				{
					SPProvisioningAssistant.CopyFile(fileInfo, newPath + fileInfo.Name, true);
				}
			}
			if (recursive)
			{
				foreach (DirectoryInfo directoryInfo in di.GetDirectories())
				{
					SPProvisioningAssistant.CopyDirectory(directoryInfo, newPath + directoryInfo.Name, accessLevel, true, over);
				}
			}
		}

		// Token: 0x06008904 RID: 35076 RVA: 0x003CA1E0 File Offset: 0x003C83E0
		public static DirectoryInfo CreateDirectory(DirectoryInfo di, SPAclGroupAccessLevel accessLevel)
		{
			ULS.SendTraceTag(959866479U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.CreateDirectory({0}, Secure admin access: {1})", new object[]
			{
				di.FullName,
				accessLevel.ToString()
			}) });
			DirectorySecurity commonAclEx = SPProvisioningAssistant.GetCommonAclEx<DirectorySecurity>(new DirectorySecurity(), accessLevel);
			if (di.Exists)
			{
				di.SetAccessControl(commonAclEx);
			}
			else
			{
				di.Create(commonAclEx);
			}
			return di;
		}

		// Token: 0x06008905 RID: 35077 RVA: 0x003CA264 File Offset: 0x003C8464
		internal static T CreateDuplicateAcl<T>(T fs) where T : FileSystemSecurity, new()
		{
			T t = new T();
			foreach (object obj in fs.GetAccessRules(true, true, typeof(SecurityIdentifier)))
			{
				FileSystemAccessRule fileSystemAccessRule = (FileSystemAccessRule)obj;
				t.AddAccessRule(fileSystemAccessRule);
			}
			foreach (object obj2 in fs.GetAuditRules(true, true, typeof(SecurityIdentifier)))
			{
				FileSystemAuditRule fileSystemAuditRule = (FileSystemAuditRule)obj2;
				t.AddAuditRule(fileSystemAuditRule);
			}
			return t;
		}

		// Token: 0x06008906 RID: 35078 RVA: 0x003CA34C File Offset: 0x003C854C
		internal static RegistrySecurity CreateDuplicateAcl<T>(RegistrySecurity fs)
		{
			RegistrySecurity registrySecurity = new RegistrySecurity();
			foreach (object obj in fs.GetAccessRules(true, true, typeof(SecurityIdentifier)))
			{
				RegistryAccessRule registryAccessRule = (RegistryAccessRule)obj;
				registrySecurity.AddAccessRule(registryAccessRule);
			}
			foreach (object obj2 in fs.GetAuditRules(true, true, typeof(SecurityIdentifier)))
			{
				RegistryAuditRule registryAuditRule = (RegistryAuditRule)obj2;
				registrySecurity.AddAuditRule(registryAuditRule);
			}
			return registrySecurity;
		}

		// Token: 0x06008907 RID: 35079 RVA: 0x003CA418 File Offset: 0x003C8618
		internal static T GetCommonAclEx<T>(T fs, SPAclGroupAccessLevel groupAccessLevels) where T : FileSystemSecurity, new()
		{
			InheritanceFlags inheritanceFlags = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
			if (typeof(T) == typeof(FileSecurity))
			{
				inheritanceFlags = InheritanceFlags.None;
			}
			if (!fs.AreAccessRulesCanonical)
			{
				fs = SPProvisioningAssistant.CreateDuplicateAcl<T>(fs);
			}
			fs.AddAccessRule(new FileSystemAccessRule(SPProvisioningAssistant.AdminProcessGroup, FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
			switch (groupAccessLevels & SPAclGroupAccessLevel.WSSWPG_GroupMask)
			{
			case SPAclGroupAccessLevel.None:
				break;
			case SPAclGroupAccessLevel.WSSWPG_ReadExecute:
				fs.AddAccessRule(new FileSystemAccessRule(SPProvisioningAssistant.UserProcessGroup, FileSystemRights.ReadAndExecute, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
				break;
			case SPAclGroupAccessLevel.WSSWPG_Full:
				fs.AddAccessRule(new FileSystemAccessRule(SPProvisioningAssistant.UserProcessGroup, FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
				break;
			default:
				throw new ArgumentOutOfRangeException("groupAccessLevels");
			}
			if (groupAccessLevels.HasFlag(SPAclGroupAccessLevel.LocalUsers_ReadExecute))
			{
				fs.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.ReadAndExecute, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
			}
			fs.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
			fs.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
			if (!SPNetApi32.CanAddMembersToLocalGroups)
			{
				fs.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow));
			}
			return fs;
		}

		// Token: 0x06008908 RID: 35080 RVA: 0x003CA584 File Offset: 0x003C8784
		public static void ResetAcl(FileSystemInfo fi, SPAclGroupAccessLevel accessLevel, bool append)
		{
			ULS.SendTraceTag(959866480U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ResetAcl({0}, {1})", new object[]
			{
				fi.ToString(),
				append.ToString(CultureInfo.InvariantCulture)
			}) });
			if (!fi.Exists)
			{
				ULS.SendTraceTag(959866481U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "ResetAclFailed because {0} doesn't exist.", new object[] { fi.ToString() }) });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "AclSetFailedBecauseFileNotFound", new object[] { fi.FullName }));
			}
			if (fi.GetType() == typeof(FileInfo))
			{
				FileSecurity fileSecurity;
				if (append)
				{
					fileSecurity = File.GetAccessControl(fi.FullName, AccessControlSections.All);
				}
				else
				{
					fileSecurity = new FileSecurity();
				}
				if (!fileSecurity.AreAccessRulesCanonical)
				{
					fileSecurity = SPProvisioningAssistant.CreateDuplicateAcl<FileSecurity>(fileSecurity);
				}
				File.SetAccessControl(fi.FullName, SPProvisioningAssistant.GetCommonAclEx<FileSecurity>(fileSecurity, accessLevel));
				return;
			}
			DirectorySecurity directorySecurity;
			if (append)
			{
				directorySecurity = Directory.GetAccessControl(fi.FullName, AccessControlSections.All);
			}
			else
			{
				directorySecurity = new DirectorySecurity();
			}
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
			}
			Directory.SetAccessControl(fi.FullName, SPProvisioningAssistant.GetCommonAclEx<DirectorySecurity>(directorySecurity, accessLevel));
		}

		// Token: 0x06008909 RID: 35081 RVA: 0x003CA6E8 File Offset: 0x003C88E8
		public static void EnsureMimeMap()
		{
			ULS.SendTraceTag(963864949U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Entering SPProvisioningAssistant.EnsureMimeMap" });
			using (SPIisMimeMap spiisMimeMap = new SPIisMimeMap())
			{
				spiisMimeMap.Remove(".ai");
				Dictionary<string, string> mimeMap = spiisMimeMap.MimeMap;
				foreach (string[] array in SPProvisioningAssistant.MIME_MAP_ADDITIONS)
				{
					mimeMap[array[0]] = array[1];
				}
				spiisMimeMap.MimeMap = mimeMap;
				spiisMimeMap.Update();
			}
			ULS.SendTraceTag(963864950U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPProvisioningAssistant.EnsureMimeMap" });
		}

		// Token: 0x0600890A RID: 35082 RVA: 0x003CA7B4 File Offset: 0x003C89B4
		public static void EnsureGlobalAsax(string globalAsaxPath)
		{
			FileInfo fileInfo = new FileInfo(globalAsaxPath);
			if (fileInfo.Exists)
			{
				return;
			}
			ULS.SendTraceTag(959866482U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Writing global.asax file to {0}", new object[] { fileInfo.FullName }) });
			FileStream fileStream = fileInfo.Create();
			if (!fileStream.CanWrite)
			{
				fileStream = fileInfo.OpenWrite();
			}
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.Write("<%@ Assembly Name=\"Microsoft.SharePoint\"%><%@ Application Language=\"C#\" Inherits=\"Microsoft.SharePoint.ApplicationRuntime.SPHttpApplication\" %>");
				streamWriter.Close();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959866483U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "global.asax write failed: {0}", new object[] { ex.ToString() }) });
				throw;
			}
		}

		// Token: 0x0600890B RID: 35083 RVA: 0x003CA8A4 File Offset: 0x003C8AA4
		public static void ConfigureRequestManagementRegistryValues()
		{
			using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters"))
			{
				if (registryKey != null)
				{
					int num = (int)registryKey.GetValue("MaxUserPort", -1);
					int num2 = (int)registryKey.GetValue("TCPTimedWaitDelay", -1);
					using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions16.0\\WSS"))
					{
						if (registryKey2 != null)
						{
							if (num != -1)
							{
								registryKey2.SetValue("MaxUserPort", num);
							}
							if (num2 != -1)
							{
								registryKey2.SetValue("TCPTimedWaitDelay", num2);
							}
						}
					}
					registryKey.SetValue("MaxUserPort", 65534, RegistryValueKind.DWord);
					registryKey.SetValue("TCPTimedWaitDelay", 30, RegistryValueKind.DWord);
					SPAdvApi32.RestartService("iisadmin");
				}
			}
		}

		// Token: 0x0600890C RID: 35084 RVA: 0x003CA99C File Offset: 0x003C8B9C
		public static void UnconfigureRequestManagementRegistryValues()
		{
			int num = -1;
			int num2 = -1;
			using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions16.0\\WSS"))
			{
				if (registryKey != null)
				{
					num = (int)registryKey.GetValue("MaxUserPort", -1);
					num2 = (int)registryKey.GetValue("TCPTimedWaitDelay", -1);
					if (num != -1)
					{
						registryKey.DeleteValue("MaxUserPort");
					}
					if (num2 != -1)
					{
						registryKey.DeleteValue("TCPTimedWaitDelay");
					}
				}
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters"))
			{
				if (registryKey2 != null)
				{
					registryKey2.DeleteValue("MaxUserPort");
					registryKey2.DeleteValue("TCPTimedWaitDelay");
					if (num != -1)
					{
						registryKey2.SetValue("MaxUserPort", num);
					}
					if (num2 != -1)
					{
						registryKey2.SetValue("TCPTimedWaitDelay", num2);
					}
					SPAdvApi32.RestartService("iisadmin");
				}
			}
		}

		// Token: 0x0600890D RID: 35085 RVA: 0x003CAAA0 File Offset: 0x003C8CA0
		internal static void UpdateGroupMembers(string[] loginsToAdd, string[] loginsToRemove, SPProvisioningAssistant.SPGroupsEnum group)
		{
			if (loginsToRemove != null)
			{
				foreach (string text in loginsToRemove)
				{
					if (!string.IsNullOrEmpty(text))
					{
						SPProvisioningAssistant.RemoveGroupMember(text, group);
					}
				}
			}
			if (loginsToAdd != null)
			{
				foreach (string text2 in loginsToAdd)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						SPProvisioningAssistant.AddGroupMember(text2, group);
					}
				}
			}
		}

		// Token: 0x0600890E RID: 35086 RVA: 0x003CAB04 File Offset: 0x003C8D04
		internal static void AddGroupMember(string username, SPProvisioningAssistant.SPGroupsEnum group)
		{
			ULS.SendTraceTag(959866484U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Adding {0} to local group {1}.", new object[]
			{
				username,
				group.ToString()
			});
			switch (group)
			{
			case SPProvisioningAssistant.SPGroupsEnum.WSS_WPG:
				SPNetApi32.NetLocalGroupAddMember(SPConstants.WorkerProcessGroupName, username);
				return;
			case SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG:
				SPNetApi32.NetLocalGroupAddMember(SPConstants.AdminWorkerProcessGroupName, username);
				return;
			case SPProvisioningAssistant.SPGroupsEnum.IIS_WPG:
				try
				{
					SPNetApi32.NetLocalGroupAddMember(SPNetApi32.IisWorkerProcessGroupName, username);
					return;
				}
				catch
				{
					return;
				}
				break;
			case SPProvisioningAssistant.SPGroupsEnum.WSS_RESTRICTED_WPG:
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
				{
					SPNetApi32.NetLocalGroupAddMember(SPConstants.FarmAdminGroupName, username);
					return;
				}
				throw new NotSupportedException();
			case SPProvisioningAssistant.SPGroupsEnum.PerformanceMonitorUsers:
				break;
			case SPProvisioningAssistant.SPGroupsEnum.Administrators:
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
				{
					SPNetApi32.NetLocalGroupAddMember(SPProvisioningAssistant.GetWellKnownAccountName(WellKnownSidType.BuiltinAdministratorsSid), username);
					return;
				}
				throw new NotSupportedException();
			default:
				throw new NotSupportedException();
			}
			SPNetApi32.NetLocalGroupAddMember(SPProvisioningAssistant.GetWellKnownAccountName(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid), username);
		}

		// Token: 0x0600890F RID: 35087 RVA: 0x003CABF4 File Offset: 0x003C8DF4
		internal static void RemoveGroupMember(string username, SPProvisioningAssistant.SPGroupsEnum group)
		{
			switch (group)
			{
			case SPProvisioningAssistant.SPGroupsEnum.WSS_WPG:
				SPNetApi32.NetLocalGroupDelMember(SPConstants.WorkerProcessGroupName, username);
				return;
			case SPProvisioningAssistant.SPGroupsEnum.WSS_ADMIN_WPG:
				SPNetApi32.NetLocalGroupDelMember(SPConstants.AdminWorkerProcessGroupName, username);
				return;
			case SPProvisioningAssistant.SPGroupsEnum.IIS_WPG:
				SPNetApi32.NetLocalGroupDelMember(SPNetApi32.IisWorkerProcessGroupName, username);
				return;
			case SPProvisioningAssistant.SPGroupsEnum.WSS_RESTRICTED_WPG:
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
				{
					SPNetApi32.NetLocalGroupDelMember(SPConstants.FarmAdminGroupName, username);
					return;
				}
				throw new NotSupportedException();
			case SPProvisioningAssistant.SPGroupsEnum.PerformanceMonitorUsers:
				SPNetApi32.NetLocalGroupDelMember(SPProvisioningAssistant.GetWellKnownAccountName(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid), username);
				return;
			case SPProvisioningAssistant.SPGroupsEnum.Administrators:
				if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
				{
					SPNetApi32.NetLocalGroupDelMember(SPProvisioningAssistant.GetWellKnownAccountName(WellKnownSidType.BuiltinAdministratorsSid), username);
					return;
				}
				throw new NotSupportedException();
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x06008910 RID: 35088 RVA: 0x003CACA0 File Offset: 0x003C8EA0
		internal static void SetGroupMember(string username, SPProvisioningAssistant.SPGroupsEnum group)
		{
			ULS.SendTraceTag(36442134U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting {0} as the member of local group {1}.", new object[]
			{
				username,
				group.ToString()
			});
			if (group == SPProvisioningAssistant.SPGroupsEnum.WSS_RESTRICTED_WPG)
			{
				SPNetApi32.NetLocalGroupSetMember(SPConstants.FarmAdminGroupName, username);
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06008911 RID: 35089 RVA: 0x003CACF4 File Offset: 0x003C8EF4
		internal static string GetWellKnownAccountName(WellKnownSidType sid)
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(sid, null);
			NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
			int num = ntaccount.Value.IndexOf("\\", StringComparison.Ordinal) + 1;
			return ntaccount.Value.Substring(num);
		}

		// Token: 0x06008912 RID: 35090 RVA: 0x003CAD40 File Offset: 0x003C8F40
		internal static void SetupClaimsAuthDirectories(SPIisSettings settings)
		{
			if (settings.UseClaimsAuthentication && settings.UseFormsClaimsAuthenticationProvider)
			{
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(settings.Path.ToString() + "\\_forms"), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			}
			if (settings.UseClaimsAuthentication && settings.UseTrustedClaimsAuthenticationProvider)
			{
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(settings.Path.ToString() + "\\_trust"), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			}
		}

		// Token: 0x06008913 RID: 35091 RVA: 0x003CADB0 File Offset: 0x003C8FB0
		internal static void SetupClaimsAuthVirtualDirectories(SPIisWebSite site, SPIisSettings settings)
		{
			string serverComment = site.ServerComment;
			if (settings.UseClaimsAuthentication)
			{
				SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_ClaimsAuthVirtualDirectories);
				if (settings.UseFormsClaimsAuthenticationProvider)
				{
					SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_ClaimsAuthFormsVirtualDirectories);
				}
				if (settings.UseWindowsClaimsAuthenticationProvider)
				{
					SPWindowsAuthenticationProvider windowsClaimsAuthenticationProvider = settings.WindowsClaimsAuthenticationProvider;
					SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_ClaimsAuthWindowsVirtualDirectories, new SPIisVirtualDirectory.AuthorizationFlags?(windowsClaimsAuthenticationProvider.AuthorizationFlags));
				}
				if (settings.UseTrustedClaimsAuthenticationProvider)
				{
					SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_ClaimsAuthTrustedProviderVirtualDirectories);
				}
			}
		}

		// Token: 0x06008914 RID: 35092 RVA: 0x003CAE22 File Offset: 0x003C9022
		internal static void CreateClaimsVirtualDirectories(string serverComment)
		{
			SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_VirtualDirectoriesClaimsAuth);
		}

		// Token: 0x06008915 RID: 35093 RVA: 0x003CAE2F File Offset: 0x003C902F
		internal static void CreateVirtualDirectories(string serverComment, bool adminSite)
		{
			SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_VirtualDirectories);
			SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_VirtualDirectoriesCurrentVersion);
			SPProvisioningAssistant.CreateClaimsVirtualDirectories(serverComment);
			SPProvisioningAssistant.CreateStaticVirtualDirectories(serverComment);
			if (adminSite)
			{
				SPProvisioningAssistant.CreateVirtualDirectories(serverComment, SPProvisioningAssistant.s_AdminVirtualDirectories);
			}
		}

		// Token: 0x06008916 RID: 35094 RVA: 0x003CAE64 File Offset: 0x003C9064
		private static void CreateStaticVirtualDirectories(string serverComment)
		{
			ULS.SendTraceTag(1668100462U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating applications for static content under {0}.", new object[] { serverComment });
			try
			{
				SPProvisioningAssistant.VirtualDirectorySettings[] array = SPProvisioningAssistant.DiscoverLcidNamedDirectories().ToArray();
				SPProvisioningAssistant.CreateVirtualDirectories(serverComment, array);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668100463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error happened while converting the path to an application.  Static content in this directory may be served more slowly than necessary.  This non-critical error will be ignored and unprovisioning will continue: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06008917 RID: 35095 RVA: 0x003CAEE4 File Offset: 0x003C90E4
		private static void EnsureAnonAccess(Configuration appConfig, string location)
		{
			ConfigurationSection section = appConfig.GetSection("system.webServer/security/authentication/anonymousAuthentication", location);
			section.SetAttributeValue("enabled", true);
			foreach (string text in SPProvisioningAssistant.s_NonAnonymousAuthSections)
			{
				ConfigurationSection section2 = appConfig.GetSection("system.webServer/security/authentication/" + text, location);
				section2.SetAttributeValue("enabled", false);
			}
		}

		// Token: 0x06008918 RID: 35096 RVA: 0x003CAF50 File Offset: 0x003C9150
		private static void EnsureAnonAccessWebConfig(string siteName, string sitePhysicalPath, SPProvisioningAssistant.VirtualDirectorySettings[] virtualDirectories)
		{
			ULS.SendTraceTag(1668100464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating web.config files allowing anonymous access to static files.");
			foreach (SPProvisioningAssistant.VirtualDirectorySettings virtualDirectorySettings in virtualDirectories)
			{
				try
				{
					string physicalPath = virtualDirectorySettings.GetPhysicalPath(sitePhysicalPath);
					DirectoryInfo directoryInfo = new DirectoryInfo(physicalPath);
					if (directoryInfo == null || !directoryInfo.Exists)
					{
						ULS.SendTraceTag(1668100465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The filesystem directory for the {0} virtual directory under the {1} site could not be found.  A web.config file allowing anonymous access to this directory could not be created.  Some static content such as images or scripts may be inaccessible, especially in forms/claims authentication modes.  Create a new web.config file with an authorization node allowing all users to bypass this error.", new object[] { virtualDirectorySettings.Url, siteName });
					}
					else
					{
						FileInfo fileInfo = new FileInfo(Path.Combine(directoryInfo.FullName, "web.config"));
						if (fileInfo.Exists)
						{
							ULS.SendTraceTag(1668100466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An existing web.config file was found in the vdir.");
						}
						else
						{
							XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
							xmlWriterSettings.Indent = true;
							using (XmlWriter xmlWriter = XmlWriter.Create(fileInfo.FullName, xmlWriterSettings))
							{
								xmlWriter.WriteStartDocument(true);
								xmlWriter.WriteStartElement("configuration");
								xmlWriter.WriteStartElement("system.web");
								xmlWriter.WriteStartElement("authorization");
								xmlWriter.WriteStartElement("allow");
								xmlWriter.WriteAttributeString("users", "*");
								xmlWriter.Close();
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1668100467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A non-critical error occured while creating a web.config for static content.  The error will be ignored and unprovisioning will continue.  Some static content such as images or scripts may be inaccessible, especially in forms/claims authentication modes.  Create a new web.config file with an authorization node allowing all users to bypass this error. {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x06008919 RID: 35097 RVA: 0x003CB254 File Offset: 0x003C9454
		internal static void EnsureAnonymousAuthorizationSettings(string siteName)
		{
			ULS.SendTraceTag(1731343154U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring the anonymous authorization settings are configured for site: {0}.", new object[] { siteName });
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				bool flag = false;
				Configuration webConfiguration = manager.GetWebConfiguration(siteName, "/");
				foreach (string text in SPProvisioningAssistant.s_AnonymousRootRequests)
				{
					flag |= SPProvisioningAssistant.AuthorizeEveryone(webConfiguration, text.Substring("/".Length));
				}
				Configuration webConfiguration2 = manager.GetWebConfiguration(siteName, "/_vti_bin/");
				foreach (string text2 in SPProvisioningAssistant.s_AnonymousVtiBinRequests)
				{
					flag |= SPProvisioningAssistant.AuthorizeEveryone(webConfiguration2, text2.Substring("/_vti_bin/".Length));
				}
				Configuration webConfiguration3 = manager.GetWebConfiguration(siteName, "/_layouts/");
				foreach (string text3 in SPProvisioningAssistant.s_AnonymousLayoutsRequests)
				{
					flag |= SPProvisioningAssistant.AuthorizeEveryone(webConfiguration3, text3.Substring("/_layouts/".Length));
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("16\\template\\layouts"));
				if (directoryInfo.Exists)
				{
					foreach (FileInfo fileInfo in directoryInfo.GetFiles("*.js"))
					{
						flag |= SPProvisioningAssistant.AuthorizeEveryone(webConfiguration3, fileInfo.Name);
					}
				}
				return flag;
			});
		}

		// Token: 0x0600891A RID: 35098 RVA: 0x003CB2A8 File Offset: 0x003C94A8
		private static bool AuthorizeEveryone(Configuration webConfig, string location)
		{
			ConfigurationSection section = webConfig.GetSection("system.web/authorization", location);
			ConfigurationElementCollection collection = section.GetCollection();
			if (collection.Count > 0)
			{
				ConfigurationElement configurationElement = collection[0];
				if (string.Equals(configurationElement.ElementTagName, "allow", StringComparison.OrdinalIgnoreCase) && string.Equals(configurationElement.Attributes["users"].Value as string, "*", StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			ConfigurationElement configurationElement2 = collection.CreateElement("allow");
			configurationElement2.Attributes["users"].Value = "*";
			collection.AddAt(0, configurationElement2);
			return true;
		}

		// Token: 0x0600891B RID: 35099 RVA: 0x003CB348 File Offset: 0x003C9548
		private static void DeleteStaticVirtualDirectories(SPIisWebSite site)
		{
			ULS.SendTraceTag(1668100468U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting applications for static content under {0}.", new object[] { site.ServerComment });
			try
			{
				SPProvisioningAssistant.DeleteVirtualDirectories(site, SPProvisioningAssistant.DiscoverLcidNamedDirectories().ToArray());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668100469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error happened while deleting the application.  This non-critical error will be ignored and unprovisioning will continue: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600891C RID: 35100 RVA: 0x003CB3C8 File Offset: 0x003C95C8
		private static List<SPProvisioningAssistant.VirtualDirectorySettings> DiscoverLcidNamedDirectories()
		{
			List<SPProvisioningAssistant.VirtualDirectorySettings> list = new List<SPProvisioningAssistant.VirtualDirectorySettings>();
			DirectoryInfo directoryInfo = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("16\\template\\layouts"));
			if (directoryInfo.Exists)
			{
				ULS.SendTraceTag(1668100470U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning {0} for subdirectories that look like lcids.", new object[] { directoryInfo.FullName });
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
				{
					string name = directoryInfo2.Name;
					int num;
					if (int.TryParse(name, out num))
					{
						ULS.SendTraceTag(1668100471U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found {0}.  This will be made into an application.", new object[] { num });
						list.Add(new SPProvisioningAssistant.VirtualDirectorySettings
						{
							VirtualDirectoryPath = "/_layouts/15/" + name,
							Url = "_layouts/15/" + name,
							SetupPath = "16\\template\\layouts\\" + name,
							AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
							AllowAnonymousAccess = true,
							InheritParentAuthorizationFlags = false
						});
					}
				}
			}
			DirectoryInfo directoryInfo3 = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("14\\template\\layouts"));
			if (directoryInfo3.Exists)
			{
				ULS.SendTraceTag(561674U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning {0} for subdirectories that look like lcids.", new object[] { directoryInfo3.FullName });
				foreach (DirectoryInfo directoryInfo4 in directoryInfo3.GetDirectories())
				{
					string name2 = directoryInfo4.Name;
					int num2;
					if (int.TryParse(name2, out num2))
					{
						ULS.SendTraceTag(561675U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found {0}.  This will be made into an application.", new object[] { num2 });
						list.Add(new SPProvisioningAssistant.VirtualDirectorySettings
						{
							VirtualDirectoryPath = "/_layouts/" + name2,
							Url = "_layouts/" + name2,
							SetupPath = "14\\template\\layouts\\" + name2,
							AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
							AllowAnonymousAccess = true,
							InheritParentAuthorizationFlags = false
						});
					}
				}
			}
			return list;
		}

		// Token: 0x0600891D RID: 35101 RVA: 0x003CB5F8 File Offset: 0x003C97F8
		private static void CreateVirtualDirectories(string serverComment, SPProvisioningAssistant.VirtualDirectorySettings[] virtualDirectories)
		{
			SPProvisioningAssistant.CreateVirtualDirectories(serverComment, virtualDirectories, null);
		}

		// Token: 0x0600891E RID: 35102 RVA: 0x003CB928 File Offset: 0x003C9B28
		private static void CreateVirtualDirectories(string serverComment, SPProvisioningAssistant.VirtualDirectorySettings[] virtualDirectories, SPIisVirtualDirectory.AuthorizationFlags? additionalAuthorization)
		{
			if (virtualDirectories.Length == 0)
			{
				return;
			}
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				Site site = manager.Sites[serverComment];
				Application application = site.Applications["/"];
				string physicalPath = application.VirtualDirectories["/"].PhysicalPath;
				foreach (SPProvisioningAssistant.VirtualDirectorySettings virtualDirectorySettings in virtualDirectories)
				{
					string physicalPath2 = virtualDirectorySettings.GetPhysicalPath(physicalPath);
					DirectoryInfo directoryInfo = new DirectoryInfo(physicalPath2);
					if (!directoryInfo.Exists)
					{
						Directory.CreateDirectory(physicalPath2);
					}
					Application application2 = site.Applications[virtualDirectorySettings.ApplicationPath];
					if (application2 == null)
					{
						if (!string.Equals(virtualDirectorySettings.VirtualDirectoryPath, "/", StringComparison.OrdinalIgnoreCase))
						{
							throw new NotSupportedException();
						}
						ULS.SendTraceTag(959866488U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Creating a new application for the virtual directory." });
						application2 = site.Applications.Add(virtualDirectorySettings.ApplicationPath, physicalPath2);
						if (string.IsNullOrEmpty(virtualDirectorySettings.ApplicationPoolName))
						{
							application2.ApplicationPoolName = application.ApplicationPoolName;
						}
						else
						{
							application2.ApplicationPoolName = virtualDirectorySettings.ApplicationPoolName;
						}
					}
					else
					{
						Microsoft.Web.Administration.VirtualDirectory virtualDirectory = application2.VirtualDirectories[virtualDirectorySettings.VirtualDirectoryPath];
						if (virtualDirectory == null)
						{
							ULS.SendTraceTag(959866485U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating the virtual directory {0} ({1}).", new object[] { virtualDirectorySettings.Url, physicalPath2 });
							application2.VirtualDirectories.Add(virtualDirectorySettings.VirtualDirectoryPath, physicalPath2);
						}
						else
						{
							virtualDirectory.PhysicalPath = physicalPath2;
						}
					}
					string location = virtualDirectorySettings.GetLocation(serverComment);
					ULS.SendTraceTag(959866487U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting the virtual directory access flags to {0}.", new object[] { (int)virtualDirectorySettings.AccessFlags });
					SPProvisioningAssistant.SetAccessPolicy(applicationHostConfiguration, location, virtualDirectorySettings.AccessFlags);
					if (!virtualDirectorySettings.InheritParentAuthorizationFlags)
					{
						ULS.SendTraceTag(963864951U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Configuring the virtual directory to specific access." });
						SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
						if (additionalAuthorization != null)
						{
							authorizationFlags |= additionalAuthorization.Value;
						}
						SPProvisioningAssistant.SetAuthFlags(applicationHostConfiguration, location, authorizationFlags);
					}
					if (virtualDirectorySettings.AllowAnonymousAccess)
					{
						ULS.SendTraceTag(959866490U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Configuring the virtual directory to allow anonymous access." });
						SPProvisioningAssistant.SetAuthentication(applicationHostConfiguration, location, "anonymousAuthentication", true);
					}
					ULS.SendTraceTag(959866672U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Configuring the virtual directory content expiration." });
					ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent", location);
					ConfigurationElement childElement = section.GetChildElement("clientCache");
					childElement.SetAttributeValue("cacheControlMode", "UseMaxAge");
					childElement.SetAttributeValue("cacheControlMaxAge", new TimeSpan(365, 0, 0, 0));
				}
				return true;
			});
		}

		// Token: 0x0600891F RID: 35103 RVA: 0x003CB96C File Offset: 0x003C9B6C
		private static void SetAuthFlags(Configuration appconfig, string location, SPIisVirtualDirectory.AuthorizationFlags authFlags)
		{
			SPProvisioningAssistant.SetAuthentication(appconfig, location, "anonymousAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.Anonymous & authFlags) != (SPIisVirtualDirectory.AuthorizationFlags)0);
			SPProvisioningAssistant.SetAuthentication(appconfig, location, "basicAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.Basic & authFlags) != (SPIisVirtualDirectory.AuthorizationFlags)0);
			SPProvisioningAssistant.SetAuthentication(appconfig, location, "windowsAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.NTLM & authFlags) != (SPIisVirtualDirectory.AuthorizationFlags)0);
			SPProvisioningAssistant.SetAuthentication(appconfig, location, "digestAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.MD5 & authFlags) != (SPIisVirtualDirectory.AuthorizationFlags)0);
			if ((SPIisVirtualDirectory.AuthorizationFlags.Passport & authFlags) != (SPIisVirtualDirectory.AuthorizationFlags)0)
			{
				ULS.SendTraceTag(1701995833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Passport authentication is no longer supported, use ADFS instead. Location: {0}", new object[] { location });
			}
		}

		// Token: 0x06008920 RID: 35104 RVA: 0x003CB9F8 File Offset: 0x003C9BF8
		private static void SetAuthentication(Configuration appConfig, string location, string authenticationName, bool isEnabled)
		{
			ConfigurationSection section = appConfig.GetSection("system.webServer/security/authentication/" + authenticationName, location);
			section.SetAttributeValue("enabled", isEnabled);
		}

		// Token: 0x06008921 RID: 35105 RVA: 0x003CBA2C File Offset: 0x003C9C2C
		private static void SetAccessPolicy(Configuration appConfig, string location, Microsoft.SharePoint.Administration.AccessFlags accessFlags)
		{
			string text = string.Empty;
			if ((accessFlags & Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ) != (Microsoft.SharePoint.Administration.AccessFlags)0)
			{
				text = "Read";
			}
			if ((accessFlags & Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE) != (Microsoft.SharePoint.Administration.AccessFlags)0)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ", ";
				}
				text += "Execute";
			}
			if ((accessFlags & Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT) != (Microsoft.SharePoint.Administration.AccessFlags)0)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ", ";
				}
				text += "Script";
			}
			ConfigurationSection section = appConfig.GetSection("system.webServer/handlers", location);
			section.SetAttributeValue("accessPolicy", text);
		}

		// Token: 0x06008922 RID: 35106 RVA: 0x003CBAB4 File Offset: 0x003C9CB4
		internal static void DeleteVirtualDirectories(SPIisWebSite site, SPProvisioningAssistant.VirtualDirectorySettings[] virtualDirectories)
		{
			using (SPIisVirtualDirectory rootVirtualDirectory = site.RootVirtualDirectory)
			{
				foreach (SPProvisioningAssistant.VirtualDirectorySettings virtualDirectorySettings in virtualDirectories)
				{
					using (SPIisVirtualDirectory spiisVirtualDirectory = new SPIisVirtualDirectory(rootVirtualDirectory, virtualDirectorySettings.Url))
					{
						spiisVirtualDirectory.Unprovision();
					}
				}
			}
		}

		// Token: 0x06008923 RID: 35107 RVA: 0x003CBB28 File Offset: 0x003C9D28
		private static void StopSitesWithMatchingBindings(SPIisSettings settings)
		{
			foreach (SPServerBinding spserverBinding in settings.ServerBindings)
			{
				string text = spserverBinding.HostHeader;
				bool flag = true;
				if (string.IsNullOrEmpty(text))
				{
					text = Environment.MachineName;
					flag = false;
				}
				UriBuilder uriBuilder = new UriBuilder("http", text, spserverBinding.Port);
				int num;
				if (SPIisWebSite.Lookup(uriBuilder.Uri, flag, out num))
				{
					using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
					{
						ULS.SendTraceTag(959866673U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Stopping existing IIS Site {0} because its bindings match another site.", new object[] { num });
						spiisWebSite.Stop();
					}
				}
			}
			foreach (SPSecureBinding spsecureBinding in settings.SecureBindings)
			{
				string text2 = spsecureBinding.HostHeader;
				bool flag2 = true;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = Environment.MachineName;
					flag2 = false;
				}
				UriBuilder uriBuilder2 = new UriBuilder("https", text2, spsecureBinding.Port);
				int num;
				if (SPIisWebSite.Lookup(uriBuilder2.Uri, flag2, out num))
				{
					using (SPIisWebSite spiisWebSite2 = new SPIisWebSite(num))
					{
						ULS.SendTraceTag(959866674U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Stopping existing IIS Site {0} because its bindings match another site.", new object[] { num });
						spiisWebSite2.Stop();
					}
				}
			}
		}

		// Token: 0x06008924 RID: 35108 RVA: 0x003CBCE8 File Offset: 0x003C9EE8
		internal static Version GetVersionOnIisWebSite(int iisInstanceId)
		{
			Version version = null;
			DirectoryInfo rootVirtualDirectoryPhysicalPath;
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(iisInstanceId))
			{
				if (spiisWebSite.CurrentSite == null)
				{
					return null;
				}
				rootVirtualDirectoryPhysicalPath = spiisWebSite.GetRootVirtualDirectoryPhysicalPath();
			}
			if (rootVirtualDirectoryPhysicalPath == null || !rootVirtualDirectoryPhysicalPath.Exists)
			{
				return null;
			}
			FileInfo fileInfo = new FileInfo(rootVirtualDirectoryPhysicalPath.FullName + "\\_vti_pvt\\service.cnf");
			if (!fileInfo.Exists)
			{
				return version;
			}
			using (StreamReader streamReader = fileInfo.OpenText())
			{
				streamReader.ReadLine();
				string text = streamReader.ReadLine();
				if (text == null || text.Length <= 23)
				{
					return version;
				}
				string text2 = text.Substring(23);
				try
				{
					version = new Version(text2);
				}
				catch (FormatException)
				{
				}
			}
			return version;
		}

		// Token: 0x06008925 RID: 35109 RVA: 0x003CBDD0 File Offset: 0x003C9FD0
		internal static Version GetBuildVersionOnIisWebSite(int iisInstanceId)
		{
			Version version = null;
			DirectoryInfo rootVirtualDirectoryPhysicalPath;
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(iisInstanceId))
			{
				if (spiisWebSite == null)
				{
					return null;
				}
				rootVirtualDirectoryPhysicalPath = spiisWebSite.GetRootVirtualDirectoryPhysicalPath();
			}
			if (rootVirtualDirectoryPhysicalPath == null || !rootVirtualDirectoryPhysicalPath.Exists)
			{
				return null;
			}
			FileInfo fileInfo = new FileInfo(rootVirtualDirectoryPhysicalPath.FullName + "\\_vti_pvt\\buildversion.cnf");
			if (!fileInfo.Exists)
			{
				return SPProvisioningAssistant.GetVersionOnIisWebSite(iisInstanceId);
			}
			using (StreamReader streamReader = fileInfo.OpenText())
			{
				streamReader.ReadLine();
				string text = streamReader.ReadLine();
				if (text == null || text.Length <= 20)
				{
					return version;
				}
				string text2 = text.Substring(20);
				try
				{
					version = new Version(text2);
				}
				catch (FormatException)
				{
				}
			}
			return version;
		}

		// Token: 0x06008926 RID: 35110 RVA: 0x003CBEB8 File Offset: 0x003CA0B8
		private static void ApplySettingsToSite(SPIisWebSite site, SPIisSettings settings, string applicationPoolName, bool adminWebApp)
		{
			if (adminWebApp)
			{
				ULS.SendTraceTag(37041542U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "adminWebApp is true {0}", new object[] { settings.ServerComment }) });
			}
			else
			{
				ULS.SendTraceTag(37041543U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "adminWebApp is false {0}", new object[] { settings.ServerComment }) });
			}
			if (adminWebApp || SPProvisioningAssistant.GetVersionOnIisWebSite(site.InstanceId) == null)
			{
				bool flag = false;
				bool flag2 = false;
				if (site.Exists)
				{
					if (site.ServerBindings.Length > 0 && settings.ServerBindings.Count > 0)
					{
						flag = site.ServerPorts[0] == settings.ServerBindings[0].Port;
					}
					if (site.SecureBindings.Length > 0 && settings.SecureBindings.Count > 0)
					{
						flag2 = site.SecurePorts[0] == settings.SecureBindings[0].Port;
					}
				}
				if (!flag)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					if (site.Exists && !adminWebApp)
					{
						string[] serverBindings = site.ServerBindings;
						foreach (string text in serverBindings)
						{
							dictionary[text] = null;
						}
					}
					foreach (SPServerBinding spserverBinding in settings.ServerBindings)
					{
						dictionary[string.Format(CultureInfo.InvariantCulture, ":{0}:{1}", new object[] { spserverBinding.Port, spserverBinding.HostHeader })] = null;
					}
					string[] array2 = new string[dictionary.Count];
					dictionary.Keys.CopyTo(array2, 0);
					site.ServerBindings = array2;
				}
				if (!flag2)
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					if (!adminWebApp)
					{
						string[] secureBindings = site.SecureBindings;
						foreach (string text2 in secureBindings)
						{
							dictionary2[text2] = null;
						}
					}
					foreach (SPSecureBinding spsecureBinding in settings.SecureBindings)
					{
						dictionary2[string.Format(CultureInfo.InvariantCulture, ":{0}:{1}", new object[] { spsecureBinding.Port, spsecureBinding.HostHeader })] = null;
					}
					string[] array4 = new string[dictionary2.Count];
					dictionary2.Keys.CopyTo(array4, 0);
					site.SecureBindings = array4;
				}
				if (!site.Exists || !flag || !flag2)
				{
					site.Update();
				}
			}
			using (SPIisVirtualDirectory rootVirtualDirectory = site.RootVirtualDirectory)
			{
				SPProvisioningAssistant.ApplySettingsToVirtualDirectory(rootVirtualDirectory, settings, applicationPoolName);
			}
		}

		// Token: 0x170028F1 RID: 10481
		// (get) Token: 0x06008927 RID: 35111 RVA: 0x003CC1E4 File Offset: 0x003CA3E4
		private static NTAccount UserProcessGroup
		{
			get
			{
				return new NTAccount(SPConstants.WorkerProcessGroupName);
			}
		}

		// Token: 0x170028F2 RID: 10482
		// (get) Token: 0x06008928 RID: 35112 RVA: 0x003CC1F0 File Offset: 0x003CA3F0
		private static NTAccount AdminProcessGroup
		{
			get
			{
				return new NTAccount(SPConstants.AdminWorkerProcessGroupName);
			}
		}

		// Token: 0x170028F3 RID: 10483
		// (get) Token: 0x06008929 RID: 35113 RVA: 0x003CC1FC File Offset: 0x003CA3FC
		internal static NTAccount FarmAdminGroup
		{
			get
			{
				return new NTAccount(SPConstants.FarmAdminGroupName);
			}
		}

		// Token: 0x0600892A RID: 35114 RVA: 0x003CC208 File Offset: 0x003CA408
		private static void ApplySettingsToVirtualDirectory(SPIisVirtualDirectory appVdir, SPIisSettings settings, string applicationPoolName)
		{
			appVdir.IsApplication = true;
			SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = appVdir.AuthorizationProtocols & (SPIisVirtualDirectory.AuthorizationFlags.MD5 | SPIisVirtualDirectory.AuthorizationFlags.Passport);
			appVdir.AuthorizationProtocols = settings.AuthorizationFlags | authorizationFlags;
			appVdir.AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT;
			SPProvisioningAssistant.CreateDirectory(settings.Path, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			appVdir.Path = settings.Path;
			appVdir.ApplicationPoolId = applicationPoolName;
			appVdir.Update();
		}

		// Token: 0x0600892B RID: 35115 RVA: 0x003CC268 File Offset: 0x003CA468
		internal static void AddCustomHeaders(SPIisVirtualDirectory virtualDirectory, bool enableClientIntegration)
		{
			List<string> list = new List<string>();
			foreach (string text in virtualDirectory.CustomHeaders)
			{
				if (string.IsNullOrWhiteSpace(text.Split(":".ToCharArray(), 2)[1]))
				{
					if (text.StartsWith("X-Powered-By: ", StringComparison.OrdinalIgnoreCase))
					{
						list.Add("X-Powered-By: ASP.NET");
					}
				}
				else if (!text.StartsWith("MicrosoftSharePointTeamServices: ", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
			if (enableClientIntegration)
			{
				ULS.SendTraceTag(959866675U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Add the version {0} to the root of virtual directory {1}.", new object[]
				{
					"MicrosoftSharePointTeamServices: " + SPProvisioningAssistant.CurrentBinaryVersion,
					virtualDirectory.ApplicationPoolId
				});
				list.Add("MicrosoftSharePointTeamServices: " + SPProvisioningAssistant.CurrentBinaryVersion);
			}
			virtualDirectory.CustomHeaders = list.ToArray();
		}

		// Token: 0x0600892C RID: 35116 RVA: 0x003CC340 File Offset: 0x003CA540
		public static void RemoveAspNetAsWildCardScriptMap(SPIisVirtualDirectory virtualDirectory, bool clearParentScriptMaps)
		{
			bool flag = false;
			List<string> list = new List<string>();
			foreach (string text in virtualDirectory.ScriptMaps)
			{
				if (text.StartsWith("*,") && text.IndexOf(SPIisWebSite.ASPNET_ISAPI_DLL) != -1)
				{
					flag = true;
				}
				else if (!list.Contains(text))
				{
					list.Add(text);
				}
			}
			if (flag || clearParentScriptMaps)
			{
				virtualDirectory.ScriptMaps = list.ToArray();
			}
		}

		// Token: 0x0600892D RID: 35117 RVA: 0x003CC3B4 File Offset: 0x003CA5B4
		private static void SetAuthenticationProviders(SPIisVirtualDirectory vdir, bool disableKerberos)
		{
			string text = (disableKerberos ? "NTLM" : "Negotiate,NTLM");
			vdir.AuthenticationProviders = text;
		}

		// Token: 0x0600892E RID: 35118 RVA: 0x003CC3D8 File Offset: 0x003CA5D8
		internal static int RegisterAspNetClientFiles()
		{
			int num = 0;
			try
			{
				string runtimeDirectory = RuntimeEnvironment.GetRuntimeDirectory();
				string text = runtimeDirectory;
				if (!text.EndsWith("\\"))
				{
					text += "\\";
				}
				text += SPIisWebSite.ASPNETRegistrationTool;
				num = SPAdministrationServiceUtilities.RunCommand(text, " -c", new TimeSpan(0, 0, 90));
			}
			catch
			{
				ULS.SendTraceTag(959866676U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Asp.Net client files could not be registered.  This may be expected on some platforms." });
			}
			return num;
		}

		// Token: 0x0600892F RID: 35119 RVA: 0x003CC510 File Offset: 0x003CA710
		internal static void AddIsapiExtensionRestriction()
		{
			SPProvisioningAssistant.RemoveIsapiExtensionRestriction();
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/isapiCgiRestriction");
				ConfigurationElementCollection collection = section.GetCollection();
				foreach (string text in SPProvisioningAssistant.s_WebServersExtensionPaths)
				{
					string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath(text);
					ConfigurationElement configurationElement = collection.CreateElement("add");
					configurationElement["path"] = rootSetupPath;
					configurationElement["allowed"] = true;
					configurationElement["groupId"] = "Microsoft SharePoint Foundation 2010";
					configurationElement["description"] = "Microsoft SharePoint Foundation 2010";
					collection.Add(configurationElement);
				}
				return true;
			});
		}

		// Token: 0x06008930 RID: 35120 RVA: 0x003CC539 File Offset: 0x003CA739
		internal static void RemoveIsapiExtensionRestriction()
		{
			SPProvisioningAssistant.RemoveIsapiExtensionRestriction("Microsoft SharePoint Foundation 2010");
		}

		// Token: 0x06008931 RID: 35121 RVA: 0x003CC5E8 File Offset: 0x003CA7E8
		internal static void RemoveIsapiExtensionRestriction(string sectionName)
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/isapiCgiRestriction");
				ConfigurationElementCollection collection = section.GetCollection();
				List<ConfigurationElement> list = new List<ConfigurationElement>(collection);
				foreach (ConfigurationElement configurationElement in list)
				{
					string text = (string)configurationElement.GetAttributeValue("groupId");
					if (text.Equals(sectionName))
					{
						collection.Remove(configurationElement);
					}
				}
				return true;
			});
		}

		// Token: 0x06008932 RID: 35122 RVA: 0x003CC614 File Offset: 0x003CA814
		internal static bool IsFileHashDifference(string path1, string path2)
		{
			bool flag;
			using (MD5 md = MD5.Create())
			{
				byte[] array = md.ComputeHash(File.ReadAllBytes(path1));
				byte[] array2 = md.ComputeHash(File.ReadAllBytes(path2));
				flag = !array.SequenceEqual<byte>(array2);
			}
			return flag;
		}

		// Token: 0x06008933 RID: 35123 RVA: 0x003CC66C File Offset: 0x003CA86C
		internal static void CleanupWebConfig(SPIisVirtualDirectory vdir)
		{
			DirectoryInfo path = vdir.Path;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(path.FullName + "\\web.config");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/system.web/httpHandlers");
			if (xmlNode != null)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("remove[@path=\"*\"]");
				XmlElement xmlElement = xmlNode2 as XmlElement;
				if (xmlElement != null)
				{
					xmlNode.RemoveChild(xmlNode2);
				}
				xmlNode2 = xmlNode.SelectSingleNode("add[@path=\"*\"]");
				xmlElement = xmlNode2 as XmlElement;
				if (xmlElement != null)
				{
					xmlNode.RemoveChild(xmlNode2);
				}
			}
			XmlNode xmlNode3 = xmlDocument.SelectSingleNode("configuration/system.web/httpModules");
			if (xmlNode3 != null)
			{
				XmlNode xmlNode4 = xmlNode3.SelectSingleNode("add[@name=\"SPRequest\"]");
				XmlElement xmlElement2 = xmlNode4 as XmlElement;
				if (xmlElement2 != null)
				{
					xmlNode3.RemoveChild(xmlNode4);
				}
			}
			XmlNode xmlNode5 = xmlDocument.SelectSingleNode("configuration/configSections");
			if (xmlNode5 != null)
			{
				XmlNode xmlNode6 = xmlNode5.SelectSingleNode("sectionGroup[@name=\"SharePoint\"]");
				XmlElement xmlElement3 = xmlNode6 as XmlElement;
				if (xmlElement3 != null)
				{
					xmlNode5.RemoveChild(xmlNode6);
				}
			}
			XmlNode xmlNode7 = xmlDocument.SelectSingleNode("configuration");
			if (xmlNode7 != null)
			{
				XmlNode xmlNode8 = xmlNode7.SelectSingleNode("SharePoint");
				XmlElement xmlElement4 = xmlNode8 as XmlElement;
				if (xmlElement4 != null)
				{
					xmlNode7.RemoveChild(xmlNode8);
				}
			}
			xmlDocument.Save(path.FullName + "\\web.config");
		}

		// Token: 0x06008934 RID: 35124 RVA: 0x003CC7A4 File Offset: 0x003CA9A4
		private static bool IsNtfs(DirectoryInfo path)
		{
			StringBuilder stringBuilder = new StringBuilder(80);
			uint num = 0U;
			uint num2 = 0U;
			SPKernel32.FileSystemFlags fileSystemFlags = (SPKernel32.FileSystemFlags)0U;
			StringBuilder stringBuilder2 = new StringBuilder(80);
			SPKernel32.GetVolumeInformation(path.Root.ToString(), stringBuilder, stringBuilder.Capacity, ref num, ref num2, ref fileSystemFlags, stringBuilder2, stringBuilder2.Capacity);
			return (fileSystemFlags & SPKernel32.FileSystemFlags.FILE_PERSISTENT_ACLS) != (SPKernel32.FileSystemFlags)0U;
		}

		// Token: 0x04004CDE RID: 19678
		internal const string VERSION_14_STRING = "14";

		// Token: 0x04004CDF RID: 19679
		internal const string VERSION_FILESYSTEM_STRING = "16";

		// Token: 0x04004CE0 RID: 19680
		internal const string VERSION_COMPAT_STRING = "15";

		// Token: 0x04004CE1 RID: 19681
		private const string USER_BIN_SVC_URL = "_vti_bin";

		// Token: 0x04004CE2 RID: 19682
		internal const string USER_BIN_STS_SVC_URL = "_vti_bin/sts";

		// Token: 0x04004CE3 RID: 19683
		private const string USER_LAYOUTS_URL = "_layouts";

		// Token: 0x04004CE4 RID: 19684
		private const string USER_LAYOUTS_COMPAT_URL = "_layouts/15";

		// Token: 0x04004CE5 RID: 19685
		private const string USER_PVT_SVC_URL = "_vti_pvt";

		// Token: 0x04004CE6 RID: 19686
		private const string USER_IMAGES_URL = "_layouts/images";

		// Token: 0x04004CE7 RID: 19687
		private const string USER_VERSION_IMAGES_COMPAT_URL = "_layouts/15/images";

		// Token: 0x04004CE8 RID: 19688
		private const string USER_INC_URL = "_layouts/inc";

		// Token: 0x04004CE9 RID: 19689
		private const string USER_VERSION_COMPAT_INC_URL = "_layouts/15/inc";

		// Token: 0x04004CEA RID: 19690
		private const string USER_STYLES_URL = "_layouts/styles";

		// Token: 0x04004CEB RID: 19691
		private const string USER_COMPAT_STYLES_URL = "_layouts/15/styles";

		// Token: 0x04004CEC RID: 19692
		private const string USER_COMPAT_FONTS_URL = "_layouts/15/fonts";

		// Token: 0x04004CED RID: 19693
		private const string USER_CLIENTBIN_URL = "_layouts/ClientBin";

		// Token: 0x04004CEE RID: 19694
		private const string USER_COMPAT_CLIENTBIN_URL = "_layouts/15/ClientBin";

		// Token: 0x04004CEF RID: 19695
		private const string USER_WPRESOURCES_URL = "_wpresources";

		// Token: 0x04004CF0 RID: 19696
		private const string USER_CONTROLTEMPLATES_URL = "_controltemplates";

		// Token: 0x04004CF1 RID: 19697
		private const string USER_BIN_SVC_FILESYSTEM_PATH = "16\\isapi";

		// Token: 0x04004CF2 RID: 19698
		private const string USER_BIN_STS_SVC_FILESYSTEM_PATH = "16\\isapi\\sts";

		// Token: 0x04004CF3 RID: 19699
		private const string USER_WPRESOURCES_PATH = "wpresources";

		// Token: 0x04004CF4 RID: 19700
		private const string USER_LAYOUTS_FILESYSTEM_PATH = "16\\template\\layouts";

		// Token: 0x04004CF5 RID: 19701
		private const string USER_LAYOUTS_14_PATH = "14\\template\\layouts";

		// Token: 0x04004CF6 RID: 19702
		private const string USER_INC_FILESYSTEM_PATH = "16\\template\\layouts\\inc";

		// Token: 0x04004CF7 RID: 19703
		private const string USER_INC_14_PATH = "14\\template\\layouts\\inc";

		// Token: 0x04004CF8 RID: 19704
		private const string USER_CLIENTBIN_FILESYSTEM_PATH = "16\\template\\layouts\\clientbin";

		// Token: 0x04004CF9 RID: 19705
		private const string USER_CLIENTBIN_14_PATH = "14\\template\\layouts\\clientbin";

		// Token: 0x04004CFA RID: 19706
		private const string USER_IMAGES_FILESYSTEM_PATH = "16\\template\\images";

		// Token: 0x04004CFB RID: 19707
		private const string USER_IMAGES_14_PATH = "14\\template\\images";

		// Token: 0x04004CFC RID: 19708
		private const string USER_CONTROLTEMPLATES_FILESYSTEM_PATH = "16\\template\\controltemplates";

		// Token: 0x04004CFD RID: 19709
		private const string USER_CONTROLTEMPLATES_14_PATH = "14\\template\\controltemplates";

		// Token: 0x04004CFE RID: 19710
		internal const string USER_BIN_STS_SVC_ENDPOINT_FILE = "spsecuritytokenservice.svc";

		// Token: 0x04004CFF RID: 19711
		internal const string USER_BIN_STS_SVC_ENDPOINT_URL = "_vti_bin/sts/spsecuritytokenservice.svc";

		// Token: 0x04004D00 RID: 19712
		private const string GLOBALASAX_CONTENT = "<%@ Assembly Name=\"Microsoft.SharePoint\"%><%@ Application Language=\"C#\" Inherits=\"Microsoft.SharePoint.ApplicationRuntime.SPHttpApplication\" %>";

		// Token: 0x04004D01 RID: 19713
		internal const string SECURITY_TOKEN_SERVICE_APPLICATION_POOL_NAME = "SecurityTokenServiceApplicationPool";

		// Token: 0x04004D02 RID: 19714
		internal const string SECURITY_TOKEN_SERVICE_APPLICATION_POOL_SID = "IIS APPPOOL\\SecurityTokenServiceApplicationPool";

		// Token: 0x04004D03 RID: 19715
		private const string REGISTRY_PATH_TCP = "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters";

		// Token: 0x04004D04 RID: 19716
		private const string REGISTRY_PATH_BACKUPTCP = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions16.0\\WSS";

		// Token: 0x04004D05 RID: 19717
		private const string REGISTRY_KEY_MAXUSERPORT = "MaxUserPort";

		// Token: 0x04004D06 RID: 19718
		private const string REGISTRY_KEY_TIMEDWAITDELAY = "TCPTimedWaitDelay";

		// Token: 0x04004D07 RID: 19719
		private const string SERVICE_IISADMIN = "iisadmin";

		// Token: 0x04004D08 RID: 19720
		internal const string USER_IDFXPASSIVEAUTH_URL = "_login";

		// Token: 0x04004D09 RID: 19721
		internal const string USER_IDFXPASSIVEAUTH_FORMS_URL = "_forms";

		// Token: 0x04004D0A RID: 19722
		internal const string USER_IDFXPASSIVEAUTH_WINDOWS_URL = "_windows";

		// Token: 0x04004D0B RID: 19723
		internal const string USER_IDFXPASSIVEAUTH_TRUSTEDPROVIDER_URL = "_trust";

		// Token: 0x04004D0C RID: 19724
		private const string USER_IDFXPASSIVEAUTH_PATH = "16\\template\\identitymodel\\login";

		// Token: 0x04004D0D RID: 19725
		private const string USER_IDFXPASSIVEAUTH_FORMS_PATH = "_forms";

		// Token: 0x04004D0E RID: 19726
		private const string USER_IDFXPASSIVEAUTH_WINDOWS_PATH = "16\\template\\identitymodel\\windows";

		// Token: 0x04004D0F RID: 19727
		private const string USER_IDFXPASSIVEAUTH_TRUSTEDPROVIDER_PATH = "_trust";

		// Token: 0x04004D10 RID: 19728
		private const string ADMIN_SOAP_URL = "_vti_adm";

		// Token: 0x04004D11 RID: 19729
		private const string ADMIN_SETTINGS_URL = "_admin";

		// Token: 0x04004D12 RID: 19730
		private const string WILDCARD_EXTENSION = "*,";

		// Token: 0x04004D13 RID: 19731
		private const string V_ALLOW_EXTENSION = "1";

		// Token: 0x04004D14 RID: 19732
		private const string V_DENY_EXTENSION = "0";

		// Token: 0x04004D15 RID: 19733
		private const string V_ALLOW_UI_TO_DELETE = "1";

		// Token: 0x04004D16 RID: 19734
		private const string V_DENY_UI_TO_DELETE = "0";

		// Token: 0x04004D17 RID: 19735
		private const string V_STS_GROUP_ID_V4 = "Microsoft SharePoint Foundation 2010";

		// Token: 0x04004D18 RID: 19736
		private const string V_ADMINUI_WEB_SVC_EXT_DESCRIPTION_V4 = "Microsoft SharePoint Foundation 2010";

		// Token: 0x04004D19 RID: 19737
		private const string AUTHOR_EXT_PATH = "16\\isapi\\_vti_aut\\author.dll";

		// Token: 0x04004D1A RID: 19738
		private const string ADMIN_EXT_PATH = "16\\isapi\\_vti_adm\\admin.dll";

		// Token: 0x04004D1B RID: 19739
		private const string SHTML_EXT_PATH = "16\\isapi\\shtml.dll";

		// Token: 0x04004D1C RID: 19740
		private const string OWSSVR_EXT_PATH = "16\\isapi\\owssvr.dll";

		// Token: 0x04004D1D RID: 19741
		internal const int CERT_STORE_PROV_SYSTEM = 10;

		// Token: 0x04004D1E RID: 19742
		internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE = 131072;

		// Token: 0x04004D1F RID: 19743
		private const string SharePointOU = "OU=SharePoint";

		// Token: 0x04004D20 RID: 19744
		private const string SharePointO = "O=Microsoft";

		// Token: 0x04004D21 RID: 19745
		internal static readonly string WEB_CONFIG_FILESYSTEM_PATH = "16\\config";

		// Token: 0x04004D22 RID: 19746
		internal static string[] s_AnonymousLayoutsRequests = new string[] { "/_layouts/scriptresx.ashx", "/_layouts/15/scriptresx.ashx", "/_layouts/15/preauth.ashx" };

		// Token: 0x04004D23 RID: 19747
		internal static string[] s_AnonymousRootRequests = new string[] { "/favicon.ico", "/webresource.axd", "/scriptresource.axd" };

		// Token: 0x04004D24 RID: 19748
		internal static string[] s_AnonymousVtiBinRequests = new string[] { "/_vti_bin/sharedaccess.asmx", "/_vti_bin/publiccdn.ashx" };

		// Token: 0x04004D25 RID: 19749
		private static string[] s_NonAnonymousAuthSections = new string[] { "basicAuthentication", "clientCertificateMappingAuthentication", "digestAuthentication", "iisClientCertificateMappingAuthentication", "windowsAuthentication" };

		// Token: 0x04004D26 RID: 19750
		private static string[][] MIME_MAP_ADDITIONS = new string[][]
		{
			new string[] { ".xlsb", "application/vnd.ms-excel.sheet.binary.macroEnabled.12" },
			new string[] { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
			new string[] { ".xlsm", "application/vnd.ms-excel.sheet.macroEnabled.12" },
			new string[] { ".xlam", "application/vnd.ms-excel.addin.macroEnabled.12" },
			new string[] { ".xltx", "application/vnd.openxmlformats-officedocument.spreadsheetml.template" },
			new string[] { ".xltm", "application/vnd.ms-excel.template.macroEnabled.12" },
			new string[] { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
			new string[] { ".dotx", "application/vnd.openxmlformats-officedocument.wordprocessingml.template" },
			new string[] { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" },
			new string[] { ".potx", "application/vnd.openxmlformats-officedocument.presentationml.template" },
			new string[] { ".pptm", "application/vnd.ms-powerpoint.presentation.macroEnabled.12" },
			new string[] { ".ppsx", "application/vnd.openxmlformats-officedocument.presentationml.slideshow" },
			new string[] { ".ppsm", "application/vnd.ms-powerpoint.slideshow.macroEnabled.12" },
			new string[] { ".ppam", "application/vnd.ms-powerpoint.addin.macroEnabled.12" },
			new string[] { ".xps", "application/vnd.ms-xpsdocument" },
			new string[] { ".odc", "text/x-ms-odc" },
			new string[] { ".odp", "application/vnd.oasis.opendocument.presentation" },
			new string[] { ".ods", "application/vnd.oasis.opendocument.spreadsheet" },
			new string[] { ".odt", "application/vnd.oasis.opendocument.text" },
			new string[] { ".vdw", "application/vnd.visio.webdrawing" },
			new string[] { ".vsdx", "application/vnd.ms-visio.drawing" },
			new string[] { ".vsdm", "application/vnd.ms-visio.drawing.macroEnabled" },
			new string[] { ".vssx", "application/vnd.ms-visio.stencil" },
			new string[] { ".vssm", "application/vnd.ms-visio.stencil.macroEnabled" },
			new string[] { ".vstx", "application/vnd.ms-visio.template" },
			new string[] { ".vstm", "application/vnd.ms-visio.template.macroEnabled" },
			new string[] { ".accdt", "application/msaccess.template" },
			new string[] { ".mp4", "video/mp4" },
			new string[] { ".oga", "audio/ogg" },
			new string[] { ".ogg", "application/ogg" },
			new string[] { ".ogv", "video/ogg" },
			new string[] { ".webm", "video/webm" },
			new string[] { ".cachemanifest", "text/cache-manifest" },
			new string[] { ".eot", "application/vnd.ms-fontobject" },
			new string[] { ".woff", "application/font-woff" },
			new string[] { ".msg", "application/vnd.ms-outlook" },
			new string[] { ".eml", "application/eml" },
			new string[] { ".themedcss", "text/css" },
			new string[] { ".themedbmp", "image/bmp" },
			new string[] { ".themedjpg", "image/jpeg" },
			new string[] { ".themedpng", "image/png" },
			new string[] { ".themedgif", "image/gif" }
		};

		// Token: 0x04004D27 RID: 19751
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsImagesDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/images",
			Url = "_layouts/images",
			SetupPath = "14\\template\\images",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D28 RID: 19752
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsCurrentVersionImagesDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/15/images",
			Url = "_layouts/15/images",
			SetupPath = "16\\template\\images",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D29 RID: 19753
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsIncDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/inc",
			Url = "_layouts/inc",
			SetupPath = "14\\template\\layouts\\inc",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D2A RID: 19754
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsCurrentVersionIncDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/15/inc",
			Url = "_layouts/15/inc",
			SetupPath = "16\\template\\layouts\\inc",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D2B RID: 19755
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsStylesDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/styles",
			Url = "_layouts/styles",
			SetupPath = "14\\template\\layouts\\styles",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D2C RID: 19756
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsCurrentVersionStylesDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/15/styles",
			Url = "_layouts/15/styles",
			SetupPath = "16\\template\\layouts\\styles",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D2D RID: 19757
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsClientBinDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/ClientBin",
			Url = "_layouts/ClientBin",
			SetupPath = "14\\template\\layouts\\clientbin",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D2E RID: 19758
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsCurrentVersionClientBinDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/15/ClientBin",
			Url = "_layouts/15/ClientBin",
			SetupPath = "16\\template\\layouts\\clientbin",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D2F RID: 19759
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_LayoutsCurrentVersionFontsDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/15/fonts",
			Url = "_layouts/15/fonts",
			SetupPath = "16\\template\\layouts\\fonts",
			AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ,
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D30 RID: 19760
		internal static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_AnonymousLayoutsDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			SPProvisioningAssistant.s_LayoutsImagesDirectorySettings,
			SPProvisioningAssistant.s_LayoutsIncDirectorySettings,
			SPProvisioningAssistant.s_LayoutsStylesDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionImagesDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionIncDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionStylesDirectorySettings,
			SPProvisioningAssistant.s_LayoutsClientBinDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionClientBinDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionFontsDirectorySettings
		};

		// Token: 0x04004D31 RID: 19761
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings s_VtiBinAnonsvcDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_vti_bin/anonsvc",
			Url = "_vti_bin/anonsvc",
			SetupPath = "16\\isapi\\anonsvc",
			AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT),
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		};

		// Token: 0x04004D32 RID: 19762
		internal static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_AnonymousVtiBinDirectorySettings = new SPProvisioningAssistant.VirtualDirectorySettings[] { SPProvisioningAssistant.s_VtiBinAnonsvcDirectorySettings };

		// Token: 0x04004D33 RID: 19763
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_VirtualDirectoriesClaimsAuth = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				ApplicationPath = "/_vti_bin/sts",
				ApplicationPoolName = "SecurityTokenServiceApplicationPool",
				Url = "_vti_bin/sts",
				SetupPath = "16\\isapi\\sts",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT),
				AllowAnonymousAccess = true,
				InheritParentAuthorizationFlags = false
			}
		};

		// Token: 0x04004D34 RID: 19764
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_VirtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_vti_bin",
				Url = "_vti_bin",
				SetupPath = "16\\isapi",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			},
			SPProvisioningAssistant.s_VtiBinAnonsvcDirectorySettings,
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_layouts",
				Url = "_layouts",
				SetupPath = "14\\template\\layouts",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			},
			SPProvisioningAssistant.s_LayoutsImagesDirectorySettings,
			SPProvisioningAssistant.s_LayoutsIncDirectorySettings,
			SPProvisioningAssistant.s_LayoutsStylesDirectorySettings,
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_wpresources",
				Url = "_wpresources",
				SetupPath = "wpresources",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			},
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_controltemplates",
				Url = "_controltemplates",
				SetupPath = "14\\template\\controltemplates",
				AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ
			},
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_layouts/ClientBin",
				Url = "_layouts/ClientBin",
				SetupPath = "16\\template\\layouts\\clientbin",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			}
		};

		// Token: 0x04004D35 RID: 19765
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_VirtualDirectoriesCurrentVersion = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_layouts/15",
				Url = "_layouts/15",
				SetupPath = "16\\template\\layouts",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			},
			SPProvisioningAssistant.s_LayoutsCurrentVersionImagesDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionIncDirectorySettings,
			SPProvisioningAssistant.s_LayoutsCurrentVersionStylesDirectorySettings,
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_controltemplates/15",
				Url = "_controltemplates/15",
				SetupPath = "16\\template\\controltemplates",
				AccessFlags = Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ
			}
		};

		// Token: 0x04004D36 RID: 19766
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_ClaimsAuthVirtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_login",
				Url = "_login",
				SetupPath = "16\\template\\identitymodel\\login",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT),
				AllowAnonymousAccess = true
			}
		};

		// Token: 0x04004D37 RID: 19767
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_ClaimsAuthWindowsVirtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_windows",
				Url = "_windows",
				SetupPath = "16\\template\\identitymodel\\windows",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			}
		};

		// Token: 0x04004D38 RID: 19768
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_ClaimsAuthFormsVirtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_forms",
				Url = "_forms",
				SiteRelativePhysicalPath = "_forms",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT),
				AllowAnonymousAccess = true
			}
		};

		// Token: 0x04004D39 RID: 19769
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_ClaimsAuthTrustedProviderVirtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_trust",
				Url = "_trust",
				SiteRelativePhysicalPath = "_trust",
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT),
				AllowAnonymousAccess = true
			}
		};

		// Token: 0x04004D3A RID: 19770
		private static readonly string ADMIN_SOAP_PATH = "16\\admisapi";

		// Token: 0x04004D3B RID: 19771
		private static readonly string ADMIN_SETTINGS_PATH = "16\\template\\admin";

		// Token: 0x04004D3C RID: 19772
		private static readonly SPProvisioningAssistant.VirtualDirectorySettings[] s_AdminVirtualDirectories = new SPProvisioningAssistant.VirtualDirectorySettings[]
		{
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_vti_adm",
				Url = "_vti_adm",
				SetupPath = SPProvisioningAssistant.ADMIN_SOAP_PATH,
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			},
			new SPProvisioningAssistant.VirtualDirectorySettings
			{
				VirtualDirectoryPath = "/_admin",
				Url = "_admin",
				SetupPath = SPProvisioningAssistant.ADMIN_SETTINGS_PATH,
				AccessFlags = (Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_READ | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_EXECUTE | Microsoft.SharePoint.Administration.AccessFlags.MD_ACCESS_SCRIPT)
			}
		};

		// Token: 0x04004D3D RID: 19773
		internal static readonly string CurrentBinaryVersion = SPProvisioningAssistant.GetBinaryVersion(SPProvisioningAssistant.GetBuildVersion()).ToString();

		// Token: 0x04004D3E RID: 19774
		internal static readonly string CurrentBuildVersion = SPProvisioningAssistant.GetBuildVersion().ToString();

		// Token: 0x04004D3F RID: 19775
		private static readonly string[] s_WebServersExtensionPaths = new string[] { "16\\isapi\\_vti_aut\\author.dll", "16\\isapi\\_vti_adm\\admin.dll", "16\\isapi\\shtml.dll", "16\\isapi\\owssvr.dll" };

		// Token: 0x02000C7B RID: 3195
		[Serializable]
		internal enum SPGroupsEnum
		{
			// Token: 0x04004D42 RID: 19778
			WSS_WPG,
			// Token: 0x04004D43 RID: 19779
			WSS_ADMIN_WPG,
			// Token: 0x04004D44 RID: 19780
			IIS_WPG,
			// Token: 0x04004D45 RID: 19781
			WSS_RESTRICTED_WPG,
			// Token: 0x04004D46 RID: 19782
			PerformanceMonitorUsers,
			// Token: 0x04004D47 RID: 19783
			Administrators
		}

		// Token: 0x02000C7C RID: 3196
		[Serializable]
		internal enum OverwriteSetting
		{
			// Token: 0x04004D49 RID: 19785
			Always,
			// Token: 0x04004D4A RID: 19786
			IfOlder,
			// Token: 0x04004D4B RID: 19787
			Never,
			// Token: 0x04004D4C RID: 19788
			FileHash
		}

		// Token: 0x02000C7D RID: 3197
		internal class VirtualDirectorySettings
		{
			// Token: 0x170028F4 RID: 10484
			// (get) Token: 0x06008937 RID: 35127 RVA: 0x003CD616 File Offset: 0x003CB816
			// (set) Token: 0x06008938 RID: 35128 RVA: 0x003CD61E File Offset: 0x003CB81E
			public string ApplicationPath
			{
				get
				{
					return this.m_applicationPath;
				}
				set
				{
					this.m_applicationPath = value;
				}
			}

			// Token: 0x170028F5 RID: 10485
			// (get) Token: 0x06008939 RID: 35129 RVA: 0x003CD627 File Offset: 0x003CB827
			// (set) Token: 0x0600893A RID: 35130 RVA: 0x003CD62F File Offset: 0x003CB82F
			public string VirtualDirectoryPath
			{
				get
				{
					return this.m_virtualDirectoryPath;
				}
				set
				{
					this.m_virtualDirectoryPath = value;
				}
			}

			// Token: 0x170028F6 RID: 10486
			// (get) Token: 0x0600893B RID: 35131 RVA: 0x003CD638 File Offset: 0x003CB838
			// (set) Token: 0x0600893C RID: 35132 RVA: 0x003CD640 File Offset: 0x003CB840
			public string ApplicationPoolName { get; set; }

			// Token: 0x170028F7 RID: 10487
			// (get) Token: 0x0600893D RID: 35133 RVA: 0x003CD649 File Offset: 0x003CB849
			// (set) Token: 0x0600893E RID: 35134 RVA: 0x003CD651 File Offset: 0x003CB851
			public Microsoft.SharePoint.Administration.AccessFlags AccessFlags { get; set; }

			// Token: 0x170028F8 RID: 10488
			// (get) Token: 0x0600893F RID: 35135 RVA: 0x003CD65A File Offset: 0x003CB85A
			// (set) Token: 0x06008940 RID: 35136 RVA: 0x003CD662 File Offset: 0x003CB862
			public string Url { get; set; }

			// Token: 0x170028F9 RID: 10489
			// (get) Token: 0x06008941 RID: 35137 RVA: 0x003CD66B File Offset: 0x003CB86B
			// (set) Token: 0x06008942 RID: 35138 RVA: 0x003CD673 File Offset: 0x003CB873
			public bool AllowAnonymousAccess
			{
				get
				{
					return this.m_allowAnonymousAccess;
				}
				set
				{
					this.m_allowAnonymousAccess = value;
				}
			}

			// Token: 0x170028FA RID: 10490
			// (get) Token: 0x06008943 RID: 35139 RVA: 0x003CD67C File Offset: 0x003CB87C
			// (set) Token: 0x06008944 RID: 35140 RVA: 0x003CD684 File Offset: 0x003CB884
			public bool InheritParentAuthorizationFlags
			{
				get
				{
					return this.m_inheritParentAuth;
				}
				set
				{
					this.m_inheritParentAuth = value;
				}
			}

			// Token: 0x170028FB RID: 10491
			// (get) Token: 0x06008945 RID: 35141 RVA: 0x003CD68D File Offset: 0x003CB88D
			// (set) Token: 0x06008946 RID: 35142 RVA: 0x003CD695 File Offset: 0x003CB895
			public string SetupPath { get; set; }

			// Token: 0x170028FC RID: 10492
			// (get) Token: 0x06008947 RID: 35143 RVA: 0x003CD69E File Offset: 0x003CB89E
			// (set) Token: 0x06008948 RID: 35144 RVA: 0x003CD6A6 File Offset: 0x003CB8A6
			public string SiteRelativePhysicalPath { get; set; }

			// Token: 0x06008949 RID: 35145 RVA: 0x003CD6AF File Offset: 0x003CB8AF
			public string GetPhysicalPath(string sitePhysicalPath)
			{
				if (this.SetupPath != null)
				{
					return SPAdministrationServiceUtilities.GetRootSetupPath(this.SetupPath);
				}
				if (this.SiteRelativePhysicalPath == null)
				{
					throw new InvalidOperationException();
				}
				return sitePhysicalPath + "\\" + this.SiteRelativePhysicalPath;
			}

			// Token: 0x0600894A RID: 35146 RVA: 0x003CD6E4 File Offset: 0x003CB8E4
			public string GetLocation(string serverComment)
			{
				string text = serverComment;
				if (this.ApplicationPath != "/")
				{
					text += this.ApplicationPath;
				}
				if (this.VirtualDirectoryPath != "/")
				{
					text += this.VirtualDirectoryPath;
				}
				return text;
			}

			// Token: 0x170028FD RID: 10493
			// (get) Token: 0x0600894B RID: 35147 RVA: 0x003CD734 File Offset: 0x003CB934
			public string RequestPath
			{
				get
				{
					string text = string.Empty;
					if (this.ApplicationPath != "/")
					{
						text += this.ApplicationPath;
					}
					if (this.VirtualDirectoryPath != "/")
					{
						text += this.VirtualDirectoryPath;
					}
					return text + "/";
				}
			}

			// Token: 0x04004D4D RID: 19789
			public const string ROOT_URL_PATH = "/";

			// Token: 0x04004D4E RID: 19790
			private string m_applicationPath = "/";

			// Token: 0x04004D4F RID: 19791
			private string m_virtualDirectoryPath = "/";

			// Token: 0x04004D50 RID: 19792
			private bool m_allowAnonymousAccess;

			// Token: 0x04004D51 RID: 19793
			private bool m_inheritParentAuth = true;
		}

		// Token: 0x02000C7E RID: 3198
		[SuppressUnmanagedCodeSecurity]
		private class UnsafeNativeMethods
		{
			// Token: 0x0600894D RID: 35149
			[DllImport("CRYPT32", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern IntPtr CertOpenStore(int storeProvider, int encodingType, int hcryptProv, int flags, string pvPara);

			// Token: 0x0600894E RID: 35150
			[DllImport("CRYPT32", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool CertCloseStore(IntPtr storeProvider, int flags);
		}

		// Token: 0x02000C7F RID: 3199
		private class NativeMethods
		{
			// Token: 0x06008950 RID: 35152
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref int peUse);

			// Token: 0x06008951 RID: 35153
			[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
			internal static extern bool ConvertStringSidToSid(string stringSid, out IntPtr sid);
		}
	}
}
