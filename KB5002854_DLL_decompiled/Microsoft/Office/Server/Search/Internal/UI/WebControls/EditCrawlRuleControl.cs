using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditCrawlRuleControl : UserControl
{
	protected enum PageMode
	{
		AddRuleMode,
		EditRuleMode
	}

	protected PageMode mode;

	protected InputFormCustomValidator valCustomPath;

	protected InputFormCustomValidator valCustomCredentials;

	protected InputFormCustomValidator valCustomCookie;

	protected PageLevelError pageLevelError;

	protected InputFormTextBox pathTextBox;

	protected InputFormCheckBox useRegExp;

	protected InputFormRadioButton excludeRadioButton;

	protected InputFormRadioButton includeRadioButton;

	protected InputFormCheckBox suppressIndexingCheckBox;

	protected InputFormCheckBox includeComplexUrlsCheckBox;

	protected InputFormCheckBox includeComplexUrlsInExclusionsCheckBox;

	protected InputFormCheckBox crawlAsHttpCheckBox;

	protected InputFormRadioButton defaultAccessRadioButton;

	protected InputFormRadioButton httpAnonymousAccessRadioButton;

	protected InputFormRadioButton accountAccessRadioButton;

	protected InputFormRadioButton certificateAccessRadioButton;

	protected InputFormRadioButton formsAuthRadioButton;

	protected InputFormRadioButton cookiesAuthRadioButton;

	protected InputFormTextBox accountAccessUsernameTextBox;

	protected InputFormTextBox accountAccessPasswordTextBox;

	protected InputFormTextBox accountAccessPasswordConfirmTextBox;

	protected InputFormCheckBox basicAuthCheckBox;

	protected InputFormCustomValidator accountUsernameValidator;

	protected InputFormDropDownList certificateAccessDropDown;

	protected InputFormCustomValidator certificateAccessValidator;

	protected TextBoxLoc accountChangedHidden;

	protected FormsAuthenticationControl formsAuthenticationControl;

	protected CookiesAuthenticationControl cookiesAuthenticationControl;

	private Microsoft.Office.Server.Search.Administration.Content content;

	private SearchServiceApplication searchApp;

	private int startAtIndex;

	private SearchUserControlMode userControlMode;

	public SearchServiceApplication SearchApp
	{
		get
		{
			return searchApp;
		}
		set
		{
			searchApp = value;
		}
	}

	internal int StartAt
	{
		get
		{
			return startAtIndex;
		}
		set
		{
			startAtIndex = value;
		}
	}

	public SearchUserControlMode UserControlMode
	{
		get
		{
			return userControlMode;
		}
		set
		{
			userControlMode = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		formsAuthenticationControl.SearchApplication = SearchApp;
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		RegisterScripts();
		((Control)(object)pathTextBox).Focus();
		string text = base.Request.QueryString["path"];
		string text2 = base.Request.QueryString["addPath"];
		if (string.IsNullOrEmpty(text))
		{
			mode = PageMode.AddRuleMode;
			if (!string.IsNullOrEmpty(text2))
			{
				((TextBox)(object)pathTextBox).Text = text2;
			}
		}
		else
		{
			mode = PageMode.EditRuleMode;
		}
		content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
		if (base.IsPostBack)
		{
			return;
		}
		string[] array = content.ClientCertificateNames;
		if (array == null)
		{
			array = new string[0];
		}
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (!string.IsNullOrEmpty(array[num]))
			{
				((ListControl)(object)certificateAccessDropDown).Items.Add(array[num]);
			}
		}
		string text3 = content.DefaultGatheringAccount;
		if (string.IsNullOrEmpty(text3))
		{
			text3 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManageSearchService_None_Label);
		}
		((CheckBox)(object)defaultAccessRadioButton).Text = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_DefaultAccessRadio_Label), new object[1] { text3 });
		if (mode == PageMode.AddRuleMode)
		{
			if (!base.IsPostBack && string.Compare(base.Request.QueryString["addruletype"], CrawlRuleType.InclusionRule.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				bool result = false;
				if (!bool.TryParse(base.Request.QueryString["addsuppressindexing"], out result))
				{
					result = false;
				}
				bool result2 = false;
				if (!bool.TryParse(base.Request.QueryString["addcomplexurl"], out result2))
				{
					result2 = false;
				}
				bool result3 = false;
				if (!bool.TryParse(base.Request.QueryString["addcrawlashttp"], out result3))
				{
					result3 = false;
				}
				CrawlRuleAuthenticationType authType = CrawlRuleAuthenticationType.DefaultRuleAccess;
				string strA = base.Request.QueryString["addauthtype"];
				if (string.Compare(strA, CrawlRuleAuthenticationType.DefaultRuleAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.DefaultRuleAccess;
				}
				else if (string.Compare(strA, CrawlRuleAuthenticationType.BasicAccountRuleAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.BasicAccountRuleAccess;
				}
				else if (string.Compare(strA, CrawlRuleAuthenticationType.NTLMAccountRuleAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.NTLMAccountRuleAccess;
				}
				else if (string.Compare(strA, CrawlRuleAuthenticationType.CertificateRuleAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.CertificateRuleAccess;
				}
				else if (string.Compare(strA, CrawlRuleAuthenticationType.FormRuleAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.FormRuleAccess;
				}
				else if (string.Compare(strA, CrawlRuleAuthenticationType.CookieRuleAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.CookieRuleAccess;
				}
				else if (string.Compare(strA, CrawlRuleAuthenticationType.AnonymousAccess.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					authType = CrawlRuleAuthenticationType.AnonymousAccess;
				}
				PreFillProvisionValues(result, result2, result3, authType, null, fillPassword: false, base.Request.QueryString["addcertname"], null, null, DateTime.UtcNow);
			}
		}
		else
		{
			CrawlRule crawlRule = null;
			try
			{
				crawlRule = content.CrawlRules[text];
			}
			catch
			{
				pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_NoSuchRule_Error);
				return;
			}
			((TextBox)(object)pathTextBox).Text = crawlRule.Path;
			((CheckBox)(object)useRegExp).Checked = crawlRule.IsAdvancedRegularExpression;
			if (crawlRule.Type == CrawlRuleType.ExclusionRule)
			{
				((CheckBox)(object)excludeRadioButton).Checked = true;
				((CheckBox)(object)includeRadioButton).Checked = false;
				((CheckBox)(object)includeComplexUrlsInExclusionsCheckBox).Checked = crawlRule.FollowComplexUrls;
			}
			else if (crawlRule.Type == CrawlRuleType.InclusionRule)
			{
				PreFillProvisionValues(crawlRule.SuppressIndexing, crawlRule.FollowComplexUrls, crawlRule.CrawlAsHttp, crawlRule.AuthenticationType, crawlRule.AuthenticationPath, fillPassword: true, crawlRule.AccountName, crawlRule.ErrorPages, crawlRule.Method, crawlRule.AccountLastModified);
			}
			else
			{
				pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_InvalidType_Error);
			}
		}
	}

	private void PreFillProvisionValues(bool suppressIndexing, bool followComplexUrls, bool crawlAsHttp, CrawlRuleAuthenticationType authType, string authPath, bool fillPassword, string accountName, StringCollection errorPages, string method, DateTime accountLastModified)
	{
		((CheckBox)(object)excludeRadioButton).Checked = false;
		((CheckBox)(object)includeRadioButton).Checked = true;
		((CheckBox)(object)suppressIndexingCheckBox).Checked = suppressIndexing;
		((CheckBox)(object)includeComplexUrlsCheckBox).Checked = followComplexUrls;
		((CheckBox)(object)crawlAsHttpCheckBox).Checked = crawlAsHttp;
		((CheckBox)(object)defaultAccessRadioButton).Checked = false;
		((CheckBox)(object)httpAnonymousAccessRadioButton).Checked = false;
		((CheckBox)(object)accountAccessRadioButton).Checked = false;
		((CheckBox)(object)certificateAccessRadioButton).Checked = false;
		((CheckBox)(object)formsAuthRadioButton).Checked = false;
		((CheckBox)(object)cookiesAuthRadioButton).Checked = false;
		switch (authType)
		{
		case CrawlRuleAuthenticationType.DefaultRuleAccess:
			((CheckBox)(object)defaultAccessRadioButton).Checked = true;
			break;
		case CrawlRuleAuthenticationType.BasicAccountRuleAccess:
			((CheckBox)(object)accountAccessRadioButton).Checked = true;
			((CheckBox)(object)basicAuthCheckBox).Checked = false;
			((TextBox)(object)accountAccessUsernameTextBox).Text = accountName;
			if (fillPassword)
			{
				((TextBox)(object)accountAccessPasswordTextBox).Text = "randompassword1";
				((TextBox)(object)accountAccessPasswordConfirmTextBox).Text = "randompassword2";
			}
			break;
		case CrawlRuleAuthenticationType.NTLMAccountRuleAccess:
			((CheckBox)(object)accountAccessRadioButton).Checked = true;
			((CheckBox)(object)basicAuthCheckBox).Checked = true;
			((TextBox)(object)accountAccessUsernameTextBox).Text = accountName;
			if (fillPassword)
			{
				((TextBox)(object)accountAccessPasswordTextBox).Text = "randompassword1";
				((TextBox)(object)accountAccessPasswordConfirmTextBox).Text = "randompassword2";
			}
			break;
		case CrawlRuleAuthenticationType.CertificateRuleAccess:
		{
			((CheckBox)(object)certificateAccessRadioButton).Checked = true;
			ListItem listItem = ((ListControl)(object)certificateAccessDropDown).Items.FindByValue(accountName);
			if (listItem != null)
			{
				((ListControl)(object)certificateAccessDropDown).SelectedIndex = ((ListControl)(object)certificateAccessDropDown).Items.IndexOf(listItem);
			}
			else
			{
				((ListControl)(object)certificateAccessDropDown).SelectedIndex = 0;
			}
			break;
		}
		case CrawlRuleAuthenticationType.FormRuleAccess:
		{
			((CheckBox)(object)formsAuthRadioButton).Checked = true;
			if (string.IsNullOrEmpty(authPath) || string.IsNullOrEmpty(method))
			{
				break;
			}
			Uri loginPageUri2 = new Uri(authPath);
			if (errorPages != null && errorPages.Count > 0)
			{
				try
				{
					loginPageUri2 = new Uri(errorPages[0]);
				}
				catch (UriFormatException)
				{
				}
			}
			NameValueCollection nameValueCollection = new NameValueCollection();
			NameValueCollection nameValueCollection2 = new NameValueCollection();
			StringCollection stringCollection2 = new StringCollection();
			nameValueCollection.Add("publicinput", "publicinput");
			nameValueCollection2.Add("privateinput", "privateinput");
			stringCollection2.Add("storedcookie");
			formsAuthenticationControl.Initialize(loginPageUri2, method, authPath, nameValueCollection, nameValueCollection2, stringCollection2, accountLastModified.ToLocalTime());
			break;
		}
		case CrawlRuleAuthenticationType.CookieRuleAccess:
		{
			((CheckBox)(object)cookiesAuthRadioButton).Checked = true;
			StringCollection stringCollection = new StringCollection();
			stringCollection.Add("storedcookie");
			Uri loginPageUri = null;
			if (!IsCookieFromFile(errorPages) && errorPages != null)
			{
				StringEnumerator enumerator = errorPages.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						try
						{
							loginPageUri = new Uri(current);
						}
						catch (UriFormatException)
						{
							continue;
						}
						break;
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			StringCollection validErrorPages = GetValidErrorPages(errorPages);
			cookiesAuthenticationControl.Initialize(loginPageUri, null, null, stringCollection, validErrorPages, accountLastModified.ToLocalTime());
			break;
		}
		case CrawlRuleAuthenticationType.AnonymousAccess:
			((CheckBox)(object)httpAnonymousAccessRadioButton).Checked = true;
			break;
		default:
			((WebControl)(object)defaultAccessRadioButton).Enabled = false;
			((WebControl)(object)httpAnonymousAccessRadioButton).Enabled = false;
			((WebControl)(object)accountAccessRadioButton).Enabled = false;
			((WebControl)(object)certificateAccessRadioButton).Enabled = false;
			((WebControl)(object)formsAuthRadioButton).Enabled = false;
			((WebControl)(object)cookiesAuthRadioButton).Enabled = false;
			break;
		}
	}

	private static StringCollection GetValidErrorPages(StringCollection errorPages)
	{
		StringCollection stringCollection = new StringCollection();
		if (errorPages != null)
		{
			StringEnumerator enumerator = errorPages.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!"file://local".Equals(current, StringComparison.OrdinalIgnoreCase))
					{
						stringCollection.Add(current);
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return stringCollection;
	}

	private static bool IsCookieFromFile(StringCollection errorPages)
	{
		if (errorPages != null)
		{
			StringEnumerator enumerator = errorPages.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if ("file://local".Equals(current, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return false;
	}

	protected void DeleteRule(CrawlRule rule)
	{
		if (rule != null)
		{
			string path = rule.Path;
			content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
			rule = content.CrawlRules[path];
			rule.Delete();
		}
	}

	protected void RollBackUpdateForRule(string rulePath, string oldPath, CrawlRuleType oldType, bool oldSuppress, bool oldFollow, bool oldRegExp)
	{
		content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
		CrawlRule crawlRule = content.CrawlRules[rulePath];
		if (crawlRule != null)
		{
			crawlRule.Path = oldPath;
			crawlRule.Type = oldType;
			crawlRule.SuppressIndexing = oldSuppress;
			crawlRule.FollowComplexUrls = oldFollow;
			crawlRule.IsAdvancedRegularExpression = oldRegExp;
			crawlRule.Update();
		}
	}

	private void HandleComException(COMException ce, CrawlRuleAuthenticationType authType)
	{
		switch (ce.ErrorCode)
		{
		case -2147218174:
			((BaseValidator)(object)valCustomPath).IsValid = false;
			valCustomPath.ErrorMessage = StringResourceManager.GetString(LocStringId.EditCrawlRule_DuplicateError);
			break;
		case -2147218096:
			((BaseValidator)(object)valCustomPath).IsValid = false;
			valCustomPath.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_InvalidPath_Error);
			break;
		case -2147218132:
		case -2147023570:
			switch (authType)
			{
			case CrawlRuleAuthenticationType.NTLMAccountRuleAccess:
			case CrawlRuleAuthenticationType.BasicAccountRuleAccess:
				((BaseValidator)(object)accountUsernameValidator).IsValid = false;
				accountUsernameValidator.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentAccessAccount_InvalidLogin_Error);
				break;
			case CrawlRuleAuthenticationType.CertificateRuleAccess:
				((BaseValidator)(object)certificateAccessValidator).IsValid = false;
				break;
			}
			break;
		default:
			throw ce;
		}
	}

	internal void Commit()
	{
		if (!Page.IsValid)
		{
			return;
		}
		string text = base.Request.QueryString["path"];
		if (string.IsNullOrEmpty(text))
		{
			mode = PageMode.AddRuleMode;
		}
		else
		{
			mode = PageMode.EditRuleMode;
		}
		string text2 = ((TextBox)(object)pathTextBox).Text;
		bool flag = false;
		bool suppressIndexing = false;
		bool flag2 = false;
		bool crawlAsHttp = false;
		bool isAdvancedRegularExpression = false;
		if (((CheckBox)(object)useRegExp).Checked)
		{
			isAdvancedRegularExpression = true;
		}
		if (((CheckBox)(object)excludeRadioButton).Checked)
		{
			flag = false;
			flag2 = (((CheckBox)(object)includeComplexUrlsInExclusionsCheckBox).Checked ? true : false);
		}
		else
		{
			if (!((CheckBox)(object)includeRadioButton).Checked)
			{
				pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_InvalidType_Error);
				return;
			}
			flag = true;
			suppressIndexing = (((CheckBox)(object)suppressIndexingCheckBox).Checked ? true : false);
			flag2 = (((CheckBox)(object)includeComplexUrlsCheckBox).Checked ? true : false);
			crawlAsHttp = (((CheckBox)(object)crawlAsHttpCheckBox).Checked ? true : false);
		}
		CrawlRuleAuthenticationType crawlRuleAuthenticationType = CrawlRuleAuthenticationType.DefaultRuleAccess;
		string text3 = string.Empty;
		string strIn = string.Empty;
		if (flag)
		{
			if (((CheckBox)(object)defaultAccessRadioButton).Checked)
			{
				crawlRuleAuthenticationType = CrawlRuleAuthenticationType.DefaultRuleAccess;
			}
			else if (((CheckBox)(object)httpAnonymousAccessRadioButton).Checked)
			{
				crawlRuleAuthenticationType = CrawlRuleAuthenticationType.AnonymousAccess;
			}
			else if (((CheckBox)(object)accountAccessRadioButton).Checked)
			{
				text3 = ((TextBox)(object)accountAccessUsernameTextBox).Text;
				strIn = ((TextBox)(object)accountAccessPasswordTextBox).Text;
				crawlRuleAuthenticationType = (((CheckBox)(object)basicAuthCheckBox).Checked ? CrawlRuleAuthenticationType.NTLMAccountRuleAccess : CrawlRuleAuthenticationType.BasicAccountRuleAccess);
			}
			else if (((CheckBox)(object)certificateAccessRadioButton).Checked)
			{
				crawlRuleAuthenticationType = CrawlRuleAuthenticationType.CertificateRuleAccess;
				text3 = ((ListControl)(object)certificateAccessDropDown).SelectedItem.Text;
			}
			else if (((CheckBox)(object)formsAuthRadioButton).Checked)
			{
				crawlRuleAuthenticationType = CrawlRuleAuthenticationType.FormRuleAccess;
				if (!formsAuthenticationControl.IsValid)
				{
					((BaseValidator)(object)valCustomCookie).IsValid = false;
					return;
				}
			}
			else
			{
				if (!((CheckBox)(object)cookiesAuthRadioButton).Checked)
				{
					pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_InvalidAuthType_Error);
					return;
				}
				crawlRuleAuthenticationType = CrawlRuleAuthenticationType.CookieRuleAccess;
				if (!cookiesAuthenticationControl.IsValid)
				{
					((BaseValidator)(object)valCustomCookie).IsValid = false;
					return;
				}
			}
		}
		if (content == null)
		{
			content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
		}
		CrawlRule crawlRule = null;
		if (mode == PageMode.AddRuleMode)
		{
			try
			{
				crawlRule = content.CrawlRules.Create((!flag) ? CrawlRuleType.ExclusionRule : CrawlRuleType.InclusionRule, ((CheckBox)(object)useRegExp).Checked, text2);
				crawlRule.SuppressIndexing = suppressIndexing;
				crawlRule.FollowComplexUrls = flag2;
				crawlRule.IsAdvancedRegularExpression = isAdvancedRegularExpression;
				crawlRule.CrawlAsHttp = crawlAsHttp;
				crawlRule.Update();
				if (flag)
				{
					switch (crawlRuleAuthenticationType)
					{
					case CrawlRuleAuthenticationType.FormRuleAccess:
						SetFormsAuthCredentials(crawlRule);
						break;
					case CrawlRuleAuthenticationType.CookieRuleAccess:
						SetCookiesAuthCredentials(crawlRule);
						break;
					default:
						if (!string.IsNullOrEmpty(((TextBox)(object)accountChangedHidden).Text) || crawlRuleAuthenticationType != crawlRule.AuthenticationType)
						{
							crawlRule.SetCredentials(crawlRuleAuthenticationType, text3, SearchAdminUtils.SecureStringFromString(strIn));
						}
						break;
					}
				}
			}
			catch (RemotingException ex)
			{
				DeleteRule(crawlRule);
				HandleComException((COMException)ex.InnerException, crawlRuleAuthenticationType);
				return;
			}
			catch (COMException ce)
			{
				DeleteRule(crawlRule);
				HandleComException(ce, crawlRuleAuthenticationType);
				return;
			}
			catch (Exception)
			{
				DeleteRule(crawlRule);
				throw;
			}
		}
		else if (mode == PageMode.EditRuleMode)
		{
			string oldPath = string.Empty;
			CrawlRuleType oldType = CrawlRuleType.InclusionRule;
			bool oldSuppress = false;
			bool oldFollow = false;
			bool oldRegExp = false;
			try
			{
				crawlRule = content.CrawlRules[text];
				oldPath = crawlRule.Path;
				oldType = crawlRule.Type;
				oldSuppress = crawlRule.SuppressIndexing;
				oldFollow = crawlRule.FollowComplexUrls;
				oldRegExp = crawlRule.IsAdvancedRegularExpression;
				crawlRule.Path = text2;
				crawlRule.IsAdvancedRegularExpression = ((CheckBox)(object)useRegExp).Checked;
				if (flag)
				{
					crawlRule.Type = CrawlRuleType.InclusionRule;
				}
				else
				{
					crawlRule.Type = CrawlRuleType.ExclusionRule;
				}
				crawlRule.SuppressIndexing = suppressIndexing;
				crawlRule.FollowComplexUrls = flag2;
				crawlRule.CrawlAsHttp = crawlAsHttp;
				crawlRule.Update();
			}
			catch (RemotingException ex3)
			{
				RollBackUpdateForRule(text, oldPath, oldType, oldSuppress, oldFollow, oldRegExp);
				HandleComException((COMException)ex3.InnerException, crawlRuleAuthenticationType);
				return;
			}
			catch (COMException ce2)
			{
				RollBackUpdateForRule(text, oldPath, oldType, oldSuppress, oldFollow, oldRegExp);
				HandleComException(ce2, crawlRuleAuthenticationType);
				return;
			}
			catch (Exception)
			{
				RollBackUpdateForRule(text, oldPath, oldType, oldSuppress, oldFollow, oldRegExp);
				throw;
			}
			try
			{
				if (flag)
				{
					switch (crawlRuleAuthenticationType)
					{
					case CrawlRuleAuthenticationType.FormRuleAccess:
						SetFormsAuthCredentials(crawlRule);
						goto end_IL_0427;
					case CrawlRuleAuthenticationType.CookieRuleAccess:
						SetCookiesAuthCredentials(crawlRule);
						goto end_IL_0427;
					case CrawlRuleAuthenticationType.CertificateRuleAccess:
						if (!(text3 != crawlRule.AccountName))
						{
							break;
						}
						crawlRule.SetCredentials(crawlRuleAuthenticationType, text3, null);
						goto end_IL_0427;
					}
					if (!string.IsNullOrEmpty(((TextBox)(object)accountChangedHidden).Text) || crawlRuleAuthenticationType != crawlRule.AuthenticationType)
					{
						crawlRule.SetCredentials(crawlRuleAuthenticationType, text3, SearchAdminUtils.SecureStringFromString(strIn));
					}
				}
				end_IL_0427:;
			}
			catch (RemotingException ex5)
			{
				HandleComException((COMException)ex5.InnerException, crawlRuleAuthenticationType);
				return;
			}
			catch (COMException ce3)
			{
				HandleComException(ce3, crawlRuleAuthenticationType);
				return;
			}
		}
		int num = 30;
		StartAt = crawlRule.Priority / num * num;
	}

	private void SetFormsAuthCredentials(CrawlRule rule)
	{
		if (formsAuthenticationControl.HasChanges)
		{
			StringCollection stringCollection = new StringCollection();
			stringCollection.Add(NormalizeLocation(formsAuthenticationControl.LoginPageLocation));
			rule.SetCredentials(CrawlRuleAuthenticationType.FormRuleAccess, formsAuthenticationControl.AuthSubmissionMethod, formsAuthenticationControl.AuthSubmissionPath, GetEncodedPairs(formsAuthenticationControl.PublicInputs), GetEncodedPairs(formsAuthenticationControl.PrivateInputs), stringCollection);
		}
	}

	private static NameValueCollection GetEncodedPairs(NameValueCollection pairs)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (pairs != null)
		{
			for (int i = 0; i < pairs.AllKeys.Length; i++)
			{
				nameValueCollection.Add(SPHttpUtility.UrlKeyValueEncode(pairs.AllKeys[i]), SPHttpUtility.UrlKeyValueEncode(pairs[i]));
			}
		}
		return nameValueCollection;
	}

	private static string NormalizeLocation(string location)
	{
		try
		{
			Uri uri = new Uri(location);
			string text = uri.ToString();
			if (!string.IsNullOrEmpty(uri.Query))
			{
				text = text.Substring(0, text.Length - uri.Query.Length);
			}
			return SPHttpUtility.UrlPathEncode(text, true);
		}
		catch (UriFormatException)
		{
			return location;
		}
	}

	private void SetCookiesAuthCredentials(CrawlRule rule)
	{
		if (!cookiesAuthenticationControl.HasChanges)
		{
			return;
		}
		StringCollection stringCollection = new StringCollection();
		if (cookiesAuthenticationControl.ObtainsCookieFromUrl)
		{
			stringCollection.Add(NormalizeLocation(cookiesAuthenticationControl.LoginPageLocation));
		}
		else
		{
			stringCollection.Add("file://local");
			string[] errorPageLocations = cookiesAuthenticationControl.GetErrorPageLocations();
			string[] array = errorPageLocations;
			foreach (string value in array)
			{
				stringCollection.Add(value);
			}
		}
		rule.SetCredentials(CrawlRuleAuthenticationType.CookieRuleAccess, cookiesAuthenticationControl.CookiesAsStrings, stringCollection);
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnAuthenticationTypeChange()\r\n                    {\r\n                        // hide the authentiction controls\r\n                        document.getElementById('accountAccessSection').style.display = 'none';\r\n                        document.getElementById('certificateAccessSection').style.display = 'none';\r\n                        document.getElementById('formsAuthSection').style.display = 'none';\r\n                        document.getElementById('cookiesAuthSection').style.display = 'none';");
		stringBuilder.Append("\r\n                        document.getElementById('authenticationHelpText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_DefaultAuthenticationText)));
		stringBuilder.Append("';\r\n                        \r\n                        // show the ones necessary\r\n                        if(document.getElementById('");
		stringBuilder.Append(((Control)(object)accountAccessRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                        {            \r\n                            document.getElementById('accountAccessSection').style.display = 'block';");
		stringBuilder.Append("\r\n                            document.getElementById('authenticationHelpText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_OtherAccountAuthenticationText)));
		stringBuilder.Append("';\r\n\r\n                        }\r\n                        else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)certificateAccessRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                        {\r\n                            document.getElementById('certificateAccessSection').style.display = 'block';");
		stringBuilder.Append("\r\n                            document.getElementById('authenticationHelpText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_ClientCertificateAuthenticationText)));
		stringBuilder.Append("';\r\n                        }\r\n                        else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)formsAuthRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                        {\r\n                            document.getElementById('formsAuthSection').style.display = 'block';");
		stringBuilder.Append("\r\n                            document.getElementById('authenticationHelpText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_FormsAuthenticationText)));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_FormsAuthenticationCautionText)));
		stringBuilder.Append("';\r\n                        }\r\n                        else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)cookiesAuthRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                        {\r\n                            document.getElementById('cookiesAuthSection').style.display = 'block';");
		stringBuilder.Append("\r\n                            document.getElementById('authenticationHelpText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawlRule_CookiesAuthenticationText)));
		stringBuilder.Append("';\r\n                        }\r\n                    }");
		stringBuilder.Append("\r\n                    function OnRuleTypeChange(init)\r\n                    {\r\n                        // disable various buttons\r\n                        if(document.getElementById('");
		stringBuilder.Append(((Control)(object)excludeRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                        {\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)includeComplexUrlsInExclusionsCheckBox).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)defaultAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)httpAnonymousAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)accountAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)certificateAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)suppressIndexingCheckBox).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)includeComplexUrlsCheckBox).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)crawlAsHttpCheckBox).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)formsAuthRadioButton).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)cookiesAuthRadioButton).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                        }\r\n                        else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)includeRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                        {\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)includeComplexUrlsInExclusionsCheckBox).ClientID);
		stringBuilder.Append("').disabled = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)defaultAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)httpAnonymousAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)accountAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)certificateAccessRadioButton).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)suppressIndexingCheckBox).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)includeComplexUrlsCheckBox).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)crawlAsHttpCheckBox).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)formsAuthRadioButton).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)cookiesAuthRadioButton).ClientID);
		stringBuilder.Append("').disabled = false;\r\n                        }\r\n                        \r\n                        if(!init)\r\n                        {            \r\n                            // set authentication back to default\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)defaultAccessRadioButton).ClientID);
		stringBuilder.Append("').checked = true;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)httpAnonymousAccessRadioButton).ClientID);
		stringBuilder.Append("').checked = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)accountAccessRadioButton).ClientID);
		stringBuilder.Append("').checked = false;\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)certificateAccessRadioButton).ClientID);
		stringBuilder.Append("').checked = false;\r\n                        }\r\n                        \r\n                        OnAuthenticationTypeChange();\r\n                    }");
		stringBuilder.Append("\r\n                    function OnAccountChange()\r\n                    {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)accountChangedHidden).ClientID);
		stringBuilder.Append("').value = '1';\r\n                    }");
		stringBuilder.Append("\r\n                    function OnLoad()\r\n                    {\r\n                        // set the authentication input controls accordingly\r\n                        OnRuleTypeChange(true);\r\n                    }\r\n\r\n                    // append an onload event handler\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    { \r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n                    ");
		stringBuilder.Append("</script>");
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__EditCrawlRuleScripts__", stringBuilder.ToString());
	}

	public void AccountUsernameValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (((CheckBox)(object)accountAccessRadioButton).Checked && string.IsNullOrEmpty(((TextBox)(object)accountAccessUsernameTextBox).Text))
		{
			args.IsValid = false;
		}
	}

	public void AccountPasswordValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (((CheckBox)(object)accountAccessRadioButton).Checked && ((TextBox)(object)accountAccessPasswordTextBox).Text != ((TextBox)(object)accountAccessPasswordConfirmTextBox).Text)
		{
			args.IsValid = false;
		}
	}
}
