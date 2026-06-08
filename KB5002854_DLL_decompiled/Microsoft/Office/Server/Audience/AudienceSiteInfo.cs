using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AudienceSiteInfo
{
	public AudienceAccessRights AccessRights
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use SPServiceContext instead.")]
	public ServerContext CurrentServerContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("SiteGuid property is obsolete")]
	public Guid SiteGuid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("SiteURL property is obsolete")]
	public string SiteURL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public AudienceSiteInfo(ServerContext serverContext, AudienceAccessRights AccessRights)
	{
	}

	public AudienceSiteInfo(SPServiceContext serviceContext, AudienceAccessRights AccessRights)
	{
	}

	internal AudienceSiteInfo(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, AudienceAccessRights AccessRights)
	{
	}

	[Obsolete("AudienceSiteInfo constructor using the bCentral and bPublic parameters is obsolete")]
	public AudienceSiteInfo(ServerContext serverContext, bool bCentral, bool bPublic, AudienceAccessRights AccessRights)
	{
	}
}
