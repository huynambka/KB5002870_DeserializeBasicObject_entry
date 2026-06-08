using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("06625B52-95AC-4c15-954C-E90657A11523")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ProfileDBCacheServiceClient : Microsoft.Office.Server.UserProfiles.MossClientBase<Microsoft.Office.Server.UserProfiles.IProfileDBCacheService>, IDisposable
{
	protected override bool RequireDelegation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileDBCacheServiceClient(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, SPServiceLoadBalancer loadBalancer)
	{
	}

	protected override void ExecuteOnChannel(string operationName, CodeBlock codeBlock)
	{
	}

	internal List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetUserData(Microsoft.Office.Server.UserProfiles.Cache.UserSearchCriteria searchCriteria)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.UserProfiles.Cache.UserMembershipData> GetMemberships(Microsoft.Office.Server.UserProfiles.Cache.UserMembershipSearchCriteria searchCriteria)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.UserProfiles.Cache.MemberGroupData> GetMemberGroupData(Microsoft.Office.Server.UserProfiles.Cache.MemberGroupSearchCriteria searchCriteria)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string VirtualPath()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public new void Dispose()
	{
	}
}
