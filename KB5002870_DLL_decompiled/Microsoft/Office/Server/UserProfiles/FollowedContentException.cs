using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FollowedContentException : SPException
{
	protected FollowedContentException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public FollowedContentException(FollowedContentExceptionCode error, string errorMessage)
	{
	}
}
