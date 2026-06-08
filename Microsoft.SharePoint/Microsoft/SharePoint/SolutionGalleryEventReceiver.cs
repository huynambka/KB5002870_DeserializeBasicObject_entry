using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011FA RID: 4602
	internal class SolutionGalleryEventReceiver : SPItemEventReceiver
	{
		// Token: 0x0600B761 RID: 46945 RVA: 0x004998ED File Offset: 0x00497AED
		public override void ItemDeleting(SPItemEventProperties properties)
		{
			SolutionGalleryEventReceiver.PreventModifyActivatedSolution(properties);
		}

		// Token: 0x0600B762 RID: 46946 RVA: 0x004998F5 File Offset: 0x00497AF5
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			SolutionGalleryEventReceiver.PreventModifyActivatedSolution(properties);
		}

		// Token: 0x0600B763 RID: 46947 RVA: 0x00499900 File Offset: 0x00497B00
		private static void PreventModifyActivatedSolution(SPItemEventProperties properties)
		{
			SPListItem listItem = properties.ListItem;
			if (listItem != null)
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				if (SolutionGalleryEventReceiver.IsSolutionGalleryItemActivated(listItem))
				{
					properties.ErrorMessage = SPResource.GetString("ErrorMessageCannotModifyActiveSolution", new object[0]);
					return;
				}
				properties.Status = SPEventReceiverStatus.Continue;
			}
		}

		// Token: 0x0600B764 RID: 46948 RVA: 0x00499944 File Offset: 0x00497B44
		private static bool IsSolutionGalleryItemActivated(SPListItem item)
		{
			SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue((string)item["Status"]);
			if (string.IsNullOrEmpty(spfieldLookupValue.LookupValue))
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
			SPFieldLookupValue spfieldLookupValue2 = new SPFieldLookupValue((string)item["SolutionGalleryItemId"]);
			int lookupId = spfieldLookupValue2.LookupId;
			return num2 == lookupId;
		}

		// Token: 0x04006BE3 RID: 27619
		private const string statusFieldName = "Status";

		// Token: 0x04006BE4 RID: 27620
		private const string solutionHashFieldName = "SolutionHash";

		// Token: 0x04006BE5 RID: 27621
		private const string hashFieldName = "Hash";

		// Token: 0x04006BE6 RID: 27622
		private const string idFieldName = "ID";

		// Token: 0x04006BE7 RID: 27623
		private const string solutionGalleryItemIdFieldName = "SolutionGalleryItemId";
	}
}
