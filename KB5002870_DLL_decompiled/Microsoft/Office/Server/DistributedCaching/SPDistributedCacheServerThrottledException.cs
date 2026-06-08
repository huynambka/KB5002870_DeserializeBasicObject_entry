using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheServerThrottledException : SPDistributedCacheException
{
	public SPDistributedCacheServerThrottledException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheServerThrottledException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheServerThrottledException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheServerThrottledException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
