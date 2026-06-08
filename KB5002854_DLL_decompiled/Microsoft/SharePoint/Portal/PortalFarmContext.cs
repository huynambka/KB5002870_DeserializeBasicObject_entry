using System.Collections;

namespace Microsoft.SharePoint.Portal;

internal sealed class PortalFarmContext
{
	private ServiceAddressCollection m_SearchServerAddressCollection;

	private ServiceAddressCollection m_IndexServerAddressCollection;

	public ServiceAddressCollection SearchServerAddresses => m_SearchServerAddressCollection;

	public ServiceAddressCollection IndexServerAddresses => m_IndexServerAddressCollection;

	internal PortalFarmContext()
	{
		m_SearchServerAddressCollection = new ServiceAddressCollection();
		m_IndexServerAddressCollection = new ServiceAddressCollection();
	}

	internal void Update(IEnumerable searchServiceCollection, IEnumerable indexServiceCollection)
	{
		m_SearchServerAddressCollection.Refresh(searchServiceCollection);
		m_IndexServerAddressCollection.Refresh(indexServiceCollection);
	}
}
