using System;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034E8 RID: 13544
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardCallToField : SPMobileGroupBoardMultiUserField
	{
		// Token: 0x0601F963 RID: 129379 RVA: 0x00AF6EE4 File Offset: 0x00AF50E4
		public override bool TrySaveFieldValue()
		{
			if (!this.ReadOnly)
			{
				CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(this.ListItem);
				calltrackConfirmFields.ComputeFields(this.PostValue.ToString());
				return true;
			}
			return false;
		}
	}
}
