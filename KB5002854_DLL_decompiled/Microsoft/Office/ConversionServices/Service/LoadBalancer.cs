using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.ConversionServices.Service;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class LoadBalancer : SPServiceLoadBalancer, IFormattable
{
	internal class RoundRobinUriCollection
	{
		private List<LoadBalancedUriEndpoint> m_Addresses;

		private int m_AddressIndex;

		internal List<LoadBalancedUriEndpoint> Addresses => m_Addresses;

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

		internal RoundRobinUriCollection(List<LoadBalancedUriEndpoint> addresses, int index)
		{
			if (addresses == null)
			{
				throw new ArgumentNullException("addresses");
			}
			m_Addresses = addresses;
			AddressIndex = index;
		}
	}

	internal sealed class LoadBalancerContext : SPServiceLoadBalancerContext
	{
		private LoadBalancer m_RoundRobinLoadBalancer;

		private LoadBalancedUriEndpoint m_Endpoint;

		private SPServiceLoadBalancerStatus m_Status;

		public override Uri EndpointAddress
		{
			get
			{
				if (m_Endpoint != null)
				{
					return m_Endpoint.Uri;
				}
				return null;
			}
		}

		public override SPServiceLoadBalancerStatus Status
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return m_Status;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				m_Status = value;
			}
		}

		internal LoadBalancedUriEndpoint Endpoint => m_Endpoint;

		internal LoadBalancerContext(LoadBalancer loadBalancer, LoadBalancedUriEndpoint endpoint)
		{
			if (loadBalancer == null)
			{
				throw new ArgumentNullException("loadBalancer");
			}
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			m_RoundRobinLoadBalancer = loadBalancer;
			m_Endpoint = endpoint;
		}

		public override void EndOperation()
		{
			m_RoundRobinLoadBalancer.EndOperation(this);
		}
	}

	internal class LoadBalancedUriEndpoint
	{
		private Uri m_Uri;

		private long m_FailureExpirationDateTimeInTicks;

		internal Uri Uri
		{
			get
			{
				return m_Uri;
			}
			set
			{
				m_Uri = value;
			}
		}

		internal SPServiceLoadBalancerStatus Status
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				SPServiceLoadBalancerStatus result = (SPServiceLoadBalancerStatus)1;
				if (0 == m_FailureExpirationDateTimeInTicks || DateTime.UtcNow.Ticks > m_FailureExpirationDateTimeInTicks)
				{
					result = (SPServiceLoadBalancerStatus)0;
				}
				return result;
			}
		}

		internal LoadBalancedUriEndpoint(Uri uri)
		{
			if (null == uri)
			{
				throw new ArgumentNullException("uri");
			}
			m_Uri = uri;
		}

		internal void Update(SPServiceLoadBalancerStatus status)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between I4 and Unknown
			if ((int)status == 0)
			{
				m_FailureExpirationDateTimeInTicks = 0L;
			}
			else if (1 == (int)status)
			{
				m_FailureExpirationDateTimeInTicks = DateTime.UtcNow.Ticks + ExpireFailedAddressInterval.Ticks;
			}
		}
	}

	private RoundRobinUriCollection m_RoundRobinUriCollection;

	private object m_WriterLock = new object();

	internal static TimeSpan ExpireFailedAddressInterval => new TimeSpan(0, 10, 0);

	internal IEnumerable<Uri> Endpoints => ((SPServiceLoadBalancer)this).EndpointAddresses;

	internal LoadBalancer()
	{
	}

	internal LoadBalancer(Uri serviceAddress)
		: base(serviceAddress)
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
					List<LoadBalancedUriEndpoint> endpoints = GetEndpoints(((SPServiceLoadBalancer)this).EndpointAddresses);
					Random random = new Random();
					int index = random.Next(endpoints.Count);
					m_RoundRobinUriCollection = new RoundRobinUriCollection(endpoints, index);
				}
			}
		}
		LoadBalancedUriEndpoint nextOnlineAddress = GetNextOnlineAddress();
		if (nextOnlineAddress == null)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.NoEndpointsFound));
		}
		return (SPServiceLoadBalancerContext)(object)new LoadBalancerContext(this, nextOnlineAddress);
	}

	protected override void OnEndpointAddressesChanged(object sender, EventArgs e)
	{
		((SPServiceLoadBalancer)this).OnEndpointAddressesChanged(sender, e);
		if (m_RoundRobinUriCollection != null)
		{
			Update(((SPServiceLoadBalancer)this).EndpointAddresses);
		}
	}

	internal void EndOperation(LoadBalancerContext context)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Endpoint != null && ((int)((SPServiceLoadBalancerContext)context).Status == 0 || CanMarkFailedEndPoint()))
		{
			context.Endpoint.Update(((SPServiceLoadBalancerContext)context).Status);
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Load Balancer", formatProvider);
	}

	private LoadBalancedUriEndpoint GetNextOnlineAddress()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		RoundRobinUriCollection roundRobinUriCollection = m_RoundRobinUriCollection;
		List<LoadBalancedUriEndpoint> addresses = roundRobinUriCollection.Addresses;
		int num = roundRobinUriCollection.AddressIndex;
		if (addresses.Count == 0)
		{
			return null;
		}
		int num2 = ((addresses.Count < num) ? addresses.Count : num);
		do
		{
			num++;
			if (addresses.Count <= num)
			{
				num = 0;
			}
		}
		while ((int)addresses[num].Status != 0 && num != num2);
		if (num2 == num && (int)addresses[num].Status != 0)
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
			List<LoadBalancedUriEndpoint> addresses2 = m_RoundRobinUriCollection.Addresses;
			if (addresses2 != null && collection != null && collection.Count == addresses2.Count)
			{
				bool flag = false;
				int num = 0;
				foreach (Uri address in addresses)
				{
					LoadBalancedUriEndpoint loadBalancedUriEndpoint = Find(addresses2, address);
					if (loadBalancedUriEndpoint == null)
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
			RoundRobinUriCollection roundRobinUriCollection = new RoundRobinUriCollection(GetEndpointsWithStatus(addresses), m_RoundRobinUriCollection.AddressIndex);
			m_RoundRobinUriCollection = roundRobinUriCollection;
		}
	}

	private List<LoadBalancedUriEndpoint> GetEndpoints(IEnumerable<Uri> applicationAddresses)
	{
		List<LoadBalancedUriEndpoint> list = new List<LoadBalancedUriEndpoint>();
		foreach (Uri applicationAddress in applicationAddresses)
		{
			LoadBalancedUriEndpoint item = new LoadBalancedUriEndpoint(applicationAddress);
			list.Add(item);
		}
		return list;
	}

	private List<LoadBalancedUriEndpoint> GetEndpointsWithStatus(IEnumerable<Uri> applicationAddresses)
	{
		List<LoadBalancedUriEndpoint> addresses = m_RoundRobinUriCollection.Addresses;
		List<LoadBalancedUriEndpoint> list = new List<LoadBalancedUriEndpoint>();
		foreach (Uri applicationAddress in applicationAddresses)
		{
			LoadBalancedUriEndpoint loadBalancedUriEndpoint = Find(addresses, applicationAddress);
			if (loadBalancedUriEndpoint == null)
			{
				list.Add(new LoadBalancedUriEndpoint(applicationAddress));
			}
			else
			{
				list.Add(loadBalancedUriEndpoint);
			}
		}
		return list;
	}

	private LoadBalancedUriEndpoint Find(List<LoadBalancedUriEndpoint> addresses, Uri uri)
	{
		foreach (LoadBalancedUriEndpoint address in addresses)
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		List<LoadBalancedUriEndpoint> addresses = m_RoundRobinUriCollection.Addresses;
		int num = 0;
		foreach (LoadBalancedUriEndpoint item in addresses)
		{
			if ((int)item.Status == 1)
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
