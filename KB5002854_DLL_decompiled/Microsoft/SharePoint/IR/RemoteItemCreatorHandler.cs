using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class RemoteItemCreatorHandler : BaseHandler
{
	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		DateTime? dateTime = null;
		if (context.SourceItem.File != null)
		{
			dateTime = context.SourceItem.File.TimeCreated;
		}
		else if (context.SourceItem.Folder != null)
		{
			dateTime = context.SourceItem.Folder.TimeCreated;
		}
		else
		{
			ULS.SendTraceTag(24479558u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get created date in UTC since the source item is neither a file nor folder.");
		}
		if (dateTime.HasValue)
		{
			aIRReference.RemoteItemCreatedDateTime = dateTime.Value;
		}
		SPUser user = BaseHandler.GetUser(context.SourceItem, SPBuiltInFieldId.Author);
		aIRReference.RemoteItemCreatorDisplayName = user.Name;
		aIRReference.RemoteItemCreatorID = user.LoginName;
		aIRReference.RemoteItemCreatorSipAddress = user.SipAddress;
	}
}
