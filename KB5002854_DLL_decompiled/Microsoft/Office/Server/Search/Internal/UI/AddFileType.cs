using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddFileType : SearchApplicationAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormTextBox extensionTextBox;

	protected PageLevelError pageLevelError;

	protected InputFormCustomValidator valCustomExtension;

	protected InputFormSectionHelpText addFileTypeHelpText;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private void Page_PreRender(object sender, EventArgs e)
	{
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageTitle.Text = text;
		pageHeader.Text = text;
		((Control)(object)extensionTextBox).Focus();
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
		if (!((Page)(object)this).IsPostBack)
		{
			Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(GetCurrentSearchApplication(cached: false));
			if (!content.ExtensionList.IsInclusionList)
			{
				addFileTypeHelpText.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_ExtensionExclusionHelp_Text);
			}
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		Extension extension = null;
		try
		{
			Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(GetCurrentSearchApplication(cached: false));
			extension = content.ExtensionList.Create(((TextBox)(object)extensionTextBox).Text);
		}
		catch (ExternalException ex)
		{
			extension?.Delete();
			((BaseValidator)(object)valCustomExtension).IsValid = false;
			switch (ex.ErrorCode)
			{
			case -2147218174:
				valCustomExtension.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_ExtensionExists_Error);
				break;
			case -2147218107:
				valCustomExtension.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_ExtensionInvalid_Error);
				break;
			default:
				valCustomExtension.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_AddExtensionUnknown_Error);
				break;
			}
			return;
		}
		catch (RemotingException ex2)
		{
			extension?.Delete();
			((BaseValidator)(object)valCustomExtension).IsValid = false;
			Exception innerException = ex2.InnerException;
			if (innerException is COMException)
			{
				int errorCode = ((COMException)innerException).ErrorCode;
				if (errorCode == -2147218174)
				{
					valCustomExtension.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_ExtensionExists_Error);
				}
				else
				{
					valCustomExtension.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_AddExtensionUnknown_Error);
				}
			}
			else
			{
				valCustomExtension.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFileType_AddExtensionUnknown_Error);
			}
			return;
		}
		SPUtility.Redirect(FormatPageUrlWithSSAId("managefiletypes.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("managefiletypes.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}
}
