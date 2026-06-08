using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class DirectoryAccessLocal : DirectoryAccess
{
	private DirectorySession directorySession;

	private int dynamicGroupsLimit;

	internal DirectoryAccessLocal(int dynamicGroupsLimit)
	{
		this.dynamicGroupsLimit = dynamicGroupsLimit;
	}

	internal override void Open(string siteUrl)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected O, but got Unknown
			SPServiceContext val = SPServiceContext.Current ?? SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(17876488u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DirectoryAccess: Opening directory session with service context for site subscription ID <name>{0}</name>", val.SiteSubscriptionId.Id);
			}
			SPServiceContextScope val2 = new SPServiceContextScope(val);
			try
			{
				directorySession = new DirectorySession();
				directorySession.ClientType = "SearchQueryAugmentation";
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		});
	}

	internal override Guid GetUserId(string principalName)
	{
		if (directorySession == null)
		{
			throw new InvalidOperationException("Can't get user ID for principal:  No session to federated directory. (Federated directory not available on this machine?)");
		}
		return directorySession.GetDirectoryObjectId("PrincipalName", (object)principalName, (DirectoryObjectType)1);
	}

	internal override IEnumerable<Guid> GetMembership(string principalName)
	{
		if (directorySession == null)
		{
			throw new InvalidOperationException("Can't get group memberships for user:  No session to federated directory. (Federated directory not available on this machine?)");
		}
		int limit = dynamicGroupsLimit;
		if (limit < 0)
		{
			limit = int.MaxValue;
		}
		LinkRequestSchema val = new LinkRequestSchema();
		val.Name = "Membership";
		val.IncludeTotalCount = true;
		val.DirectoryObjectSubType = 1;
		val.Count = limit + 1;
		LinkRequestSchema membershipRequestSchema = val;
		UserRequestSchema userRequestSchema = new UserRequestSchema();
		((RequestSchema)userRequestSchema).Links.Add(membershipRequestSchema);
		KeyValuePair<string, object>[] matchProperty = new KeyValuePair<string, object>[1]
		{
			new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, principalName)
		};
		IEnumerable<User> users = directorySession.GetUsers((IEnumerable<KeyValuePair<string, object>>)matchProperty, (MatchOption)0, userRequestSchema);
		User user = users.FirstOrDefault();
		if (user == null)
		{
			throw new InternalQueryErrorException(string.Format("DirectoryAccess: Failed to get user object for user principal name <name>{0}</name>", principalName ?? "(unknown)"));
		}
		ULS.SendTraceTag(5595726u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DirectoryAccess: Got user object for user principal name <name>{0}</name>", principalName ?? "(unknown)");
		LinkCollection m = user.Membership;
		if (((DirectoryObjectAttributeCollection<Link>)(object)m).Count > limit)
		{
			throw new InternalQueryErrorException($"User <name>{principalName}</name> is member of too many unified groups, limit is {limit}");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx))
		{
			GroupRequestSchema val2 = new GroupRequestSchema();
			((RequestSchema)val2).Properties.Add(((BuiltInProperties)Group.BuiltInSchema.Properties).DisplayName);
			IEnumerable<Guid> enumerable = ((IEnumerable<Link>)m).Select((Link x) => x.TargetObjectId);
			IEnumerable<Group> groups = directorySession.GetGroups(enumerable, val2);
			foreach (Group item in groups)
			{
				ULS.SendTraceTag(5595727u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "DirectoryAccess: Member of group <name>{0}</name>", item.DisplayName);
			}
		}
		foreach (Link gm in (DirectoryObjectAttributeCollection<Link>)(object)m)
		{
			yield return gm.TargetObjectId;
		}
	}

	protected override void Dispose(bool disposing)
	{
	}
}
