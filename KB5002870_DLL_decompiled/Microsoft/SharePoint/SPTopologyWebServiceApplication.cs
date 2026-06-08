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

namespace Microsoft.SharePoint;

[Guid("2BE74868-FC36-4f20-9E03-D886DEDC8574")]
[ServiceBehavior]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTopologyWebServiceApplication : SPIisWebServiceApplication, ITopologyWebServiceApplication
{
	internal const string DefaultLocalObjectName = "Topology";

	[Persisted]
	private Uri m_StaticUri;

	public override string DisplayName => TypeName;

	public override string TypeName => SPResource.GetString("TopologyServiceApplicationTypeName");

	protected override string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\Topology");

	protected override string VirtualPath => "topology.svc";

	public override Guid ApplicationClassId => new Guid("ECE729DB-E3D3-4e91-B225-E27B050BF5ED");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override Uri Uri
	{
		get
		{
			Uri uri = StaticUri;
			if (null == uri)
			{
				uri = GetDynamicUri();
			}
			return uri;
		}
	}

	internal Uri StaticUri
	{
		get
		{
			return m_StaticUri;
		}
		set
		{
			m_StaticUri = value;
		}
	}

	internal override string IisApplicationName => Name;

	internal static SPTopologyWebServiceApplication LocalOrThrow
	{
		get
		{
			SPTopologyWebService value = SPFarm.LocalOrThrow.Services.GetValue<SPTopologyWebService>(SPConstants.DefaultLocalObjectName);
			if (null == value)
			{
				throw new InvalidOperationException(SPResource.GetString("TopologyServiceNotFound"));
			}
			SPTopologyWebServiceApplication value2 = value.Applications.GetValue<SPTopologyWebServiceApplication>("Topology");
			if (null == value2)
			{
				throw new InvalidOperationException(SPResource.GetString("TopologyServiceApplicationNotFound"));
			}
			return value2;
		}
	}

	public SPTopologyWebServiceApplication()
	{
	}

	internal SPTopologyWebServiceApplication(SPTopologyWebService service, SPIisWebServiceApplicationPool applicationPool)
		: base("Topology", service, applicationPool)
	{
	}

	public ReadOnlyCollection<Uri> GetEndPoints(Guid serviceId)
	{
		LogTopologyServiceApplicationUsage("GetEndPoints");
		if (serviceId.Equals(Guid.Empty))
		{
			throw new ArgumentNullException("serviceId");
		}
		try
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new FaultException<SPTopologyWebServiceApplicationFault>(new SPTopologyWebServiceApplicationFault(SPResource.GetString("NoFarmObject")));
			}
			if (!(local.GetObject(serviceId) is ISharedServiceApplication { DefaultEndpoint: var defaultEndpoint }))
			{
				throw new FaultException<SPTopologyWebServiceApplicationFault>(new SPTopologyWebServiceApplicationFault(SPResource.GetString("TopologyRequestedApplicationNotFound")));
			}
			if (defaultEndpoint == null)
			{
				throw new FaultException<SPTopologyWebServiceApplicationFault>(new SPTopologyWebServiceApplicationFault(SPResource.GetString("TopologyRequestedEndpointNotFound")));
			}
			List<Uri> list = new List<Uri>(defaultEndpoint.ListenUris);
			return new ReadOnlyCollection<Uri>(list);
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
	}

	public ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications()
	{
		try
		{
			LogTopologyServiceApplicationUsage("EnumerateSharedServiceApplications");
			List<SPSharedServiceApplicationInfo> list = new List<SPSharedServiceApplicationInfo>();
			foreach (SPService service in SPFarm.Local.Services)
			{
				foreach (SPServiceApplication application in service.Applications)
				{
					if (application is ISharedServiceApplication { Shared: not false } sharedServiceApplication && !sharedServiceApplication.GetType().Equals(typeof(SPTopologyWebServiceApplication)))
					{
						list.Add(new SPSharedServiceApplicationInfo(sharedServiceApplication));
					}
				}
			}
			return new ReadOnlyCollection<SPSharedServiceApplicationInfo>(list);
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSS_TopologyService_EnumerateSharedServiceApplications_Error.Send(ex.Message);
			throw new FaultException(ex.ToString());
		}
	}

	public override void Unprovision(bool deleteData)
	{
		throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted"));
	}

	public override void Delete()
	{
		throw new InvalidOperationException(SPResource.GetString("SystemServiceApplicationCannotBeDeleted"));
	}

	public override bool IsConnected(SPServiceApplicationProxy proxy)
	{
		SPTopologyWebServiceApplicationProxy sPTopologyWebServiceApplicationProxy = proxy as SPTopologyWebServiceApplicationProxy;
		if (null == sPTopologyWebServiceApplicationProxy)
		{
			return false;
		}
		bool result = false;
		Uri serviceEndpointUri = sPTopologyWebServiceApplicationProxy.ServiceEndpointUri;
		foreach (SPIisWebServiceEndpoint endpoint in Endpoints)
		{
			foreach (Uri listenUri in endpoint.ListenUris)
			{
				if (listenUri == serviceEndpointUri)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static SPTopologyWebServiceApplication EnsureDefaultApplication()
	{
		ULS.SendTraceTag(862746488u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the topology web service application");
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
		}
		SPTopologyWebService value = local.Services.GetValue<SPTopologyWebService>();
		if (null == value)
		{
			throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceObject"));
		}
		SPTopologyWebServiceApplication sPTopologyWebServiceApplication = value.Applications.GetValue<SPTopologyWebServiceApplication>("Topology");
		if (null == sPTopologyWebServiceApplication)
		{
			SPIisWebServiceApplicationPool applicationPool = SPIisWebServiceApplicationPool.EnsureSystemDefault();
			sPTopologyWebServiceApplication = new SPTopologyWebServiceApplication(value, applicationPool);
			sPTopologyWebServiceApplication.Update(ensure: true);
			sPTopologyWebServiceApplication.AddServiceEndpoint(string.Empty, SPIisWebServiceBindingType.Https, string.Empty);
			ULS.SendTraceTag(862746489u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully created the topology web service application");
		}
		else
		{
			ULS.SendTraceTag(862746490u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The topology web service application is already created");
		}
		if (sPTopologyWebServiceApplication.Status != SPObjectStatus.Online)
		{
			ULS.SendTraceTag(1651341111u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Begin provisioning the topology web service application");
			sPTopologyWebServiceApplication.Provision();
			ULS.SendTraceTag(1651341112u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the topology web service application");
		}
		else
		{
			ULS.SendTraceTag(1651341113u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The topology web service application is already provisioned");
		}
		return sPTopologyWebServiceApplication;
	}

	private Uri GetDynamicUri()
	{
		Uri uri = null;
		SPTopologyWebService sPTopologyWebService = base.Parent as SPTopologyWebService;
		if (null == sPTopologyWebService)
		{
			throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceObject"));
		}
		foreach (SPServiceInstance instance in sPTopologyWebService.Instances)
		{
			if (instance.Status != SPObjectStatus.Online)
			{
				continue;
			}
			SPTopologyWebServiceInstance sPTopologyWebServiceInstance = instance as SPTopologyWebServiceInstance;
			if (sPTopologyWebServiceInstance != null)
			{
				SPIisWebServiceEndpoint defaultEndpoint = DefaultEndpoint;
				if (defaultEndpoint != null)
				{
					uri = defaultEndpoint.GetEndpointUri(sPTopologyWebServiceInstance);
				}
			}
			break;
		}
		if (null == uri)
		{
			ULS.SendTraceTag(862746672u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No servers are actively running the Topology service. Cannot build the Uri");
			throw new SPException(SPResource.GetString("NoTopologyServiceObject"));
		}
		return uri;
	}

	private void LogTopologyServiceApplicationUsage(string methodName)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (!(null == local) && local.LoggingEnabled)
			{
				SPFeatureUsageEntry sPFeatureUsageEntry = new SPFeatureUsageEntry();
				sPFeatureUsageEntry.FarmId = SPFarm.Local.Id;
				sPFeatureUsageEntry.TimestampUtc = DateTime.UtcNow;
				sPFeatureUsageEntry.CorrelationId = Guid.Empty;
				sPFeatureUsageEntry.MachineName = SPServer.Local.Name;
				sPFeatureUsageEntry.SiteUrl = string.Format(CultureInfo.InvariantCulture, "{0}?{1}", new object[2] { Uri, methodName });
				sPFeatureUsageEntry.FeatureId = GetType().GUID;
				sPFeatureUsageEntry.FeatureName = GetType().FullName;
				local.LogUsage(sPFeatureUsageEntry);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1681158966u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Usage logging for the Application Discovery and Load Balancer Service Application failed with an exception: {0}", ex.ToString());
		}
	}
}
