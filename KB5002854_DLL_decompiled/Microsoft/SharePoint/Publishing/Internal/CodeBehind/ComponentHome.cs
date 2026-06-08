using System;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ComponentHome : BasePublishingPage
{
	internal string DefaultComponent { get; set; }

	internal string AdditionalQuerystring { get; set; }

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnInit(EventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (ComponentRibbonHelper.IsPageLayout(((Control)(object)this).Page.Request.QueryString["Url"], out var associatedContentTypeFieldValue))
		{
			DefaultComponent = "PageFields";
			ComponentRibbonHelper.PageFieldsGalleryButtonList pageFieldsGalleryButtonListForContentTypeId = ComponentRibbonHelper.GetPageFieldsGalleryButtonListForContentTypeId(associatedContentTypeFieldValue.Id);
			ComponentRibbonHelper.PageFieldsGalleryButtonInfo pageFieldsGalleryButtonInfo = pageFieldsGalleryButtonListForContentTypeId.buttonInfoList.First();
			AdditionalQuerystring = "FieldName=" + SPHttpUtility.UrlKeyValueEncode(pageFieldsGalleryButtonInfo.buttonLabelText);
		}
		else
		{
			DefaultComponent = "TopNavigationNoFlyoutWithStartNode";
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = ((Control)(object)this).Page.Request.QueryString["Url"];
		string text2 = "ComponentConfigureControls.aspx?ComponentName=" + DefaultComponent + "&Url=" + SPHttpUtility.UrlKeyValueEncode(text);
		if (!string.IsNullOrEmpty(AdditionalQuerystring))
		{
			text2 = text2 + "&" + AdditionalQuerystring;
		}
		SPUtility.Redirect(text2, (SPRedirectFlags)5, HttpContext.Current);
	}
}
