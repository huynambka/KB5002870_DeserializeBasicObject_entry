using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentPathCollection : ListItemBasedCollection<ContentDeploymentPath>
{
	protected internal override string MaxNumberItemsExceededErrorMsg => Resources.GetFormattedString("CDErrorMaxCDPathsExceededError", 2000u);

	public ContentDeploymentPathCollection(SPListItemCollection listItems)
		: base(listItems)
	{
	}

	internal override ContentDeploymentPath CreateItemInstance()
	{
		return new ContentDeploymentPath(this);
	}

	internal override ContentDeploymentPath CreateItemInstance(object itemToWrap)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new ContentDeploymentPath((SPListItem)itemToWrap, this);
	}
}
