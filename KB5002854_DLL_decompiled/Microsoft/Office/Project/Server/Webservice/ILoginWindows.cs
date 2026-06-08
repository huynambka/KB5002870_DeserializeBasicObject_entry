using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("LoginWindows")]
public interface ILoginWindows
{
	bool Login();

	void Logoff();
}
