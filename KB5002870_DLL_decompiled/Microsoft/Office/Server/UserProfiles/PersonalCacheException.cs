using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalCacheException : SPException
{
	protected PersonalCacheException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public PersonalCacheException(PersonalCacheExceptionCode error, string errorMessage = null)
	{
	}
}
