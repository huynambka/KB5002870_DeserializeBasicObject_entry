using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ScopePage : ScopesPageBase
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

	protected BreadcrumbSection breadcrumbs;

	private PageAction action;

	private Scope scope;

	private Dictionary<int, InputFormCheckBox> displayGroupCheckBoxesById;

	private bool fSiteSettingsUpgraded;

	public ScopePage()
	{
		scope = null;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		try
		{
			SiteSettings siteSettings = new SiteSettings(SPContext.Current.Site);
			if (siteSettings.GetUpgradeStatus() == SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				fSiteSettingsUpgraded = true;
			}
			string text = ((Page)(object)this).Request.QueryString["scope"];
			if (text == null)
			{
				action = PageAction.Create;
				if (fSiteSettingsUpgraded)
				{
					DisplayError(StringResourceManager.GetString(LocStringId.ScopeOperationObsolete), canRetry: false);
					return;
				}
			}
			else
			{
				try
				{
					int id = int.Parse(text, NumberFormatInfo.CurrentInfo);
					scope = base.ScopesManager.AllScopes[id];
					if (scope == null || !scope.DisplayInAdminUI || (scope.IsShared && ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId != 3))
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
			int num = 0;
			displayGroupCheckBoxesById = new Dictionary<int, InputFormCheckBox>();
			foreach (ScopeDisplayGroup item in base.ScopesManager.GetDisplayGroupsForSite(new Uri(SPContext.Current.Site.Url)))
			{
				if (item.DisplayInAdminUI)
				{
					InputFormCheckBox val = new InputFormCheckBox();
					((CheckBox)(object)val).Text = item.Name;
					StringBuilder stringBuilder = new StringBuilder("displayGroupCheckBox");
					stringBuilder.Append(ScopesUtilities.GetDisplayGroupHtmlIDSuffix(num, item));
					((Control)(object)val).ID = stringBuilder.ToString();
					val.IndentedControl = false;
					displayGroupCheckBoxesById.Add(item.ID, val);
					((Control)(object)displayGroupsCheckBoxes).Controls.AddAt(num, (Control)(object)val);
					num++;
				}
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
					parentUrlHiddenTextBox.Text = "viewscopes.aspx";
				}
				((Control)(object)displayGroupsSection).Visible = true;
				if (PageAction.Edit == action)
				{
					foreach (KeyValuePair<int, InputFormCheckBox> item2 in displayGroupCheckBoxesById)
					{
						ScopeDisplayGroup displayGroup = base.ScopesManager.GetDisplayGroup(new Uri(SPContext.Current.Site.Url), item2.Key);
						if (displayGroup != null)
						{
							((CheckBox)(object)item2.Value).Checked = displayGroup.Contains(scope);
						}
					}
				}
				string empty = string.Empty;
				if (action == PageAction.Create)
				{
					empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Create_PageTitle_Text);
					((CheckBox)(object)useDefaultRadioButton).Checked = true;
					((CheckBox)(object)specifyPageRadioButton).Checked = false;
				}
				else
				{
					empty = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Edit_PageTitle_Text);
					PreFillProvisionValues(scope.Name, scope.Description, scope.AlternateResultsPage);
					((Control)(object)deleteButton).Visible = true;
				}
				empty = SPHttpUtility.HtmlEncode(empty);
				pageTitle.Text = empty;
				pageHeader.Text = empty;
			}
			((Control)(object)contactTextBox).Visible = false;
			((WebControl)(object)targetResultsPageTextBox).Enabled = !((CheckBox)(object)useDefaultRadioButton).Checked;
			((WebControl)(object)targetResultsPageRequiredValidator).Enabled = true;
			((Control)(object)titleTextBox).Focus();
			CreateClientScript();
			AttachClientScriptToControls();
			if (action == PageAction.Create)
			{
				AddBreadcrumbs(breadcrumbs, ScopesPageType.AddScope, 0);
			}
			else
			{
				AddBreadcrumbs(breadcrumbs, ScopesPageType.EditScope, scope.ID);
			}
			((Button)(object)deleteButton).Click += DeleteButtonClick;
			((Button)(object)okButton).Click += OkButtonClick;
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)deleteButton).Visible = false;
				DisableControls();
			}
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

	private void DisableControls()
	{
		((WebControl)(object)titleTextBox).Enabled = false;
		((WebControl)(object)descriptionTextBox).Enabled = false;
		((WebControl)(object)contactTextBox).Enabled = false;
		((WebControl)(object)useDefaultRadioButton).Enabled = false;
		((WebControl)(object)targetResultsPageTextBox).Enabled = false;
		((WebControl)(object)deleteButton).Enabled = false;
		((WebControl)(object)okButton).Enabled = false;
	}

	private void DisplayError(string message, bool canRetry)
	{
		pageLevelError.ErrorText = message;
		if (!canRetry)
		{
			DisableControls();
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
		SPUtility.Redirect("viewscopes.aspx", (SPRedirectFlags)1, HttpContext.Current);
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
					scope = base.ScopesManager.AllScopes.Create(((TextBox)(object)titleTextBox).Text, ((TextBox)(object)descriptionTextBox).Text, new Uri(SPContext.Current.Site.Url), displayInAdminUI: true, ((CheckBox)(object)specifyPageRadioButton).Checked ? ((TextBox)(object)targetResultsPageTextBox).Text : null, ScopeCompilationType.AlwaysCompile);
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
			foreach (KeyValuePair<int, InputFormCheckBox> item in displayGroupCheckBoxesById)
			{
				ScopeDisplayGroup displayGroup = base.ScopesManager.GetDisplayGroup(new Uri(SPContext.Current.Site.Url), item.Key);
				if (displayGroup == null)
				{
					continue;
				}
				if (((CheckBox)(object)item.Value).Checked)
				{
					if (!displayGroup.Contains(scope))
					{
						displayGroup.Add(scope);
					}
				}
				else if (displayGroup.Contains(scope))
				{
					displayGroup.Remove(scope);
				}
				displayGroup.Update();
			}
			if (SPUtility.RedirectValidate(parentUrlHiddenTextBox.Text, HttpContext.Current))
			{
				SPUtility.Redirect(parentUrlHiddenTextBox.Text, (SPRedirectFlags)64, HttpContext.Current);
			}
			else
			{
				SPUtility.Redirect("viewscopes.aspx", (SPRedirectFlags)64, HttpContext.Current);
			}
		}
		catch (Exception ex4)
		{
			DisplayError(ScopesUtilities.ComputeUiErrorMessage(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_Error_CouldNotSave_FormatText, ex4), canRetry: true);
		}
	}
}
