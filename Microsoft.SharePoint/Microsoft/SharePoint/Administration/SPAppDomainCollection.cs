using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000728 RID: 1832
	[Guid("0a1ef126-9303-43ff-9c0a-cd777610b47c")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPAppDomainCollection : SPAutoSerializingObject, ICollection<SPAppDomain>, IEnumerable<SPAppDomain>, IEnumerable
	{
		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x0600477D RID: 18301 RVA: 0x00232186 File Offset: 0x00230386
		public int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_AppDomains.Count;
			}
		}

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x0600477E RID: 18302 RVA: 0x00232193 File Offset: 0x00230393
		public bool IsReadOnly
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x170013A0 RID: 5024
		public SPAppDomain this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				SPAppDomain spappDomain = this.m_AppDomains[index];
				spappDomain.SetCollection(this);
				return spappDomain;
			}
		}

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06004780 RID: 18304 RVA: 0x002321D2 File Offset: 0x002303D2
		internal SPWebApplication WebApplication
		{
			get
			{
				return this.m_WebApplication;
			}
		}

		// Token: 0x06004781 RID: 18305 RVA: 0x002321DA File Offset: 0x002303DA
		public SPAppDomainCollection()
		{
		}

		// Token: 0x06004782 RID: 18306 RVA: 0x002321E2 File Offset: 0x002303E2
		public SPAppDomainCollection(SPWebApplication webApplication)
		{
			this.m_AppDomains = new List<SPAppDomain>();
			this.m_AppDomainForZone = new Dictionary<SPUrlZone, SPAppDomain>();
			this.m_WebApplication = webApplication;
		}

		// Token: 0x06004783 RID: 18307 RVA: 0x00232207 File Offset: 0x00230407
		public void Delete(string appDomain)
		{
			this.Delete(appDomain, true);
		}

		// Token: 0x06004784 RID: 18308 RVA: 0x00232211 File Offset: 0x00230411
		public string GetAppDomain(SPUrlZone zone)
		{
			return this.GetAppDomain(zone, true);
		}

		// Token: 0x06004785 RID: 18309 RVA: 0x0023221C File Offset: 0x0023041C
		public string GetAppDomain(SPUrlZone zone, bool withFallback)
		{
			string text = string.Empty;
			SPAppDomain spappDomain = null;
			if (!this.m_AppDomainForZone.TryGetValue(zone, out spappDomain) && withFallback && !this.m_AppDomainForZone.TryGetValue(SPUrlZone.Default, out spappDomain) && withFallback)
			{
				AppManagementService local = AppManagementService.Local;
				if (null != local && !string.IsNullOrEmpty(local.AppDomain))
				{
					text = local.AppDomain;
				}
			}
			if (spappDomain != null)
			{
				text = spappDomain.AppDomain;
			}
			return text;
		}

		// Token: 0x06004786 RID: 18310 RVA: 0x00232285 File Offset: 0x00230485
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPAppDomain> GetEnumerator()
		{
			return this.m_AppDomains.GetEnumerator();
		}

		// Token: 0x06004787 RID: 18311 RVA: 0x00232297 File Offset: 0x00230497
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_AppDomains.GetEnumerator();
		}

		// Token: 0x06004788 RID: 18312 RVA: 0x002322A9 File Offset: 0x002304A9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Clear()
		{
			this.m_AppDomains.Clear();
			this.m_AppDomainForZone.Clear();
		}

		// Token: 0x06004789 RID: 18313 RVA: 0x002322C1 File Offset: 0x002304C1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Contains(SPAppDomain appDomain)
		{
			return this.m_AppDomains.Contains(appDomain);
		}

		// Token: 0x0600478A RID: 18314 RVA: 0x002322D0 File Offset: 0x002304D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(SPAppDomain[] array, int count)
		{
			int num = count;
			foreach (SPAppDomain spappDomain in this)
			{
				array[num++] = spappDomain;
			}
		}

		// Token: 0x0600478B RID: 18315 RVA: 0x0023231C File Offset: 0x0023051C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Remove(SPAppDomain appDomain)
		{
			if (this.Contains(appDomain))
			{
				this.Delete(appDomain.AppDomain);
				return true;
			}
			return false;
		}

		// Token: 0x0600478C RID: 18316 RVA: 0x00232338 File Offset: 0x00230538
		public void Add(SPAppDomain appDomain)
		{
			try
			{
				bool flag = true;
				if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.WebApplication.AlternateUrls.GetResponseUrl(appDomain.UrlZone, false) == null)
				{
					throw new ArgumentException(SPResource.GetString("AppDomainAddError_NotExtended", new object[0]));
				}
				if (this.m_AppDomainForZone.ContainsKey(appDomain.UrlZone))
				{
					throw new ArgumentException(SPResource.GetString("AppDomainAddError_AppDomainExists", new object[0]));
				}
				SPAppDomain spappDomain = this.WebApplication.Farm.AppDomainCollections.LookupAppDomain(appDomain.AppDomain);
				if (spappDomain != null)
				{
					if (spappDomain.Port != appDomain.Port || spappDomain.UrlZone != appDomain.UrlZone || spappDomain.IsSchemeSSL != appDomain.IsSchemeSSL || !(spappDomain.Collection.WebApplication.ApplicationPool.Username == this.WebApplication.ApplicationPool.Username) || spappDomain.Collection.WebApplication.GetResponseUri(appDomain.UrlZone).Port != this.WebApplication.GetResponseUri(appDomain.UrlZone).Port || !SPUtility.HaveMatchingAuthSchemes(spappDomain.Collection.WebApplication.IisSettings[appDomain.UrlZone], this.WebApplication.IisSettings[appDomain.UrlZone]))
					{
						ULS.SendTraceTag(2885700U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed when trying to add app domain because one of the properties did not match where the app domain is shared. Port - Existing: {0}, New: {1}; Zone - Existing: {2}, New: {3}; SchemeIsSSL - Existing: {4}, New: {5}; AppPool User - Existing: {6}, New: {7}; WebApp Public Url Port - Existing: {8}, New: {9}", new object[]
						{
							spappDomain.Port,
							appDomain.Port,
							spappDomain.UrlZone,
							appDomain.UrlZone,
							spappDomain.IsSchemeSSL,
							appDomain.IsSchemeSSL,
							spappDomain.Collection.WebApplication.ApplicationPool.Username,
							this.WebApplication.ApplicationPool.Username,
							spappDomain.Collection.WebApplication.GetResponseUri(appDomain.UrlZone).Port,
							this.WebApplication.GetResponseUri(appDomain.UrlZone).Port
						});
						throw new ArgumentException(SPResource.GetString("AppDomainAddError_AppDomainInUse", new object[0]));
					}
					flag = false;
				}
				appDomain.SetCollection(this);
				if (appDomain.Port == 0)
				{
					SPIisSettings spiisSettings = this.WebApplication.IisSettings[appDomain.UrlZone];
					bool flag2 = false;
					if (appDomain.IsSchemeSSL)
					{
						using (IEnumerator<SPSecureBinding> enumerator = spiisSettings.SecureBindings.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPSecureBinding spsecureBinding = enumerator.Current;
								if (string.IsNullOrEmpty(spsecureBinding.HostHeader))
								{
									flag2 = true;
								}
							}
							goto IL_0328;
						}
					}
					foreach (SPServerBinding spserverBinding in spiisSettings.ServerBindings)
					{
						if (string.IsNullOrEmpty(spserverBinding.HostHeader))
						{
							flag2 = true;
						}
					}
					IL_0328:
					if (!flag2)
					{
						throw new ArgumentException(SPResource.GetString("AppDomainAddError_NoWildcardBinding", new object[0]));
					}
				}
				else if (flag)
				{
					appDomain.CreatedBindingInIIS = this.AddPortBindingIfNecessary(appDomain);
				}
				this.m_AppDomains.Add(appDomain);
				this.m_AppDomainForZone[appDomain.UrlZone] = appDomain;
				this.WebApplication.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2885701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed when trying to add app domain for Web Application {0}. Exception: {1}", new object[]
				{
					this.WebApplication.GetResponseUri(SPUrlZone.Default),
					ex.ToString()
				});
				throw;
			}
			finally
			{
				this.WebApplication.Farm.AppDomainCollections.FlushCaches();
			}
		}

		// Token: 0x0600478D RID: 18317 RVA: 0x0023277C File Offset: 0x0023097C
		private bool AddPortBindingIfNecessary(SPAppDomain appDomain)
		{
			bool flag = true;
			SPIisSettings spiisSettings = this.WebApplication.IisSettings[appDomain.UrlZone];
			if (appDomain.IsSchemeSSL)
			{
				using (IEnumerator<SPSecureBinding> enumerator = spiisSettings.SecureBindings.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPSecureBinding spsecureBinding = enumerator.Current;
						if (spsecureBinding.Port == appDomain.Port && string.IsNullOrEmpty(spsecureBinding.HostHeader))
						{
							flag = false;
							break;
						}
					}
					goto IL_00BB;
				}
			}
			foreach (SPServerBinding spserverBinding in spiisSettings.ServerBindings)
			{
				if (spserverBinding.Port == appDomain.Port && string.IsNullOrEmpty(spserverBinding.HostHeader))
				{
					flag = false;
					break;
				}
			}
			IL_00BB:
			if (flag)
			{
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(this.WebApplication.Farm);
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						foreach (SPIisSettings spiisSettings2 in spwebApplication.IisSettings.Values)
						{
							foreach (SPServerBinding spserverBinding2 in spiisSettings2.ServerBindings)
							{
								if (spserverBinding2.Port == appDomain.Port)
								{
									if (appDomain.IsSchemeSSL)
									{
										throw new ArgumentException(SPResource.GetString("IisBindingInUse", new object[0]));
									}
									if (string.IsNullOrEmpty(spserverBinding2.HostHeader))
									{
										throw new ArgumentException(SPResource.GetString("IisBindingInUse", new object[0]));
									}
								}
							}
							foreach (SPSecureBinding spsecureBinding2 in spiisSettings2.SecureBindings)
							{
								if (spsecureBinding2.Port == appDomain.Port)
								{
									if (!appDomain.IsSchemeSSL)
									{
										throw new ArgumentException(SPResource.GetString("IisBindingInUse", new object[0]));
									}
									if (string.IsNullOrEmpty(spsecureBinding2.HostHeader))
									{
										throw new ArgumentException(SPResource.GetString("IisBindingInUse", new object[0]));
									}
								}
							}
						}
					}
				}
				this.AddNewBinding(spiisSettings, appDomain.Port, appDomain.IsSchemeSSL);
			}
			return flag;
		}

		// Token: 0x0600478E RID: 18318 RVA: 0x00232AC4 File Offset: 0x00230CC4
		private void AddNewBinding(SPIisSettings iisSettings, int port, bool isSSL)
		{
			if (isSSL)
			{
				SPSecureBinding spsecureBinding = new SPSecureBinding();
				spsecureBinding.Port = port;
				iisSettings.SecureBindings.Add(spsecureBinding);
			}
			else
			{
				SPServerBinding spserverBinding = new SPServerBinding();
				spserverBinding.Port = port;
				iisSettings.ServerBindings.Add(spserverBinding);
			}
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationServiceUtilities.AddBindingInIIS(iisSettings.ServerComment, port, isSSL);
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoAddBindingInIIS(iisSettings.ServerComment, port, isSSL);
			}
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				new SPAppDomainBindingCreationJobDefinition(iisSettings.ServerComment, port, isSSL)
				{
					Schedule = new SPOneTimeSchedule(DateTime.Now)
				}.Update();
			}
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x00232B70 File Offset: 0x00230D70
		internal void Delete(string strAppDomain, bool throwIfNotFound)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPAppDomain spappDomain = this.m_AppDomains[i];
				if (spappDomain.AppDomain == strAppDomain)
				{
					this.Delete(i);
					return;
				}
			}
			if (throwIfNotFound)
			{
				throw new ArgumentException(SPResource.GetString("InvalidValueForAppDomainDelete", new object[0]), strAppDomain);
			}
		}

		// Token: 0x06004790 RID: 18320 RVA: 0x00232BCC File Offset: 0x00230DCC
		internal void Delete(int index)
		{
			try
			{
				if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				SPAppDomain spappDomain = this.m_AppDomains[index];
				if (spappDomain.Port != 0 && spappDomain.CreatedBindingInIIS)
				{
					SPAppDomain spappDomain2 = null;
					List<SPAppDomain> list = this.WebApplication.Farm.AppDomainCollections.LookupAppDomainList(spappDomain.AppDomain);
					if (list.Count > 1)
					{
						foreach (SPAppDomain spappDomain3 in list)
						{
							if (spappDomain3.Collection.WebApplication.Id != this.WebApplication.Id)
							{
								spappDomain2 = spappDomain3;
								break;
							}
						}
					}
					SPIisSettings spiisSettings;
					try
					{
						spiisSettings = this.WebApplication.IisSettings[spappDomain.UrlZone];
					}
					catch (KeyNotFoundException)
					{
						ULS.SendTraceTag(2885702U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Removing App Domain: Could not find the IIS site corresponding to the zone. Most likely the web app has been unextended from this zone. Skipping the binding removal. Zone: {0}.", new object[] { spappDomain.UrlZone });
						spiisSettings = null;
					}
					if (spiisSettings != null)
					{
						if (spappDomain.IsSchemeSSL)
						{
							for (int i = 0; i < spiisSettings.SecureBindings.Count; i++)
							{
								SPSecureBinding spsecureBinding = spiisSettings.SecureBindings[i];
								if (spsecureBinding.Port == spappDomain.Port)
								{
									spiisSettings.SecureBindings.RemoveAt(i);
									break;
								}
							}
						}
						else
						{
							for (int j = 0; j < spiisSettings.SecureBindings.Count; j++)
							{
								SPServerBinding spserverBinding = spiisSettings.ServerBindings[j];
								if (spserverBinding.Port == spappDomain.Port)
								{
									spiisSettings.ServerBindings.RemoveAt(j);
									break;
								}
							}
						}
						if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
						{
							SPAdministrationServiceUtilities.RemoveBindingFromIIS(spiisSettings.ServerComment, spappDomain.Port, spappDomain.IsSchemeSSL);
						}
						else
						{
							SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
							administrationOperation.DoRemoveBindingFromIIS(spiisSettings.ServerComment, spappDomain.Port, spappDomain.IsSchemeSSL);
						}
						if (SPFarm.Local.TimerService.Instances.Count > 1)
						{
							new SPAppDomainBindingRemovalJobDefinition(spiisSettings.ServerComment, spappDomain.Port, spappDomain.IsSchemeSSL)
							{
								Schedule = new SPOneTimeSchedule(DateTime.Now)
							}.Update();
						}
					}
					if (spappDomain2 != null)
					{
						SPWebApplication webApplication = spappDomain2.Collection.WebApplication;
						this.AddNewBinding(webApplication.IisSettings[spappDomain2.UrlZone], spappDomain2.Port, spappDomain2.IsSchemeSSL);
						spappDomain2.CreatedBindingInIIS = true;
						webApplication.Update();
					}
				}
				this.m_AppDomains.RemoveAt(index);
				this.m_AppDomainForZone.Remove(spappDomain.UrlZone);
				this.WebApplication.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2885703U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed when trying to delete app domain for Web Application {0}. Exception: {1}", new object[]
				{
					this.WebApplication.GetResponseUri(SPUrlZone.Default),
					ex.ToString()
				});
				throw;
			}
			finally
			{
				this.WebApplication.Farm.AppDomainCollections.FlushCaches();
			}
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x00232F5C File Offset: 0x0023115C
		internal void Initialize(SPWebApplication webApplication)
		{
			this.m_WebApplication = webApplication;
		}

		// Token: 0x04002CE2 RID: 11490
		[Persisted]
		private List<SPAppDomain> m_AppDomains;

		// Token: 0x04002CE3 RID: 11491
		[Persisted]
		private Dictionary<SPUrlZone, SPAppDomain> m_AppDomainForZone;

		// Token: 0x04002CE4 RID: 11492
		private SPWebApplication m_WebApplication;
	}
}
