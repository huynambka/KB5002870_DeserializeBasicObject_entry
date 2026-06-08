using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class GroupBoardFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1647603556u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "NoWebException");
		}
		SetDefaultFilterForNonWorkingDayView(sPWeb);
	}

	private static void SetDefaultFilterForNonWorkingDayView(SPWeb web)
	{
		SPView defaultNonWorkingDaysView = GroupBoardUtility.GetDefaultNonWorkingDaysView(web);
		if (defaultNonWorkingDaysView != null)
		{
			defaultNonWorkingDaysView.Query = "<Where><Eq><FieldRef Name=\"IsNonWorkingDay\"/><Value Type=\"Boolean\">1</Value></Eq></Where><OrderBy><FieldRef Name=\"Category\" /><FieldRef Name=\"V4HolidayDate\" /></OrderBy>";
			defaultNonWorkingDaysView.Update();
		}
	}
}
