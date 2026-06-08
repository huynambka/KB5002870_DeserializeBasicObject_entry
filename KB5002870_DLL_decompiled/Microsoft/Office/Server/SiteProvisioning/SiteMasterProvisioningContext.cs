using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.SiteProvisioning;

[Serializable]
internal class SiteMasterProvisioningContext : Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext
{
	internal Guid ContentDatabaseId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected byte SMProvCtxVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SiteMasterProvisioningContext()
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public SiteMasterProvisioningContext(SerializationInfo info, StreamingContext context)
	{
	}
}
