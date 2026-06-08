using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class InvalidUpdateOperationException : UserProfileException
{
	public InvalidUpdateOperationException()
	{
	}

	public InvalidUpdateOperationException(string msg)
	{
	}

	public InvalidUpdateOperationException(string msg, Exception e)
	{
	}

	protected InvalidUpdateOperationException(SerializationInfo i, StreamingContext c)
	{
	}
}
