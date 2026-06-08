using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IRecordUndeclarationHandler
{
	RecordOperationResult OnUndeclare(SPListItem item);
}
