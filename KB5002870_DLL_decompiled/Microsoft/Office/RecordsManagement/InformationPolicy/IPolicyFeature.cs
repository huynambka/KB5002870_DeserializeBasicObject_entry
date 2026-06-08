using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IPolicyFeature
{
	void OnGlobalCustomDataChange(PolicyFeature feature);

	void OnCustomDataChange(PolicyItem policyItem, SPContentType ct);

	bool ProcessListItem(SPSite site, PolicyItem policyItem, SPListItem listItem);

	bool ProcessListItemOnRemove(SPSite site, SPListItem listItem);

	void Register(SPContentType ct);

	void UnRegister(SPContentType ct);
}
