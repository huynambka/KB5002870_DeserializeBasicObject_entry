using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B54 RID: 2900
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRoundRobinServiceLoadBalancer : SPServiceLoadBalancer
	{
		// Token: 0x17002410 RID: 9232
		// (get) Token: 0x06007BEB RID: 31723 RVA: 0x0038E4CC File Offset: 0x0038C6CC
		internal static TimeSpan ExpireFailedAddressInterval
		{
			get
			{
				SPTopologyWebServiceProxy value = SPFarm.Local.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
				if (null == value)
				{
					throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceProxyObject", new object[0]));
				}
				return value.ExpireFailedEndPointsInterval;
			}
		}

		// Token: 0x17002411 RID: 9233
		// (get) Token: 0x06007BEC RID: 31724 RVA: 0x0038E6A0 File Offset: 0x0038C8A0
		internal IEnumerable<SPLoadBalancedUriEndpoint> ApplicationAddresses
		{
			get
			{
				foreach (SPLoadBalancedUriEndpoint endpoint in this.m_RoundRobinUriCollection.Addresses)
				{
					yield return endpoint;
				}
				yield break;
			}
		}

		// Token: 0x06007BED RID: 31725 RVA: 0x0038E6BD File Offset: 0x0038C8BD
		public SPRoundRobinServiceLoadBalancer()
		{
		}

		// Token: 0x06007BEE RID: 31726 RVA: 0x0038E6D0 File Offset: 0x0038C8D0
		public SPRoundRobinServiceLoadBalancer(Uri serviceAddress)
			: base(serviceAddress)
		{
		}

		// Token: 0x06007BEF RID: 31727 RVA: 0x0038E6E4 File Offset: 0x0038C8E4
		internal SPRoundRobinServiceLoadBalancer(Uri serviceAddress, Guid id)
			: base(serviceAddress, id)
		{
		}

		// Token: 0x06007BF0 RID: 31728 RVA: 0x0038E6FC File Offset: 0x0038C8FC
		public override SPServiceLoadBalancerContext BeginOperation()
		{
			if (this.m_RoundRobinUriCollection == null)
			{
				lock (this.m_WriterLock)
				{
					if (this.m_RoundRobinUriCollection == null)
					{
						List<SPLoadBalancedUriEndpoint> endpoints = this.GetEndpoints(this.EndpointAddresses);
						Random random = new Random();
						int num = random.Next(endpoints.Count);
						this.m_RoundRobinUriCollection = new SPRoundRobinServiceLoadBalancer.SPRoundRobinUriCollection(endpoints, num);
					}
				}
			}
			SPLoadBalancedUriEndpoint nextOnlineAddress = this.GetNextOnlineAddress();
			if (nextOnlineAddress == null)
			{
				throw new SPEndpointAddressNotFoundException(SPResource.GetString("NoRemoteApplicationAddresses", new object[0]));
			}
			return new SPRoundRobinServiceLoadBalancerContext(this, nextOnlineAddress);
		}

		// Token: 0x06007BF1 RID: 31729 RVA: 0x0038E7A0 File Offset: 0x0038C9A0
		protected override void OnEndpointAddressesChanged(object sender, EventArgs e)
		{
			base.OnEndpointAddressesChanged(sender, e);
			if (this.m_RoundRobinUriCollection != null)
			{
				this.Update(this.EndpointAddresses);
			}
		}

		// Token: 0x06007BF2 RID: 31730 RVA: 0x0038E7C0 File Offset: 0x0038C9C0
		internal void EndOperation(SPServiceLoadBalancerContext context)
		{
			SPRoundRobinServiceLoadBalancerContext sproundRobinServiceLoadBalancerContext = context as SPRoundRobinServiceLoadBalancerContext;
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			bool flag = this.CanMarkFailedEndPoint();
			if (sproundRobinServiceLoadBalancerContext.Endpoint != null && (sproundRobinServiceLoadBalancerContext.Status == SPServiceLoadBalancerStatus.Succeeded || flag))
			{
				sproundRobinServiceLoadBalancerContext.Endpoint.Update(sproundRobinServiceLoadBalancerContext.Status);
			}
			if (sproundRobinServiceLoadBalancerContext.Endpoint != null && SPServiceLoadBalancerStatus.Failed == sproundRobinServiceLoadBalancerContext.Status && !flag)
			{
				SPRoundRobinServiceLoadBalancerEvent.LogEvent(this, SPRoundRobinServiceLoadBalancerEventType.NoAvailableEndpointsFailure);
			}
		}

		// Token: 0x06007BF3 RID: 31731 RVA: 0x0038E828 File Offset: 0x0038CA28
		private SPLoadBalancedUriEndpoint GetNextOnlineAddress()
		{
			SPRoundRobinServiceLoadBalancer.SPRoundRobinUriCollection roundRobinUriCollection = this.m_RoundRobinUriCollection;
			List<SPLoadBalancedUriEndpoint> addresses = roundRobinUriCollection.Addresses;
			int num = roundRobinUriCollection.AddressIndex;
			int indexOfSelf = roundRobinUriCollection.IndexOfSelf;
			List<int> indexesOfSameRole = roundRobinUriCollection.IndexesOfSameRole;
			if (addresses.Count == 0)
			{
				return null;
			}
			if (indexOfSelf >= 0 && ((SPServer.Local != null && SPServer.Local.AlwaysRouteToSelf) || addresses[indexOfSelf].Status == SPServiceLoadBalancerStatus.Succeeded))
			{
				ULS.SendTraceTag(6821460U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Same-machine-routing is selected.", new object[0]));
				num = indexOfSelf;
				roundRobinUriCollection.AddressIndex = num;
				return roundRobinUriCollection.Addresses[num];
			}
			if (indexesOfSameRole != null && indexesOfSameRole.Count > 0)
			{
				int num2 = indexesOfSameRole.IndexOf(num);
				if (num2 == -1)
				{
					num2 = 0;
				}
				int num3 = num2;
				for (;;)
				{
					num3++;
					if (indexesOfSameRole.Count <= num3)
					{
						num3 = 0;
					}
					if (addresses[indexesOfSameRole[num3]].Status == SPServiceLoadBalancerStatus.Succeeded)
					{
						break;
					}
					if (num3 == num2)
					{
						goto IL_0107;
					}
				}
				num = indexesOfSameRole[num3];
				roundRobinUriCollection.AddressIndex = num;
				return roundRobinUriCollection.Addresses[num];
			}
			IL_0107:
			int num4 = ((addresses.Count < num) ? addresses.Count : num);
			do
			{
				num++;
				if (addresses.Count <= num)
				{
					num = 0;
				}
			}
			while (addresses[num].Status != SPServiceLoadBalancerStatus.Succeeded && num != num4);
			if (num4 == num && addresses[num].Status != SPServiceLoadBalancerStatus.Succeeded)
			{
				num++;
				if (addresses.Count <= num)
				{
					num = 0;
				}
			}
			roundRobinUriCollection.AddressIndex = num;
			return roundRobinUriCollection.Addresses[num];
		}

		// Token: 0x06007BF4 RID: 31732 RVA: 0x0038E9A8 File Offset: 0x0038CBA8
		private void Update(IEnumerable<Uri> addresses)
		{
			if (addresses == null)
			{
				throw new ArgumentNullException("addresses");
			}
			lock (this.m_WriterLock)
			{
				ICollection<Uri> collection = addresses as ICollection<Uri>;
				if (collection == null && addresses != null)
				{
					collection = new List<Uri>(addresses);
				}
				List<SPLoadBalancedUriEndpoint> addresses2 = this.m_RoundRobinUriCollection.Addresses;
				if (addresses2 != null && collection != null && collection.Count == addresses2.Count)
				{
					bool flag2 = false;
					int num = 0;
					foreach (Uri uri in addresses)
					{
						if (this.Find(addresses2, uri) == null)
						{
							flag2 = true;
							break;
						}
						num++;
					}
					if (!flag2 && num == addresses2.Count)
					{
						return;
					}
				}
				SPRoundRobinServiceLoadBalancer.SPRoundRobinUriCollection sproundRobinUriCollection = new SPRoundRobinServiceLoadBalancer.SPRoundRobinUriCollection(this.GetEndpointsWithStatus(addresses), this.m_RoundRobinUriCollection.AddressIndex);
				this.m_RoundRobinUriCollection = sproundRobinUriCollection;
			}
		}

		// Token: 0x06007BF5 RID: 31733 RVA: 0x0038EAA8 File Offset: 0x0038CCA8
		private List<SPLoadBalancedUriEndpoint> GetEndpoints(IEnumerable<Uri> applicationAddresses)
		{
			List<SPLoadBalancedUriEndpoint> list = new List<SPLoadBalancedUriEndpoint>();
			foreach (Uri uri in applicationAddresses)
			{
				SPLoadBalancedUriEndpoint sploadBalancedUriEndpoint = new SPLoadBalancedUriEndpoint(uri, this);
				list.Add(sploadBalancedUriEndpoint);
			}
			return list;
		}

		// Token: 0x06007BF6 RID: 31734 RVA: 0x0038EB00 File Offset: 0x0038CD00
		private List<SPLoadBalancedUriEndpoint> GetEndpointsWithStatus(IEnumerable<Uri> applicationAddresses)
		{
			List<SPLoadBalancedUriEndpoint> addresses = this.m_RoundRobinUriCollection.Addresses;
			List<SPLoadBalancedUriEndpoint> list = new List<SPLoadBalancedUriEndpoint>();
			foreach (Uri uri in applicationAddresses)
			{
				SPLoadBalancedUriEndpoint sploadBalancedUriEndpoint = this.Find(addresses, uri);
				if (sploadBalancedUriEndpoint == null)
				{
					list.Add(new SPLoadBalancedUriEndpoint(uri, this));
				}
				else
				{
					list.Add(sploadBalancedUriEndpoint);
				}
			}
			return list;
		}

		// Token: 0x06007BF7 RID: 31735 RVA: 0x0038EB7C File Offset: 0x0038CD7C
		private SPLoadBalancedUriEndpoint Find(List<SPLoadBalancedUriEndpoint> addresses, Uri uri)
		{
			foreach (SPLoadBalancedUriEndpoint sploadBalancedUriEndpoint in addresses)
			{
				if (sploadBalancedUriEndpoint.Uri.Equals(uri))
				{
					return sploadBalancedUriEndpoint;
				}
			}
			return null;
		}

		// Token: 0x06007BF8 RID: 31736 RVA: 0x0038EBD8 File Offset: 0x0038CDD8
		private bool CanMarkFailedEndPoint()
		{
			List<SPLoadBalancedUriEndpoint> addresses = this.m_RoundRobinUriCollection.Addresses;
			int num = 0;
			foreach (SPLoadBalancedUriEndpoint sploadBalancedUriEndpoint in addresses)
			{
				if (sploadBalancedUriEndpoint.Status == SPServiceLoadBalancerStatus.Failed)
				{
					num++;
				}
			}
			return num + 1 < addresses.Count;
		}

		// Token: 0x040045D9 RID: 17881
		private SPRoundRobinServiceLoadBalancer.SPRoundRobinUriCollection m_RoundRobinUriCollection;

		// Token: 0x040045DA RID: 17882
		private object m_WriterLock = new object();

		// Token: 0x02000B55 RID: 2901
		private class SPRoundRobinUriCollection
		{
			// Token: 0x06007BF9 RID: 31737 RVA: 0x0038EC48 File Offset: 0x0038CE48
			internal SPRoundRobinUriCollection(List<SPLoadBalancedUriEndpoint> addresses, int index)
			{
				if (addresses == null)
				{
					throw new ArgumentNullException("addresses");
				}
				this.m_Addresses = addresses;
				this.AddressIndex = index;
				this.UpdateSelfIndex();
			}

			// Token: 0x17002412 RID: 9234
			// (get) Token: 0x06007BFA RID: 31738 RVA: 0x0038EC79 File Offset: 0x0038CE79
			private bool AlwaysRouteToSelf
			{
				get
				{
					return SPServer.Local != null && SPServer.Local.AlwaysRouteToSelf;
				}
			}

			// Token: 0x17002413 RID: 9235
			// (get) Token: 0x06007BFB RID: 31739 RVA: 0x0038EC94 File Offset: 0x0038CE94
			private bool RouteToSelfIfPossible
			{
				get
				{
					string routeToSelfIfPossible = SPConstants.RouteToSelfIfPossible;
					return SPServerRoleManager.IsMinRoleFeatureEnabled() || (SPFarm.Local.Properties.ContainsKey(routeToSelfIfPossible) && SPFarm.Local.Properties[routeToSelfIfPossible].GetType() == typeof(bool) && (bool)SPFarm.Local.Properties[routeToSelfIfPossible]);
				}
			}

			// Token: 0x17002414 RID: 9236
			// (get) Token: 0x06007BFC RID: 31740 RVA: 0x0038ED00 File Offset: 0x0038CF00
			private bool RouteToSameRoleIfPossible
			{
				get
				{
					string routeToSameRoleIfPossible = SPConstants.RouteToSameRoleIfPossible;
					return SPFarm.Local.Properties.ContainsKey(routeToSameRoleIfPossible) && SPFarm.Local.Properties[routeToSameRoleIfPossible].GetType() == typeof(bool) && (bool)SPFarm.Local.Properties[routeToSameRoleIfPossible];
				}
			}

			// Token: 0x06007BFD RID: 31741 RVA: 0x0038ED64 File Offset: 0x0038CF64
			private void UpdateSelfIndex()
			{
				ULS.SendTraceTag(3724821U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Starting UpdateSelfIndex()");
				this.m_IndexOfSelf = -1;
				if (this.AlwaysRouteToSelf || this.RouteToSelfIfPossible)
				{
					ULS.SendTraceTag(3724822U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Self-routing is enabled for {0}", new object[] { SPServer.Local.Address }));
					Uri uri = new Uri("http://" + SPServer.Local.Address);
					for (int i = 0; i < this.m_Addresses.Count; i++)
					{
						if (Uri.Compare(this.m_Addresses[i].Uri, uri, UriComponents.Host, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0)
						{
							ULS.SendTraceTag(3724823U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "UpdateSelfIndex: Found Self - {0}", new object[] { i }));
							if (this.m_Addresses[i].Status == SPServiceLoadBalancerStatus.Succeeded)
							{
								ULS.SendTraceTag(3724824U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Self is alive");
							}
							this.m_IndexOfSelf = i;
							break;
						}
					}
				}
				if (!this.AlwaysRouteToSelf && this.RouteToSameRoleIfPossible)
				{
					ULS.SendTraceTag(4773785U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Same-role-routing is enabled for {0}", new object[] { SPServer.Local.Address }));
					this.m_IndexesOfSameRole = new List<int>();
					string address = SPServer.Local.Address;
					int num = 0;
					while (num < address.Length && char.IsLetter(address[num]))
					{
						num++;
					}
					if (num > 1 && num < address.Length)
					{
						string text = address.Substring(0, num);
						ULS.SendTraceTag(4773786U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Same-role-routing will be enabled for Role {0}", new object[] { text.ToUpperInvariant() }));
						for (int j = 0; j < this.m_Addresses.Count; j++)
						{
							if (this.m_Addresses[j].Uri.Host.StartsWith(text, StringComparison.OrdinalIgnoreCase))
							{
								ULS.SendTraceTag(4773787U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "UpdateSelfIndex: Found Same Role - {0} : {1}", new object[]
								{
									j,
									this.m_Addresses[j].Uri.Host
								}));
								this.m_IndexesOfSameRole.Add(j);
							}
						}
					}
				}
				ULS.SendTraceTag(3724825U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting UpdateSelfIndex()");
			}

			// Token: 0x17002415 RID: 9237
			// (get) Token: 0x06007BFE RID: 31742 RVA: 0x0038F01A File Offset: 0x0038D21A
			internal List<SPLoadBalancedUriEndpoint> Addresses
			{
				get
				{
					return this.m_Addresses;
				}
			}

			// Token: 0x17002416 RID: 9238
			// (get) Token: 0x06007BFF RID: 31743 RVA: 0x0038F022 File Offset: 0x0038D222
			// (set) Token: 0x06007C00 RID: 31744 RVA: 0x0038F02A File Offset: 0x0038D22A
			internal int AddressIndex
			{
				get
				{
					return this.m_AddressIndex;
				}
				set
				{
					if (value < this.Addresses.Count)
					{
						this.m_AddressIndex = value;
						return;
					}
					this.m_AddressIndex = -1;
				}
			}

			// Token: 0x17002417 RID: 9239
			// (get) Token: 0x06007C01 RID: 31745 RVA: 0x0038F049 File Offset: 0x0038D249
			internal int IndexOfSelf
			{
				get
				{
					return this.m_IndexOfSelf;
				}
			}

			// Token: 0x17002418 RID: 9240
			// (get) Token: 0x06007C02 RID: 31746 RVA: 0x0038F051 File Offset: 0x0038D251
			internal List<int> IndexesOfSameRole
			{
				get
				{
					return this.m_IndexesOfSameRole;
				}
			}

			// Token: 0x040045DB RID: 17883
			private List<SPLoadBalancedUriEndpoint> m_Addresses;

			// Token: 0x040045DC RID: 17884
			private int m_AddressIndex;

			// Token: 0x040045DD RID: 17885
			private int m_IndexOfSelf = -1;

			// Token: 0x040045DE RID: 17886
			private List<int> m_IndexesOfSameRole;
		}
	}
}
