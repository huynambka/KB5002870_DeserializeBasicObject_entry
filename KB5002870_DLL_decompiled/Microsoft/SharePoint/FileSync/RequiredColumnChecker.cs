using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class RequiredColumnChecker : BaseFeatureChecker
{
	public override SyncRestrictedFeatureCheckType Type => SyncRestrictedFeatureCheckType.NonRealTime;

	public override Exception Exception => new SyncNotConfiguredException(3019, "Sync on library with required column or field with validation formula is not supported.");

	public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
	{
		SPFieldCollection fields = list.Fields;
		if (fields != null)
		{
			foreach (SPField item in fields)
			{
				if ((item.Required || item.ValidationFormula != null) && item.InternalName != "FileLeafRef")
				{
					ULS.SendTraceTag(18409481u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Required column or validation formula present. InternalName [{0}] Required [{1}]", item.InternalName, item.Required);
					return true;
				}
			}
		}
		return false;
	}
}
