using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardCompositeField : SPMobileFieldMetaData
{
	public override string DefaultTemplateName
	{
		get
		{
			string result = "MobileCompositeField";
			if (!(Field is SPFieldFacilities) && Field is SPFieldLookup { AllowMultipleValues: not false } && IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
			{
				result = "MobileMultiValueCompositeField";
			}
			return result;
		}
	}
}
