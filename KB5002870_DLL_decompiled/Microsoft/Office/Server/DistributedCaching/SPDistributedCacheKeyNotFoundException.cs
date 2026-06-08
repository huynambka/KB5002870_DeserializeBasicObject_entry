using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheKeyNotFoundException : SPDistributedCacheException
{
	public SPDistributedCacheKeyNotFoundException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheKeyNotFoundException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheKeyNotFoundException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheKeyNotFoundException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
