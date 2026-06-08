using System.Web.Services;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Webservice;

namespace Microsoft.Office.Project.Server.PSIAuth;

[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LoginWindows/", Name = "LoginWindows", Description = "Contains the Login web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class LoginWindows : WebService, ILoginWindows
{
	[WebMethod]
	public bool Login()
	{
		PJContext pJContext = PJContext.GetContext(isWebServiceCall: true, ignoreCachedContext: true);
		if (pJContext != null)
		{
			pJContext.RemoveDelegation();
			return true;
		}
		return false;
	}

	[WebMethod]
	public void Logoff()
	{
		PSIAuthUtil.Signout();
	}
}
