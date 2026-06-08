using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SelectPicture2 : LayoutsPageBase
{
	protected StringValue pageTitle;

	protected ProfileImagePicker imagePicker;

	protected Button OkButton;

	protected PageLevelError uploadError;

	public PageLevelError UploadErrorControl => uploadError;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (string.Equals(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FeedAttachment"), true.ToString(), StringComparison.OrdinalIgnoreCase) && string.Equals(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FileAttachment"), true.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			pageTitle.LocId = (LocStringId)1903;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			OkButton.Text = StringResourceManager.GetString((LocStringId)1908);
		}
		else
		{
			OkButton.Text = StringResourceManager.GetString((LocStringId)1907);
		}
		OkButton.Click += OkButton_Click;
		imagePicker.ErrorControl = UploadErrorControl;
		OkButton.Attributes.Remove("accesskey");
		OkButton.Attributes.Add("AccessKey", StringResourceManager.GetString((LocStringId)852));
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		imagePicker.clickOK(sender, e);
	}
}
