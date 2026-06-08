using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentJobCollection : ListItemBasedCollection<ContentDeploymentJob>
{
	protected internal override string MaxNumberItemsExceededErrorMsg => Resources.GetFormattedString("CDErrorMaxCDJobsExceededError", 2000u);

	public ContentDeploymentJobCollection(SPListItemCollection listItems)
		: base(listItems)
	{
	}

	internal override ContentDeploymentJob CreateItemInstance()
	{
		return new ContentDeploymentJob(this);
	}

	internal override ContentDeploymentJob CreateItemInstance(object itemToWrap)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new ContentDeploymentJob((SPListItem)itemToWrap, this);
	}
}
