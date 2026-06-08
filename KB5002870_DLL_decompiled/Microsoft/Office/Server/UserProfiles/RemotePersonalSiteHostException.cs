using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class RemotePersonalSiteHostException : UserProfileException
{
	internal string RemotePersonalSiteHostUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public RemotePersonalSiteHostException()
	{
	}

	public RemotePersonalSiteHostException(string msg)
	{
	}

	public RemotePersonalSiteHostException(string msg, Exception e)
	{
	}

	protected RemotePersonalSiteHostException(SerializationInfo i, StreamingContext c)
	{
	}
}
