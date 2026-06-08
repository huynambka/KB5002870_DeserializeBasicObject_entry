using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.StsAdmin;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPStsadmCommand
{
	int Run(string command, StringDictionary keyValues, out string output);

	string GetHelpMessage(string command);
}
