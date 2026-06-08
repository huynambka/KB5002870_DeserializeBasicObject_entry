using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class OthersHandler : BaseHandler
{
	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		aIRReference.Title = context.SourceItem.Name;
		aIRReference.ChildCount = GetChildCount(context, aIRReference);
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ClickThroughIdKillSwitch, "11/17/2017", "ClickThroughIdKillSwitch") && !string.IsNullOrEmpty(context.ClickThroughId))
		{
			aIRReference.ClickThroughId = context.ClickThroughId;
		}
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ContentMigrationDateTimeKillSwitch, "11/17/2017", "ContentMigrationDateTimeKillSwitch") && context.ContentMigrationDateTime.HasValue)
		{
			aIRReference.ContentMigrationDateTime = context.ContentMigrationDateTime.Value;
		}
	}

	private static int GetChildCount(SharedWithContext context, IRReference aIRReference)
	{
		return context.SourceItem.Folder?.ItemCount ?? 0;
	}
}
