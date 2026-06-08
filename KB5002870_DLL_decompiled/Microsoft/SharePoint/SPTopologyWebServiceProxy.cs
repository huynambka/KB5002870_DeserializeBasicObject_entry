using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Guid("ABE953A6-438C-4FEF-AC20-A6336BD6E493")]
internal class SPTopologyWebServiceProxy : SPIisWebServiceProxy
{
	[Persisted]
	private TimeSpan m_ExpireFailedEndPointsInterval = new TimeSpan(0, 10, 0);

	public TimeSpan ExpireFailedEndPointsInterval
	{
		get
		{
			return m_ExpireFailedEndPointsInterval;
		}
		set
		{
			m_ExpireFailedEndPointsInterval = value;
		}
	}

	public override string TypeName => SPResource.GetString("TopologyServiceProxyTypeName");

	public SPTopologyWebServiceProxy()
	{
	}

	internal SPTopologyWebServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	public override void Provision()
	{
		SPConnectedServiceApplicationAddressesRefreshJob.Register();
		base.Provision();
	}
}
