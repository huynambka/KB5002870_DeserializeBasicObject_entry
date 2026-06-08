using System.Collections;
using System.Collections.Generic;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

internal class SPIisApplicationPoolCollection : SPMetabaseObject, IEnumerable<SPIisApplicationPool>, IEnumerable
{
	protected override string SchemaClassName => "IIsApplicationPools";

	public SPIisApplicationPoolCollection(SPIisService parent)
		: base(parent, "AppPools")
	{
	}

	public IEnumerator<SPIisApplicationPool> GetEnumerator()
	{
		foreach (ApplicationPool pool in (ConfigurationElementCollectionBase<ApplicationPool>)(object)base.CurrentServerManager.ApplicationPools)
		{
			yield return new SPIisApplicationPool(pool.Name);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (ApplicationPool pool in (ConfigurationElementCollectionBase<ApplicationPool>)(object)base.CurrentServerManager.ApplicationPools)
		{
			yield return new SPIisApplicationPool(pool.Name);
		}
	}
}
