using System;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignMapDrive : DesignPage
{
	protected EncodedLiteral mapDriveDescription;

	protected HtmlGenericControl requiredCheckOutOnDiv;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		base.SubTitle = Resources.GetString("HtmlDesignManagerMapDrive");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string text = CreateNetworkDriveLink("/_catalogs/masterpage/");
		((Literal)(object)mapDriveDescription).Text = Resources.GetFormattedString("HtmlDesignPageMapDriveDescription", text);
		listGallery = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
		if (listGallery.ForceCheckout)
		{
			requiredCheckOutOnDiv.Visible = true;
		}
		else
		{
			requiredCheckOutOnDiv.Visible = false;
		}
	}
}
