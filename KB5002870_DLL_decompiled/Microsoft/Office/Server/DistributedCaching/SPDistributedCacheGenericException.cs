using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheGenericException : SPDistributedCacheException
{
	public SPDistributedCacheGenericException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheGenericException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheGenericException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheGenericException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
