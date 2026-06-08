using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCachedObjectNotSerializableException : SPDistributedCacheException
{
	public SPDistributedCachedObjectNotSerializableException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCachedObjectNotSerializableException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCachedObjectNotSerializableException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCachedObjectNotSerializableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
