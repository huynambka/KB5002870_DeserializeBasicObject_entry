using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheInvalidCacheLockHandleException : SPDistributedCacheException
{
	public SPDistributedCacheInvalidCacheLockHandleException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheInvalidCacheLockHandleException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheInvalidCacheLockHandleException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheInvalidCacheLockHandleException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
