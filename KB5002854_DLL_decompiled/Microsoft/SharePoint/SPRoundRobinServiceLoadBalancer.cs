using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRoundRobinServiceLoadBalancer : SPServiceLoadBalancer
{
	private class SPRoundRobinUriCollection
	{
		private List<SPLoadBalancedUriEndpoint> m_Addresses;

		private int m_AddressIndex;

		private int m_IndexOfSelf = -1;

		private List<int> m_IndexesOfSameRole;

		private bool AlwaysRouteToSelf
		{
			get
			{
				if (SPServer.Local != null)
				{
					return SPServer.Local.AlwaysRouteToSelf;
				}
				return false;
			}
		}

		private bool RouteToSelfIfPossible
		{
			get
			{
				string routeToSelfIfPossible = SPConstants.RouteToSelfIfPossible;
				if (!SPServerRoleManager.IsMinRoleFeatureEnabled())
				{
					if (SPFarm.Local.Properties.ContainsKey(routeToSelfIfPossible) && SPFarm.Local.Properties[routeToSelfIfPossible].GetType() == typeof(bool))
					{
						return (bool)SPFarm.Local.Properties[routeToSelfIfPossible];
					}
					return false;
				}
				return true;
			}
		}

		private bool RouteToSameRoleIfPossible
		{
			get
			{
				string routeToSameRoleIfPossible = SPConstants.RouteToSameRoleIfPossible;
				if (SPFarm.Local.Properties.ContainsKey(routeToSameRoleIfPossible) && SPFarm.Local.Properties[routeToSameRoleIfPossible].GetType() == typeof(bool))
				{
					return (bool)SPFarm.Local.Properties[routeToSameRoleIfPossible];
				}
				return false;
			}
		}

		internal List<SPLoadBalancedUriEndpoint> Addresses => m_Addresses;

		internal int AddressIndex
		{
			get
			{
				return m_AddressIndex;
			}
			set
			{
				if (value < Addresses.Count)
				{
					m_AddressIndex = value;
				}
				else
				{
					m_AddressIndex = -1;
				}
			}
		}

		internal int IndexOfSelf => m_IndexOfSelf;

		internal List<int> IndexesOfSameRole => m_IndexesOfSameRole;

		internal SPRoundRobinUriCollection(List<SPLoadBalancedUriEndpoint> addresses, int index)
		{
			if (addresses == null)
			{
				throw new ArgumentNullException("addresses");
			}
			m_Addresses = addresses;
			AddressIndex = index;
			UpdateSelfIndex();
		}

		private void UpdateSelfIndex()
		{
			ULS.SendTraceTag(3724821u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Starting UpdateSelfIndex()");
			m_IndexOfSelf = -1;
			if (AlwaysRouteToSelf || RouteToSelfIfPossible)
			{
				ULS.SendTraceTag(3724822u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Self-routing is enabled for {0}", new object[1] { SPServer.Local.Address }));
				Uri uri = new Uri("http://" + SPServer.Local.Address);
				for (int i = 0; i < m_Addresses.Count; i++)
				{
					if (Uri.Compare(m_Addresses[i].Uri, uri, UriComponents.Host, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0)
					{
						ULS.SendTraceTag(3724823u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "UpdateSelfIndex: Found Self - {0}", new object[1] { i }));
						if (m_Addresses[i].Status == SPServiceLoadBalancerStatus.Succeeded)
						{
							ULS.SendTraceTag(3724824u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Self is alive");
						}
						m_IndexOfSelf = i;
						break;
					}
				}
			}
			if (!AlwaysRouteToSelf && RouteToSameRoleIfPossible)
			{
				ULS.SendTraceTag(4773785u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Same-role-routing is enabled for {0}", new object[1] { SPServer.Local.Address }));
				m_IndexesOfSameRole = new List<int>();
				string address = SPServer.Local.Address;
				int j;
				for (j = 0; j < address.Length && char.IsLetter(address[j]); j++)
				{
				}
				if (j > 1 && j < address.Length)
				{
					string text = address.Substring(0, j);
					ULS.SendTraceTag(4773786u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Same-role-routing will be enabled for Role {0}", new object[1] { text.ToUpperInvariant() }));
					for (int k = 0; k < m_Addresses.Count; k++)
					{
						if (m_Addresses[k].Uri.Host.StartsWith(text, StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(4773787u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "UpdateSelfIndex: Found Same Role - {0} : {1}", new object[2]
							{
								k,
								m_Addresses[k].Uri.Host
							}));
							m_IndexesOfSameRole.Add(k);
						}
					}
				}
			}
			ULS.SendTraceTag(3724825u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting UpdateSelfIndex()");
		}
	}

	private SPRoundRobinUriCollection m_RoundRobinUriCollection;

	private object m_WriterLock = new object();

	internal static TimeSpan ExpireFailedAddressInterval
	{
		get
		{
			SPTopologyWebServiceProxy value = SPFarm.Local.ServiceProxies.GetValue<SPTopologyWebServiceProxy>(SPConstants.DefaultLocalObjectName);
			if (null == value)
			{
				throw new InvalidOperationException(SPResource.GetString("NoTopologyServiceProxyObject"));
			}
			return value.ExpireFailedEndPointsInterval;
		}
	}

	internal IEnumerable<SPLoadBalancedUriEndpoint> ApplicationAddresses
	{
		get
		{
			foreach (SPLoadBalancedUriEndpoint address in m_RoundRobinUriCollection.Addresses)
			{
				yield return address;
			}
		}
	}

	public SPRoundRobinServiceLoadBalancer()
	{
	}

	public SPRoundRobinServiceLoadBalancer(Uri serviceAddress)
		: base(serviceAddress)
	{
	}

	internal SPRoundRobinServiceLoadBalancer(Uri serviceAddress, Guid id)
		: base(serviceAddress, id)
	{
	}

	public override SPServiceLoadBalancerContext BeginOperation()
	{
		if (m_RoundRobinUriCollection == null)
		{
			lock (m_WriterLock)
			{
				if (m_RoundRobinUriCollection == null)
				{
					List<SPLoadBalancedUriEndpoint> endpoints = GetEndpoints(EndpointAddresses);
					Random random = new Random();
					int index = random.Next(endpoints.Count);
					m_RoundRobinUriCollection = new SPRoundRobinUriCollection(endpoints, index);
				}
			}
		}
		SPLoadBalancedUriEndpoint nextOnlineAddress = GetNextOnlineAddress();
		if (nextOnlineAddress == null)
		{
			throw new SPEndpointAddressNotFoundException(SPResource.GetString("NoRemoteApplicationAddresses"));
		}
		return new SPRoundRobinServiceLoadBalancerContext(this, nextOnlineAddress);
	}

	protected override void OnEndpointAddressesChanged(object sender, EventArgs e)
	{
		base.OnEndpointAddressesChanged(sender, e);
		if (m_RoundRobinUriCollection != null)
		{
			Update(EndpointAddresses);
		}
	}

	internal void EndOperation(SPServiceLoadBalancerContext context)
	{
		SPRoundRobinServiceLoadBalancerContext sPRoundRobinServiceLoadBalancerContext = context as SPRoundRobinServiceLoadBalancerContext;
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		bool flag = CanMarkFailedEndPoint();
		if (sPRoundRobinServiceLoadBalancerContext.Endpoint != null && (sPRoundRobinServiceLoadBalancerContext.Status == SPServiceLoadBalancerStatus.Succeeded || flag))
		{
			sPRoundRobinServiceLoadBalancerContext.Endpoint.Update(sPRoundRobinServiceLoadBalancerContext.Status);
		}
		if (sPRoundRobinServiceLoadBalancerContext.Endpoint != null && SPServiceLoadBalancerStatus.Failed == sPRoundRobinServiceLoadBalancerContext.Status && !flag)
		{
			SPRoundRobinServiceLoadBalancerEvent.LogEvent(this, SPRoundRobinServiceLoadBalancerEventType.NoAvailableEndpointsFailure);
		}
	}

	private SPLoadBalancedUriEndpoint GetNextOnlineAddress()
	{
		SPRoundRobinUriCollection roundRobinUriCollection = m_RoundRobinUriCollection;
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
			ULS.SendTraceTag(6821460u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Same-machine-routing is selected."));
			num = (roundRobinUriCollection.AddressIndex = indexOfSelf);
			return roundRobinUriCollection.Addresses[num];
		}
		if (indexesOfSameRole != null && indexesOfSameRole.Count > 0)
		{
			int num3 = indexesOfSameRole.IndexOf(num);
			if (num3 == -1)
			{
				num3 = 0;
			}
			int num4 = num3;
			do
			{
				num4++;
				if (indexesOfSameRole.Count <= num4)
				{
					num4 = 0;
				}
				if (addresses[indexesOfSameRole[num4]].Status == SPServiceLoadBalancerStatus.Succeeded)
				{
					num = (roundRobinUriCollection.AddressIndex = indexesOfSameRole[num4]);
					return roundRobinUriCollection.Addresses[num];
				}
			}
			while (num4 != num3);
		}
		int num6 = ((addresses.Count < num) ? addresses.Count : num);
		do
		{
			num++;
			if (addresses.Count <= num)
			{
				num = 0;
			}
		}
		while (addresses[num].Status != SPServiceLoadBalancerStatus.Succeeded && num != num6);
		if (num6 == num && addresses[num].Status != SPServiceLoadBalancerStatus.Succeeded)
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

	private void Update(IEnumerable<Uri> addresses)
	{
		if (addresses == null)
		{
			throw new ArgumentNullException("addresses");
		}
		lock (m_WriterLock)
		{
			ICollection<Uri> collection = addresses as ICollection<Uri>;
			if (collection == null && addresses != null)
			{
				collection = new List<Uri>(addresses);
			}
			List<SPLoadBalancedUriEndpoint> addresses2 = m_RoundRobinUriCollection.Addresses;
			if (addresses2 != null && collection != null && collection.Count == addresses2.Count)
			{
				bool flag = false;
				int num = 0;
				foreach (Uri address in addresses)
				{
					SPLoadBalancedUriEndpoint sPLoadBalancedUriEndpoint = Find(addresses2, address);
					if (sPLoadBalancedUriEndpoint == null)
					{
						flag = true;
						break;
					}
					num++;
				}
				if (!flag && num == addresses2.Count)
				{
					return;
				}
			}
			SPRoundRobinUriCollection roundRobinUriCollection = new SPRoundRobinUriCollection(GetEndpointsWithStatus(addresses), m_RoundRobinUriCollection.AddressIndex);
			m_RoundRobinUriCollection = roundRobinUriCollection;
		}
	}

	private List<SPLoadBalancedUriEndpoint> GetEndpoints(IEnumerable<Uri> applicationAddresses)
	{
		List<SPLoadBalancedUriEndpoint> list = new List<SPLoadBalancedUriEndpoint>();
		foreach (Uri applicationAddress in applicationAddresses)
		{
			SPLoadBalancedUriEndpoint item = new SPLoadBalancedUriEndpoint(applicationAddress, this);
			list.Add(item);
		}
		return list;
	}

	private List<SPLoadBalancedUriEndpoint> GetEndpointsWithStatus(IEnumerable<Uri> applicationAddresses)
	{
		List<SPLoadBalancedUriEndpoint> addresses = m_RoundRobinUriCollection.Addresses;
		List<SPLoadBalancedUriEndpoint> list = new List<SPLoadBalancedUriEndpoint>();
		foreach (Uri applicationAddress in applicationAddresses)
		{
			SPLoadBalancedUriEndpoint sPLoadBalancedUriEndpoint = Find(addresses, applicationAddress);
			if (sPLoadBalancedUriEndpoint == null)
			{
				list.Add(new SPLoadBalancedUriEndpoint(applicationAddress, this));
			}
			else
			{
				list.Add(sPLoadBalancedUriEndpoint);
			}
		}
		return list;
	}

	private SPLoadBalancedUriEndpoint Find(List<SPLoadBalancedUriEndpoint> addresses, Uri uri)
	{
		foreach (SPLoadBalancedUriEndpoint address in addresses)
		{
			if (address.Uri.Equals(uri))
			{
				return address;
			}
		}
		return null;
	}

	private bool CanMarkFailedEndPoint()
	{
		List<SPLoadBalancedUriEndpoint> addresses = m_RoundRobinUriCollection.Addresses;
		int num = 0;
		foreach (SPLoadBalancedUriEndpoint item in addresses)
		{
			if (item.Status == SPServiceLoadBalancerStatus.Failed)
			{
				num++;
			}
		}
		if (num + 1 < addresses.Count)
		{
			return true;
		}
		return false;
	}
}
