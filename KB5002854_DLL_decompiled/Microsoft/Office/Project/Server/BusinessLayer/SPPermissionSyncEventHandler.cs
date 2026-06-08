using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPPermissionSyncEventHandler
{
	private SPSecurityModeLogic _spSecurityModeLogic;

	private IPlatformContext _context;

	private HashSet<int> _usersToSync = new HashSet<int>();

	private HashSet<Tuple<int, int>> _groupMembersToSync = new HashSet<Tuple<int, int>>();

	private HashSet<int> _groupsToSync = new HashSet<int>();

	private bool _syncAllGroupsWithoutMembers;

	private bool _ensureSPGroupsForSPSecurityMode;

	private bool _syncProjectSiteGroupAssociations;

	public SPPermissionSyncEventHandler(SPSecurityModeLogic spPSecurityModeLogic, IPlatformContext context)
	{
		_spSecurityModeLogic = spPSecurityModeLogic;
		_context = context;
	}

	public void ExecuteMinimumOperationSet()
	{
		_context.Error.SendTraceTag(1914517u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Executing minumum operation set for site:{0}", _context.Site.Url);
		if (_usersToSync.Any())
		{
			_context.Error.SendTraceTag(1914518u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Calling SyncUserInformation for userIds:{0}", string.Join(",", _usersToSync));
			_spSecurityModeLogic.SyncUserInformation(_usersToSync);
		}
		if (_syncAllGroupsWithoutMembers)
		{
			_context.Error.SendTraceTag(1914519u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Calling SyncAllSPGroupsToProject(without members)");
			_spSecurityModeLogic.SyncAllSPGroupsToProject(includeMembers: false);
		}
		_groupMembersToSync = _groupMembersToSync.Where((Tuple<int, int> mi) => !_groupsToSync.Contains(mi.Item1)).ToSet();
		if (_groupsToSync.Any())
		{
			_groupsToSync.Apply(delegate(int groupId)
			{
				_context.Error.SendTraceTag(1914520u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Calling SyncSingleSPGroupToProject for groupId:{0}", groupId);
				_spSecurityModeLogic.SyncSingleSPGroupToProject(groupId);
			});
		}
		if (_groupMembersToSync.Any())
		{
			_groupMembersToSync.Apply(delegate(Tuple<int, int> mi)
			{
				_context.Error.SendTraceTag(1914521u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Calling SyncSingleSPGroupMemberToProject for groupId:{0}, userId:{1}", mi.Item1, mi.Item2);
				_spSecurityModeLogic.SyncSingleSPGroupMemberToProject(mi.Item1, mi.Item2);
			});
		}
		if (_ensureSPGroupsForSPSecurityMode)
		{
			_context.Error.SendTraceTag(1914522u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Calling EnsureSPGroupsForSPSecurityMode");
			_spSecurityModeLogic.EnsureSPGroupsForSPSecurityMode();
		}
		if (_syncProjectSiteGroupAssociations)
		{
			_context.Error.SendTraceTag(1914523u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: Calling SyncProjectSiteGroupAssociations");
			_spSecurityModeLogic.SyncProjectSiteGroupAssociations(null);
		}
	}

	public void OnAddUser(int userId)
	{
		_context.Error.SendTraceTag(264417u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnAddUser(site:{0}, userId:{1})", _context.Site.Url, userId);
		_usersToSync.Add(userId);
	}

	public void OnUpdateUser(int userId)
	{
		_context.Error.SendTraceTag(264418u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnUpdateUser(site:{0}, userId:{1})", _context.Site.Url, userId);
		_usersToSync.Add(userId);
	}

	public void OnMemberAddGroup(int groupId, int userId)
	{
		_context.Error.SendTraceTag(264419u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnMemberAddGroup(site:{0}, groupId:{1}, userId:{2})", _context.Site.Url, groupId, userId);
		_groupMembersToSync.Add(Tuple.Create(groupId, userId));
	}

	public void OnMemberDeleteGroup(int groupId, int userId)
	{
		_context.Error.SendTraceTag(266241u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnMemberDeleteGroup(site:{0}, groupId:{1}, userId:{2})", _context.Site.Url, groupId, userId);
		_groupMembersToSync.Add(Tuple.Create(groupId, userId));
	}

	public void OnAddGroup(int groupId)
	{
		_context.Error.SendTraceTag(837389u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnAddGroup(site:{0}, groupId:{1})", _context.Site.Url, groupId);
		_groupsToSync.Add(groupId);
	}

	public void OnUpdateGroup(int groupId)
	{
		_context.Error.SendTraceTag(837390u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnUpdateGroup(site:{0}, groupId:{1})", _context.Site.Url, groupId);
		_ensureSPGroupsForSPSecurityMode = true;
		_groupsToSync.Add(groupId);
	}

	public void OnDeleteGroup(int groupId)
	{
		_context.Error.SendTraceTag(266242u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnDeleteGroup(site:{0}, groupId:{1})", _context.Site.Url, groupId);
		_ensureSPGroupsForSPSecurityMode = true;
		_groupsToSync.Add(groupId);
		_syncProjectSiteGroupAssociations = true;
	}

	public void OnAddWeb(Guid webId)
	{
		_context.Error.SendTraceTag(837391u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnAddWeb(site:{0}, webId:{1})", _context.Site.Url, webId);
		_syncAllGroupsWithoutMembers = true;
		_syncProjectSiteGroupAssociations = true;
	}

	public void OnChangeWeb(Guid webId)
	{
		_context.Error.SendTraceTag(837392u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnChangeWeb(site:{0}, webId:{1})", _context.Site.Url, webId);
		_syncAllGroupsWithoutMembers = true;
		_syncProjectSiteGroupAssociations = true;
	}

	public void OnDeleteWeb(Guid webId)
	{
		_context.Error.SendTraceTag(837393u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPPermissionSyncEventHandler: OnDeleteWeb(site:{0}, webId:{1})", _context.Site.Url, webId);
		_syncAllGroupsWithoutMembers = true;
		_syncProjectSiteGroupAssociations = true;
	}
}
