using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface IAclCache
{
	SPReusableAcl this[Guid key] { get; set; }

	bool ContainsAllAcls { get; }

	bool TooManyAcls { get; }

	SPBasePermissions GetEffectivePermissions(Guid scopeId, SPWeb contextWeb);

	SPReusableAcl GetAclForScope(Guid scopeId, bool disposeOfSite = false);

	bool UserHasRights(Guid scopeId, SPBasePermissions requiredPermissions, SPWeb contextWeb);

	void LoadAllAcls(SPSite site);

	Dictionary<Guid, SPBasePermissions> GetEffectiveRightsForAllAcls(SPSite site, SPWeb web);
}
