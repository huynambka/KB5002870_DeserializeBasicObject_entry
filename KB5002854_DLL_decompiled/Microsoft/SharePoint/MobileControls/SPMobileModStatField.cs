using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileModStatField : SPMobileChoiceField
{
	protected override MobileControl CreateControlForDisplay()
	{
		return CreateControlForView();
	}

	protected override MobileControl CreateControlForView()
	{
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		LabelControl.Text = text;
		return LabelControl;
	}

	protected override string GetEllipsisString(string source)
	{
		if (PageType == PAGETYPE.PAGE_VIEW)
		{
			return SPMobileUtility.GetEllipsisString(source, TextLengthLimit);
		}
		if (PageType == PAGETYPE.PAGE_DISPLAYFORM)
		{
			return SPMobileUtility.GetEllipsisString(source, base.OptionTextLengthLimit);
		}
		return source;
	}
}
