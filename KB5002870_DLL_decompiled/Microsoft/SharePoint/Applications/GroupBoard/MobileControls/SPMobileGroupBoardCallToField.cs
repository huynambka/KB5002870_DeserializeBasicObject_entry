using System;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardCallToField : SPMobileGroupBoardMultiUserField
{
	public override bool TrySaveFieldValue()
	{
		if (!ReadOnly)
		{
			CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(ListItem);
			calltrackConfirmFields.ComputeFields(PostValue.ToString());
			return true;
		}
		return false;
	}
}
