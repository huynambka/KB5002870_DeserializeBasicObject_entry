using System;
using System.Net;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.Administration.Query;

public class TenantRealmProvider : ITenantRealmProvider
{
	public void AddCredentials(HttpWebRequest webRequest, Guid realm)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			webRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			webRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(ResolveIdentityContext(realm), (string)null, realm.ToString());
			webRequest.PreAuthenticate = true;
		});
	}

	public Guid GetRealm(SPServiceContext context)
	{
		throw new NotImplementedException();
	}

	public SPIdentityContext ResolveIdentityContext(Guid realm)
	{
		throw new NotImplementedException();
	}
}
