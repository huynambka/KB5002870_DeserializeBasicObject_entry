using System;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

public struct OOTBFieldUpgradeInfo
{
	internal Guid fieldId;

	internal string sourceId;

	internal bool? canToggleHidden;

	internal OOTBFieldUpgradeInfo(Guid fieldId, string sourceId)
	{
		this.fieldId = fieldId;
		this.sourceId = sourceId;
		canToggleHidden = null;
	}

	internal OOTBFieldUpgradeInfo(Guid fieldId, bool canToggleHidden)
	{
		this.fieldId = fieldId;
		sourceId = null;
		this.canToggleHidden = canToggleHidden;
	}
}
