using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

internal interface ISecurityAuthorizationDataProvider
{
	Guid SiteId { get; }

	Guid CorrelationUid { get; }

	Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode();

	DataSet ReadEffectiveGlobalPermissions();

	DataSet ReadEffectiveCategoryPermissions(ISet<Guid> objUids, Guid objTypeUid);
}
