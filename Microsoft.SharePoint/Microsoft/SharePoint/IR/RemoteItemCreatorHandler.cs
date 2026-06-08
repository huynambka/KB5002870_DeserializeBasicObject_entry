using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BDA RID: 7130
	internal class RemoteItemCreatorHandler : BaseHandler
	{
		// Token: 0x06011B5A RID: 72538 RVA: 0x006D8DA0 File Offset: 0x006D6FA0
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			DateTime? dateTime = null;
			if (context.SourceItem.File != null)
			{
				dateTime = new DateTime?(context.SourceItem.File.TimeCreated);
			}
			else if (context.SourceItem.Folder != null)
			{
				dateTime = new DateTime?(context.SourceItem.Folder.TimeCreated);
			}
			else
			{
				ULS.SendTraceTag(24479558U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get created date in UTC since the source item is neither a file nor folder.");
			}
			if (dateTime != null)
			{
				aIRReference.RemoteItemCreatedDateTime = dateTime.Value;
			}
			SPUser user = BaseHandler.GetUser(context.SourceItem, SPBuiltInFieldId.Author);
			aIRReference.RemoteItemCreatorDisplayName = user.Name;
			aIRReference.RemoteItemCreatorID = user.LoginName;
			aIRReference.RemoteItemCreatorSipAddress = user.SipAddress;
		}
	}
}
