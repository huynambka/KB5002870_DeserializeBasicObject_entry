using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidFeedSchemaMappingException : Exception
{
	public InvalidFeedSchemaMappingException()
	{
	}

	public InvalidFeedSchemaMappingException(string msg)
	{
	}

	public InvalidFeedSchemaMappingException(string msg, Exception e)
	{
	}

	protected InvalidFeedSchemaMappingException(SerializationInfo i, StreamingContext c)
	{
	}
}
