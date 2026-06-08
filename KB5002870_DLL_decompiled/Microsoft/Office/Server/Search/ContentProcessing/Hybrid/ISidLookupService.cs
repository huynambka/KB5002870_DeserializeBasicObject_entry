using System;
using System.Security.Principal;

namespace Microsoft.Office.Server.Search.ContentProcessing.Hybrid;

public interface ISidLookupService
{
	AdUserInfo Lookup(Guid tenantId, SecurityIdentifier sid);
}
