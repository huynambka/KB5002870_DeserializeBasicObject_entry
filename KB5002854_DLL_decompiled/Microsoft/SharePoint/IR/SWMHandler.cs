using System;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class SWMHandler : BaseHandler
{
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
