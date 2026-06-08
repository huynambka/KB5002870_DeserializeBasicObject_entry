using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MySiteProfileHandler : IProfileEventInterface
{
	public virtual bool PreProfileDeleted(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("use PreProfileDeleted(UserProfile profile) instead.")]
	public virtual bool PreProfileDeleted(ServerContext context, UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("use SetMySiteOwner(UserProfile profile, string newOwner) instead.")]
	public virtual void SetMySiteOwner(ServerContext context, UserProfile profile, string newOwner)
	{
	}

	public virtual void SetMySiteOwner(UserProfile profile, string newOwner)
	{
	}

	internal static void SendMail(SPWeb web, string recipients, string subject, string emailBody)
	{
	}
}
