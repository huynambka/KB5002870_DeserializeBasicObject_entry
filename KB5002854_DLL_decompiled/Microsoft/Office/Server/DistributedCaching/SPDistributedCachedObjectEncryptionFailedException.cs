using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCachedObjectEncryptionFailedException : SPDistributedCacheException
{
	public SPDistributedCachedObjectEncryptionFailedException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCachedObjectEncryptionFailedException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCachedObjectEncryptionFailedException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCachedObjectEncryptionFailedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
