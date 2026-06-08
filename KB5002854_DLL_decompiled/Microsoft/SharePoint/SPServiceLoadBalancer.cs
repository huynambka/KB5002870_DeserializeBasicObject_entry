using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServiceLoadBalancer : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_Id;

	[Persisted]
	private Guid m_ConnectedServiceApplicationId;

	[Persisted]
	private Uri m_Uri;

	private bool m_Initialized;

	private long m_ConnectedServiceApplicationVersion;

	private object m_WriterLock = new object();

	protected Uri Uri => m_Uri;

	protected virtual IEnumerable<Uri> EndpointAddresses
	{
		get
		{
			if (Guid.Empty == m_ConnectedServiceApplicationId)
			{
				throw new InvalidOperationException(SPResource.GetString("ConnectedApplicationUnavailable"));
			}
			SPConnectedServiceApplication connectedApp = SPFarm.Local.GetObject(m_ConnectedServiceApplicationId) as SPConnectedServiceApplication;
			if (null == connectedApp)
			{
				throw new InvalidOperationException(SPResource.GetString("ConnectedApplicationUnavailable"));
			}
			foreach (Uri applicationAddress in connectedApp.ApplicationAddresses)
			{
				yield return applicationAddress;
			}
		}
	}

	protected virtual bool Provisioned => Guid.Empty != m_ConnectedServiceApplicationId;

	internal Guid Id => m_Id;

	public SPServiceLoadBalancer()
	{
	}

	protected SPServiceLoadBalancer(Uri serviceUri)
	{
		if (null == serviceUri)
		{
			throw new ArgumentNullException("serviceUri");
		}
		m_Id = Guid.NewGuid();
		m_Uri = new Uri(serviceUri.ToString());
	}

	internal SPServiceLoadBalancer(Uri serviceUri, Guid connectedServiceApplicationId)
		: this(serviceUri)
	{
		if (Guid.Empty == connectedServiceApplicationId)
		{
			throw new ArgumentNullException("connectedServiceApplicationId");
		}
		m_ConnectedServiceApplicationId = connectedServiceApplicationId;
	}

	public abstract SPServiceLoadBalancerContext BeginOperation();

	public virtual void Provision()
	{
		if (null == Uri)
		{
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(862745953u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning load balancer for service uri - {0}", Uri.ToString());
		if (Guid.Empty != m_ConnectedServiceApplicationId)
		{
			ULS.SendTraceTag(862745965u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The load balancer is already provisioned, skipping this step");
			return;
		}
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			ULS.SendTraceTag(862745966u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Local is null.");
			throw new InvalidOperationException();
		}
		SPLoadBalancedUri serviceLoadBalancerUri = null;
		if (!SPLoadBalancedUri.TryCreate(Uri, out serviceLoadBalancerUri))
		{
			ULS.SendTraceTag(862746164u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The specified service uri cannot be load balanced by the default LoadBalancer. Uri: '{0}'", Uri);
			throw new InvalidOperationException(SPResource.GetString("InvalidUriFormatForDefaultLoadBalancer"));
		}
		SPTopologyWebServiceProxy value = local.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
		if (null == value)
		{
			ULS.SendTraceTag(862746480u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTopologyWebServiceProxy is not installed on the local farm");
			throw new InvalidOperationException();
		}
		SPTopologyWebServiceApplicationProxy sPTopologyWebServiceApplicationProxy = value.ApplicationProxies.GetValue<SPTopologyWebServiceApplicationProxy>(serviceLoadBalancerUri.TopologyId.ToString());
		if (null == sPTopologyWebServiceApplicationProxy)
		{
			ULS.SendTraceTag(862746481u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating topology application proxy for service {0}", serviceLoadBalancerUri.TopologyServiceUri);
			sPTopologyWebServiceApplicationProxy = new SPTopologyWebServiceApplicationProxy(serviceLoadBalancerUri.TopologyId.ToString(), value, serviceLoadBalancerUri);
			value.ApplicationProxies.Ensure(sPTopologyWebServiceApplicationProxy);
			sPTopologyWebServiceApplicationProxy.Provision();
		}
		ULS.SendTraceTag(862746482u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating connected application for service id {0}", serviceLoadBalancerUri.ApplicationId.ToString());
		SPConnectedServiceApplicationCollection sPConnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(sPTopologyWebServiceApplicationProxy);
		SPConnectedServiceApplication newObj = new SPConnectedServiceApplication(GenerateConnectedApplicationName(serviceLoadBalancerUri.ApplicationId, m_Id), serviceLoadBalancerUri.ApplicationId, sPTopologyWebServiceApplicationProxy);
		newObj = sPConnectedServiceApplicationCollection.Ensure(newObj);
		m_ConnectedServiceApplicationId = newObj.Id;
		try
		{
			ReadOnlyCollection<Uri> endPoints = sPTopologyWebServiceApplicationProxy.GetEndPoints(serviceLoadBalancerUri.ApplicationId);
			newObj.UpdateAddresses(endPoints);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(862746484u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The load balancer for service uri - {0} / connected application {1} was not properly initialized. There will be delay in loading addresses for this service. Exception thrown was {2}", Uri.ToString(), newObj.Id, ex.ToString());
			newObj.UpdateAddressesState(SPConnectedServiceApplicationAddressesState.UpdateFailed);
		}
		ULS.SendTraceTag(862746485u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned load balancer for service uri - {0}", Uri.ToString());
	}

	public virtual void Unprovision()
	{
		if (Guid.Empty == m_ConnectedServiceApplicationId)
		{
			ULS.SendTraceTag(862746486u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The load balancer is not provisioned, so cannot unprovision it");
			return;
		}
		SPConnectedServiceApplication sPConnectedServiceApplication = SPFarm.Local.GetObject(m_ConnectedServiceApplicationId) as SPConnectedServiceApplication;
		if (null != sPConnectedServiceApplication)
		{
			sPConnectedServiceApplication.Delete();
		}
		m_ConnectedServiceApplicationId = Guid.Empty;
	}

	protected virtual void OnEndpointAddressesChanged(object sender, EventArgs e)
	{
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		if (m_Initialized)
		{
			return;
		}
		lock (m_WriterLock)
		{
			if (!m_Initialized)
			{
				LoadBalancerRefreshTimerCallback();
				SPLoadBalancerRefreshTimer.EnsureLoadBalancerCallbackRegistered(this);
				m_Initialized = true;
			}
		}
	}

	internal void LoadBalancerRefreshTimerCallback()
	{
		if (!Provisioned)
		{
			return;
		}
		SPConnectedServiceApplication sPConnectedServiceApplication = null;
		SPFarm local = SPFarm.Local;
		if (null != local)
		{
			sPConnectedServiceApplication = local.GetObject(m_ConnectedServiceApplicationId) as SPConnectedServiceApplication;
		}
		if (!(null != sPConnectedServiceApplication) || sPConnectedServiceApplication.Version == m_ConnectedServiceApplicationVersion)
		{
			return;
		}
		lock (m_WriterLock)
		{
			if (sPConnectedServiceApplication.Version != m_ConnectedServiceApplicationVersion)
			{
				OnEndpointAddressesChanged(this, new EventArgs());
				m_ConnectedServiceApplicationVersion = sPConnectedServiceApplication.Version;
			}
		}
	}

	private string GenerateConnectedApplicationName(Guid applicationId, Guid loadBalancerId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			applicationId.ToString(),
			loadBalancerId.ToString()
		});
	}
}
