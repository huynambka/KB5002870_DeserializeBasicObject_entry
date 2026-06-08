using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EC6 RID: 7878
	internal static class SPSharingHintHelper
	{
		// Token: 0x06013804 RID: 79876 RVA: 0x0078B440 File Offset: 0x00789640
		internal static string GetNewHashIfDirty(SPListItem targetListItem, SPFieldUserValueCollection cachedSharedWithUsers, List<SPObjectSharingInformationUser> completeSharedWithUsers, string sharingHintHashFieldInternalName)
		{
			if (targetListItem == null || completeSharedWithUsers == null || cachedSharedWithUsers == null || sharingHintHashFieldInternalName == null || sharingHintHashFieldInternalName.Length == 0)
			{
				ULS.SendTraceTag(7094627U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "SPSharingHintHelper.GetNewHashIfDirty: Failed to get new hash for list item '{0}'.", new object[] { targetListItem.Url });
			}
			else
			{
				object obj = targetListItem[sharingHintHashFieldInternalName];
				string text = obj as string;
				string text2 = SPSharingHintHelper.CreateSharingHintHash(completeSharedWithUsers, cachedSharedWithUsers);
				if (string.Compare(text, text2, true) != 0)
				{
					return text2;
				}
			}
			return "";
		}

		// Token: 0x06013805 RID: 79877 RVA: 0x0078B4D8 File Offset: 0x007896D8
		private static string CreateSharingHintHash(List<SPObjectSharingInformationUser> completeSharedWithUsers, SPFieldUserValueCollection cachedSharedWithUsers)
		{
			if (completeSharedWithUsers == null || cachedSharedWithUsers == null)
			{
				return "";
			}
			int count = completeSharedWithUsers.Count;
			int count2 = cachedSharedWithUsers.Count;
			StringBuilder stringBuilder = new StringBuilder();
			completeSharedWithUsers.Sort((SPObjectSharingInformationUser a, SPObjectSharingInformationUser b) => a.ID.CompareTo(b.ID));
			for (int i = 0; i < count; i++)
			{
				stringBuilder.Append(SPSharingHintHelper.FormatStringForHash(completeSharedWithUsers[i].User.ID.ToString()));
				if (i != count - 1)
				{
					stringBuilder.Append(";");
				}
			}
			if (count2 > 0)
			{
				stringBuilder.Append(";");
			}
			for (int j = 0; j < count2; j++)
			{
				stringBuilder.Append(SPSharingHintHelper.FormatStringForHash(cachedSharedWithUsers[j].User.ID.ToString()));
				if (j != count2 - 1)
				{
					stringBuilder.Append(";");
				}
			}
			string text = stringBuilder.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return "0;";
			}
			return text.GetHashCode().ToString();
		}

		// Token: 0x06013806 RID: 79878 RVA: 0x0078B5ED File Offset: 0x007897ED
		private static string FormatStringForHash(string stringToFormat)
		{
			if (string.IsNullOrEmpty(stringToFormat))
			{
				return "0;";
			}
			return stringToFormat.Length + ";" + stringToFormat;
		}
	}
}
