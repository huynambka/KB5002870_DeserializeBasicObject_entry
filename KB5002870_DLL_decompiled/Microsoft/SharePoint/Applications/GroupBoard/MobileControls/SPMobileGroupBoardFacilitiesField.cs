using System;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardFacilitiesField : SPMobileLookupField
{
	public override bool ReadOnly => true;
}
