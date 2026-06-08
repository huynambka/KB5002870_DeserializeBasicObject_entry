using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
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
public class SearchApplicationScopePage : SearchApplicationScopesPageBase
{
	private enum PageAction
	{
		Create,
		Edit
	}

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected TextBox parentUrlHiddenTextBox;

	protected PageLevelError pageLevelError;

	protected InputFormTextBox titleTextBox;

	protected InputFormTextBox descriptionTextBox;

	protected InputFormTextBox contactTextBox;

	protected InputFormSection displayGroupsSection;

	protected InputFormSectionFieldArea displayGroupsCheckBoxes;

	protected InputFormRadioButton useDefaultRadioButton;

	protected InputFormRadioButton specifyPageRadioButton;

	protected InputFormTextBox targetResultsPageTextBox;

	protected InputFormRequiredFieldValidator targetResultsPageRequiredValidator;

	protected InputFormConfirmButtonAtBottom deleteButton;

	protected InputFormButtonAtBottom okButton;

	protected InputFormClientButtonAtBottom cancelButton;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private PageAction action;

	private Scope scope;

	public SearchApplicationScopePage()
	{
		scope = null;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		try
		{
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
			string text = ((Page)(object)this).Request.QueryString["scope"];
			if (text == null)
			{
				action = PageAction.Create;
			}
			else
			{
				try
				{
					int id = int.Parse(text, NumberFormatInfo.CurrentInfo);
					scope = base.ScopesManager.AllScopes[id];
					if (!scope.DisplayInAdminUI)
					{
						DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
						return;
					}
				}
				catch (KeyNotFoundException)
				{
					DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
					return;
				}
				action = PageAction.Edit;
			}
			if (!((Page)(object)this).IsPostBack)
			{
				Uri urlReferrer = HttpContext.Current.Request.UrlReferrer;
				if (null != urlReferrer && SPUtility.RedirectValidate(urlReferrer.ToString(), HttpContext.Current))
				{
					parentUrlHiddenTextBox.Text = urlReferrer.ToString();
				}
				else
				{
					parentUrlHiddenTextBox.Text = FormatPageUrlWithSSAId("viewscopes.aspx");
				}
				((Control)(object)displayGroupsSection).Visible = false;
				string empty = string.Empty;
				if (action == PageAction.Create)
				{
					empty = string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Create_Central_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name });
					((TextBox)(object)contactTextBox).Text = HttpContext.Current.User.Identity.Name;
					((CheckBox)(object)useDefaultRadioButton).Checked = true;
					((CheckBox)(object)specifyPageRadioButton).Checked = false;
					PreFillProvisionValues(((Page)(object)this).Request.QueryString["addtitle"], ((Page)(object)this).Request.QueryString["adddesc"], ((Page)(object)this).Request.QueryString["addresultspage"]);
					if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["returnToList"]))
					{
						parentUrlHiddenTextBox.Text = FormatPageUrlWithSSAId("viewscopes.aspx");
					}
				}
				else
				{
					empty = string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Edit_Central_PageTitle_Text), new object[1] { base.ScopesManager.SearchApplicationDisplayName });
					((TextBox)(object)contactTextBox).Text = scope.LastModifiedBy;
					PreFillProvisionValues(scope.Name, scope.Description, scope.AlternateResultsPage);
					((Control)(object)deleteButton).Visible = true;
					if (!scope.CanBeDeleted)
					{
						((WebControl)(object)deleteButton).Enabled = false;
					}
				}
				empty = SPHttpUtility.HtmlEncode(empty);
				pageTitle.Text = empty;
				pageHeader.Text = empty;
			}
			((WebControl)(object)targetResultsPageTextBox).Enabled = !((CheckBox)(object)useDefaultRadioButton).Checked;
			((WebControl)(object)targetResultsPageRequiredValidator).Enabled = true;
			((Control)(object)titleTextBox).Focus();
			CreateClientScript();
			AttachClientScriptToControls();
			((Button)(object)deleteButton).Click += DeleteButtonClick;
			((Button)(object)okButton).Click += OkButtonClick;
		}
		catch (UnauthorizedAccessException ex2)
		{
			SPUtility.HandleAccessDenied((Exception)ex2);
		}
	}

	private void PreFillProvisionValues(string title, string description, string targetResultsPage)
	{
		if (!string.IsNullOrEmpty(title))
		{
			((TextBox)(object)titleTextBox).Text = title;
		}
		if (!string.IsNullOrEmpty(description))
		{
			((TextBox)(object)descriptionTextBox).Text = description;
		}
		if (targetResultsPage == null)
		{
			((CheckBox)(object)useDefaultRadioButton).Checked = true;
			((CheckBox)(object)specifyPageRadioButton).Checked = false;
		}
		else
		{
			((CheckBox)(object)useDefaultRadioButton).Checked = false;
			((CheckBox)(object)specifyPageRadioButton).Checked = true;
			((TextBox)(object)targetResultsPageTextBox).Text = targetResultsPage;
		}
	}

	private void DisplayError(string message, bool canRetry)
	{
		pageLevelError.ErrorText = message;
		if (!canRetry)
		{
			((WebControl)(object)titleTextBox).Enabled = false;
			((WebControl)(object)descriptionTextBox).Enabled = false;
			((WebControl)(object)contactTextBox).Enabled = false;
			((WebControl)(object)useDefaultRadioButton).Enabled = false;
			((WebControl)(object)targetResultsPageTextBox).Enabled = false;
			((WebControl)(object)deleteButton).Enabled = false;
			((WebControl)(object)okButton).Enabled = false;
		}
	}

	private void CreateClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    <script language=\"javascript\">\r\n                        function AdjustEnablementOfControls()\r\n                        {\r\n                            var hasTargetResultsUrl = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)specifyPageRadioButton).ClientID));
		stringBuilder.Append("').checked;\r\n                            document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)targetResultsPageTextBox).ClientID));
		stringBuilder.Append("').disabled = !hasTargetResultsUrl;\r\n                        }\r\n                    </script>");
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__AdjustEnablementOfButtons__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    <script language=\"javascript\">\r\n                        function Cancel()\r\n                        {\r\n                            window.location = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(parentUrlHiddenTextBox.ClientID));
		stringBuilder.Append("').value;\r\n                        }\r\n                    </script>");
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__Cancel__", stringBuilder.ToString());
	}

	private void AttachClientScriptToControls()
	{
		cancelButton.ClientOnClickScript = "Cancel(); return false";
	}

	private void DeleteButtonClick(object sender, EventArgs e)
	{
		scope.Delete();
		SPUtility.Redirect(FormatPageUrlWithSSAId("viewscopes.aspx"), (SPRedirectFlags)1, HttpContext.Current);
	}

	private void OkButtonClick(object sender, EventArgs e)
	{
		((WebControl)(object)targetResultsPageRequiredValidator).Enabled = !((CheckBox)(object)useDefaultRadioButton).Checked;
		if (!((Control)(object)this).Page.IsValid)
		{
			pageLevelError.ErrorTextLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.ServerAdminValidator_Input_Page_Level_Error;
			return;
		}
		try
		{
			if (action == PageAction.Create)
			{
				try
				{
					scope = base.ScopesManager.AllScopes.Create(((TextBox)(object)titleTextBox).Text, ((TextBox)(object)descriptionTextBox).Text, null, displayInAdminUI: true, ((CheckBox)(object)specifyPageRadioButton).Checked ? ((TextBox)(object)targetResultsPageTextBox).Text : null, ScopeCompilationType.AlwaysCompile);
				}
				catch (ArgumentOutOfRangeException)
				{
					throw;
				}
				catch (ArgumentException)
				{
					pageLevelError.ErrorTextLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_DuplicateNames_Text;
					return;
				}
			}
			else
			{
				scope.Name = ((TextBox)(object)titleTextBox).Text;
				scope.Description = ((TextBox)(object)descriptionTextBox).Text;
				if (((CheckBox)(object)specifyPageRadioButton).Checked)
				{
					scope.AlternateResultsPage = ((TextBox)(object)targetResultsPageTextBox).Text;
				}
				else
				{
					scope.AlternateResultsPage = null;
				}
				try
				{
					scope.Update();
				}
				catch (ArgumentException)
				{
					pageLevelError.ErrorTextLocId = Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_DuplicateNames_Text;
					return;
				}
			}
			if (SPUtility.RedirectValidate(parentUrlHiddenTextBox.Text, HttpContext.Current))
			{
				SPUtility.Redirect(parentUrlHiddenTextBox.Text, (SPRedirectFlags)64, HttpContext.Current);
			}
			else
			{
				SPUtility.Redirect(FormatPageUrlWithSSAId("viewscopes.aspx"), (SPRedirectFlags)64, HttpContext.Current);
			}
		}
		catch (Exception ex4)
		{
			DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_Error_CouldNotSave_FormatText, ex4.Message), canRetry: true);
		}
	}
}
