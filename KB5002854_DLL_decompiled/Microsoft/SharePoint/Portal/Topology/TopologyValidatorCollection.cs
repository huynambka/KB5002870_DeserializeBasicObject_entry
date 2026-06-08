using System;
using System.Collections;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class TopologyValidatorCollection : IEnumerable
{
	private ArrayList m_Collection;

	internal TopologyValidatorCollection()
	{
		m_Collection = new ArrayList();
		m_Collection.Add(new StandaloneTopologyValidator());
		m_Collection.Add(new DeveloperTopologyValidator());
		m_Collection.Add(new DeveloperTopologyValidator2());
		m_Collection.Add(new MinifarmTopologyValidator());
		m_Collection.Add(new MinifarmTopologyValidator2());
		m_Collection.Add(new DivisionalTopologyValidator());
		m_Collection.Add(new EnterpriseTopologyValidator());
		m_Collection.Add(new FederatedDeveloperTopologyValidator());
		m_Collection.Add(new FederatedDeveloperTopologyValidator2());
		m_Collection.Add(new FederatedMinifarmTopologyValidator());
		m_Collection.Add(new FederatedClientTopologyValidator());
	}

	public IEnumerator GetEnumerator()
	{
		return m_Collection.GetEnumerator();
	}
}
