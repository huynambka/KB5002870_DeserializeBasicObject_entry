using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentJobReportCollection : ListItemBasedReadOnlyCollection<ContentDeploymentJobReport>
{
	public ContentDeploymentJobReportCollection(SPListItemCollection listItems)
		: base(listItems)
	{
	}

	internal override ContentDeploymentJobReport CreateItemInstance(object itemToWrap)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPListItem listItem = (SPListItem)itemToWrap;
		ContentDeploymentJobReport contentDeploymentJobReport = new ContentDeploymentJobReport();
		contentDeploymentJobReport.Initialize(listItem, isNewlyCreated: false);
		return contentDeploymentJobReport;
	}
}
