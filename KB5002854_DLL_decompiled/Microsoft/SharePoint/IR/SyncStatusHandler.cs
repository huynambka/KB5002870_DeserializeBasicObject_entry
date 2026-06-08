using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class SyncStatusHandler : BaseHandler
{
	private readonly DateTime syncDateTime;

	private readonly bool inaccessible;

	private DateTime? inaccessibleDateTime;

	private static readonly Guid InaccessibleDateTimeKillSwitch = new Guid("{D0D5135A-B7C6-4BC0-988D-159260CCBB91}");

	internal SyncStatusHandler()
		: this(DateTime.UtcNow, inaccessible: false)
	{
	}

	internal SyncStatusHandler(DateTime syncDateTime, bool inaccessible, DateTime? inaccessibleDateTime = null)
	{
		if (!SPKillSwitch.IsActivated(InaccessibleDateTimeKillSwitch, "1/10/2018", "Pass inaccessible date explicitly."))
		{
			if (inaccessible && !inaccessibleDateTime.HasValue)
			{
				throw new ArgumentException("Must specify inaccessibleDateTime for inaccessible item.");
			}
			this.inaccessibleDateTime = inaccessibleDateTime;
		}
		this.syncDateTime = syncDateTime;
		this.inaccessible = inaccessible;
	}

	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		UpdateIRReference(aIRReference);
	}

	internal void UpdateIRReference(IRReference aIRReference)
	{
		if (!SPKillSwitch.IsActivated(InaccessibleDateTimeKillSwitch, "1/10/2018", "Pass inaccessible date explicitly."))
		{
			if (inaccessible && inaccessibleDateTime.HasValue)
			{
				aIRReference.InaccessibleDateTime = inaccessibleDateTime.Value;
			}
		}
		else if (inaccessible)
		{
			aIRReference.InaccessibleDateTime = syncDateTime;
		}
		aIRReference.Inaccessible = inaccessible;
		aIRReference.LastSyncDateTime = syncDateTime;
	}
}
