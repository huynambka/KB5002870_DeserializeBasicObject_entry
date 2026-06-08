using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BDB RID: 7131
	internal class RemoteItemModiferHandler : BaseHandler
	{
		// Token: 0x06011B5C RID: 72540 RVA: 0x006D8E6A File Offset: 0x006D706A
		internal RemoteItemModiferHandler()
		{
		}

		// Token: 0x06011B5D RID: 72541 RVA: 0x006D8E72 File Offset: 0x006D7072
		internal RemoteItemModiferHandler(bool forCheckingUpdate)
		{
			this.forCheckingUpdate = forCheckingUpdate;
		}

		// Token: 0x06011B5E RID: 72542 RVA: 0x006D8E84 File Offset: 0x006D7084
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			DateTime? dateTime = null;
			if (context.SourceItem.File != null)
			{
				dateTime = new DateTime?(context.SourceItem.File.TimeLastModified);
			}
			else if (context.SourceItem.Folder != null)
			{
				dateTime = new DateTime?(context.SourceItem.Folder.TimeLastModified);
			}
			else
			{
				ULS.SendTraceTag(24479559U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get modified date in UTC since the source item is neither a file or folder.");
			}
			if (dateTime != null)
			{
				aIRReference.RemoteItemModifiedDateTime = dateTime.Value;
			}
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ImproveSyncJobPerfKillSwitch, "1/3/2018", "Improve the performance of the sync job"))
			{
				this.PopulateModifierInfo(context.SourceItem, aIRReference);
				return;
			}
			SPUser user = BaseHandler.GetUser(context.SourceItem, SPBuiltInFieldId.Editor);
			aIRReference.RemoteItemModifierDisplayName = user.Name;
			aIRReference.RemoteItemModifierID = user.LoginName;
			aIRReference.RemoteItemModifierSipAddress = user.SipAddress;
		}

		// Token: 0x06011B5F RID: 72543 RVA: 0x006D8F6C File Offset: 0x006D716C
		private void PopulateModifierInfo(SPListItem sourceItem, IRReference aIRReference)
		{
			if (this.forCheckingUpdate)
			{
				aIRReference.RemoteItemModifierDisplayName = RemoteItemModiferHandler.GetLookupFieldValue(sourceItem, "EditorTitle");
				aIRReference.RemoteItemModifierID = RemoteItemModiferHandler.GetLookupFieldValue(sourceItem, "EditorLoginName");
				aIRReference.RemoteItemModifierSipAddress = RemoteItemModiferHandler.GetLookupFieldValue(sourceItem, "EditorSipAddress");
				return;
			}
			SPUser user = BaseHandler.GetUser(sourceItem, SPBuiltInFieldId.Editor);
			aIRReference.RemoteItemModifierDisplayName = user.Name;
			aIRReference.RemoteItemModifierID = user.LoginName;
			aIRReference.RemoteItemModifierSipAddress = user.SipAddress;
		}

		// Token: 0x06011B60 RID: 72544 RVA: 0x006D8FE8 File Offset: 0x006D71E8
		private static string GetLookupFieldValue(SPListItem listItem, string fieldName)
		{
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(listItem[fieldName] as string);
			return spfieldLookupValueCollection[0].LookupValue;
		}

		// Token: 0x0400B9E4 RID: 47588
		private readonly bool forCheckingUpdate;
	}
}
