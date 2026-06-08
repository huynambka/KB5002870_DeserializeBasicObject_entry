using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("E32AD5DE-8A47-45E9-9AB0-EA408B416F40")]
internal sealed class SPInstallState : SPPersistedObject
{
	[Persisted]
	private List<Guid> m_ProductGuids;

	internal IEnumerable<Guid> Products
	{
		get
		{
			foreach (Guid productGuid in m_ProductGuids)
			{
				yield return productGuid;
			}
		}
		set
		{
			m_ProductGuids.Clear();
			m_ProductGuids.AddRange(value);
		}
	}

	public SPInstallState()
	{
	}

	internal SPInstallState(string name, SPFarm farm)
		: base(name, farm)
	{
		m_ProductGuids = new List<Guid>();
	}
}
