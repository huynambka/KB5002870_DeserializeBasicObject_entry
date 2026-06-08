using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCachedObjectAlreadyLockedException : SPDistributedCacheException
{
	public SPDistributedCachedObjectAlreadyLockedException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCachedObjectAlreadyLockedException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCachedObjectAlreadyLockedException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCachedObjectAlreadyLockedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
