using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCachedObjectDecryptionFailedException : SPDistributedCacheException
{
	public SPDistributedCachedObjectDecryptionFailedException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCachedObjectDecryptionFailedException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCachedObjectDecryptionFailedException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCachedObjectDecryptionFailedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
