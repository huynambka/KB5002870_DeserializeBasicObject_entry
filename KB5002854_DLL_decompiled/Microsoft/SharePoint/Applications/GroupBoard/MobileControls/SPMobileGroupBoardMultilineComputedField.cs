using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardMultilineComputedField : SPMobileComputedField
{
	protected override MobileControl CreateControlAsLabel()
	{
		if (Field == null)
		{
			return null;
		}
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (!string.IsNullOrEmpty(text))
		{
			if (NeedEllipsisRendering)
			{
				text = GetEllipsisString(text);
			}
			int num = text.IndexOf('\r');
			if (num != -1)
			{
				text = SPMobileUtility.GetEllipsisString(text, num);
			}
			LabelControl.Text = text;
		}
		return LabelControl;
	}
}
