using System;
using System.Collections.Generic;
using System.Globalization;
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
public class AddServerNameMappings : SearchApplicationAdminPageBase
{
	protected PageLevelError pageLevelError;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormTextBox indexAddressTextBox;

	protected InputFormTextBox displayAddressTextBox;

	protected InputFormCustomValidator validateSourceUrl;

	protected InputFormCustomValidator validateTargetUrl;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private void Page_PreRender(object sender, EventArgs e)
	{
		((Control)(object)indexAddressTextBox).Focus();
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
		string text = ((Page)(object)this).Request.QueryString["source"];
		if (string.IsNullOrEmpty(text))
		{
			string text2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			pageTitle.Text = text2;
			pageHeader.Text = text2;
			if (!((Page)(object)this).IsPostBack)
			{
				string text3 = ((Page)(object)this).Request.QueryString["addsource"];
				if (!string.IsNullOrEmpty(text3))
				{
					((TextBox)(object)indexAddressTextBox).Text = text3;
				}
				string text4 = ((Page)(object)this).Request.QueryString["addtarget"];
				if (!string.IsNullOrEmpty(text4))
				{
					((TextBox)(object)displayAddressTextBox).Text = text4;
				}
			}
			return;
		}
		pageTitle.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_EditPageTitle_Text);
		pageHeader.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_EditPageTitle_Text);
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(StringResourceManager.GetString(LocStringId.SearchAppNotSelectedException)));
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(searchServiceApplication);
		CrawlMapping crawlMapping = null;
		try
		{
			crawlMapping = content.CrawlMappings[new Uri(text)];
		}
		catch (ArgumentException)
		{
			pageLevelError.EncodedErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_MappingNotFound_Error);
			return;
		}
		catch (KeyNotFoundException)
		{
			pageLevelError.EncodedErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_MappingNotFound_Error);
			return;
		}
		((TextBox)(object)indexAddressTextBox).Text = crawlMapping.Source.ToString();
		((TextBox)(object)displayAddressTextBox).Text = crawlMapping.Target.ToString();
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid || !MappingSourceValidation() || !MappingTargetValidation())
		{
			return;
		}
		string text = ((Page)(object)this).Request.QueryString["source"];
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SSPNotCreated_Error)));
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(searchServiceApplication);
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				content.CrawlMappings.Create(new Uri(((TextBox)(object)indexAddressTextBox).Text), new Uri(((TextBox)(object)displayAddressTextBox).Text));
			}
			catch (ArgumentException)
			{
				((BaseValidator)(object)validateSourceUrl).IsValid = false;
				validateSourceUrl.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_DuplicateIndexAddress_Error);
				return;
			}
		}
		else
		{
			Uri uri = new Uri(((TextBox)(object)indexAddressTextBox).Text);
			Uri uri2 = new Uri(((TextBox)(object)displayAddressTextBox).Text);
			CrawlMapping crawlMapping = null;
			try
			{
				crawlMapping = content.CrawlMappings[new Uri(text)];
			}
			catch (ArgumentException)
			{
				pageLevelError.EncodedErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_MappingNotFound_Error);
				return;
			}
			catch (KeyNotFoundException)
			{
				pageLevelError.EncodedErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_MappingNotFound_Error);
				return;
			}
			if (!crawlMapping.Source.Equals(uri) || !crawlMapping.Target.Equals(uri2))
			{
				crawlMapping.Delete();
				try
				{
					content.CrawlMappings.Create(uri, uri2);
				}
				catch (InvalidOperationException)
				{
					((BaseValidator)(object)validateSourceUrl).IsValid = false;
					validateSourceUrl.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_DuplicateIndexAddress_Error);
					return;
				}
			}
		}
		SPUtility.Redirect(FormatPageUrlWithSSAId("listservernamemappings.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("listservernamemappings.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}

	protected bool MappingSourceValidation()
	{
		Uri result = null;
		if (!Uri.TryCreate(((TextBox)(object)indexAddressTextBox).Text.TrimEnd('/', '\\'), UriKind.Absolute, out result))
		{
			((BaseValidator)(object)validateSourceUrl).IsValid = false;
			return false;
		}
		return true;
	}

	protected bool MappingTargetValidation()
	{
		Uri result = null;
		if (!Uri.TryCreate(((TextBox)(object)displayAddressTextBox).Text.TrimEnd('/', '\\'), UriKind.Absolute, out result))
		{
			((BaseValidator)(object)validateTargetUrl).IsValid = false;
			return false;
		}
		Uri obj = new Uri(((TextBox)(object)indexAddressTextBox).Text.TrimEnd('/', '\\'));
		if (result.Equals(obj))
		{
			((BaseValidator)(object)validateTargetUrl).IsValid = false;
			validateTargetUrl.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddServerNameMapping_SourceEqualsTarget_Error);
			return false;
		}
		return true;
	}
}
