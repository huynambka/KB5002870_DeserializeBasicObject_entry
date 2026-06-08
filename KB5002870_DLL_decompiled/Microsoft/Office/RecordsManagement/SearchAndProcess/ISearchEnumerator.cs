using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISearchEnumerator : IEnumerator
{
	bool IsNull { get; }
}
