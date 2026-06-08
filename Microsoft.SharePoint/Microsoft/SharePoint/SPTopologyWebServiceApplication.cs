using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B82 RID: 2946
	[Guid("2BE74868-FC36-4f20-9E03-D886DEDC8574")]
	[ServiceBehavior]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPTopologyWebServiceApplication : SPIisWebServiceApplication, ITopologyWebServiceApplication
	{
		// Token: 0x06007D23 RID: 32035 RVA: 0x00394933 File Offset: 0x00392B33
		public SPTopologyWebServiceApplication()
		{
		}

		// Token: 0x06007D24 RID: 32036 RVA: 0x0039493B File Offset: 0x00392B3B
		internal SPTopologyWebServiceApplication(SPTopologyWebService service, SPIisWebServiceApplicationPool applicationPool)
			: base("Topology", service, applicationPool)
		{
		}

		// Token: 0x17002468 RID: 9320
		// (get) Token: 0x06007D25 RID: 32037 RVA: 0x0039494A File Offset: 0x00392B4A
		public override string DisplayName
		{
			get
			{
				return this.TypeName;
			}
		}

		// Token: 0x17002469 RID: 9321
		// (get) Token: 0x06007D26 RID: 32038 RVA: 0x00394952 File Offset: 0x00392B52
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("TopologyServiceApplicationTypeName", new object[0]);
			}
		}

		// Token: 0x1700246A RID: 9322
		// (get) Token: 0x06007D27 RID: 32039 RVA: 0x00394964 File Offset: 0x00392B64
		protected override string InstallPath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("WebServices\\Topology");
			}
		}

		// Token: 0x1700246B RID: 9323
		// (get) Token: 0x06007D28 RID: 32040 RVA: 0x00394970 File Offset: 0x00392B70
		protected override string VirtualPath
		{
			get
			{
				return "topology.svc";
			}
		}

		// Token: 0x1700246C RID: 9324
		// (get) Token: 0x06007D29 RID: 32041 RVA: 0x00394977 File Offset: 0x00392B77
		public override Guid ApplicationClassId
		{
			get
			{
				return new Guid("ECE729DB-E3D3-4e91-B225-E27B050BF5ED");
			}
		}

		// Token: 0x1700246D RID: 9325
		// (get) Token: 0x06007D2A RID: 32042 RVA: 0x00394983 File Offset: 0x00392B83
		public override Version ApplicationVersion
		{
			get
			{
				return new Version("1.0.0.0");
			}
		}

		// Token: 0x1700246E RID: 9326
		// (get) Token: 0x06007D2B RID: 32043 RVA: 0x00394990 File Offset: 0x00392B90
		public override Uri Uri
		{
			get
			{
				Uri uri = this.StaticUri;
				if (null == uri)
				{
					uri = this.GetDynamicUri();
				}
				return uri;
			}
		}

		// Token: 0x1700246F RID: 9327
		// (get) Token: 0x06007D2C RID: 32044 RVA: 0x003949B5 File Offset: 0x00392BB5
		// (set) Token: 0x06007D2D RID: 32045 RVA: 0x003949BD File Offset: 0x00392BBD
		internal Uri StaticUri
		{
			get
			{
				return this.m_StaticUri;
			}
			set
			{
				this.m_StaticUri = value;
			}
		}

		// Token: 0x17002470 RID: 9328
		// (get) Token: 0x06007D2E RID: 32046 RVA: 0x003949C6 File Offset: 0x00392BC6
		internal override string IisApplicationName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x06007D2F RID: 32047 RVA: 0x003949D0 File Offset: 0x00392BD0
		public ReadOnlyCollection<Uri> GetEndPoints(Guid serviceId)
		{
			this.LogTopologyServiceApplicationUsage("GetEndPoints");
			if (serviceId.Equals(Guid.Empty))
			{
				throw new ArgumentNullException("serviceId");
			}
			ReadOnlyCollection<Uri> readOnlyCollection;
			try
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new FaultException<SPTopologyWebServiceApplicationFault>(new SPTopologyWebServiceApplicationFault(SPResource.GetString("NoFarmObject", new object[0])));
				}
				ISharedServiceApplication sharedServiceApplication = local.GetObject(serviceId) as ISharedServiceApplication;
				if (sharedServiceApplication == null)
				{
					throw new FaultException<SPTopologyWebServiceApplicationFault>(new SPTopologyWebServiceApplicationFault(SPResource.GetString("TopologyRequestedApplicationNotFound", new object[0])));
				}
				IServiceEndpoint defaultEndpoint = sharedServiceApplication.DefaultEndpoint;
				if (defaultEndpoint == null)
				{
					throw new FaultException<SPTopologyWebServiceApplicationFault>(new SPTopologyWebServiceApplicationFault(SPResource.GetString("TopologyRequestedEndpointNotFound", new object[0])));
				}
				List<Uri> list = new List<Uri>(defaultEndpoint.ListenUris);
				readOnlyCollection = new ReadOnlyCollection<Uri>(list);
			}
			catch (Exception ex)
			{
				if (ex is FaultException<SPTopologyWebServiceApplicationFault>)
				{
					throw;
				}
				ULSEvent.eventWSS_TopologyService_GetEndpoints_Error.Send(ex.Message);
				throw new FaultException(ex.ToString());
			}
			return readOnlyCollection;
		}

		// Token: 0x06007D30 RID: 32048 RVA: 0x00394AD0 File Offset: 0x00392CD0
		public ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications()
		{
			ReadOnlyCollection<SPSharedServiceApplicationInfo> readOnlyCollection;
			try
			{
				this.LogTopologyServiceApplicationUsage("EnumerateSharedServiceApplications");
				List<SPSharedServiceApplicationInfo> list = new List<SPSharedServiceApplicationInfo>();
				foreach (SPService spservice in SPFarm.Local.Services)
				{
					foreach (SPServiceApplication spserviceApplication in spservice.Applications)
					{
						ISharedServiceApplication sharedServiceApplication = spserviceApplication as ISharedServiceApplication;
						if (sharedServiceApplication != null && sharedServiceApplication.Shared && !sharedServiceApplication.GetType().Equals(typeof(SPTopologyWebServiceApplication)))
						{
							list.Add(new SPSharedServiceApplicationInfo(sharedServiceApplication));
						}
					}
				}
				readOnlyCollection = new ReadOnlyCollection<SPSharedServiceApplicationInfo>(list);
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSS_TopologyService_EnumerateSharedServiceApplications_Error.Send(ex.Message);
				throw new FaultException(ex.ToString());
			}
			return readOnlyCollection;
		}

		// Token: 0x06007D31 RID: 32049 RVA: 0x00394BD8 File Offset: 0x00392DD8
		public override void Unprovision(bool deleteData)
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted", new object[0]));
		}

		// Token: 0x06007D32 RID: 32050 RVA: 0x00394BEF File Offset: 0x00392DEF
		public override void Delete()
		{
			throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted", new object[0]));
		}

		// Token: 0x06007D33 RID: 32051 RVA: 0x00394C08 File Offset: 0x00392E08
		public override bool IsConnected(SPServiceApplicationProxy proxy)
		{
			SPTopologyWebServiceApplicationProxy sptopologyWebServiceApplicationProxy = proxy as SPTopologyWebServiceApplicationProxy;
			if (null == sptopologyWebServiceApplicationProxy)
			{
				return false;
			}
			bool flag = false;
			Uri serviceEndpointUri = sptopologyWebServiceApplicationProxy.ServiceEndpointUri;
			foreach (IServiceEndpoint serviceEndpoint in this.Endpoints)
			{
				SPIisWebServiceEndpoint spiisWebServiceEndpoint = (SPIisWebServiceEndpoint)serviceEndpoint;
				foreach (Uri uri in spiisWebServiceEndpoint.ListenUris)
				{
					if (uri == serviceEndpointUri)
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x17002471 RID: 9329
		// (get) Token: 0x06007D34 RID: 32052 RVA: 0x00394CC0 File Offset: 0x00392EC0
		internal static SPTopologyWebServiceApplication LocalOrThrow
		{
			get
			{
				SPTopologyWebService value = SPFarm.LocalOrThrow.Services.GetValue<SPTopologyWebService>(SPConstants.DefaultLocalObjectName);
				if (null == value)
				{
					throw new InvalidOperationException(SPResource.GetString("TopologyServiceNotFound", new object[0]));
				}
				SPTopologyWebServiceApplication value2 = value.Applications.GetValue<SPTopologyWebServiceApplication>("Topology");
				if (null == value2)
				{
					throw new InvalidOperationException(SPResource.GetString("TopologyServiceApplicationNotFound", new object[0]));
				}
				return value2;
			}
		}

		// Token: 0x06007D35 RID: 32053 RVA: 0x00394D34 File Offset: 0x00392F34
		internal static SPTopologyWebServiceApplication EnsureDefaultApplication()
		{
			ULS.SendTraceTag(862746488U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the topology web service application");
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPTopologyWebService value = local.Services.GetValue<SPTopologyWebService>();
			if (null == value)
			{
				throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceObject", new object[0]));
			}
			SPTopologyWebServiceApplication sptopologyWebServiceApplication = value.Applications.GetValue<SPTopologyWebServiceApplication>("Topology");
			if (null == sptopologyWebServiceApplication)
			{
				SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.EnsureSystemDefault();
				sptopologyWebServiceApplication = new SPTopologyWebServiceApplication(value, spiisWebServiceApplicationPool);
				sptopologyWebServiceApplication.Update(true);
				sptopologyWebServiceApplication.AddServiceEndpoint(string.Empty, SPIisWebServiceBindingType.Https, string.Empty);
				ULS.SendTraceTag(862746489U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the topology web service application");
			}
			else
			{
				ULS.SendTraceTag(862746490U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The topology web service application is already created");
			}
			if (sptopologyWebServiceApplication.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(1651341111U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Begin provisioning the topology web service application");
				sptopologyWebServiceApplication.Provision();
				ULS.SendTraceTag(1651341112U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the topology web service application");
			}
			else
			{
				ULS.SendTraceTag(1651341113U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The topology web service application is already provisioned");
			}
			return sptopologyWebServiceApplication;
		}

		// Token: 0x06007D36 RID: 32054 RVA: 0x00394E6C File Offset: 0x0039306C
		private Uri GetDynamicUri()
		{
			Uri uri = null;
			SPTopologyWebService sptopologyWebService = base.Parent as SPTopologyWebService;
			if (null == sptopologyWebService)
			{
				throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceObject", new object[0]));
			}
			foreach (SPServiceInstance spserviceInstance in sptopologyWebService.Instances)
			{
				if (spserviceInstance.Status == SPObjectStatus.Online)
				{
					SPTopologyWebServiceInstance sptopologyWebServiceInstance = spserviceInstance as SPTopologyWebServiceInstance;
					if (!(sptopologyWebServiceInstance != null))
					{
						break;
					}
					SPIisWebServiceEndpoint defaultEndpoint = this.DefaultEndpoint;
					if (defaultEndpoint != null)
					{
						uri = defaultEndpoint.GetEndpointUri(sptopologyWebServiceInstance);
						break;
					}
					break;
				}
			}
			if (null == uri)
			{
				ULS.SendTraceTag(862746672U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No servers are actively running the Topology service. Cannot build the Uri");
				throw new SPException(SPResource.GetString("NoTopologyServiceObject", new object[0]));
			}
			return uri;
		}

		// Token: 0x06007D37 RID: 32055 RVA: 0x00394F50 File Offset: 0x00393150
		private void LogTopologyServiceApplicationUsage(string methodName)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (!(null == local) && local.LoggingEnabled)
				{
					local.LogUsage(new SPFeatureUsageEntry
					{
						FarmId = SPFarm.Local.Id,
						TimestampUtc = DateTime.UtcNow,
						CorrelationId = Guid.Empty,
						MachineName = SPServer.Local.Name,
						SiteUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}", new object[] { this.Uri, methodName }),
						FeatureId = base.GetType().GUID,
						FeatureName = base.GetType().FullName
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1681158966U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Usage logging for the Application Discovery and Load Balancer Service Application failed with an exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x04004667 RID: 18023
		internal const string DefaultLocalObjectName = "Topology";

		// Token: 0x04004668 RID: 18024
		[Persisted]
		private Uri m_StaticUri;
	}
}
