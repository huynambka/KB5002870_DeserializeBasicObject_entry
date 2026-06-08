using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class RemoteItemModiferHandler : BaseHandler
{
	private readonly bool forCheckingUpdate;

	internal RemoteItemModiferHandler()
	{
	}

	internal RemoteItemModiferHandler(bool forCheckingUpdate)
	{
		this.forCheckingUpdate = forCheckingUpdate;
	}

	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		DateTime? dateTime = null;
		if (context.SourceItem.File != null)
		{
			dateTime = context.SourceItem.File.TimeLastModified;
		}
		else if (context.SourceItem.Folder != null)
		{
			dateTime = context.SourceItem.Folder.TimeLastModified;
		}
		else
		{
			ULS.SendTraceTag(24479559u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get modified date in UTC since the source item is neither a file or folder.");
		}
		if (dateTime.HasValue)
		{
			aIRReference.RemoteItemModifiedDateTime = dateTime.Value;
		}
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ImproveSyncJobPerfKillSwitch, "1/3/2018", "Improve the performance of the sync job"))
		{
			PopulateModifierInfo(context.SourceItem, aIRReference);
			return;
		}
		SPUser user = BaseHandler.GetUser(context.SourceItem, SPBuiltInFieldId.Editor);
		aIRReference.RemoteItemModifierDisplayName = user.Name;
		aIRReference.RemoteItemModifierID = user.LoginName;
		aIRReference.RemoteItemModifierSipAddress = user.SipAddress;
	}

	private void PopulateModifierInfo(SPListItem sourceItem, IRReference aIRReference)
	{
		if (forCheckingUpdate)
		{
			aIRReference.RemoteItemModifierDisplayName = GetLookupFieldValue(sourceItem, "EditorTitle");
			aIRReference.RemoteItemModifierID = GetLookupFieldValue(sourceItem, "EditorLoginName");
			aIRReference.RemoteItemModifierSipAddress = GetLookupFieldValue(sourceItem, "EditorSipAddress");
		}
		else
		{
			SPUser user = BaseHandler.GetUser(sourceItem, SPBuiltInFieldId.Editor);
			aIRReference.RemoteItemModifierDisplayName = user.Name;
			aIRReference.RemoteItemModifierID = user.LoginName;
			aIRReference.RemoteItemModifierSipAddress = user.SipAddress;
		}
	}

	private static string GetLookupFieldValue(SPListItem listItem, string fieldName)
	{
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(listItem[fieldName] as string);
		return sPFieldLookupValueCollection[0].LookupValue;
	}
}
