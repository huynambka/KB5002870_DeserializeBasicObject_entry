using System;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE0 RID: 7136
	internal class SWMHandler : BaseHandler
	{
		// Token: 0x06011B6B RID: 72555 RVA: 0x006D91B8 File Offset: 0x006D73B8
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			if (context.SharedByUser != null)
			{
				aIRReference.SWMSharedById = context.SharedByUser.LoginName;
				aIRReference.SWMSharedByDisplayName = context.SharedByUser.Name;
				aIRReference.SWMSharedBySipAddress = context.SharedByUser.SipAddress;
				aIRReference.SWMSharedByDateTime = DateTime.UtcNow;
			}
			else
			{
				aIRReference.SWMSharedById = null;
				aIRReference.SWMSharedByDisplayName = null;
				aIRReference.SWMSharedBySipAddress = null;
				aIRReference.SWMSharedByDateTime = default(DateTime);
			}
			aIRReference.SWMHidden = false;
			if (context.SharingInitiator == null)
			{
				throw new ArgumentException("SharingInitiator can not be null");
			}
			aIRReference.SWMSharingInitiatorId = context.SharingInitiator.LoginName;
			aIRReference.SWMSharingInitiatorDisplayName = context.SharingInitiator.Name;
			aIRReference.SWMSharingInitiatorSipAddress = context.SharingInitiator.SipAddress;
			aIRReference.SWMSharingInitiatedDateTime = context.SharingInitiatedDateTime ?? DateTime.UtcNow;
		}
	}
}
