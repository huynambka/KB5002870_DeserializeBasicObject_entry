using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddSiteHitRule : SearchCentralAdminPageBase
{
	private const uint noThreadLimit = uint.MaxValue;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected InputFormTextBox siteTextBox;

	protected InputFormTextBox threadLimitTextBox;

	protected InputFormTextBox timeLimitTextBox;

	protected InputFormRadioButton requestLimitDocs;

	protected InputFormRadioButton requestLimitTime;

	protected InputFormCustomValidator documentLimitValidator;

	protected InputFormCustomValidator timeLimitValidator;

	protected InputFormCustomValidator siteValidator;

	private void Page_PreRender(object sender, EventArgs e)
	{
		RegisterScripts();
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		((Control)(object)siteTextBox).Focus();
		string text = ((Page)(object)this).Request.QueryString["rule"];
		if (text != null)
		{
			((WebControl)(object)siteTextBox).Enabled = false;
			pageTitle.Text = StringResourceManager.GetString(LocStringId.AddSiteHitRule_EditPageTitle_Text);
			pageHeader.Text = StringResourceManager.GetString(LocStringId.AddSiteHitRule_EditPageTitle_Text);
			SiteHitRule siteHitRule = SearchService.Service.SiteHitRules[text];
			((TextBox)(object)siteTextBox).Text = siteHitRule.Site;
			if (siteHitRule.Behavior == SiteHitRuleBehavior.SimultaneousRequests)
			{
				((CheckBox)(object)requestLimitDocs).Checked = true;
				((CheckBox)(object)requestLimitTime).Checked = false;
				InitThreadLimit((uint)siteHitRule.HitRate);
			}
			else if (siteHitRule.Behavior == SiteHitRuleBehavior.DelayBetweenRequests)
			{
				((CheckBox)(object)requestLimitTime).Checked = true;
				((CheckBox)(object)requestLimitDocs).Checked = false;
				((TextBox)(object)timeLimitTextBox).Text = siteHitRule.HitRate.ToString(NumberFormatInfo.CurrentInfo);
				InitThreadLimit(uint.MaxValue);
			}
		}
		else
		{
			pageTitle.Text = StringResourceManager.GetString(LocStringId.AddSiteHitRule_AddPageTitle_Text);
			pageHeader.Text = StringResourceManager.GetString(LocStringId.AddSiteHitRule_AddPageTitle_Text);
			InitThreadLimit(uint.MaxValue);
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = ((Page)(object)this).Request.QueryString["rule"];
		if (text != null)
		{
			SiteHitRule siteHitRule = SearchService.Service.SiteHitRules[text];
			if (((CheckBox)(object)requestLimitDocs).Checked)
			{
				siteHitRule.Behavior = SiteHitRuleBehavior.SimultaneousRequests;
				siteHitRule.HitRate = int.Parse(((TextBox)(object)threadLimitTextBox).Text, NumberFormatInfo.CurrentInfo);
			}
			else if (((CheckBox)(object)requestLimitTime).Checked)
			{
				siteHitRule.Behavior = SiteHitRuleBehavior.DelayBetweenRequests;
				siteHitRule.HitRate = int.Parse(((TextBox)(object)timeLimitTextBox).Text, NumberFormatInfo.CurrentInfo);
			}
			siteHitRule.Update();
		}
		else
		{
			string text2 = ((TextBox)(object)siteTextBox).Text;
			int num = -1;
			SiteHitRuleBehavior behavior;
			if (((CheckBox)(object)requestLimitDocs).Checked)
			{
				num = int.Parse(((TextBox)(object)threadLimitTextBox).Text, NumberFormatInfo.CurrentInfo);
				behavior = SiteHitRuleBehavior.SimultaneousRequests;
			}
			else
			{
				if (!((CheckBox)(object)requestLimitTime).Checked)
				{
					return;
				}
				num = int.Parse(((TextBox)(object)timeLimitTextBox).Text, NumberFormatInfo.CurrentInfo);
				behavior = SiteHitRuleBehavior.DelayBetweenRequests;
			}
			if (SearchService.Service.SiteHitRules.Exists(text2))
			{
				((BaseValidator)(object)siteValidator).IsValid = false;
				siteValidator.ErrorMessage = StringResourceManager.GetString(LocStringId.AddSiteHitRule_Duplicate_Error);
				return;
			}
			try
			{
				SearchService.Service.SiteHitRules.Create(text2, num, behavior);
			}
			catch (ArgumentOutOfRangeException)
			{
				((BaseValidator)(object)siteValidator).IsValid = false;
				siteValidator.ErrorMessage = StringResourceManager.GetString(LocStringId.AddSiteHitRule_Invalid_Error);
				return;
			}
		}
		RedirectToManageSiteHitRulesPage();
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		RedirectToManageSiteHitRulesPage();
	}

	private void RedirectToManageSiteHitRulesPage()
	{
		SPUtility.Redirect("managesitehitrules.aspx", (SPRedirectFlags)65, HttpContext.Current);
	}

	private void InitThreadLimit(uint limit)
	{
		((TextBox)(object)threadLimitTextBox).Text = ((limit != uint.MaxValue) ? limit : 8u).ToString(NumberFormatInfo.CurrentInfo);
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    { \r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnRequestTypeChange');\r\n                    ");
		stringBuilder.Append("\r\n                    function OnRequestTypeChange()\r\n                    {\r\n                        document.forms[0].elements['");
		stringBuilder.Append(((Control)(object)threadLimitTextBox).ClientID);
		stringBuilder.Append("'].disabled = true;\r\n                        document.forms[0].elements['");
		stringBuilder.Append(((Control)(object)timeLimitTextBox).ClientID);
		stringBuilder.Append("'].disabled = true;\r\n                        \r\n                        if(document.forms[0].elements['");
		stringBuilder.Append(((Control)(object)requestLimitDocs).ClientID);
		stringBuilder.Append("'].checked)\r\n                        {\r\n                            document.forms[0].elements['");
		stringBuilder.Append(((Control)(object)threadLimitTextBox).ClientID);
		stringBuilder.Append("'].disabled = false;\r\n                        }\r\n                        else if(document.forms[0].elements['");
		stringBuilder.Append(((Control)(object)requestLimitTime).ClientID);
		stringBuilder.Append("'].checked)\r\n                        {\r\n                            document.forms[0].elements['");
		stringBuilder.Append(((Control)(object)timeLimitTextBox).ClientID);
		stringBuilder.Append("'].disabled = false;\r\n                        }\r\n                    }\r\n\r\n                </script>");
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__AddSiteRuleScripts__", stringBuilder.ToString());
	}

	public void RequestTimeLimitValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (((CheckBox)(object)requestLimitTime).Checked)
		{
			if (!int.TryParse(((TextBox)(object)timeLimitTextBox).Text, out var result))
			{
				args.IsValid = false;
			}
			if (result < 1 || result > 1000)
			{
				args.IsValid = false;
			}
		}
	}
}
