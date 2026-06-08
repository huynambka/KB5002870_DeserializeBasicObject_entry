using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SPDistributedCacheServerStillConfiguringException : SPDistributedCacheException
{
	public SPDistributedCacheServerStillConfiguringException()
		: this("Exception is thrown from SPDistributedCache internal execution!")
	{
	}

	public SPDistributedCacheServerStillConfiguringException(string msg)
		: base(msg)
	{
	}

	public SPDistributedCacheServerStillConfiguringException(string msg, Exception e)
		: base(msg, e)
	{
	}

	protected SPDistributedCacheServerStillConfiguringException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
