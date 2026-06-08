using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheClientRequestTimeOutException : SPDistributedCacheException
{
	public SPDistributedCacheClientRequestTimeOutException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheClientRequestTimeOutException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheClientRequestTimeOutException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheClientRequestTimeOutException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
