using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheClusterDownException : SPDistributedCacheException
{
	public SPDistributedCacheClusterDownException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheClusterDownException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheClusterDownException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheClusterDownException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
