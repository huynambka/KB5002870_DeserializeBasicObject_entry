using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Security;
using System.Security.Permissions;
using System.ServiceProcess;
using System.Text;
using System.Web.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008F1 RID: 2289
	[Obsolete("Most of the functionality in this class is available in SPFarm or SPWebService.", false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPGlobalAdmin : IDisposable
	{
		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x06005E6C RID: 24172 RVA: 0x002D05CC File Offset: 0x002CE7CC
		public SPGlobalConfig Config
		{
			get
			{
				if (this.m_Config == null)
				{
					this.m_Config = new SPGlobalConfig(this);
				}
				return this.m_Config;
			}
		}

		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x06005E6D RID: 24173 RVA: 0x002D05E8 File Offset: 0x002CE7E8
		public Version Version
		{
			get
			{
				if (this.m_StsVersion == null)
				{
					string text;
					this.Request.GetSTSVersion(out text);
					this.m_StsVersion = new Version(text);
				}
				return this.m_StsVersion;
			}
		}

		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x06005E6E RID: 24174 RVA: 0x002D0622 File Offset: 0x002CE822
		internal SPRequest Request
		{
			get
			{
				if (this.m_Request == null)
				{
					this.m_Request = SPFarm.Request;
				}
				return this.m_Request;
			}
		}

		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x06005E6F RID: 24175 RVA: 0x002D063D File Offset: 0x002CE83D
		public static CultureInfo ServerCulture
		{
			get
			{
				return SPGlobal.ServerCulture;
			}
		}

		// Token: 0x17001A76 RID: 6774
		// (get) Token: 0x06005E70 RID: 24176 RVA: 0x002D0644 File Offset: 0x002CE844
		// (set) Token: 0x06005E71 RID: 24177 RVA: 0x002D0651 File Offset: 0x002CE851
		public bool AllowUnsafeUpdates
		{
			get
			{
				return this.Request.GetIgnoreCanary();
			}
			set
			{
				this.SetAllowUnsafeUpdates(value);
			}
		}

		// Token: 0x06005E72 RID: 24178 RVA: 0x002D065A File Offset: 0x002CE85A
		[SharePointPermission(SecurityAction.LinkDemand, UnsafeSaveOnGet = true)]
		private void SetAllowUnsafeUpdates(bool allowUnsafeUpdates)
		{
			this.Request.SetIgnoreCanary(allowUnsafeUpdates);
		}

		// Token: 0x06005E74 RID: 24180 RVA: 0x002D0670 File Offset: 0x002CE870
		public void CheckVirtualServerState(SPVirtualServerState nState)
		{
			if (nState == SPVirtualServerState.NotAdministrable)
			{
				throw new SPException(SPResource.GetString("VirtualServerNotAdministrable", new object[0]));
			}
			if (nState == SPVirtualServerState.NotNTFS)
			{
				throw new SPException(SPResource.GetString("VirtualServerNotNTFS", new object[0]));
			}
		}

		// Token: 0x06005E75 RID: 24181 RVA: 0x002D06A8 File Offset: 0x002CE8A8
		[Obsolete("OpenVirtualServer is obsolete.  Use SPWebApplication.Lookup() instead.", false)]
		public SPVirtualServer OpenVirtualServer(Uri uri)
		{
			SPWebApplication spwebApplication = SPWebApplication.Lookup(uri);
			int num = 0;
			bool flag = false;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					SPIisWebSite.Lookup(uri, out num);
					if (spwebApplication != null)
					{
						List<SPIisWebSite> localIisWebSites = spwebApplication.GetLocalIisWebSites();
						flag = localIisWebSites.Count != 0;
						foreach (SPIisWebSite spiisWebSite in localIisWebSites)
						{
							spiisWebSite.Dispose();
						}
					}
				}
			}
			catch
			{
				throw;
			}
			if (!flag)
			{
				if (num != 0)
				{
					using (SPIisWebSite spiisWebSite2 = new SPIisWebSite(num))
					{
						return new SPVirtualServer(spiisWebSite2);
					}
				}
				return null;
			}
			SPAlternateUrl spalternateUrl = spwebApplication.AlternateUrls[SPAlternateUrl.Canonicalize(uri)];
			SPUrlZone spurlZone;
			if (spalternateUrl != null)
			{
				spurlZone = spalternateUrl.UrlZone;
			}
			else
			{
				spurlZone = SPUrlZone.Default;
			}
			SPVirtualServer spvirtualServer;
			using (SPIisWebSite spiisWebSite3 = new SPIisWebSite(num))
			{
				spvirtualServer = new SPVirtualServer(spwebApplication, spurlZone, spiisWebSite3);
			}
			return spvirtualServer;
		}

		// Token: 0x06005E76 RID: 24182 RVA: 0x002D07E4 File Offset: 0x002CE9E4
		[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
		public SPVirtualServer ExtendVirtualServer(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
		{
			return this.ExtendVirtualServer(strDatabaseServer, strDatabaseName, strUserName, strPassword, uri, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, false, true);
		}

		// Token: 0x06005E77 RID: 24183 RVA: 0x002D080C File Offset: 0x002CEA0C
		[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
		public SPVirtualServer ExtendVirtualServer(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword, bool bAllowAnonymous, bool bEnsureNTLM)
		{
			return this.ExtendVirtualServerCore(true, strDatabaseServer, strDatabaseName, strUserName, strPassword, uri, null, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, SPSecureString.FromString(strAppPoolPassword), bAllowAnonymous, Guid.NewGuid(), bEnsureNTLM, false);
		}

		// Token: 0x06005E78 RID: 24184 RVA: 0x002D0844 File Offset: 0x002CEA44
		[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
		public SPVirtualServer ExtendVirtualServer(Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
		{
			return this.ExtendVirtualServer(uri, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, false, true);
		}

		// Token: 0x06005E79 RID: 24185 RVA: 0x002D0864 File Offset: 0x002CEA64
		[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
		public SPVirtualServer ExtendVirtualServer(Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword, bool bAllowAnonymous, bool bEnsureNTLM)
		{
			return this.ExtendVirtualServerCore(false, null, null, null, null, uri, null, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, SPSecureString.FromString(strAppPoolPassword), bAllowAnonymous, Guid.NewGuid(), bEnsureNTLM, false);
		}

		// Token: 0x06005E7A RID: 24186 RVA: 0x002D0898 File Offset: 0x002CEA98
		internal SPVirtualServer ExtendVirtualServerCore(bool bCreateContentDatabase, string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, string strIisWebSiteName, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, SecureString sstrAppPoolPassword, bool bAllowAnonymous, Guid webAppId, bool bEnsureNTLM, bool bindHostHeaderInIis)
		{
			return this.ExtendVirtualServerCore(bCreateContentDatabase, false, strDatabaseServer, strDatabaseName, strUserName, strPassword, uri, strIisWebSiteName, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, sstrAppPoolPassword, bAllowAnonymous, webAppId, bEnsureNTLM, bindHostHeaderInIis);
		}

		// Token: 0x06005E7B RID: 24187 RVA: 0x002D08CC File Offset: 0x002CEACC
		internal SPVirtualServer ExtendVirtualServerCore(bool bCreateContentDatabase, bool bUseClaimsAuthentication, string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, string strIisWebSiteName, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, SecureString sstrAppPoolPassword, bool bAllowAnonymous, Guid webAppId, bool bEnsureNTLM, bool bindHostHeaderInIis)
		{
			DirectoryInfo directoryInfo = null;
			string text = (bindHostHeaderInIis ? uri.Host : string.Empty);
			StringBuilder stringBuilder = new StringBuilder();
			if (strIisWebSiteName != null)
			{
				stringBuilder.Append(strIisWebSiteName);
				try
				{
					int num;
					if (SPIisWebSite.LookupByServerComment(strIisWebSiteName, out num))
					{
						using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
						{
							directoryInfo = spiisWebSite.GetRootVirtualDirectoryPhysicalPath();
						}
					}
					goto IL_009A;
				}
				catch
				{
					goto IL_009A;
				}
			}
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[]
			{
				string.IsNullOrEmpty(text) ? string.Empty : text,
				uri.Port
			}));
			IL_009A:
			SPWebApplication spwebApplication = SPWebApplication.CreateDefaultInstance(SPWebService.ContentService, webAppId, strAppPoolId, bConfigurableAppPoolAccount ? IdentityType.SpecificUser : IdentityType.NetworkService, strAppPoolUserName, sstrAppPoolPassword, stringBuilder.ToString(), uri.Scheme == Uri.UriSchemeHttps, text, uri.Port, bAllowAnonymous, directoryInfo, uri, bEnsureNTLM, bCreateContentDatabase, strDatabaseServer, strDatabaseName, strUserName, strPassword, null, true);
			if (bUseClaimsAuthentication)
			{
				spwebApplication.UseClaimsAuthentication = true;
				spwebApplication.Update();
			}
			spwebApplication.Provision();
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				new SPWebApplicationProvisioningJobDefinition(spwebApplication)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
			return new SPVirtualServer(spwebApplication, SPUrlZone.Default);
		}

		// Token: 0x06005E7C RID: 24188 RVA: 0x002D0A34 File Offset: 0x002CEC34
		[Obsolete("To extend a web application to a new iis web site, add a new entry to SPWebApplication.IisSettings.  Duplicating IIS Web Sites on other machines in the farm is now handled automattically.", false)]
		public SPVirtualServer ExtendVirtualServerInWebFarm(Uri uri, string strVirtualServerName, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
		{
			return this.ExtendVirtualServerInWebFarm(uri, strVirtualServerName, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, false, false);
		}

		// Token: 0x06005E7D RID: 24189 RVA: 0x002D0A54 File Offset: 0x002CEC54
		[Obsolete("To extend a web application to a new iis web site, add a new entry to SPWebApplication.IisSettings.  Duplicating IIS Web Sites on other machines in the farm is now handled automattically.", false)]
		public SPVirtualServer ExtendVirtualServerInWebFarm(Uri uri, string virtualServerName, bool bCreateNewAppPool, string appPoolId, bool bConfigurableAppPoolAccount, string appPoolUserName, string appPoolPassword, bool bAllowAnonymous, bool bEnsureNTLM)
		{
			SPWebApplication value = SPWebService.ContentService.WebApplications.GetValue<SPWebApplication>(virtualServerName);
			if (value == null)
			{
				throw new ArgumentException(SPResource.GetString("ApplicationNotFound", new object[] { virtualServerName }));
			}
			SPUrlZone spurlZone = SPUrlZone.Default;
			bool flag = true;
			bool flag2 = SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps);
			foreach (KeyValuePair<SPUrlZone, SPIisSettings> keyValuePair in value.IisSettings)
			{
				SPUrlZone key = keyValuePair.Key;
				SPIisSettings value2 = keyValuePair.Value;
				if (!flag2)
				{
					using (IEnumerator<SPServerBinding> enumerator2 = value2.ServerBindings.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							SPServerBinding spserverBinding = enumerator2.Current;
							if (spserverBinding.Port == uri.Port)
							{
								spurlZone = key;
								flag = false;
								break;
							}
						}
						goto IL_010A;
					}
					goto IL_00C4;
				}
				goto IL_00C4;
				IL_010A:
				if (flag)
				{
					continue;
				}
				break;
				IL_00C4:
				foreach (SPSecureBinding spsecureBinding in value2.SecureBindings)
				{
					if (spsecureBinding.Port == uri.Port)
					{
						spurlZone = key;
						flag = false;
						break;
					}
				}
				goto IL_010A;
			}
			if (flag)
			{
				bool flag3 = false;
				foreach (object obj in Enum.GetValues(typeof(SPUrlZone)))
				{
					SPUrlZone spurlZone2 = (SPUrlZone)obj;
					if (!value.IisSettings.ContainsKey(spurlZone2))
					{
						flag3 = true;
						spurlZone = spurlZone2;
						break;
					}
				}
				if (!flag3)
				{
					throw new InvalidOperationException(SPResource.GetString("CannotFindUnusedUrlZone", new object[0]));
				}
			}
			return this.ExtendVirtualServerInWebFarm(uri, virtualServerName, spurlZone, bAllowAnonymous, bEnsureNTLM);
		}

		// Token: 0x06005E7E RID: 24190 RVA: 0x002D0C48 File Offset: 0x002CEE48
		[Obsolete("To extend a web application to a new iis web site, add a new entry to SPWebApplication.IisSettings.  Duplicating IIS Web Sites on other machines in the farm is now handled automattically.", false)]
		public SPVirtualServer ExtendVirtualServerInWebFarm(Uri uri, string virtualServerName, SPUrlZone zone, bool bAllowAnonymous, bool bEnsureNTLM)
		{
			SPWebApplication value = SPWebService.ContentService.WebApplications.GetValue<SPWebApplication>(virtualServerName);
			if (value == null)
			{
				throw new ArgumentException(SPResource.GetString("ApplicationNotFound", new object[] { virtualServerName }));
			}
			if (!value.IisSettings.ContainsKey(zone))
			{
				int num;
				string text;
				SPIisSettings spiisSettings;
				if (SPIisWebSite.Lookup(uri, out num))
				{
					using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
					{
						text = spiisWebSite.ServerComment;
						spiisSettings = value.CreateIisSettingsObject(text, SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps), string.Empty, uri.Port, bAllowAnonymous, bEnsureNTLM, spiisWebSite.GetRootVirtualDirectoryPhysicalPath(), value.Farm);
						goto IL_0106;
					}
				}
				text = string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[]
				{
					string.Empty,
					uri.Port
				});
				spiisSettings = value.CreateIisSettingsObject(text, SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps), string.Empty, uri.Port, bAllowAnonymous, bEnsureNTLM, null, value.Farm);
				IL_0106:
				value.IisSettings.Add(zone, spiisSettings);
				value.AlternateUrls.SetResponseUrl(new SPAlternateUrl(uri, zone));
				value.AlternateUrls.Update();
				value.Update();
			}
			else
			{
				string text = value.IisSettings[zone].ServerComment;
			}
			value.Provision();
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				new SPWebApplicationProvisioningJobDefinition(value)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
			return new SPVirtualServer(value, zone);
		}

		// Token: 0x06005E7F RID: 24191 RVA: 0x002D0DF4 File Offset: 0x002CEFF4
		[Obsolete("To remove SharePoint from an IIS Web Site, remove the IISSettings object from the Web application that the site is serving, and call SPWebApplication.Unprovision().", false)]
		public void UnextendVirtualServer(Uri uri, bool bDropContentDB)
		{
			this.UnextendVirtualServer(uri, bDropContentDB, false);
		}

		// Token: 0x06005E80 RID: 24192 RVA: 0x002D0E00 File Offset: 0x002CF000
		internal void UnextendVirtualServer(Uri uri, bool bDropContentDB, bool bDropIisSites)
		{
			int num;
			if (!SPIisWebSite.Lookup(uri, out num))
			{
				throw new ArgumentException(SPResource.GetString("IIsWebSiteNotFound", new object[] { uri.ToString() }));
			}
			SPWebApplication spwebApplication = SPWebApplication.Lookup(uri);
			if (spwebApplication == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { uri.ToString() }));
			}
			SPUrlZone urlZone = spwebApplication.AlternateUrls[SPAlternateUrl.Canonicalize(uri)].UrlZone;
			SPVirtualServer spvirtualServer;
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
			{
				spvirtualServer = new SPVirtualServer(spiisWebSite);
			}
			spvirtualServer.InitializeApplicationComponents(spwebApplication, urlZone);
			this.UnextendVirtualServer(spvirtualServer, bDropContentDB, bDropIisSites);
		}

		// Token: 0x06005E81 RID: 24193 RVA: 0x002D0EC8 File Offset: 0x002CF0C8
		[Obsolete("To remove SharePoint from an IIS Web Site, remove the IISSettings object from the Web application that the site is serving, and call SPWebApplication.Unprovision().", false)]
		public void UnextendVirtualServer(SPVirtualServer vs, bool bDropContentDB)
		{
			this.UnextendVirtualServer(vs, bDropContentDB, false);
		}

		// Token: 0x06005E82 RID: 24194 RVA: 0x002D0ED4 File Offset: 0x002CF0D4
		internal void UnextendVirtualServer(SPVirtualServer vs, bool bDropContentDB, bool bDropIisSites)
		{
			if (vs.State != SPVirtualServerState.Ready)
			{
				return;
			}
			SPWebApplication webApplication = vs.WebApplication;
			SPIisSettings spiisSettings;
			if (webApplication.IisSettings.Count > 0 && webApplication.IisSettings.TryGetValue(vs.Zone, out spiisSettings))
			{
				string[] array = new string[] { spiisSettings.ServerComment };
				string[] array2 = new string[] { spiisSettings.Path.ToString() };
				bool flag = webApplication.IisSettings.Count == 1;
				SPWebApplication.UnprovisionIisWebSites(bDropIisSites, array, webApplication.ApplicationPool.Name);
				SPSolution.RetractSolutions(webApplication.Farm, webApplication.Id, array2, array, flag);
				if (SPFarm.Local.TimerService.Instances.Count > 1)
				{
					new SPIisWebsiteUnprovisioningJobDefinition(bDropIisSites, array, webApplication.ApplicationPool.Name, array2, webApplication.Id, flag)
					{
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					}.Update();
				}
				webApplication.IisSettings.Remove(vs.Zone);
				if (vs.Zone != SPUrlZone.Default)
				{
					webApplication.AlternateUrls.UnsetResponseUrl(vs.Zone);
					webApplication.AlternateUrls.Update();
				}
				webApplication.Update();
			}
			if (bDropContentDB)
			{
				foreach (SPContentDatabase spcontentDatabase in webApplication.ContentDatabases)
				{
					spcontentDatabase.Unprovision();
				}
				webApplication.Delete();
			}
		}

		// Token: 0x06005E83 RID: 24195 RVA: 0x002D1050 File Offset: 0x002CF250
		[Obsolete("The Administration Web application is now created at the same time as the server farm.  To provision the central administration site on a server, enable the central administration web service instance.", false)]
		public Uri CreateAdminVirtualServer(bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
		{
			this.Log(7, "Creating admin virtual server.");
			if (!SPFarm.Joined)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminVSCreatedInNullFarm", new object[0]));
			}
			SPServer local = SPServer.Local;
			foreach (SPServiceInstance spserviceInstance in local.ServiceInstances)
			{
				if (spserviceInstance.Service.Id == SPWebService.AdministrationService.Id)
				{
					spserviceInstance.Provision();
					break;
				}
			}
			return SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default);
		}

		// Token: 0x06005E84 RID: 24196 RVA: 0x002D10F4 File Offset: 0x002CF2F4
		internal static int GenerateRandomPort()
		{
			return SPGlobalAdmin.GenerateRandomPort(0);
		}

		// Token: 0x06005E85 RID: 24197 RVA: 0x002D10FC File Offset: 0x002CF2FC
		internal static int GenerateRandomPort(int initialValue)
		{
			int num3;
			using (ServiceController serviceController = new ServiceController("W3SVC"))
			{
				ServiceControllerStatus status = serviceController.Status;
				if (serviceController.Status != ServiceControllerStatus.Running)
				{
					try
					{
						serviceController.Start();
					}
					catch (Exception)
					{
					}
				}
				string machineName = Environment.MachineName;
				bool flag = false;
				int num = 0;
				Random random = new Random();
				int num2 = initialValue ?? random.Next(1150, 49151);
				while (num < 48001 && !flag)
				{
					try
					{
						using (new TcpClient(machineName, num2))
						{
						}
					}
					catch (Exception)
					{
						flag = true;
					}
					if (!flag)
					{
						num2 = random.Next(1150, 49151);
					}
					num++;
				}
				if (!flag)
				{
					throw new SPException(SPResource.GetString("CantFindUnusedPort", new object[0]));
				}
				if (status == ServiceControllerStatus.Stopped)
				{
					try
					{
						serviceController.Stop();
					}
					catch (Exception)
					{
					}
				}
				num3 = num2;
			}
			return num3;
		}

		// Token: 0x06005E86 RID: 24198 RVA: 0x002D1220 File Offset: 0x002CF420
		[Obsolete("To change the port of the administration site, update the SPIisSettings associated with SPAdministrationWebApplication.Local and call SPWebApplication.Provision().", false)]
		public void SetAdminPort(int nPort, bool bSsl)
		{
			this.SetAdminPort(nPort, bSsl, true);
		}

		// Token: 0x06005E87 RID: 24199 RVA: 0x002D122C File Offset: 0x002CF42C
		internal void SetAdminPort(int nPort, bool bSsl, bool bCreateJob)
		{
			if (!SPFarm.Joined)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
			}
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPIisSettings spiisSettings = local.IisSettings[SPUrlZone.Default];
			if (bSsl)
			{
				SPSecureBinding spsecureBinding;
				if (spiisSettings.SecureBindings.Count == 0)
				{
					spsecureBinding = new SPSecureBinding();
					spiisSettings.SecureBindings.Add(spsecureBinding);
				}
				else
				{
					spsecureBinding = spiisSettings.SecureBindings[0];
				}
				spsecureBinding.Port = nPort;
				spiisSettings.ServerBindings.Clear();
			}
			else
			{
				SPServerBinding spserverBinding;
				if (spiisSettings.ServerBindings.Count == 0)
				{
					spserverBinding = new SPServerBinding();
					spiisSettings.ServerBindings.Add(spserverBinding);
				}
				else
				{
					spserverBinding = spiisSettings.ServerBindings[0];
				}
				spserverBinding.Port = nPort;
				spiisSettings.SecureBindings.Clear();
			}
			SPAlternateUrlCollection alternateUrls = local.AlternateUrls;
			UriBuilder uriBuilder = new UriBuilder(alternateUrls.GetResponseUrl(SPUrlZone.Default).Uri);
			uriBuilder.Port = nPort;
			uriBuilder.Host = Environment.MachineName;
			if (bSsl)
			{
				uriBuilder.Scheme = Uri.UriSchemeHttps;
			}
			else
			{
				uriBuilder.Scheme = Uri.UriSchemeHttp;
			}
			alternateUrls.SetResponseUrl(new SPAlternateUrl(uriBuilder.Uri, SPUrlZone.Default));
			alternateUrls.Update();
			local.Update();
			local.Provision();
			if (bCreateJob && SPFarm.Local.TimerService.Instances.Count > 1)
			{
				new SPWebApplicationProvisioningJobDefinition(local)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}

		// Token: 0x06005E88 RID: 24200 RVA: 0x002D139C File Offset: 0x002CF59C
		[Obsolete("Use SPAdministrationWebApplication.Local to change this setting.", false)]
		public void SetAdminPortAppPool(bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
		{
			this.SetAdminPortAppPool(bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, IdentityType.SpecificUser, true, true);
		}

		// Token: 0x06005E89 RID: 24201 RVA: 0x002D13BC File Offset: 0x002CF5BC
		internal void SetAdminPortAppPool(bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword, IdentityType identity, bool bDeployPool, bool bProvision)
		{
			this.Log(7, "Changing admin virtual server's application pool");
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPWebService administrationService = SPWebService.AdministrationService;
			SPApplicationPool applicationPool = local.ApplicationPool;
			SPApplicationPool spapplicationPool = new SPApplicationPool(strAppPoolId, administrationService);
			using (SPIisApplicationPool spiisApplicationPool = new SPIisApplicationPool(strAppPoolId))
			{
				if (bCreateNewAppPool && spiisApplicationPool.Exists)
				{
					throw new SPDuplicateObjectException(spapplicationPool);
				}
				if (!bCreateNewAppPool && !spiisApplicationPool.Exists)
				{
					throw new SPException(SPResource.GetString("AppPoolDoesNotExist", new object[] { strAppPoolId }));
				}
			}
			SPApplicationPool spapplicationPool2 = administrationService.ApplicationPools.Ensure(spapplicationPool);
			if (bConfigurableAppPoolAccount)
			{
				spapplicationPool2.CurrentIdentityType = identity;
				spapplicationPool2.Username = strAppPoolUserName;
				spapplicationPool2.SecurePassword = SPSecureString.FromString(strAppPoolPassword);
			}
			spapplicationPool2.Update();
			SPServer.AddMemberToLocalAdministrationWorkerProcessGroup(spapplicationPool2.Username);
			SPServer.SetMemberInLocalFarmAdministrationGroup(spapplicationPool2.Username);
			local.ApplicationPool = spapplicationPool2;
			local.Update();
			if (bDeployPool)
			{
				local.ApplicationPool.Deploy();
			}
			if (bCreateNewAppPool && applicationPool.Id != spapplicationPool2.Id)
			{
				applicationPool.Delete();
				applicationPool.Recycle();
			}
			if (bProvision)
			{
				local.Provision();
				if (SPFarm.Local.TimerService.Instances.Count > 1)
				{
					new SPWebApplicationProvisioningJobDefinition(local)
					{
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					}.Update();
				}
			}
		}

		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x06005E8A RID: 24202 RVA: 0x002D1528 File Offset: 0x002CF728
		[Obsolete("Use SPWebService.ApplicationPools instead.", false)]
		public IDictionary ApplicationPools
		{
			get
			{
				if (this.m_ApplicationPools == null)
				{
					this.m_ApplicationPools = new Hashtable();
					using (SPIisService spiisService = new SPIisService())
					{
						foreach (SPIisApplicationPool spiisApplicationPool in spiisService.ApplicationPools)
						{
							string text;
							switch (spiisApplicationPool.CurrentIdentityType)
							{
							case IdentityType.LocalSystem:
								text = SPResource.GetString("LocalSystem", new object[0]);
								break;
							case IdentityType.LocalService:
								text = SPResource.GetString("LocalService", new object[0]);
								break;
							case IdentityType.NetworkService:
								text = SPResource.GetString("NetworkService", new object[0]);
								break;
							default:
								text = spiisApplicationPool.Username;
								break;
							}
							this.m_ApplicationPools.Add(spiisApplicationPool.Path, text);
						}
					}
				}
				return this.m_ApplicationPools;
			}
		}

		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x06005E8B RID: 24203 RVA: 0x002D1618 File Offset: 0x002CF818
		[Obsolete("Call SPAdministrationWebApplication.Local.GetResponseUri() instead.", false)]
		public Uri AdminPortUrl
		{
			get
			{
				if (SPFarm.Joined)
				{
					return SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default);
				}
				throw new ArgumentException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
			}
		}

		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x06005E8C RID: 24204 RVA: 0x002D1642 File Offset: 0x002CF842
		[Obsolete("Call SPAdministrationWebApplication.Local.ApplicationPool.Name instead.", false)]
		public string AdminPortApplicationPoolId
		{
			get
			{
				return SPAdministrationWebApplication.Local.ApplicationPool.Name;
			}
		}

		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x06005E8D RID: 24205 RVA: 0x002D1654 File Offset: 0x002CF854
		[Obsolete("Use SPAdministrationWebApplication.Local.IisSettings instead.", false)]
		public int AdminPortIISInstanceId
		{
			get
			{
				List<SPIisWebSite> localIisWebSites = SPAdministrationWebApplication.Local.GetLocalIisWebSites();
				int instanceId;
				try
				{
					instanceId = localIisWebSites[0].InstanceId;
				}
				finally
				{
					foreach (SPIisWebSite spiisWebSite in localIisWebSites)
					{
						spiisWebSite.Dispose();
					}
				}
				return instanceId;
			}
		}

		// Token: 0x06005E8E RID: 24206 RVA: 0x002D16CC File Offset: 0x002CF8CC
		[Obsolete("DeleteAdminVirtualServer is obsolete.  Call SPWebServiceInstance.LocalAdministration.Unprovision() instead.", false)]
		public void DeleteAdminVirtualServer()
		{
			SPWebServiceInstance localAdministration = SPWebServiceInstance.LocalAdministration;
			if (localAdministration != null)
			{
				localAdministration.Unprovision();
			}
		}

		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x06005E8F RID: 24207 RVA: 0x002D16EE File Offset: 0x002CF8EE
		[Obsolete("SPGlobalAdmin.VirtualServers is obsolete.  Use SPWebService.ContentService.WebApplications instead.", false)]
		public SPVirtualServerCollection VirtualServers
		{
			get
			{
				if (this.m_VirtualServers == null)
				{
					this.m_VirtualServers = new SPVirtualServerCollection();
				}
				return this.m_VirtualServers;
			}
		}

		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x06005E90 RID: 24208 RVA: 0x002D170C File Offset: 0x002CF90C
		[Obsolete("SPGlobalAdmin.VirtualServers is obsolete.  Use SPWebService.ContentService.WebApplications instead.", false)]
		public string[] VirtualServerNames
		{
			get
			{
				List<string> list = new List<string>();
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					SPWebService value = local.Services.GetValue<SPWebService>();
					if (value != null)
					{
						foreach (SPWebApplication spwebApplication in value.WebApplications)
						{
							list.Add(spwebApplication.Name);
						}
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x06005E91 RID: 24209 RVA: 0x002D1794 File Offset: 0x002CF994
		[Obsolete("Use SPFarm.Create instead.")]
		public SPConfigDatabase CreateConfigDatabase(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005E92 RID: 24210 RVA: 0x002D179B File Offset: 0x002CF99B
		[Obsolete("Use SPFarm.Create instead.")]
		public SPConfigDatabase CreateConfigDatabase(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, bool bHostHeaderAsSiteName, bool bIsADMode, string strADDomain, string strADOU)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005E93 RID: 24211 RVA: 0x002D17A2 File Offset: 0x002CF9A2
		[Obsolete("UpgradeApplication() is a deprecated method")]
		public void UpgradeApplication()
		{
			this.UpgradeConfigDB(false);
		}

		// Token: 0x06005E94 RID: 24212 RVA: 0x002D17AB File Offset: 0x002CF9AB
		[Obsolete("UpgradeConfigDB() is a deprecated method")]
		public void UpgradeConfigDB()
		{
			this.UpgradeConfigDB(false);
		}

		// Token: 0x06005E95 RID: 24213 RVA: 0x002D17B4 File Offset: 0x002CF9B4
		[Obsolete("UpgradeConfigDB() is a deprecated method")]
		public void UpgradeConfigDB(bool bForceUpgrade)
		{
		}

		// Token: 0x06005E96 RID: 24214 RVA: 0x002D17B6 File Offset: 0x002CF9B6
		[Obsolete("Use SPFarm.Join() instead.")]
		public SPConfigDatabase UpdateConfigDatabaseConnection(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005E97 RID: 24215 RVA: 0x002D17C0 File Offset: 0x002CF9C0
		[Obsolete("Use SPFarm.UnJoin()instead.", false)]
		public void DeleteConfigDB()
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local != null)
			{
				local.Farm.Unjoin();
				local.Delete();
			}
		}

		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x06005E98 RID: 24216 RVA: 0x002D17F0 File Offset: 0x002CF9F0
		[Obsolete("The configuration database should not be accessed directly.", false)]
		public SPConfigDatabase ConfigDatabase
		{
			get
			{
				SPConfigurationDatabase local = SPConfigurationDatabase.Local;
				if (local == null)
				{
					return null;
				}
				SafeSqlConnectionStringBuilder connectionString = local.ConnectionString;
				return new SPConfigDatabase(connectionString.DataSource, connectionString.InitialCatalog, connectionString.IntegratedSecurity, connectionString.UserID, connectionString.Password, this.Version);
			}
		}

		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x06005E99 RID: 24217 RVA: 0x002D1840 File Offset: 0x002CFA40
		[Obsolete("The configuration database should not be accessed directly.", false)]
		public string ConfigDatabaseServer
		{
			get
			{
				SPConfigDatabase configDatabase = this.ConfigDatabase;
				if (configDatabase != null)
				{
					return configDatabase.Server;
				}
				return null;
			}
		}

		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x06005E9A RID: 24218 RVA: 0x002D1860 File Offset: 0x002CFA60
		[Obsolete("The configuration database should not be accessed directly.", false)]
		public string ConfigDatabaseName
		{
			get
			{
				SPConfigDatabase configDatabase = this.ConfigDatabase;
				if (configDatabase != null)
				{
					return configDatabase.Name;
				}
				return null;
			}
		}

		// Token: 0x17001A80 RID: 6784
		// (get) Token: 0x06005E9B RID: 24219 RVA: 0x002D1880 File Offset: 0x002CFA80
		[Obsolete("The authentication mode can now vary for each database.  A database will use NT authentication if its Username property is null.", false)]
		public bool UseNtAuthenticationForDatabase
		{
			get
			{
				SPConfigurationDatabase local = SPConfigurationDatabase.Local;
				return local == null || local.Username == null;
			}
		}

		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x06005E9C RID: 24220 RVA: 0x002D18A8 File Offset: 0x002CFAA8
		[Obsolete("The configuration database should not be accessed directly.", false)]
		public string ConfigDatabaseUser
		{
			get
			{
				SPConfigDatabase configDatabase = this.ConfigDatabase;
				if (configDatabase != null)
				{
					return configDatabase.UserName;
				}
				return null;
			}
		}

		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x06005E9D RID: 24221 RVA: 0x002D18C7 File Offset: 0x002CFAC7
		internal SqlSession ConfigurationDatabaseSqlSession
		{
			get
			{
				return SPConfigurationDatabase.Local.SqlSession;
			}
		}

		// Token: 0x06005E9E RID: 24222 RVA: 0x002D18D3 File Offset: 0x002CFAD3
		[Obsolete("This method is no longer necessary.", false)]
		public void RegisterASPNETClient()
		{
			SPProvisioningAssistant.RegisterAspNetClientFiles();
		}

		// Token: 0x06005E9F RID: 24223 RVA: 0x002D18DC File Offset: 0x002CFADC
		[Obsolete("Call SPWindowsServiceInstance.Provision().", false)]
		public void StartDBService(string strDatabaseServer)
		{
			string instanceFromServerName = SPSqlConnectionString.GetInstanceFromServerName(strDatabaseServer);
			if (instanceFromServerName == null || instanceFromServerName == string.Empty)
			{
				return;
			}
			string text = string.Format("MSSQL${0}", instanceFromServerName);
			SPWindowsServiceInstance.Enable(text, true);
			SPAdvApi32.StartService(text);
		}

		// Token: 0x06005EA0 RID: 24224 RVA: 0x002D191A File Offset: 0x002CFB1A
		[Obsolete("Call SPWindowsServiceInstance.Provision().", false)]
		public void StartTimerService()
		{
			SPTimerServiceInstance.Local.Start();
		}

		// Token: 0x06005EA1 RID: 24225 RVA: 0x002D1928 File Offset: 0x002CFB28
		internal TraceSeverity SPLogSeverityToULSTraceSeverity(SPLogSeverity severity)
		{
			TraceSeverity traceSeverity;
			if (severity <= SPLogSeverity.Error)
			{
				traceSeverity = TraceSeverity.Unexpected;
			}
			else if (severity <= SPLogSeverity.Warning)
			{
				traceSeverity = TraceSeverity.Monitorable;
			}
			else if (severity <= SPLogSeverity.Infrequent)
			{
				traceSeverity = TraceSeverity.High;
			}
			else if (severity <= SPLogSeverity.Common)
			{
				traceSeverity = TraceSeverity.Medium;
			}
			else
			{
				traceSeverity = TraceSeverity.Verbose;
			}
			return traceSeverity;
		}

		// Token: 0x06005EA2 RID: 24226 RVA: 0x002D1960 File Offset: 0x002CFB60
		[Obsolete("Use the SPDiagnosticsService.SetAll(TraceSeverity) api instead.", false)]
		public void SetLogThreshold(int iThreshold)
		{
			this.Request.LogHelper(SPREQUEST_LOGHELPER_ENUM.SPREQUEST_LOGHELPER_SETTHRESHOLD, iThreshold, null);
			if (SPDiagnosticsService.Local == null)
			{
				return;
			}
			IDiagnosticsManager local = SPDiagnosticsService.Local;
			if (local == null)
			{
				return;
			}
			local.SetAll(this.SPLogSeverityToULSTraceSeverity((SPLogSeverity)iThreshold));
			local.Update();
		}

		// Token: 0x06005EA3 RID: 24227 RVA: 0x002D19A6 File Offset: 0x002CFBA6
		[Obsolete("This method is obsolete.", false)]
		public void Log(int iSeverity, string strMessage)
		{
			this.Request.LogHelper(SPREQUEST_LOGHELPER_ENUM.SPREQUEST_LOGHELPER_LOG, iSeverity, strMessage);
		}

		// Token: 0x06005EA4 RID: 24228 RVA: 0x002D19B8 File Offset: 0x002CFBB8
		[Obsolete("Web Templates are now accessed via SPWebService.", false)]
		public string ListCustomGlobalWebTemplates(uint lcid)
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate", new object[0]));
			}
			StringBuilder stringBuilder = new StringBuilder(contentService.GalleryCustomTemplates.Count * 40);
			foreach (SPPersistedCustomWebTemplate sppersistedCustomWebTemplate in contentService.GalleryCustomTemplates)
			{
				if (lcid == 9999U || lcid == sppersistedCustomWebTemplate.LocaleId)
				{
					stringBuilder.Append(sppersistedCustomWebTemplate.ToString());
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005EA5 RID: 24229 RVA: 0x002D1A5C File Offset: 0x002CFC5C
		[Obsolete("Web Templates are now accessed via SPWebService.", false)]
		public void AddCustomGlobalWebTemplate(string strFwp, string strTitle, string strDescription)
		{
			int num = -1;
			uint num2 = 0U;
			try
			{
				this.Request.GetInfoFromCabinet(strFwp, out num2, out num);
			}
			catch (SPException)
			{
				throw new SPException(SPResource.GetString("CannotParseWebTemplateFile", new object[] { strFwp }));
			}
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate", new object[0]));
			}
			contentService.GalleryCustomTemplates.Add(new SPPersistedCustomWebTemplate(contentService, contentService.m_GalleryCustomTemplateRefCount++, num, strTitle, strDescription, strFwp, num2));
			contentService.Update();
		}

		// Token: 0x06005EA6 RID: 24230 RVA: 0x002D1B04 File Offset: 0x002CFD04
		[Obsolete("Web Templates are now accessed via SPWebService.", false)]
		public void DeleteCustomGlobalWebTemplate(string strTitle, uint lcid)
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate", new object[0]));
			}
			ArrayList arrayList = new ArrayList();
			foreach (SPPersistedCustomWebTemplate sppersistedCustomWebTemplate in contentService.GalleryCustomTemplates)
			{
				if ((lcid == 9999U || lcid == sppersistedCustomWebTemplate.LocaleId) && SPUtility.StsCompareStrings(sppersistedCustomWebTemplate.Title, strTitle))
				{
					arrayList.Add(sppersistedCustomWebTemplate.Id);
				}
			}
			if (arrayList.Count == 0)
			{
				throw new SPException(SPResource.GetString("NoWebTemplatesDeleted", new object[] { strTitle }));
			}
			foreach (object obj in arrayList)
			{
				Guid guid = (Guid)obj;
				contentService.GalleryCustomTemplates.Remove(guid);
			}
		}

		// Token: 0x06005EA7 RID: 24231 RVA: 0x002D1C24 File Offset: 0x002CFE24
		[Obsolete("Use the SPSolution objects instead.", false)]
		public string EnumWPPacks(string strName, string strUrl, bool bEntireFarm)
		{
			SPSolutionCollection solutions = SPFarm.Local.Solutions;
			StringBuilder stringBuilder = new StringBuilder(1024);
			SPWebApplication spwebApplication = null;
			SPUrlZone spurlZone = SPUrlZone.Default;
			if (strUrl != null && strUrl.Length > 0)
			{
				spwebApplication = SPGlobalAdmin.WebApplicationFromUrl(strUrl);
				Uri uri = new Uri(strUrl);
				SPAlternateUrl spalternateUrl = SPAlternateUrl.Lookup(uri);
				if (spalternateUrl != null)
				{
					spurlZone = spalternateUrl.UrlZone;
				}
			}
			if (strName != null && strName.Length > 0)
			{
				SPSolution spsolution = solutions[strName];
				if (spsolution == null)
				{
					throw new SPException(SPResource.GetString("SolutionNotInStore", new object[] { strName }));
				}
				if (!spsolution.IsWebPartPackage)
				{
					throw new SPException(SPResource.GetString("SolutionUseDisplaySolution", new object[0]));
				}
				using (IEnumerator<SPSolutionLanguagePack> enumerator = spsolution.LanguagePacks.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPSolutionLanguagePack spsolutionLanguagePack = enumerator.Current;
						stringBuilder.Append(this.EnumWPLangPack(spsolution.Name, spsolutionLanguagePack, spwebApplication, spurlZone, bEntireFarm));
					}
					goto IL_0175;
				}
			}
			foreach (SPSolution spsolution2 in solutions)
			{
				if (spsolution2.IsWebPartPackage)
				{
					foreach (SPSolutionLanguagePack spsolutionLanguagePack2 in spsolution2.LanguagePacks)
					{
						stringBuilder.Append(this.EnumWPLangPack(spsolution2.Name, spsolutionLanguagePack2, spwebApplication, spurlZone, bEntireFarm));
					}
				}
			}
			IL_0175:
			return stringBuilder.ToString();
		}

		// Token: 0x06005EA8 RID: 24232 RVA: 0x002D1DD4 File Offset: 0x002CFFD4
		[Obsolete("Use the SPSolution objects instead.", false)]
		private string EnumWPLangPack(string wppackName, SPSolutionLanguagePack langpack, SPWebApplication webapp, SPUrlZone zone, bool bEntireFarm)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			if (langpack.LocaleId != 0U)
			{
				wppackName = wppackName + "/" + Convert.ToString(langpack.LocaleId, CultureInfo.InvariantCulture);
			}
			if (webapp != null)
			{
				string text = string.Empty;
				SPSolutionLanguagePack.DeploymentConfig deploymentConfig = langpack.DeploymentConfigs[webapp.Id.ToString()];
				if (deploymentConfig == null)
				{
					return string.Empty;
				}
				text = string.Concat(new object[]
				{
					wppackName,
					", ",
					webapp.GetResponseUri(zone),
					"\n"
				});
				if (bEntireFarm)
				{
					using (List<Guid>.Enumerator enumerator = deploymentConfig.ServerIds.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Guid guid = enumerator.Current;
							SPServer spserver = (SPServer)SPFarm.Local.GetObject(guid);
							stringBuilder.Append(spserver.Name + ", ");
							stringBuilder.Append(text);
						}
						goto IL_0253;
					}
				}
				stringBuilder.Append(text);
			}
			else
			{
				string text2 = string.Empty;
				if (langpack.DeploymentConfigs.Count == 0)
				{
					string @string = SPResource.GetString("WppackNotDeployed", new object[0]);
					return wppackName + ", " + @string + "\n";
				}
				foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig2 in langpack.DeploymentConfigs)
				{
					Guid guid2 = new Guid(deploymentConfig2.Name);
					SPWebApplication spwebApplication = langpack.Farm.GetObject(guid2) as SPWebApplication;
					if (spwebApplication != null)
					{
						text2 = string.Concat(new object[]
						{
							wppackName,
							", ",
							spwebApplication.GetResponseUri(zone),
							"\n"
						});
						if (bEntireFarm)
						{
							using (List<Guid>.Enumerator enumerator3 = deploymentConfig2.ServerIds.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									Guid guid3 = enumerator3.Current;
									stringBuilder.Append(guid3.ToString() + ", ");
									stringBuilder.Append(text2);
								}
								continue;
							}
						}
						stringBuilder.Append(text2);
					}
				}
			}
			IL_0253:
			return stringBuilder.ToString();
		}

		// Token: 0x06005EA9 RID: 24233 RVA: 0x002D2064 File Offset: 0x002D0264
		internal static SPWebApplication WebApplicationFromUrl(string url)
		{
			if (url.IndexOf('\\') >= 0)
			{
				throw new SPException(SPResource.GetString("InvalidUrl", new object[] { url }));
			}
			Uri uri;
			try
			{
				uri = new Uri(url);
			}
			catch (Exception ex)
			{
				throw new SPException(SPResource.GetString("InvalidUrl", new object[] { url }), ex);
			}
			if (uri.Fragment.Length > 0 || uri.Query.Length > 0)
			{
				throw new UriFormatException();
			}
			SPWebApplication spwebApplication = SPWebApplication.Lookup(uri);
			if (spwebApplication == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { url }));
			}
			if (!SPSolution.IsWebApplicationReady(spwebApplication))
			{
				throw new SPException(SPResource.GetString("SolutionNeedsWssWebApplication", new object[] { spwebApplication.GetResponseUri(SPUrlZone.Default).ToString() }));
			}
			return spwebApplication;
		}

		// Token: 0x06005EAA RID: 24234 RVA: 0x002D2158 File Offset: 0x002D0358
		internal static Collection<SPWebApplication> ListWebApplicationsFromUrl(string url)
		{
			Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
			if (url != null)
			{
				collection.Add(SPGlobalAdmin.WebApplicationFromUrl(url));
			}
			else
			{
				SPWebService contentService = SPWebService.ContentService;
				foreach (SPWebApplication spwebApplication in contentService.WebApplications)
				{
					if (SPSolution.IsWebApplicationReady(spwebApplication))
					{
						collection.Add(spwebApplication);
					}
				}
			}
			return collection;
		}

		// Token: 0x06005EAB RID: 24235 RVA: 0x002D21CC File Offset: 0x002D03CC
		[Obsolete("Use the SPSolution objects instead.", false)]
		public int AddWPPack(string strPathname, string strBaseName, uint nLang, string strUrl, bool bGlobalInstall, bool bForce, TextWriter logWriter)
		{
			SPSolutionCollection solutions = SPFarm.Local.Solutions;
			bool flag = false;
			SPSolutionLanguagePack spsolutionLanguagePack = null;
			if (strPathname != null && strBaseName != null)
			{
				throw new SPException(SPResource.GetString("NoFileAndName", new object[0]));
			}
			if (strPathname == null && strBaseName == null)
			{
				throw new SPException(SPResource.GetString("OneOfFileAndName", new object[0]));
			}
			if (nLang != 0U && !bGlobalInstall)
			{
				throw new SPException(SPResource.GetString("WppackLangPacksNeedsGlobalInst", new object[0]));
			}
			SPSolution spsolution;
			if (strPathname != null)
			{
				strPathname = strPathname.ToLower();
				string fileName = Path.GetFileName(strPathname);
				spsolution = solutions[fileName];
				if (spsolution != null)
				{
					spsolutionLanguagePack = spsolution.GetLanguagePack(nLang);
					if (spsolutionLanguagePack != null)
					{
						if (!spsolutionLanguagePack.IsWebPartPackage)
						{
							throw new SPException(SPResource.GetString("SolutionUseAddSolution", new object[0]));
						}
						if (!bForce)
						{
							throw new SPException(SPResource.GetString("PackageAlreadyInstalled", new object[0]));
						}
						SPFarmSolutionPackage spfarmSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(strPathname);
						spsolutionLanguagePack.UpdateCabFile(spfarmSolutionPackage, strPathname);
					}
				}
				if (spsolution == null || spsolutionLanguagePack == null)
				{
					spsolution = solutions.Add(strPathname, nLang);
				}
				flag = true;
			}
			else
			{
				spsolution = solutions[strBaseName];
				if (spsolution == null)
				{
					throw new SPException(SPResource.GetString("SolutionNotInStore", new object[] { strBaseName }));
				}
			}
			if (spsolution.IsWebPartPackage)
			{
				try
				{
					Collection<SPWebApplication> collection = SPGlobalAdmin.ListWebApplicationsFromUrl(strUrl);
					if (spsolutionLanguagePack == null)
					{
						spsolutionLanguagePack = spsolution.EnsureLanguagePack(nLang);
					}
					if (bGlobalInstall)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBPARTPACKAGEGLOBAL);
					}
					else
					{
						SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBPARTPACKAGEBIN);
					}
					spsolutionLanguagePack.DeployLocalCore(bGlobalInstall, collection, false, bForce, true, null);
					goto IL_01EE;
				}
				catch (Exception)
				{
					if (flag)
					{
						try
						{
							if (spsolutionLanguagePack != null && !spsolutionLanguagePack.Deployed)
							{
								solutions.Remove(spsolution.Name, nLang);
							}
						}
						catch
						{
						}
					}
					throw;
				}
				goto IL_01AD;
				IL_01EE:
				if (!(spsolutionLanguagePack != null))
				{
					return 2;
				}
				if (spsolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.DeploymentSucceeded)
				{
					return 0;
				}
				if (spsolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.DeploymentWarningsOccurred)
				{
					if (logWriter != null)
					{
						logWriter.WriteLine(spsolutionLanguagePack.LastOperationDetails);
					}
					return 1;
				}
				if (logWriter != null)
				{
					logWriter.WriteLine(spsolutionLanguagePack.LastOperationDetails);
				}
				return 2;
			}
			IL_01AD:
			if (flag)
			{
				try
				{
					solutions.Remove(spsolution.Name, nLang);
				}
				catch (Exception)
				{
				}
				throw new SPException(SPResource.GetString("SolutionUseAddSolution", new object[0]));
			}
			throw new SPException(SPResource.GetString("SolutionUseDeploySolution", new object[0]));
		}

		// Token: 0x06005EAC RID: 24236 RVA: 0x002D2434 File Offset: 0x002D0634
		[Obsolete("Use the SPSolution objects instead.", false)]
		public int RemoveWPPack(string strBaseName, uint nLang, string strUrl, TextWriter logWriter)
		{
			SPSolutionCollection solutions = SPFarm.Local.Solutions;
			SPSolution spsolution = solutions[strBaseName];
			SPSolutionLanguagePack spsolutionLanguagePack = null;
			if (spsolution == null)
			{
				throw new SPException(SPResource.GetString("SolutionNotInStore", new object[] { strBaseName }));
			}
			if (spsolution.IsWebPartPackage)
			{
				Collection<SPWebApplication> collection = SPGlobalAdmin.ListWebApplicationsFromUrl(strUrl);
				spsolutionLanguagePack = spsolution.EnsureLanguagePack(nLang);
				try
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
					spsolutionLanguagePack.RetractLocalCore(collection, false, SPCompatibilityRange.AllVersions);
				}
				catch (Exception ex)
				{
					if (spsolutionLanguagePack.DeploymentConfigs.Count == 0)
					{
						solutions.Remove(strBaseName, nLang);
						throw new SPException(SPResource.GetString("SolutionRemovedButRetractionErrors", new object[] { ex.Message }));
					}
					throw;
				}
				SPDeployStatus spdeployStatus;
				if (spsolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.RetractionWarningsOccurred)
				{
					if (logWriter != null)
					{
						logWriter.WriteLine(spsolutionLanguagePack.LastOperationDetails);
					}
					spdeployStatus = SPDeployStatus.Warning;
				}
				else if (spsolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.RetractionSucceeded)
				{
					spdeployStatus = SPDeployStatus.Success;
				}
				else
				{
					if (logWriter != null)
					{
						logWriter.WriteLine(spsolutionLanguagePack.LastOperationDetails);
					}
					spdeployStatus = SPDeployStatus.Error;
				}
				if (spsolutionLanguagePack.DeploymentConfigs.Count == 0)
				{
					solutions.Remove(strBaseName, nLang);
				}
				return (int)spdeployStatus;
			}
			throw new SPException(SPResource.GetString("SolutionUseRetractSolution", new object[0]));
		}

		// Token: 0x06005EAD RID: 24237 RVA: 0x002D2570 File Offset: 0x002D0770
		[Obsolete("This method is no longer necessary.", false)]
		public void IIS6EnableSTS(bool bEnable)
		{
		}

		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x06005EAE RID: 24238 RVA: 0x002D2572 File Offset: 0x002D0772
		[Obsolete("Use SPWebService.AdministrationService.UsageSettings instead.", false)]
		public SPUsageSettings UsageSettings
		{
			get
			{
				return SPWebService.AdministrationService.UsageSettings;
			}
		}

		// Token: 0x06005EAF RID: 24239 RVA: 0x002D257E File Offset: 0x002D077E
		[Obsolete("SPGlobalAdmin.RefreshConfigCache() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
		public void RefreshConfigCache()
		{
		}

		// Token: 0x06005EB0 RID: 24240 RVA: 0x002D2580 File Offset: 0x002D0780
		[Obsolete("SPGlobalAdmin.RefreshConfigCache() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
		public void RefreshConfigCache(Guid guidVirtualServerId, bool bAdminGroupChanged)
		{
		}

		// Token: 0x06005EB1 RID: 24241 RVA: 0x002D2582 File Offset: 0x002D0782
		[Obsolete("SPGlobalAdmin.RefreshConfigCache() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
		public void RefreshConfigCacheOnRemoteServers()
		{
		}

		// Token: 0x06005EB2 RID: 24242 RVA: 0x002D2584 File Offset: 0x002D0784
		[Obsolete("SPGlobalAdmin.RefreshConfigCacheOnRemoteServers() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
		public void RefreshConfigCacheOnRemoteServers(Guid guidVirtualServerId, bool bAdminGroupChanged)
		{
		}

		// Token: 0x06005EB3 RID: 24243 RVA: 0x002D2586 File Offset: 0x002D0786
		public bool IsCurrentUserMachineAdmin()
		{
			return SPSecurity.AuthenticationMode == AuthenticationMode.Windows && this.Request.IsCurrentUserMachineAdmin();
		}

		// Token: 0x06005EB4 RID: 24244 RVA: 0x002D259D File Offset: 0x002D079D
		[Obsolete("This method is no longer necessary.", false)]
		public bool IsCurrentUserGlobalAdmin()
		{
			return SPFarm.Local.CurrentUserIsAdministrator();
		}

		// Token: 0x06005EB5 RID: 24245 RVA: 0x002D25A9 File Offset: 0x002D07A9
		[Obsolete("This method is no longer necessary.", false)]
		public void Close()
		{
			if (this.m_Request != null)
			{
				this.m_Request.Dispose();
			}
		}

		// Token: 0x06005EB6 RID: 24246 RVA: 0x002D25BE File Offset: 0x002D07BE
		[Obsolete("This method is no longer necessary.", false)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06005EB7 RID: 24247 RVA: 0x002D25C6 File Offset: 0x002D07C6
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage)
		{
			this.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, this.OutboundMailEnableSsl, this.OutboundMailPort);
		}

		// Token: 0x06005EB8 RID: 24248 RVA: 0x002D25E0 File Offset: 0x002D07E0
		internal void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bOutboundSMTPServerEnableSsl, int nOutboundSMTPServerPortNumber)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminVSCreatedInNullFarm", new object[0]));
			}
			local.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bOutboundSMTPServerEnableSsl, nOutboundSMTPServerPortNumber);
		}

		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x06005EB9 RID: 24249 RVA: 0x002D2624 File Offset: 0x002D0824
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		public string OutboundSmtpServer
		{
			get
			{
				SPOutboundMailServiceInstance outboundMailServiceInstance = SPAdministrationWebApplication.Local.OutboundMailServiceInstance;
				if (outboundMailServiceInstance != null)
				{
					return outboundMailServiceInstance.Server.Address;
				}
				return null;
			}
		}

		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x06005EBA RID: 24250 RVA: 0x002D2652 File Offset: 0x002D0852
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		public string MailFromAddress
		{
			get
			{
				return SPAdministrationWebApplication.Local.OutboundMailSenderAddress;
			}
		}

		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x06005EBB RID: 24251 RVA: 0x002D265E File Offset: 0x002D085E
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		public string MailReplyToAddress
		{
			get
			{
				return SPAdministrationWebApplication.Local.OutboundMailReplyToAddress;
			}
		}

		// Token: 0x17001A87 RID: 6791
		// (get) Token: 0x06005EBC RID: 24252 RVA: 0x002D266A File Offset: 0x002D086A
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		internal int OutboundMailPort
		{
			get
			{
				return SPAdministrationWebApplication.Local.OutboundMailPort;
			}
		}

		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x06005EBD RID: 24253 RVA: 0x002D2676 File Offset: 0x002D0876
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		internal bool? OutboundMailEnableSsl
		{
			get
			{
				return SPAdministrationWebApplication.Local.OutboundMailEnableSsl;
			}
		}

		// Token: 0x17001A89 RID: 6793
		// (get) Token: 0x06005EBE RID: 24254 RVA: 0x002D2682 File Offset: 0x002D0882
		[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
		public int MailCodePage
		{
			get
			{
				return SPAdministrationWebApplication.Local.OutboundMailCodePage;
			}
		}

		// Token: 0x17001A8A RID: 6794
		// (get) Token: 0x06005EBF RID: 24255 RVA: 0x002D2690 File Offset: 0x002D0890
		[Obsolete("Include a FormDigest control instead.")]
		public string AdminFormDigest
		{
			get
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				SPStringCallback spstringCallback = new SPStringCallback();
				if (null == local || local.Sites.Count < 1)
				{
					throw new ArgumentException();
				}
				this.Request.RenderFormDigest(local.Sites[0].Url, spstringCallback);
				return spstringCallback.StringResult;
			}
		}

		// Token: 0x17001A8B RID: 6795
		// (get) Token: 0x06005EC0 RID: 24256 RVA: 0x002D26E9 File Offset: 0x002D08E9
		[Obsolete("Use SPWebService.ContentService.CreateActiveDirectoryAccounts instead.", false)]
		public bool AccountCreationModeEnabled
		{
			get
			{
				return SPWebService.ContentService.CreateActiveDirectoryAccounts;
			}
		}

		// Token: 0x17001A8C RID: 6796
		// (get) Token: 0x06005EC1 RID: 24257 RVA: 0x002D26F5 File Offset: 0x002D08F5
		[Obsolete("Use SPLanguageSettings.GetGlobalInstalledLanguages instead.", false)]
		public SPLanguageCollection InstalledLanguages
		{
			get
			{
				return SPLanguageSettings.GetInstalledLanguages(this.Request, null, 15, 0U);
			}
		}

		// Token: 0x17001A8D RID: 6797
		// (get) Token: 0x06005EC2 RID: 24258 RVA: 0x002D2706 File Offset: 0x002D0906
		[Obsolete("Use SPRegionalSettings.GlobalServerLanguage instead.", false)]
		public SPLanguage ServerLanguage
		{
			get
			{
				return SPRegionalSettings.GetServerLanguage(this.Request, null, 0U);
			}
		}

		// Token: 0x17001A8E RID: 6798
		// (get) Token: 0x06005EC3 RID: 24259 RVA: 0x002D2718 File Offset: 0x002D0918
		[Obsolete("Use SPRegionalSettings.TimeZones instead.", false)]
		public SPTimeZoneCollection TimeZones
		{
			get
			{
				object[,] regionalOptions = SPRegionalSettings.GetRegionalOptions(this.Request, null, SPRegionalSettingsType.TimeZones, 0U);
				return new SPTimeZoneCollection(regionalOptions);
			}
		}

		// Token: 0x17001A8F RID: 6799
		// (get) Token: 0x06005EC4 RID: 24260 RVA: 0x002D273A File Offset: 0x002D093A
		[Obsolete("Use Microsoft.SharePoint.SPSite.HostHeaderIsSiteName instead.", false)]
		public bool UseHostHeaderAsSiteName
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400390F RID: 14607
		public const string RequestFromAdminPort = "Microsoft.SharePoint.AdminPort";

		// Token: 0x04003910 RID: 14608
		internal const string WEB_CONFIG_PATH = "config";

		// Token: 0x04003911 RID: 14609
		internal const string LAYOUTS_PATH = "Template\\layouts";

		// Token: 0x04003912 RID: 14610
		internal const string WPRESOURCES_PATH = "wpresources";

		// Token: 0x04003913 RID: 14611
		internal const string ADMIN_PATH = "Template\\admin";

		// Token: 0x04003914 RID: 14612
		internal const uint LCID_WILDCARD = 9999U;

		// Token: 0x04003915 RID: 14613
		public const int AdminPortMinValue = 1150;

		// Token: 0x04003916 RID: 14614
		public const int AdminPortMaxValue = 49151;

		// Token: 0x04003917 RID: 14615
		private SPRequest m_Request;

		// Token: 0x04003918 RID: 14616
		private SPGlobalConfig m_Config;

		// Token: 0x04003919 RID: 14617
		private Version m_StsVersion;

		// Token: 0x0400391A RID: 14618
		private Hashtable m_ApplicationPools;

		// Token: 0x0400391B RID: 14619
		private SPVirtualServerCollection m_VirtualServers;
	}
}
