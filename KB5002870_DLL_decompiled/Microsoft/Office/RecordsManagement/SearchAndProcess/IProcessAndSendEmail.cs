using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IProcessAndSendEmail : IProcess
{
	void StartEmail(StringBuilder sbEmail, string[] args);

	void EndEmail(StringBuilder sbEmail, string[] args);
}
