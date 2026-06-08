using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SmtUtilities
{
	internal static void MoveItemToFolder(SPListItem item, SPFolder folder, string navigateUrl)
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(item);
		ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(folder);
		SmtInvokeCommonOperations.MoveItems(new string[1] { objectSerializer.Id }, objectSerializer2.Id, navigateUrl);
	}

	internal static void MoveItemToList(SPListItem item, SPList list, string navigateUrl)
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(item);
		ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(list);
		SmtInvokeCommonOperations.MoveItems(new string[1] { objectSerializer.Id }, objectSerializer2.Id, navigateUrl);
	}

	internal static string SerializedWebId(SPWeb web)
	{
		return ObjectSerializer.GetObjectSerializer(web).Id;
	}

	internal static string SerializedListId(SPList list)
	{
		return ObjectSerializer.GetObjectSerializer(list).Id;
	}
}
