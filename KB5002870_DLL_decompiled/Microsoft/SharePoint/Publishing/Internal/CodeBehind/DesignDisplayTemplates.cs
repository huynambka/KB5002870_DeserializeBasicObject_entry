using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignDisplayTemplates : DesignPage
{
	protected XsltListViewWebPart displayTemplatesWP;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		ComponentRibbonHelper.RegisterHtmlDesignerClientScript(((Control)(object)this).Page);
		base.SubTitle = Resources.GetString("HtmlDesignManagerDisplayTemplatesTitle");
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		listGallery = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
		SPView view = null;
		GetGalleryView("HtmlDesignViewNameDesignTemplates", out view, out var _);
		string query = "<OrderBy><FieldRef Name=\"" + listGallery.Fields[SPBuiltInFieldId.ContentType].InternalName + "\" /><FieldRef Name=\"" + listGallery.Fields[SPBuiltInFieldId.LinkFilename].InternalName + "\" /></OrderBy>" + FeatureHandler.GenerateCAMLWhereClause(new string[2]
		{
			FeatureHandler.GetCAMLQueryExpressionToIncludeContentType(DisplayTemplateContentTypeId.DisplayBase),
			FeatureHandler.GetCAMLQueryExpressionToExcludeContentType(ResourceFileType.SearchAdmin, "TemplateContentType_Code_Name")
		});
		view.Query = query;
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(((UnsecuredLayoutsPageBase)this).Web.Url);
		HttpUrlPathBuilder path = httpUrlBuilder.Path;
		path.Segments.Add("_catalogs");
		path.Segments.Add("masterpage");
		DesignPage.ConfigureXlvWebPart(displayTemplatesWP, listGallery, view);
	}
}
