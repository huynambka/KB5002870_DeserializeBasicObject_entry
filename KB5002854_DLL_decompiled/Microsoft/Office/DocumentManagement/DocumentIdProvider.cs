using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DocumentIdProvider
{
	public abstract bool DoCustomSearchBeforeDefaultSearch { get; }

	public abstract string GenerateDocumentId(SPListItem listItem);

	public abstract string GetSampleDocumentIdText(SPSite site);

	public abstract string[] GetDocumentUrlsById(SPSite site, string documentId);
}
