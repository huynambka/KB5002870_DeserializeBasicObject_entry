using System;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B34 RID: 2868
	[SPIisWebServiceBehavior]
	[Guid("0BF643A0-F042-45E3-A7B8-B8E473901BBA")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPIisWebServiceApplication : SPServiceApplication, ISharedServiceApplication, IBackupRestore
	{
		// Token: 0x06007ACB RID: 31435 RVA: 0x003892F2 File Offset: 0x003874F2
		protected SPIisWebServiceApplication()
		{
		}

		// Token: 0x06007ACC RID: 31436 RVA: 0x003892FC File Offset: 0x003874FC
		protected SPIisWebServiceApplication(string name, SPIisWebService service, SPIisWebServiceApplicationPool applicationPool)
			: base(name, service)
		{
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			this.m_Shared = false;
			this.m_Comments = null;
			this.m_TermsOfServiceUri = null;
			this.m_ApplicationPool = applicationPool;
			this.m_Acl = null;
			base.Details["ApplicationPool"] = applicationPool.DisplayName;
		}

		// Token: 0x170023B7 RID: 9143
		// (get) Token: 0x06007ACD RID: 31437 RVA: 0x0038935E File Offset: 0x0038755E
		public new static SPIisWebServiceApplication Current
		{
			get
			{
				return SPServiceApplication.Current as SPIisWebServiceApplication;
			}
		}

		// Token: 0x06007ACE RID: 31438 RVA: 0x0038936A File Offset: 0x0038756A
		public static void ConfigureServiceHost(ServiceHostBase serviceHost, SPServiceAuthenticationMode authenticationMode)
		{
			if (serviceHost == null)
			{
				throw new ArgumentNullException("serviceHost");
			}
			serviceHost.Configure(authenticationMode);
		}

		// Token: 0x170023B8 RID: 9144
		// (get) Token: 0x06007ACF RID: 31439
		protected abstract string InstallPath { get; }

		// Token: 0x170023B9 RID: 9145
		// (get) Token: 0x06007AD0 RID: 31440
		protected abstract string VirtualPath { get; }

		// Token: 0x170023BA RID: 9146
		// (get) Token: 0x06007AD1 RID: 31441 RVA: 0x00389381 File Offset: 0x00387581
		public string IisVirtualDirectoryPath
		{
			get
			{
				return this.ServiceSettings.IisSiteName + "\\" + this.IisApplicationName;
			}
		}

		// Token: 0x170023BB RID: 9147
		// (get) Token: 0x06007AD2 RID: 31442 RVA: 0x0038939E File Offset: 0x0038759E
		protected virtual string DefaultEndpointName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170023BC RID: 9148
		// (get) Token: 0x06007AD3 RID: 31443 RVA: 0x003893A5 File Offset: 0x003875A5
		internal string InternalServicePath
		{
			get
			{
				return this.VirtualPath;
			}
		}

		// Token: 0x170023BD RID: 9149
		// (get) Token: 0x06007AD4 RID: 31444 RVA: 0x003893B0 File Offset: 0x003875B0
		internal virtual string IisApplicationName
		{
			get
			{
				return base.Id.ToString("N");
			}
		}

		// Token: 0x170023BE RID: 9150
		// (get) Token: 0x06007AD5 RID: 31445 RVA: 0x003893D0 File Offset: 0x003875D0
		// (set) Token: 0x06007AD6 RID: 31446 RVA: 0x003893D8 File Offset: 0x003875D8
		public virtual SPIisWebServiceApplicationPool ApplicationPool
		{
			get
			{
				return this.m_ApplicationPool;
			}
			set
			{
				if (null == value)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProvisioningRequired = true;
				if (this.m_ApplicationPool != value)
				{
					this.m_ApplicationPool = value;
					base.Details["ApplicationPool"] = this.m_ApplicationPool.DisplayName;
				}
			}
		}

		// Token: 0x170023BF RID: 9151
		// (get) Token: 0x06007AD7 RID: 31447 RVA: 0x00389430 File Offset: 0x00387630
		internal X509Certificate2 ServiceCertificate
		{
			get
			{
				return this.ServiceSettings.LocalSslCertificate;
			}
		}

		// Token: 0x170023C0 RID: 9152
		// (get) Token: 0x06007AD8 RID: 31448 RVA: 0x00389440 File Offset: 0x00387640
		public override SPAdministrationLink PermissionsLink
		{
			get
			{
				return new SPAdministrationLink("/_admin/ServiceApplicationPermissions.aspx?id=" + base.Id.ToString("N") + "&PermissionType=Security");
			}
		}

		// Token: 0x170023C1 RID: 9153
		// (get) Token: 0x06007AD9 RID: 31449 RVA: 0x00389474 File Offset: 0x00387674
		internal SPIisWebServiceSettings ServiceSettings
		{
			get
			{
				return ((SPIisWebService)base.Service).Settings;
			}
		}

		// Token: 0x06007ADA RID: 31450 RVA: 0x00389486 File Offset: 0x00387686
		protected virtual void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
		{
			SPProcessIdentity.GrantAccessToConfigurationDatabaseStoredProcedures(processSecurityIdentifier, base.Farm);
		}

		// Token: 0x06007ADB RID: 31451 RVA: 0x00389494 File Offset: 0x00387694
		internal void RaiseOnProcessIdentityChangedEvent(SecurityIdentifier processSecurityIdentifier)
		{
			ULS.SendTraceTag(1718039654U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Raising the OnProcessIdentityChanged event for service application with name '{0}' and type '{1}'.", new object[]
			{
				this.Name,
				base.GetType().FullName
			});
			this.OnProcessIdentityChanged(processSecurityIdentifier);
		}

		// Token: 0x06007ADC RID: 31452 RVA: 0x003894DD File Offset: 0x003876DD
		public virtual SPIisWebServiceEndpoint AddServiceEndpoint(string name, SPIisWebServiceBindingType bindingType)
		{
			return this.AddServiceEndpoint(name, bindingType, null);
		}

		// Token: 0x06007ADD RID: 31453 RVA: 0x003894E8 File Offset: 0x003876E8
		public virtual SPIisWebServiceEndpoint AddServiceEndpoint(string name, SPIisWebServiceBindingType bindingType, string relativeAddress)
		{
			if (name == null)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			string bindingName = SPIisWebServiceSettings.GetBindingName(bindingType);
			if (string.IsNullOrEmpty(bindingName))
			{
				throw new ArgumentOutOfRangeException("bindingType");
			}
			SPIisWebServiceEndpoint spiisWebServiceEndpoint = new SPIisWebServiceEndpoint(name, this, bindingName, relativeAddress);
			spiisWebServiceEndpoint.Update();
			return spiisWebServiceEndpoint;
		}

		// Token: 0x06007ADE RID: 31454 RVA: 0x00389530 File Offset: 0x00387730
		public override void Provision()
		{
			this.RaiseOnProcessIdentityChangedEvent(this.m_ApplicationPool.GetSecurityIdentifier());
			SPIisWebServiceEndpointCollection spiisWebServiceEndpointCollection = new SPIisWebServiceEndpointCollection(this);
			if (spiisWebServiceEndpointCollection.Count == 0)
			{
				ULS.SendTraceTag(1718039655U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating a default http endpoint for service application with name '{0}' and type '{1}'.", new object[]
				{
					this.Name,
					base.GetType().FullName
				});
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = new SPIisWebServiceEndpoint(this.DefaultEndpointName, this, SPIisWebServiceSettings.GetBindingName(SPIisWebServiceBindingType.Http), null);
				try
				{
					spiisWebServiceEndpoint.Update();
				}
				catch (SPDuplicateObjectException ex)
				{
					SPIisWebServiceEndpoint spiisWebServiceEndpoint2 = base.Farm.GetObject(this.DefaultEndpointName, base.Id, typeof(SPIisWebServiceEndpoint)) as SPIisWebServiceEndpoint;
					if (spiisWebServiceEndpoint2 == null || !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						throw;
					}
					ULS.SendTraceTag(17946082U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Default http endpoint already exists for service application with name '{0}' and type '{1}'. Ignoring failure: {2}", new object[]
					{
						this.Name,
						base.GetType().FullName,
						ex
					});
				}
			}
			if (SPServerRoleManager.IsMinRoleFeatureEnabled() && !base.Service.AutoProvision)
			{
				base.Service.AutoProvision = true;
				base.Service.Update();
			}
			this.ProvisionInstances();
			base.Provision();
		}

		// Token: 0x06007ADF RID: 31455 RVA: 0x00389678 File Offset: 0x00387878
		public override void Unprovision(bool deleteData)
		{
			if (SPServerRoleManager.IsMinRoleFeatureEnabled() && base.Service.AutoProvision && base.Service.Applications.Count == 1)
			{
				base.Service.AutoProvision = false;
				base.Service.Update();
			}
			this.UnprovisionInstances();
			base.Unprovision(deleteData);
		}

		// Token: 0x06007AE0 RID: 31456 RVA: 0x003896D0 File Offset: 0x003878D0
		public override void Update()
		{
			base.Update();
			if (this.m_ProvisioningRequired)
			{
				this.m_ProvisioningRequired = false;
				if (this.Status == SPObjectStatus.Online)
				{
					this.ProvisionInstances();
					SPIisWebServiceApplicationPool applicationPool = this.ApplicationPool;
					if (null != applicationPool)
					{
						SecurityIdentifier securityIdentifier = applicationPool.GetSecurityIdentifier();
						if (null != securityIdentifier)
						{
							this.RaiseOnProcessIdentityChangedEvent(securityIdentifier);
						}
					}
				}
			}
		}

		// Token: 0x06007AE1 RID: 31457 RVA: 0x00389728 File Offset: 0x00387928
		public override void Delete()
		{
			this.m_DefaultEndpoint = null;
			base.Update();
			SPIisWebServiceEndpointCollection spiisWebServiceEndpointCollection = new SPIisWebServiceEndpointCollection(this);
			foreach (SPIisWebServiceEndpoint spiisWebServiceEndpoint in spiisWebServiceEndpointCollection)
			{
				spiisWebServiceEndpoint.Delete();
			}
			base.Delete();
		}

		// Token: 0x06007AE2 RID: 31458 RVA: 0x0038978C File Offset: 0x0038798C
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			this.InitializeAcl();
		}

		// Token: 0x06007AE3 RID: 31459 RVA: 0x0038979C File Offset: 0x0038799C
		private void InitializeAcl()
		{
			if (!string.IsNullOrEmpty(this.m_SerializedAcl))
			{
				this.m_Acl = new SPIisWebServiceApplicationAcl(this.m_SerializedAcl);
				return;
			}
			SPIisWebServiceApplicationSecurity spiisWebServiceApplicationSecurity = new SPIisWebServiceApplicationSecurity(this.AccessRights, new SPIisWebServiceApplicationAcl());
			this.AddDefaultAccessRules(spiisWebServiceApplicationSecurity);
			this.m_Acl = (SPIisWebServiceApplicationAcl)spiisWebServiceApplicationSecurity.ToAcl();
		}

		// Token: 0x06007AE4 RID: 31460 RVA: 0x003897F4 File Offset: 0x003879F4
		private void AddDefaultAccessRules(SPIisWebServiceApplicationSecurity security)
		{
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			SPClaim spclaim = SPSystemClaimProvider.CreateFarmClaim(base.Farm.Id);
			security.SetAccessRule(new SPAclAccessRule<SPIisWebServiceApplicationRights>(spclaim, SPIisWebServiceApplicationRights.FullControl));
		}

		// Token: 0x06007AE5 RID: 31461 RVA: 0x0038982E File Offset: 0x00387A2E
		protected Configuration OpenInstanceConfiguration()
		{
			return this.ServiceSettings.OpenConfiguration(this.IisApplicationName);
		}

		// Token: 0x06007AE6 RID: 31462 RVA: 0x00389844 File Offset: 0x00387A44
		protected override void ProvisionLocal(SPServiceInstance serviceInstance)
		{
			if (null == serviceInstance)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (!(serviceInstance is SPIisWebServiceInstance))
			{
				throw new InvalidOperationException(SPResource.GetString("TypeNotSupported", new object[0]));
			}
			base.ProvisionLocal(serviceInstance);
			this.ProvisionApplicationInstance();
			this.ProvisionApplicationInstanceSettings();
		}

		// Token: 0x06007AE7 RID: 31463 RVA: 0x00389896 File Offset: 0x00387A96
		protected override void UnprovisionLocal(SPServiceInstance serviceInstance)
		{
			if (null == serviceInstance)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			SPIisManager.UnprovisionApplication(this.ServiceSettings.IisSiteName, "/" + this.IisApplicationName, true);
			base.UnprovisionLocal(serviceInstance);
		}

		// Token: 0x06007AE8 RID: 31464 RVA: 0x003898D4 File Offset: 0x00387AD4
		private void ProvisionApplicationInstance()
		{
			string text = null;
			this.m_ApplicationPool.ProvisionLocal();
			text = this.m_ApplicationPool.IisObjectName;
			SPIisApplicationSettings spiisApplicationSettings = new SPIisApplicationSettings();
			spiisApplicationSettings.EnabledProtocols.Clear();
			foreach (IServiceEndpoint serviceEndpoint in this.Endpoints)
			{
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = (SPIisWebServiceEndpoint)serviceEndpoint;
				SPIisBinding binding = spiisWebServiceEndpoint.Binding;
				if (binding != null)
				{
					spiisApplicationSettings.EnabledProtocols.Add(binding.Protocol);
				}
			}
			SPIisManager.ProvisionApplication(this.ServiceSettings.IisSiteName, "/" + this.IisApplicationName, this.InstallPath, text, spiisApplicationSettings);
		}

		// Token: 0x06007AE9 RID: 31465 RVA: 0x00389994 File Offset: 0x00387B94
		private void ProvisionApplicationInstanceSettings()
		{
			Configuration configuration = this.OpenInstanceConfiguration();
			if (configuration == null)
			{
				throw new InvalidOperationException(SPResource.GetString("WebServiceInstanceConfigurationNotFound", new object[0]));
			}
			ULS.SendTraceTag(1970102644U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opened web.config at '{0}'.", new object[] { configuration.FilePath });
			bool flag = false;
			SPServiceApplicationConfigurationSection spserviceApplicationConfigurationSection = (SPServiceApplicationConfigurationSection)configuration.GetSection("microsoft.sharepoint/serviceApplications");
			if (spserviceApplicationConfigurationSection == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ServiceApplicationConfigurationSectionNotFound", new object[0]));
			}
			if (spserviceApplicationConfigurationSection.ApplicationId != base.Id)
			{
				ULS.SendTraceTag(1970102646U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating web service application id to '{0}' for web.config '{1}'.", new object[] { base.Id, configuration.FilePath });
				spserviceApplicationConfigurationSection.ApplicationId = base.Id;
				flag = true;
			}
			if (flag)
			{
				ULS.SendTraceTag(1970102647U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating web.config '{0}' for web service application '{1}' ({2}).", new object[] { configuration.FilePath, this.Name, this.IisApplicationName });
				configuration.Save();
			}
		}

		// Token: 0x06007AEA RID: 31466 RVA: 0x00389AB8 File Offset: 0x00387CB8
		public override bool IsConnected(SPServiceApplicationProxy proxy)
		{
			SPIisWebServiceApplicationProxy spiisWebServiceApplicationProxy = proxy as SPIisWebServiceApplicationProxy;
			if (null == spiisWebServiceApplicationProxy)
			{
				return false;
			}
			bool flag = false;
			Uri serviceEndpointUri = spiisWebServiceApplicationProxy.ServiceEndpointUri;
			if (serviceEndpointUri.AbsoluteUri.IndexOf(base.Id.ToString(), StringComparison.OrdinalIgnoreCase) > 0 || serviceEndpointUri.AbsoluteUri.IndexOf(base.Id.ToString("N"), StringComparison.OrdinalIgnoreCase) > 0)
			{
				return true;
			}
			foreach (IServiceEndpoint serviceEndpoint in this.Endpoints)
			{
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = (SPIisWebServiceEndpoint)serviceEndpoint;
				if (spiisWebServiceEndpoint.Uri == serviceEndpointUri)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x170023C2 RID: 9154
		// (get) Token: 0x06007AEB RID: 31467 RVA: 0x00389D14 File Offset: 0x00387F14
		public virtual IEnumerable<IServiceEndpoint> Endpoints
		{
			get
			{
				SPIisWebServiceEndpointCollection endpoints = new SPIisWebServiceEndpointCollection(this);
				foreach (SPIisWebServiceEndpoint endpoint in endpoints)
				{
					yield return endpoint;
				}
				yield break;
			}
		}

		// Token: 0x170023C3 RID: 9155
		// (get) Token: 0x06007AEC RID: 31468 RVA: 0x00389D34 File Offset: 0x00387F34
		// (set) Token: 0x06007AED RID: 31469 RVA: 0x00389D60 File Offset: 0x00387F60
		public virtual SPIisWebServiceEndpoint DefaultEndpoint
		{
			get
			{
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = this.m_DefaultEndpoint;
				if (null == spiisWebServiceEndpoint)
				{
					spiisWebServiceEndpoint = base.GetChild<SPIisWebServiceEndpoint>(this.DefaultEndpointName);
				}
				return spiisWebServiceEndpoint;
			}
			set
			{
				if (null == value)
				{
					throw new ArgumentNullException("value");
				}
				if (this.m_DefaultEndpoint != value)
				{
					this.m_DefaultEndpoint = value;
					base.Details["DefaultEndpoint"] = this.m_DefaultEndpoint.DisplayName;
				}
			}
		}

		// Token: 0x170023C4 RID: 9156
		// (get) Token: 0x06007AEE RID: 31470 RVA: 0x00389DB1 File Offset: 0x00387FB1
		// (set) Token: 0x06007AEF RID: 31471 RVA: 0x00389DBC File Offset: 0x00387FBC
		IServiceEndpoint ISharedServiceApplication.DefaultEndpoint
		{
			get
			{
				return this.DefaultEndpoint;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = value as SPIisWebServiceEndpoint;
				if (null == spiisWebServiceEndpoint)
				{
					throw new NotSupportedException();
				}
				this.DefaultEndpoint = spiisWebServiceEndpoint;
			}
		}

		// Token: 0x170023C5 RID: 9157
		// (get) Token: 0x06007AF0 RID: 31472 RVA: 0x00389DF4 File Offset: 0x00387FF4
		public virtual Uri Uri
		{
			get
			{
				return new SPLoadBalancedUri(this);
			}
		}

		// Token: 0x170023C6 RID: 9158
		// (get) Token: 0x06007AF1 RID: 31473 RVA: 0x00389E01 File Offset: 0x00388001
		// (set) Token: 0x06007AF2 RID: 31474 RVA: 0x00389E09 File Offset: 0x00388009
		public virtual bool Shared
		{
			get
			{
				return this.m_Shared;
			}
			set
			{
				this.m_Shared = value;
			}
		}

		// Token: 0x170023C7 RID: 9159
		// (get) Token: 0x06007AF3 RID: 31475 RVA: 0x00389E12 File Offset: 0x00388012
		// (set) Token: 0x06007AF4 RID: 31476 RVA: 0x00389E1A File Offset: 0x0038801A
		public virtual string Comments
		{
			get
			{
				return this.m_Comments;
			}
			set
			{
				if (value != null && value.Length > 256)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_Comments = value;
			}
		}

		// Token: 0x170023C8 RID: 9160
		// (get) Token: 0x06007AF5 RID: 31477 RVA: 0x00389E39 File Offset: 0x00388039
		// (set) Token: 0x06007AF6 RID: 31478 RVA: 0x00389E41 File Offset: 0x00388041
		public virtual Uri TermsOfServiceUri
		{
			get
			{
				return this.m_TermsOfServiceUri;
			}
			set
			{
				this.m_TermsOfServiceUri = value;
			}
		}

		// Token: 0x170023C9 RID: 9161
		// (get) Token: 0x06007AF7 RID: 31479 RVA: 0x00389E4A File Offset: 0x0038804A
		internal SPIisWebServiceApplicationAcl InternalAcl
		{
			get
			{
				return this.m_Acl;
			}
		}

		// Token: 0x06007AF8 RID: 31480 RVA: 0x00389E54 File Offset: 0x00388054
		protected virtual bool CheckAccess(SPIisWebServiceApplicationRights rights)
		{
			bool flag;
			using (new SPMonitoredScope("SPIisWebServiceApplication.CheckAccess"))
			{
				SPIisWebServiceApplicationAcl acl = this.m_Acl;
				if (this.m_Acl == null)
				{
					flag = false;
				}
				else
				{
					flag = acl.DoesUserHavePermissions(rights);
				}
			}
			return flag;
		}

		// Token: 0x06007AF9 RID: 31481 RVA: 0x00389EA4 File Offset: 0x003880A4
		protected virtual void DemandAccess(SPIisWebServiceApplicationRights rights)
		{
			if (!this.CheckAccess(rights))
			{
				throw new SecurityException();
			}
		}

		// Token: 0x170023CA RID: 9162
		// (get) Token: 0x06007AFA RID: 31482 RVA: 0x00389EB8 File Offset: 0x003880B8
		protected virtual SPNamedIisWebServiceApplicationRights[] AccessRights
		{
			get
			{
				return new SPNamedIisWebServiceApplicationRights[] { SPNamedIisWebServiceApplicationRights.FullControl };
			}
		}

		// Token: 0x06007AFB RID: 31483 RVA: 0x00389ED8 File Offset: 0x003880D8
		public virtual SPIisWebServiceApplicationSecurity GetAccessControl()
		{
			SPIisWebServiceApplicationAcl spiisWebServiceApplicationAcl = new SPIisWebServiceApplicationAcl(this.m_SerializedAcl);
			SPIisWebServiceApplicationSecurity spiisWebServiceApplicationSecurity = new SPIisWebServiceApplicationSecurity(this.AccessRights, spiisWebServiceApplicationAcl);
			if (string.IsNullOrEmpty(this.m_SerializedAcl))
			{
				this.AddDefaultAccessRules(spiisWebServiceApplicationSecurity);
			}
			return spiisWebServiceApplicationSecurity;
		}

		// Token: 0x06007AFC RID: 31484 RVA: 0x00389F14 File Offset: 0x00388114
		public virtual void SetAccessControl(SPIisWebServiceApplicationSecurity security)
		{
			if (base.PersistedStoreProvider != null && !base.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			string text = null;
			SPIisWebServiceApplicationAcl spiisWebServiceApplicationAcl = (SPIisWebServiceApplicationAcl)security.ToAcl();
			if (spiisWebServiceApplicationAcl != null)
			{
				text = spiisWebServiceApplicationAcl.Serialize();
			}
			string serializedAcl = this.m_SerializedAcl;
			try
			{
				this.m_SerializedAcl = text;
				this.Update();
			}
			catch
			{
				this.m_SerializedAcl = serializedAcl;
				throw;
			}
			this.m_Acl = spiisWebServiceApplicationAcl;
		}

		// Token: 0x06007AFD RID: 31485 RVA: 0x00389FAC File Offset: 0x003881AC
		protected internal override bool MigrateUserAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
		{
			SPIisWebServiceApplicationAcl spiisWebServiceApplicationAcl = (SPIisWebServiceApplicationAcl)this.GetAccessControl().ToAcl();
			bool flag = spiisWebServiceApplicationAcl.MigrateUserAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
			if (flag)
			{
				SPIisWebServiceApplicationSecurity spiisWebServiceApplicationSecurity = new SPIisWebServiceApplicationSecurity(this.AccessRights, spiisWebServiceApplicationAcl);
				this.SetAccessControl(spiisWebServiceApplicationSecurity);
			}
			bool flag2 = base.MigrateUserAccount(subscriptionId, oldPrincipalName, newPrincipalName, allowedOldBinaryIds, newBinaryId);
			return flag || flag2;
		}

		// Token: 0x170023CB RID: 9163
		// (get) Token: 0x06007AFE RID: 31486 RVA: 0x0038A000 File Offset: 0x00388200
		internal IisWebServiceApplicationBackupBehaviorAttribute BackupBehavior
		{
			get
			{
				if (this.m_BackupBehaviorAttribute == null)
				{
					this.m_BackupBehaviorAttribute = Attribute.GetCustomAttribute(base.GetType(), typeof(IisWebServiceApplicationBackupBehaviorAttribute)) as IisWebServiceApplicationBackupBehaviorAttribute;
					if (this.m_BackupBehaviorAttribute == null)
					{
						this.m_BackupBehaviorAttribute = new IisWebServiceApplicationBackupBehaviorAttribute(false);
					}
					this.m_BackupBehaviorAttribute.SetServiceApplication(this);
				}
				return this.m_BackupBehaviorAttribute;
			}
		}

		// Token: 0x170023CC RID: 9164
		// (get) Token: 0x06007AFF RID: 31487 RVA: 0x0038A05B File Offset: 0x0038825B
		// (set) Token: 0x06007B00 RID: 31488 RVA: 0x0038A068 File Offset: 0x00388268
		bool IBackupRestore.CanSelectForBackup
		{
			get
			{
				return this.BackupBehavior.CanSelectForBackup;
			}
			set
			{
			}
		}

		// Token: 0x170023CD RID: 9165
		// (get) Token: 0x06007B01 RID: 31489 RVA: 0x0038A06A File Offset: 0x0038826A
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return this.BackupBehavior.DiskSizeRequired;
			}
		}

		// Token: 0x170023CE RID: 9166
		// (get) Token: 0x06007B02 RID: 31490 RVA: 0x0038A077 File Offset: 0x00388277
		// (set) Token: 0x06007B03 RID: 31491 RVA: 0x0038A084 File Offset: 0x00388284
		bool IBackupRestore.CanSelectForRestore
		{
			get
			{
				return this.BackupBehavior.CanSelectForRestore;
			}
			set
			{
			}
		}

		// Token: 0x170023CF RID: 9167
		// (get) Token: 0x06007B04 RID: 31492 RVA: 0x0038A086 File Offset: 0x00388286
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return this.BackupBehavior.CanRenameOnRestore;
			}
		}

		// Token: 0x06007B05 RID: 31493 RVA: 0x0038A093 File Offset: 0x00388293
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnAbort(sender, info);
		}

		// Token: 0x06007B06 RID: 31494 RVA: 0x0038A0B0 File Offset: 0x003882B0
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.SetParameter("SPName", this.Name);
			SPServiceBackupRestoreUtilities.StoreObjectParentInformation(info, base.Parent);
			SPServiceBackupRestoreUtilities.StoreApplicationPoolInformation(info, this.ApplicationPool);
			SPServiceBackupRestoreUtilities.StoreDefaultEndpointName(info, this);
			SPServiceBackupRestoreUtilities.StoreFarmIdentifierClaim(info, base.Farm);
			return this.BackupBehavior.OnPrepareBackup(sender, info);
		}

		// Token: 0x06007B07 RID: 31495 RVA: 0x0038A114 File Offset: 0x00388314
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnBackup(sender, info);
		}

		// Token: 0x06007B08 RID: 31496 RVA: 0x0038A131 File Offset: 0x00388331
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnBackupComplete(sender, info);
		}

		// Token: 0x06007B09 RID: 31497 RVA: 0x0038A150 File Offset: 0x00388350
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (!this.BackupBehavior.SupportsBackupRestore)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			string text = this.TypeName;
			if (string.IsNullOrEmpty(text))
			{
				text = base.GetType().Name;
			}
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SSVCBRApplicationAndProxyDescription", new object[] { text }));
			SPServiceBackupRestoreUtilities.AddEndpointsToBackupTree(spbackupRestoreObject, this);
			SPServiceBackupRestoreUtilities.AddDatabasesToBackupTree(spbackupRestoreObject, this);
			this.BackupBehavior.AddChildObjects(spbackupRestoreObject);
		}

		// Token: 0x06007B0A RID: 31498 RVA: 0x0038A1DC File Offset: 0x003883DC
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnPreRestore(sender, info);
		}

		// Token: 0x06007B0B RID: 31499 RVA: 0x0038A1FC File Offset: 0x003883FC
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPService spservice = SPServiceBackupRestoreUtilities.RetrieveApplicationParent(info);
			if (null == spservice)
			{
				throw new SPException(SPResource.GetString("SSVCBRObjectParentNotFound", new object[0]));
			}
			if (SPRestoreMethodType.New == info.RestoreMethod)
			{
				SPServiceBackupRestoreUtilities.RenameApplication(info, spservice);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRApplicationSuccessfullyRenamed", new object[] { this.Name }));
			}
			info.ChangePersistedObjectParentId(spservice.Id);
			if (!this.BackupBehavior.OnRestore(sender, info))
			{
				return false;
			}
			this.Update(true);
			return true;
		}

		// Token: 0x06007B0C RID: 31500 RVA: 0x0038A294 File Offset: 0x00388494
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.ApplicationPool = SPServiceBackupRestoreUtilities.RetrieveOrCreateApplicationPool(info);
			SPServiceBackupRestoreUtilities.AttachDatabases(info, this);
			SPServiceBackupRestoreUtilities.RestoreAdministrationAcl(info, this);
			SPServiceBackupRestoreUtilities.RestorePermissionsAcl(info, this);
			if (!this.BackupBehavior.OnPostRestore(sender, info))
			{
				return false;
			}
			this.Update();
			SPServiceBackupRestoreUtilities.AttachServiceEndpoints(info, this);
			this.Provision();
			return true;
		}

		// Token: 0x04004571 RID: 17777
		private const int MaxCommentLength = 256;

		// Token: 0x04004572 RID: 17778
		[Persisted]
		private SPIisWebServiceEndpoint m_DefaultEndpoint;

		// Token: 0x04004573 RID: 17779
		[Persisted]
		private bool m_Shared;

		// Token: 0x04004574 RID: 17780
		[Persisted]
		private string m_Comments;

		// Token: 0x04004575 RID: 17781
		[Persisted]
		private Uri m_TermsOfServiceUri;

		// Token: 0x04004576 RID: 17782
		[Persisted]
		private string m_SerializedAcl;

		// Token: 0x04004577 RID: 17783
		[Persisted]
		private SPIisWebServiceApplicationPool m_ApplicationPool;

		// Token: 0x04004578 RID: 17784
		private SPIisWebServiceApplicationAcl m_Acl;

		// Token: 0x04004579 RID: 17785
		private bool m_ProvisioningRequired;

		// Token: 0x0400457A RID: 17786
		private IisWebServiceApplicationBackupBehaviorAttribute m_BackupBehaviorAttribute;
	}
}
