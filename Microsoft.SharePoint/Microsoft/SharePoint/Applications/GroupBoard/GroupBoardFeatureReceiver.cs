using System;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020011B5 RID: 4533
	internal sealed class GroupBoardFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600B588 RID: 46472 RVA: 0x0048F878 File Offset: 0x0048DA78
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1647603556U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "NoWebException", new object[0]);
			}
			GroupBoardFeatureReceiver.SetDefaultFilterForNonWorkingDayView(spweb);
		}

		// Token: 0x0600B589 RID: 46473 RVA: 0x0048F8BC File Offset: 0x0048DABC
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
}
