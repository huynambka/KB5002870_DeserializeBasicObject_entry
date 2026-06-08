using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheNotEnoughCacheHostsPresentException : SPDistributedCacheException
{
	public SPDistributedCacheNotEnoughCacheHostsPresentException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheNotEnoughCacheHostsPresentException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheNotEnoughCacheHostsPresentException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheNotEnoughCacheHostsPresentException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
