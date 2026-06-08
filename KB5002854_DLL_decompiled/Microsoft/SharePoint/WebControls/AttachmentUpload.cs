using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AttachmentUpload : FormComponent
{
	protected override string DefaultTemplateName => "AttachmentUpload";

	protected override string DefaultAlternateTemplateName => "CSRAttachmentUpload";

	protected override ITemplate ControlTemplate
	{
		get
		{
			if (base.IsClientRenderedForm)
			{
				return base.AlternateTemplate;
			}
			return base.Template;
		}
	}

	public override bool ComponentRequiresPostback => false;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (base.List != null && base.List.EnableAttachments)
			{
				return base.Visible;
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string str = (base.DesignMode ? string.Empty : Page.Request.Browser.Browser);
		if (!base.DesignMode && !SPUtility.StsCompareStrings(str, "IE") && !SPUtility.StsCompareStrings(str, "IEMobile") && !SPUtility.StsCompareStrings(str, "Firefox"))
		{
			Page.Form.Enctype = "multipart/form-data";
		}
	}
}
