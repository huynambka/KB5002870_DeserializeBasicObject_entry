using System;

namespace Microsoft.SharePoint;

internal class SolutionGalleryEventReceiver : SPItemEventReceiver
{
	private const string statusFieldName = "Status";

	private const string solutionHashFieldName = "SolutionHash";

	private const string hashFieldName = "Hash";

	private const string idFieldName = "ID";

	private const string solutionGalleryItemIdFieldName = "SolutionGalleryItemId";

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		PreventModifyActivatedSolution(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		PreventModifyActivatedSolution(properties);
	}

	private static void PreventModifyActivatedSolution(SPItemEventProperties properties)
	{
		SPListItem listItem = properties.ListItem;
		if (listItem != null)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			if (IsSolutionGalleryItemActivated(listItem))
			{
				properties.ErrorMessage = SPResource.GetString("ErrorMessageCannotModifyActiveSolution");
			}
			else
			{
				properties.Status = SPEventReceiverStatus.Continue;
			}
		}
	}

	private static bool IsSolutionGalleryItemActivated(SPListItem item)
	{
		SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue((string)item["Status"]);
		if (string.IsNullOrEmpty(sPFieldLookupValue.LookupValue))
		{
			return false;
		}
		string text = (string)item["SolutionHash"];
		string text2 = (string)item["Hash"];
		if (string.IsNullOrEmpty(text2))
		{
			return false;
		}
		int num = text2.IndexOf(";#", StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		num += ";#".Length;
		string text3 = text2.Substring(num, text2.Length - num);
		if (text != text3)
		{
			return false;
		}
		int num2 = (int)item["ID"];
		SPFieldLookupValue sPFieldLookupValue2 = new SPFieldLookupValue((string)item["SolutionGalleryItemId"]);
		int lookupId = sPFieldLookupValue2.LookupId;
		if (num2 != lookupId)
		{
			return false;
		}
		return true;
	}
}
