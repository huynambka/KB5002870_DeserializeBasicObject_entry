using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileChangeToken
{
	internal DateTime ChangeTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal long EventId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal ProfileType ProfileType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int Version
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public UserProfileChangeToken()
	{
	}

	internal UserProfileChangeToken(UserProfileChangeCollection changeCollection, UserProfileChangeToken originalToken)
	{
	}

	public UserProfileChangeToken(long eventId, DateTime changeTime)
	{
	}

	public UserProfileChangeToken(string changeToken)
	{
	}

	public UserProfileChangeToken(DateTime date)
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public UserProfileChangeToken(ServerContext serverContext, ProfileType profileType)
	{
	}

	public UserProfileChangeToken(SPServiceContext serviceContext, ProfileType profileType)
	{
	}

	internal UserProfileChangeToken(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, Guid partitionID, ProfileType profileType)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
