using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheRegionNotFoundException : SPDistributedCacheException
{
	public SPDistributedCacheRegionNotFoundException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheRegionNotFoundException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheRegionNotFoundException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheRegionNotFoundException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
