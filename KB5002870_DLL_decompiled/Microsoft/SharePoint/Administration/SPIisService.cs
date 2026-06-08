using System;

namespace Microsoft.SharePoint.Administration;

internal class SPIisService : SPMetabaseObject
{
	public SPIisApplicationPoolCollection ApplicationPools => new SPIisApplicationPoolCollection(this);

	protected override string SchemaClassName
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public SPIisService()
		: base(null, SPMetabaseObject.s_W3SVC)
	{
		base.ParentIsDisposable = false;
	}
}
