using System;
using System.Net;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.Office.Server.Search.Administration.Query;

public interface ITenantRealmProvider
{
	Guid GetRealm(SPServiceContext context);

	SPIdentityContext ResolveIdentityContext(Guid realm);

	void AddCredentials(HttpWebRequest request, Guid realm);
}
