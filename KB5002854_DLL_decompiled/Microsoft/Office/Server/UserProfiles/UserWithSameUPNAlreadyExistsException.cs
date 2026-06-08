using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserWithSameUPNAlreadyExistsException : UserProfileException
{
	public Guid[] FailedObjectGuids
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserWithSameUPNAlreadyExistsException(string msg)
	{
	}

	public UserWithSameUPNAlreadyExistsException(string msg, Exception e, Guid[] failedGuids)
	{
	}

	protected UserWithSameUPNAlreadyExistsException(SerializationInfo i, StreamingContext c)
	{
	}

	public UserWithSameUPNAlreadyExistsException(string msg, Guid[] failedGuids)
	{
	}
}
