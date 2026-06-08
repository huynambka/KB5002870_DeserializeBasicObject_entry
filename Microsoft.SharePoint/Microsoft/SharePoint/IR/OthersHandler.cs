using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD8 RID: 7128
	internal class OthersHandler : BaseHandler
	{
		// Token: 0x06011B53 RID: 72531 RVA: 0x006D8B94 File Offset: 0x006D6D94
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			aIRReference.Title = context.SourceItem.Name;
			aIRReference.ChildCount = OthersHandler.GetChildCount(context, aIRReference);
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ClickThroughIdKillSwitch, "11/17/2017", "ClickThroughIdKillSwitch") && !string.IsNullOrEmpty(context.ClickThroughId))
			{
				aIRReference.ClickThroughId = context.ClickThroughId;
			}
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ContentMigrationDateTimeKillSwitch, "11/17/2017", "ContentMigrationDateTimeKillSwitch") && context.ContentMigrationDateTime != null)
			{
				aIRReference.ContentMigrationDateTime = context.ContentMigrationDateTime.Value;
			}
		}

		// Token: 0x06011B54 RID: 72532 RVA: 0x006D8C28 File Offset: 0x006D6E28
		private static int GetChildCount(SharedWithContext context, IRReference aIRReference)
		{
			SPFolder folder = context.SourceItem.Folder;
			if (folder != null)
			{
				return folder.ItemCount;
			}
			return 0;
		}
	}
}
