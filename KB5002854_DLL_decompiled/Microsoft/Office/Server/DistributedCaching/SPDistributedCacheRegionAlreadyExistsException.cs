using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheRegionAlreadyExistsException : SPDistributedCacheException
{
	public SPDistributedCacheRegionAlreadyExistsException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheRegionAlreadyExistsException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheRegionAlreadyExistsException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheRegionAlreadyExistsException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
