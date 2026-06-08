using System;
using System.Collections;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMDeleteEventArgs : EventArgs
{
	private string objType;

	private string objName;

	private string listName;

	private ArrayList itemIds;

	private ArrayList containercodes;

	private string[] allowedContainerTypes = new string[9] { "SPWeb", "SPFolder", "SPList", "Area", "SPListingsList", "SPPagesList", "SPListItem", "SPPage", "SPListing" };

	public string ObjectName => objName;

	public string ListName => listName;

	public string ObjectType => objType;

	public ArrayList ItemIds => itemIds;

	public ArrayList Containers => containercodes;

	private SMDeleteEventArgs()
	{
	}

	public SMDeleteEventArgs(ArrayList targets)
	{
		containercodes = targets;
	}

	public SMDeleteEventArgs(string containerType, string container, string listName, ArrayList ids)
	{
		CommonUtilities.ConfirmNotNull(containerType, "containerType");
		CommonUtilities.ConfirmNotNull(container, "container");
		CommonUtilities.ConfirmNotNull(ids, "ids");
		if (listName != null || ids.Count != 0 || (listName != null && ids.Count > 0))
		{
			throw new ArgumentException(Resources.GetFormattedString("BothOrNeitherListAndIdsMustBeSpecified", (listName == null) ? "null" : listName, ids.Count));
		}
		objType = "";
		for (int i = 0; i < allowedContainerTypes.Length; i = checked(i + 1))
		{
			if (containerType == allowedContainerTypes[i])
			{
				objType = containerType;
				break;
			}
		}
		objName = container;
		this.listName = listName;
		itemIds = ids;
	}
}
