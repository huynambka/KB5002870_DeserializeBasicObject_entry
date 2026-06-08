using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003897 RID: 14487
	[Guid("53f725bc-3819-4021-9bb2-650a2ea3e78b")]
	internal sealed class AppManagementService : SPIisWebService, IServiceAdministration
	{
		// Token: 0x06021894 RID: 137364 RVA: 0x00BB15E7 File Offset: 0x00BAF7E7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AppManagementService()
		{
		}

		// Token: 0x06021895 RID: 137365 RVA: 0x00BB15EF File Offset: 0x00BAF7EF
		internal AppManagementService(string name, SPFarm farm)
			: base(farm)
		{
			this.Name = name;
		}

		// Token: 0x06021896 RID: 137366 RVA: 0x00BB15FF File Offset: 0x00BAF7FF
		internal AppManagementService(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700A8BC RID: 43196
		// (get) Token: 0x06021897 RID: 137367 RVA: 0x00BB1608 File Offset: 0x00BAF808
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeName", new object[0]);
			}
		}

		// Token: 0x1700A8BD RID: 43197
		// (get) Token: 0x06021898 RID: 137368 RVA: 0x00BB161F File Offset: 0x00BAF81F
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDescription", new object[0]);
			}
		}

		// Token: 0x06021899 RID: 137369 RVA: 0x00BB1636 File Offset: 0x00BAF836
		public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
		{
			if (provisioningContext == null)
			{
				throw new ArgumentNullException("provisioningContext");
			}
			if (serviceApplicationType != typeof(AppManagementServiceApplication))
			{
				throw new NotSupportedException();
			}
			return this.CreateApplication(name, serviceApplicationType, provisioningContext.IisWebServiceApplicationPool);
		}

		// Token: 0x0602189A RID: 137370 RVA: 0x00BB166C File Offset: 0x00BAF86C
		private SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPIisWebServiceApplicationPool applicationPool)
		{
			if (applicationPool == null)
			{
				throw new ArgumentNullException("applicationPool");
			}
			if (serviceApplicationType != typeof(AppManagementServiceApplication))
			{
				throw new NotSupportedException();
			}
			AppManagementServiceApplication appManagementServiceApplication = base.Farm.GetObject(name, base.Id, serviceApplicationType) as AppManagementServiceApplication;
			if (appManagementServiceApplication == null)
			{
				SPDatabaseParameters spdatabaseParameters = SPDatabaseParameters.CreateParameters("AppMng_Service_DB", SPDatabaseParameterOptions.GenerateUniqueName);
				appManagementServiceApplication = AppManagementServiceApplication.Create(name, this, applicationPool, spdatabaseParameters, false, false, SPPartitionOptions.UniquePartitionPerSubscription);
			}
			return appManagementServiceApplication;
		}

		// Token: 0x0602189B RID: 137371 RVA: 0x00BB16E4 File Offset: 0x00BAF8E4
		public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
		{
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			if (serviceApplication.GetType() != typeof(AppManagementServiceApplication))
			{
				throw new NotSupportedException();
			}
			AppManagementServiceProxy appManagementServiceProxy = (AppManagementServiceProxy)base.Farm.GetObject(string.Empty, base.Farm.Id, typeof(AppManagementServiceProxy));
			if (null == appManagementServiceProxy)
			{
				appManagementServiceProxy = new AppManagementServiceProxy(base.Farm);
				appManagementServiceProxy.Update(true);
			}
			AppManagementServiceApplicationProxy appManagementServiceApplicationProxy = appManagementServiceProxy.ApplicationProxies.GetValue<AppManagementServiceApplicationProxy>(name);
			if (appManagementServiceApplicationProxy == null)
			{
				appManagementServiceApplicationProxy = new AppManagementServiceApplicationProxy(name, appManagementServiceProxy, ((AppManagementServiceApplication)serviceApplication).Uri, SPPartitionOptions.UniquePartitionPerSubscription);
			}
			return appManagementServiceApplicationProxy;
		}

		// Token: 0x0602189C RID: 137372 RVA: 0x00BB1794 File Offset: 0x00BAF994
		public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
		{
			if (serviceApplicationType != typeof(AppManagementServiceApplication))
			{
				throw new ArgumentOutOfRangeException("serviceApplicationType");
			}
			return new SPPersistedTypeDescription(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeName", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeDescription", new object[0]));
		}

		// Token: 0x0602189D RID: 137373 RVA: 0x00BB17F0 File Offset: 0x00BAF9F0
		public Type[] GetApplicationTypes()
		{
			return new Type[] { typeof(AppManagementServiceApplication) };
		}

		// Token: 0x0602189E RID: 137374 RVA: 0x00BB1812 File Offset: 0x00BAFA12
		public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
		{
			if (serviceApplicationType == null)
			{
				throw new ArgumentNullException("serviceApplicationType");
			}
			if (serviceApplicationType != typeof(AppManagementServiceApplication))
			{
				throw new NotSupportedException();
			}
			return new SPAdministrationLink("/_admin/newappmngserviceapp.aspx");
		}

		// Token: 0x0602189F RID: 137375 RVA: 0x00BB184C File Offset: 0x00BAFA4C
		public override void Update()
		{
			base.Update();
			if (null == base.JobDefinitions.GetValue<SPLicenseRenewalJobDefinition>("job-spapp-licenserenewal"))
			{
				try
				{
					this.CreateLicenseRenewalTimerJob();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1414106U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "License renewal job creation failed: {0}", new object[] { ex.Message });
					throw;
				}
			}
		}

		// Token: 0x060218A0 RID: 137376 RVA: 0x00BB18BC File Offset: 0x00BAFABC
		public override void Delete()
		{
			ULS.SendTraceTag(1414107U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementService::Delete()");
			this.DeleteLicenseRenewalTimerJob();
			base.Delete();
			ULS.SendTraceTag(1414108U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Exiting AppManagementService::Delete()");
		}

		// Token: 0x060218A1 RID: 137377 RVA: 0x00BB18F8 File Offset: 0x00BAFAF8
		private void CreateLicenseRenewalTimerJob()
		{
			ULS.SendTraceTag(1414109U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "License renewal job is being created.");
			new SPLicenseRenewalJobDefinition("job-spapp-licenserenewal", this)
			{
				Schedule = SPSchedule.FromString("hourly between 0 and 59")
			}.Update(true);
			ULS.SendTraceTag(1414110U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Created and scheduled license renewal timer job.");
			ULS.SendTraceTag(1414111U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Warning: Although the license renewal timer job is created, it will not function until some service application is created.");
		}

		// Token: 0x060218A2 RID: 137378 RVA: 0x00BB196C File Offset: 0x00BAFB6C
		private void DeleteLicenseRenewalTimerJob()
		{
			ULS.SendTraceTag(1414112U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Begin usage deleting license renewal timer job.");
			SPLicenseRenewalJobDefinition value = base.JobDefinitions.GetValue<SPLicenseRenewalJobDefinition>("job-spapp-licenserenewal");
			if (null != value)
			{
				ULS.SendTraceTag(1414113U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleting license renewal timer job.");
				value.Delete();
				ULS.SendTraceTag(1414114U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleted license renewal timer job.");
			}
		}

		// Token: 0x1700A8BE RID: 43198
		// (get) Token: 0x060218A3 RID: 137379 RVA: 0x00BB19DB File Offset: 0x00BAFBDB
		// (set) Token: 0x060218A4 RID: 137380 RVA: 0x00BB19E4 File Offset: 0x00BAFBE4
		internal string AppDomain
		{
			get
			{
				return this.m_appDomain;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_appDomain = value;
					ULS.SendTraceTag(1976153U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app domain has been removed.");
					return;
				}
				this.m_appDomain = SPUtility.ValidateDomainName(value, 64);
				ULS.SendTraceTag(1976154U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app app domain has been set to {0}", new object[] { this.m_appDomain });
			}
		}

		// Token: 0x1700A8BF RID: 43199
		// (get) Token: 0x060218A5 RID: 137381 RVA: 0x00BB1A4C File Offset: 0x00BAFC4C
		internal AppDeniedEndpointsHelper AppDeniedEndpoints
		{
			get
			{
				if (this.m_appDeniedEndpoints == null)
				{
					this.m_appDeniedEndpoints = new List<string>();
				}
				if (this.m_appDeniedEndpointsHelper == null)
				{
					this.m_appDeniedEndpointsHelper = new AppDeniedEndpointsHelper(this.m_appDeniedEndpoints);
				}
				return this.m_appDeniedEndpointsHelper;
			}
		}

		// Token: 0x1700A8C0 RID: 43200
		// (get) Token: 0x060218A6 RID: 137382 RVA: 0x00BB1A80 File Offset: 0x00BAFC80
		internal static AppManagementService Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					return null;
				}
				return local.Services.GetValue<AppManagementService>();
			}
		}

		// Token: 0x1700A8C1 RID: 43201
		// (get) Token: 0x060218A7 RID: 137383 RVA: 0x00BB1AAC File Offset: 0x00BAFCAC
		internal static AppManagementService LocalOrThrow
		{
			get
			{
				AppManagementService local = AppManagementService.Local;
				if (null == local)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(1976155U, ULSCat.msoulscat_WSS_AppManagement, "AppManagementServiceNotAvailable", new object[0]);
				}
				return local;
			}
		}

		// Token: 0x060218A8 RID: 137384 RVA: 0x00BB1AE4 File Offset: 0x00BAFCE4
		internal static bool DoesAppDeniedEndPointExist(string endpoint)
		{
			AppManagementService localOrThrow = AppManagementService.LocalOrThrow;
			AppDeniedEndpointsHelper appDeniedEndpoints = localOrThrow.AppDeniedEndpoints;
			return appDeniedEndpoints.Contains(endpoint);
		}

		// Token: 0x0401B07E RID: 110718
		[Persisted]
		private string m_appDomain;

		// Token: 0x0401B07F RID: 110719
		[Persisted]
		private List<string> m_appDeniedEndpoints;

		// Token: 0x0401B080 RID: 110720
		private AppDeniedEndpointsHelper m_appDeniedEndpointsHelper;
	}
}
