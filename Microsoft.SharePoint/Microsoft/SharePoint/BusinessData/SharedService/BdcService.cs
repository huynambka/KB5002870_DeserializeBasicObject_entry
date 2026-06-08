using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200386C RID: 14444
	[Guid("443AA960-2F46-46b9-836F-BED134269E3E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class BdcService : SPIisWebService, IServiceAdministration
	{
		// Token: 0x06021570 RID: 136560 RVA: 0x00B965F9 File Offset: 0x00B947F9
		public BdcService()
		{
		}

		// Token: 0x06021571 RID: 136561 RVA: 0x00B96601 File Offset: 0x00B94801
		internal BdcService(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06021572 RID: 136562 RVA: 0x00B9660A File Offset: 0x00B9480A
		internal BdcService(string name, SPFarm farm)
			: base(farm)
		{
			this.Name = name;
		}

		// Token: 0x06021573 RID: 136563 RVA: 0x00B9661A File Offset: 0x00B9481A
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			PersistedLoadControllerThrottleData.EnsureDefaultThrottleData(base.Farm);
		}

		// Token: 0x06021574 RID: 136564 RVA: 0x00B96630 File Offset: 0x00B94830
		public AdministrationMetadataCatalog GetAdministrationMetadataCatalog(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			BdcServiceApplicationProxy bdcServiceApplicationProxy = (BdcServiceApplicationProxy)serviceContext.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
			if (bdcServiceApplicationProxy != null)
			{
				return bdcServiceApplicationProxy.GetCatalogPairForSubscriber(serviceContext.SiteSubscriptionId).Second;
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_NoDefaultProxy"));
		}

		// Token: 0x06021575 RID: 136565 RVA: 0x00B966A0 File Offset: 0x00B948A0
		public DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			BdcServiceApplicationProxy bdcServiceApplicationProxy = (BdcServiceApplicationProxy)serviceContext.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
			if (bdcServiceApplicationProxy != null)
			{
				return bdcServiceApplicationProxy.GetCatalogPairForSubscriber(serviceContext.SiteSubscriptionId).First;
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_NoDefaultProxy"));
		}

		// Token: 0x06021576 RID: 136566 RVA: 0x00B96710 File Offset: 0x00B94910
		public DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog(Guid partitionId, BdcServiceApplicationProxy serviceApplicationProxy)
		{
			if (SPServiceContext.Current == null)
			{
				return serviceApplicationProxy.GetCatalogPairForPartition(partitionId).First;
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_CannotOverrideServiceContext"));
		}

		// Token: 0x06021577 RID: 136567 RVA: 0x00B96750 File Offset: 0x00B94950
		private static SPServiceApplicationCollection GetServiceApplications()
		{
			BdcService value = SPFarm.Local.Services.GetValue<BdcService>();
			if (!(value == null))
			{
				return value.Applications;
			}
			return null;
		}

		// Token: 0x06021578 RID: 136568 RVA: 0x00B96780 File Offset: 0x00B94980
		internal static void GrantApplicationPoolAccess(SPDatabase database)
		{
			if (database == null)
			{
				return;
			}
			try
			{
				Version version;
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				SPDatabase.GetSqlVersion(database.SqlSession, out version, out flag, out flag2, out flag3, out flag4);
				if (flag3)
				{
					ULS.SendTraceTag(6911115U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Skip Azure DB: " + database.Name);
					return;
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(6911116U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot check DB version: " + database.Name);
				return;
			}
			SPServiceApplicationCollection serviceApplications = BdcService.GetServiceApplications();
			if (serviceApplications != null)
			{
				foreach (SPServiceApplication spserviceApplication in serviceApplications)
				{
					BdcServiceApplication bdcServiceApplication = spserviceApplication as BdcServiceApplication;
					if (bdcServiceApplication == null)
					{
						ULS.SendTraceTag(6358234U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Service application with name '{0}' and type '{1}' is not a BdcServiceApplication.", new object[]
						{
							spserviceApplication.Name,
							spserviceApplication.GetType().FullName
						});
					}
					else
					{
						SPIisWebServiceApplicationPool applicationPool = bdcServiceApplication.ApplicationPool;
						SecurityIdentifier securityIdentifier = applicationPool.GetSecurityIdentifier();
						database.GrantAccess(securityIdentifier, "SPDataAccess");
						string text = string.Format(CultureInfo.InvariantCulture, "Granted data access permission to DB {0} for identifier {1}.", new object[]
						{
							database.Name,
							securityIdentifier.Translate(typeof(NTAccount)).ToString()
						});
						ULS.SendTraceTag(6358235U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text);
					}
				}
				return;
			}
			ULS.SendTraceTag(6358233U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No BdcServiceApplications ...");
		}

		// Token: 0x1700A866 RID: 43110
		// (get) Token: 0x06021579 RID: 136569 RVA: 0x00B96928 File Offset: 0x00B94B28
		public override string TypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeName");
			}
		}

		// Token: 0x1700A867 RID: 43111
		// (get) Token: 0x0602157A RID: 136570 RVA: 0x00B96939 File Offset: 0x00B94B39
		public override string Description
		{
			get
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_Description");
			}
		}

		// Token: 0x0602157B RID: 136571 RVA: 0x00B9694C File Offset: 0x00B94B4C
		public Type[] GetApplicationTypes()
		{
			return new Type[] { typeof(BdcServiceApplication) };
		}

		// Token: 0x0602157C RID: 136572 RVA: 0x00B9696E File Offset: 0x00B94B6E
		public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
		{
			if (serviceApplicationType != typeof(BdcServiceApplication))
			{
				throw new NotSupportedException();
			}
			return new SPPersistedTypeDescription(Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeName"), Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeDescription"));
		}

		// Token: 0x0602157D RID: 136573 RVA: 0x00B969AB File Offset: 0x00B94BAB
		public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
		{
			if (provisioningContext == null)
			{
				throw new ArgumentNullException("provisioningContext");
			}
			if (serviceApplicationType != typeof(BdcServiceApplication))
			{
				throw new NotSupportedException();
			}
			return this.CreateApplication(name, serviceApplicationType, provisioningContext.IisWebServiceApplicationPool);
		}

		// Token: 0x0602157E RID: 136574 RVA: 0x00B969E4 File Offset: 0x00B94BE4
		public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPIisWebServiceApplicationPool applicationPool)
		{
			if (applicationPool == null)
			{
				throw new ArgumentNullException("applicationPool");
			}
			if (serviceApplicationType != typeof(BdcServiceApplication))
			{
				throw new NotSupportedException();
			}
			BdcServiceApplication bdcServiceApplication = base.Farm.GetObject(name, base.Id, serviceApplicationType) as BdcServiceApplication;
			if (bdcServiceApplication == null)
			{
				SPDatabaseParameters spdatabaseParameters = SPDatabaseParameters.CreateParameters("Bdc_Service_DB", SPDatabaseParameterOptions.GenerateUniqueName);
				bdcServiceApplication = BdcServiceApplication.Create(name, this, spdatabaseParameters, false, applicationPool);
			}
			return bdcServiceApplication;
		}

		// Token: 0x0602157F RID: 136575 RVA: 0x00B96A58 File Offset: 0x00B94C58
		public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
		{
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			if (serviceApplication.GetType() != typeof(BdcServiceApplication))
			{
				throw new NotSupportedException();
			}
			BdcServiceProxy bdcServiceProxy = (BdcServiceProxy)base.Farm.GetObject(string.Empty, base.Farm.Id, typeof(BdcServiceProxy));
			if (null == bdcServiceProxy)
			{
				bdcServiceProxy = new BdcServiceProxy(base.Farm);
				bdcServiceProxy.Update(true);
			}
			BdcServiceApplicationProxy bdcServiceApplicationProxy = bdcServiceProxy.ApplicationProxies.GetValue<BdcServiceApplicationProxy>(name);
			if (bdcServiceApplicationProxy == null)
			{
				bdcServiceApplicationProxy = new BdcServiceApplicationProxy(name, bdcServiceProxy, ((BdcServiceApplication)serviceApplication).Uri, SPPartitionOptions.UnPartitioned);
			}
			return bdcServiceApplicationProxy;
		}

		// Token: 0x06021580 RID: 136576 RVA: 0x00B96B08 File Offset: 0x00B94D08
		public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
		{
			if (serviceApplicationType == null)
			{
				throw new ArgumentNullException("serviceApplicationType");
			}
			if (serviceApplicationType != typeof(BdcServiceApplication))
			{
				throw new NotSupportedException();
			}
			return new SPAdministrationLink("/_admin/bdc/managebdcserviceapp.aspx?scenarioid=bdcservice");
		}
	}
}
