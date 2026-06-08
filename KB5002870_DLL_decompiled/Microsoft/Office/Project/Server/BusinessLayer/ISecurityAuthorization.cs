using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ISecurityAuthorization
{
	bool IsRunningWithElevatedProjectServerPermissions { get; }

	Microsoft.Office.Project.Server.Library.Security.PermissionMode PermissionMode { get; }

	IPSAuthentication Authenticate();

	bool AccessCheckGlobal(Guid globalPermissionUid);

	bool AccessCheckProject(Guid categoryPermissionUid, Guid projUid);

	bool AccessCheckResource(Guid categoryPermissionUid, Guid resUid);

	bool AccessCheckGlobalAnyOf(IEnumerable<Guid> globalPermissionUids);

	bool AccessCheckProjectAnyOf(IEnumerable<Guid> categoryPermissionUids, Guid projUid);

	bool AccessCheckResourceAnyOf(IEnumerable<Guid> categoryPermissionUids, Guid resUid);

	PermissionBitmask GetGlobalPermissions();

	PermissionBitmask GetProjectPermissions(Guid projUid);

	PermissionBitmask GetResourcePermissions(Guid resUid);

	IDictionary<Guid, PermissionBitmask> GetProjectPermissions(ISet<Guid> projUids);

	IDictionary<Guid, PermissionBitmask> GetResourcePermissions(ISet<Guid> resUids);

	void RunWithElevatedProjectServerPermissions(Action action);

	T RunWithElevatedProjectServerPermissions<T>(Func<T> func);
}
