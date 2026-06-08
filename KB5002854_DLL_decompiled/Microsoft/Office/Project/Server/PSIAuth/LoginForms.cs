using System.Web.Services;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Webservice;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.Office.Project.Server.PSIAuth;

[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LoginForms/", Name = "LoginForms", Description = "Contains the Login web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class LoginForms : WebService, ILoginForms
{
	[WebMethod]
	public bool Login(string username, string password)
	{
		bool flag = SPClaimsUtility.AuthenticateFormsUser(SPAlternateUrl.ContextUri, username, password);
		if (flag)
		{
			PJContext pJContext = PJContext.GetContext(isWebServiceCall: true, ignoreCachedContext: true);
			if (pJContext != null)
			{
				pJContext.RemoveDelegation();
				return flag;
			}
			return false;
		}
		return false;
	}

	[WebMethod]
	public void Logoff()
	{
		PSIAuthUtil.Signout();
	}
}
