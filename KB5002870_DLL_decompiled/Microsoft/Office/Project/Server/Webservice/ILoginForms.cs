using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("LoginForms")]
public interface ILoginForms
{
	bool Login(string username, string password);

	void Logoff();
}
