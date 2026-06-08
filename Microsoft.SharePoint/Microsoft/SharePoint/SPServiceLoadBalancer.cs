using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B4E RID: 2894
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPServiceLoadBalancer : SPAutoSerializingObject
	{
		// Token: 0x06007BC7 RID: 31687 RVA: 0x0038DAAA File Offset: 0x0038BCAA
		public SPServiceLoadBalancer()
		{
		}

		// Token: 0x06007BC8 RID: 31688 RVA: 0x0038DAC0 File Offset: 0x0038BCC0
		protected SPServiceLoadBalancer(Uri serviceUri)
		{
			if (null == serviceUri)
			{
				throw new ArgumentNullException("serviceUri");
			}
			this.m_Id = Guid.NewGuid();
			this.m_Uri = new Uri(serviceUri.ToString());
		}

		// Token: 0x06007BC9 RID: 31689 RVA: 0x0038DB0E File Offset: 0x0038BD0E
		internal SPServiceLoadBalancer(Uri serviceUri, Guid connectedServiceApplicationId)
			: this(serviceUri)
		{
			if (Guid.Empty == connectedServiceApplicationId)
			{
				throw new ArgumentNullException("connectedServiceApplicationId");
			}
			this.m_ConnectedServiceApplicationId = connectedServiceApplicationId;
		}

		// Token: 0x17002400 RID: 9216
		// (get) Token: 0x06007BCA RID: 31690 RVA: 0x0038DB36 File Offset: 0x0038BD36
		protected Uri Uri
		{
			get
			{
				return this.m_Uri;
			}
		}

		// Token: 0x17002401 RID: 9217
		// (get) Token: 0x06007BCB RID: 31691 RVA: 0x0038DD38 File Offset: 0x0038BF38
		protected virtual IEnumerable<Uri> EndpointAddresses
		{
			get
			{
				if (Guid.Empty == this.m_ConnectedServiceApplicationId)
				{
					throw new InvalidOperationException(SPResource.GetString("ConnectedApplicationUnavailable", new object[0]));
				}
				SPConnectedServiceApplication connectedApp = SPFarm.Local.GetObject(this.m_ConnectedServiceApplicationId) as SPConnectedServiceApplication;
				if (null == connectedApp)
				{
					throw new InvalidOperationException(SPResource.GetString("ConnectedApplicationUnavailable", new object[0]));
				}
				foreach (Uri uri in connectedApp.ApplicationAddresses)
				{
					yield return uri;
				}
				yield break;
			}
		}

		// Token: 0x17002402 RID: 9218
		// (get) Token: 0x06007BCC RID: 31692 RVA: 0x0038DD55 File Offset: 0x0038BF55
		protected virtual bool Provisioned
		{
			get
			{
				return Guid.Empty != this.m_ConnectedServiceApplicationId;
			}
		}

		// Token: 0x17002403 RID: 9219
		// (get) Token: 0x06007BCD RID: 31693 RVA: 0x0038DD67 File Offset: 0x0038BF67
		internal Guid Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x06007BCE RID: 31694
		public abstract SPServiceLoadBalancerContext BeginOperation();

		// Token: 0x06007BCF RID: 31695 RVA: 0x0038DD70 File Offset: 0x0038BF70
		public virtual void Provision()
		{
			if (null == this.Uri)
			{
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(862745953U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning load balancer for service uri - {0}", new object[] { this.Uri.ToString() });
			if (Guid.Empty != this.m_ConnectedServiceApplicationId)
			{
				ULS.SendTraceTag(862745965U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The load balancer is already provisioned, skipping this step");
				return;
			}
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(862745966U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFarm.Local is null.");
				throw new InvalidOperationException();
			}
			SPLoadBalancedUri sploadBalancedUri = null;
			if (!SPLoadBalancedUri.TryCreate(this.Uri, out sploadBalancedUri))
			{
				ULS.SendTraceTag(862746164U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The specified service uri cannot be load balanced by the default LoadBalancer. Uri: '{0}'", new object[] { this.Uri });
				throw new InvalidOperationException(SPResource.GetString("InvalidUriFormatForDefaultLoadBalancer", new object[0]));
			}
			SPTopologyWebServiceProxy value = local.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
			if (null == value)
			{
				ULS.SendTraceTag(862746480U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTopologyWebServiceProxy is not installed on the local farm");
				throw new InvalidOperationException();
			}
			SPTopologyWebServiceApplicationProxy sptopologyWebServiceApplicationProxy = value.ApplicationProxies.GetValue<SPTopologyWebServiceApplicationProxy>(sploadBalancedUri.TopologyId.ToString());
			if (null == sptopologyWebServiceApplicationProxy)
			{
				ULS.SendTraceTag(862746481U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating topology application proxy for service {0}", new object[] { sploadBalancedUri.TopologyServiceUri });
				sptopologyWebServiceApplicationProxy = new SPTopologyWebServiceApplicationProxy(sploadBalancedUri.TopologyId.ToString(), value, sploadBalancedUri);
				value.ApplicationProxies.Ensure(sptopologyWebServiceApplicationProxy);
				sptopologyWebServiceApplicationProxy.Provision();
			}
			ULS.SendTraceTag(862746482U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating connected application for service id {0}", new object[] { sploadBalancedUri.ApplicationId.ToString() });
			SPConnectedServiceApplicationCollection spconnectedServiceApplicationCollection = new SPConnectedServiceApplicationCollection(sptopologyWebServiceApplicationProxy);
			SPConnectedServiceApplication spconnectedServiceApplication = new SPConnectedServiceApplication(this.GenerateConnectedApplicationName(sploadBalancedUri.ApplicationId, this.m_Id), sploadBalancedUri.ApplicationId, sptopologyWebServiceApplicationProxy);
			spconnectedServiceApplication = spconnectedServiceApplicationCollection.Ensure(spconnectedServiceApplication);
			this.m_ConnectedServiceApplicationId = spconnectedServiceApplication.Id;
			try
			{
				ReadOnlyCollection<Uri> endPoints = sptopologyWebServiceApplicationProxy.GetEndPoints(sploadBalancedUri.ApplicationId);
				spconnectedServiceApplication.UpdateAddresses(endPoints);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(862746484U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The load balancer for service uri - {0} / connected application {1} was not properly initialized. There will be delay in loading addresses for this service. Exception thrown was {2}", new object[]
				{
					this.Uri.ToString(),
					spconnectedServiceApplication.Id,
					ex.ToString()
				});
				spconnectedServiceApplication.UpdateAddressesState(SPConnectedServiceApplicationAddressesState.UpdateFailed);
			}
			ULS.SendTraceTag(862746485U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned load balancer for service uri - {0}", new object[] { this.Uri.ToString() });
		}

		// Token: 0x06007BD0 RID: 31696 RVA: 0x0038E048 File Offset: 0x0038C248
		public virtual void Unprovision()
		{
			if (Guid.Empty == this.m_ConnectedServiceApplicationId)
			{
				ULS.SendTraceTag(862746486U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The load balancer is not provisioned, so cannot unprovision it");
				return;
			}
			SPConnectedServiceApplication spconnectedServiceApplication = SPFarm.Local.GetObject(this.m_ConnectedServiceApplicationId) as SPConnectedServiceApplication;
			if (null != spconnectedServiceApplication)
			{
				spconnectedServiceApplication.Delete();
			}
			this.m_ConnectedServiceApplicationId = Guid.Empty;
		}

		// Token: 0x06007BD1 RID: 31697 RVA: 0x0038E0AE File Offset: 0x0038C2AE
		protected virtual void OnEndpointAddressesChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06007BD2 RID: 31698 RVA: 0x0038E0B0 File Offset: 0x0038C2B0
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			if (!this.m_Initialized)
			{
				lock (this.m_WriterLock)
				{
					if (!this.m_Initialized)
					{
						this.LoadBalancerRefreshTimerCallback();
						SPLoadBalancerRefreshTimer.EnsureLoadBalancerCallbackRegistered(this);
						this.m_Initialized = true;
					}
				}
			}
		}

		// Token: 0x06007BD3 RID: 31699 RVA: 0x0038E114 File Offset: 0x0038C314
		internal void LoadBalancerRefreshTimerCallback()
		{
			if (this.Provisioned)
			{
				SPConnectedServiceApplication spconnectedServiceApplication = null;
				SPFarm local = SPFarm.Local;
				if (null != local)
				{
					spconnectedServiceApplication = local.GetObject(this.m_ConnectedServiceApplicationId) as SPConnectedServiceApplication;
				}
				if (null != spconnectedServiceApplication && spconnectedServiceApplication.Version != this.m_ConnectedServiceApplicationVersion)
				{
					lock (this.m_WriterLock)
					{
						if (spconnectedServiceApplication.Version != this.m_ConnectedServiceApplicationVersion)
						{
							this.OnEndpointAddressesChanged(this, new EventArgs());
							this.m_ConnectedServiceApplicationVersion = spconnectedServiceApplication.Version;
						}
					}
				}
			}
		}

		// Token: 0x06007BD4 RID: 31700 RVA: 0x0038E1B8 File Offset: 0x0038C3B8
		private string GenerateConnectedApplicationName(Guid applicationId, Guid loadBalancerId)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
			{
				applicationId.ToString(),
				loadBalancerId.ToString()
			});
		}

		// Token: 0x040045C4 RID: 17860
		[Persisted]
		private Guid m_Id;

		// Token: 0x040045C5 RID: 17861
		[Persisted]
		private Guid m_ConnectedServiceApplicationId;

		// Token: 0x040045C6 RID: 17862
		[Persisted]
		private Uri m_Uri;

		// Token: 0x040045C7 RID: 17863
		private bool m_Initialized;

		// Token: 0x040045C8 RID: 17864
		private long m_ConnectedServiceApplicationVersion;

		// Token: 0x040045C9 RID: 17865
		private object m_WriterLock = new object();
	}
}
