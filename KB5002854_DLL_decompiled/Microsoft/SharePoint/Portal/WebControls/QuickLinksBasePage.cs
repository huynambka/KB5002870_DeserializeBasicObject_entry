using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuickLinksBasePage : PersonalAdminPage
{
	internal enum LinkType
	{
		Link,
		Colleague,
		Membership,
		Document,
		Suggestion
	}

	internal const string Mode_Link = "Link";

	internal const string Mode_Colleague = "Person";

	internal const string Mode_Membership = "Membership";

	internal const string Mode_ColleagueSuggestion = "Suggestion";

	protected PageLevelError PageLevelError1;

	protected StringValue Title1;

	protected StringValue Title2;

	protected InputForm InputForm1;

	protected InputFormTextBox txbTitle;

	protected InputFormPlaceHolder phTitles;

	protected InputFormTextBox txbUrl;

	protected InputFormTextBox txbNewGroup;

	protected PeopleEditor upSelectContact;

	protected InputFormDropDownList lbxPrivacyLevel;

	protected InputFormRadioButton rbYesGroup;

	protected InputFormRadioButton rbNoGroup;

	protected InputFormRadioButton rbMultipleGroup;

	protected InputFormRadioButton rbNewGroup;

	protected InputFormRadioButton rbExistingGroup;

	protected InputFormDropDownList lbxExistingGroup;

	protected InputFormCustomValidator QuickLinks_Url_UriFieldVal;

	protected InputFormRequiredFieldValidator QuickLinks_Url_ReqFieldVal;

	protected InputFormCustomValidator QuickLinks_Group_ReqFieldVal;

	protected InputFormRequiredFieldValidator QuickLinks_Title_ReqFieldVal;

	protected InputFormSectionHelpArea InputFormSectionHelpArea1;

	protected InputFormSectionHelpArea InputFormSectionHelpArea2;

	protected ContactLinksSuggestionsMicroView suggestions;

	protected MySiteWizardColleagueSuggestionsWebPart suggestionWP;

	protected HtmlTableRow inWorkGroupSpacer;

	protected InputFormSectionHelpText InputFormSectionHelpText1;

	protected InputFormSectionHelpText InputFormSectionHelpText2;

	protected InputFormSectionHelpText InputFormSectionHelpText3;

	protected InputFormSectionHelpText InputFormSectionHelpText5;

	private List<PrivacyItem> m_objLinks = new List<PrivacyItem>();

	private IPrivacyPolicyItem m_PrivacyPolicy;

	private StringCollection m_groupList;

	private string m_DefaultRefererUrl;

	protected internal string m_strReferrerUrlKey = "__ViewStateReferrerUrl__";

	private string m_strContentClassKey = "__ViewStateContentClass__";

	private string m_strUserGuidKey = "__ViewStateUserGuid__";

	protected string m_strAddedColleagues;

	protected ColleagueConfirmation Colleague_Confirm;

	protected ProfileDetailsControl UserDetails;

	protected Button SkipButton;

	private string strLocalizedMultipleValues = StringResourceManager.GetString((LocStringId)6990);

	internal LinkType CurrentLinkType
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Mode");
			if (value != null)
			{
				switch (value)
				{
				case "Link":
					return LinkType.Link;
				case "Person":
					return LinkType.Colleague;
				case "Membership":
					return LinkType.Membership;
				case "Suggestion":
					return LinkType.Suggestion;
				}
			}
			return LinkType.Link;
		}
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		try
		{
			return ((Page)(object)this).LoadPageStateFromPersistenceMedium();
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void LoadQuickLink()
	{
		try
		{
			UserProfile myProfile = ((IPersonalPage)((Control)(object)this).Page).MyProfile;
			string[] array = new string[0];
			object value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "LinkID");
			if (value != null)
			{
				array = value.ToString().Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			}
			switch (CurrentLinkType)
			{
			case LinkType.Link:
			{
				if (!((Control)(object)this).Page.IsPostBack)
				{
					txbTitle.Focus();
				}
				QuickLinkManager quickLinks = myProfile.QuickLinks;
				m_groupList = quickLinks.GetGroupList();
				m_PrivacyPolicy = quickLinks.DefaultPolicy;
				string[] array4 = array;
				foreach (string s3 in array4)
				{
					m_objLinks.Add(quickLinks[int.Parse(s3, CultureInfo.InvariantCulture)]);
				}
				break;
			}
			case LinkType.Colleague:
			{
				ColleagueManager colleagues = myProfile.Colleagues;
				m_groupList = colleagues.GetGroupList();
				m_PrivacyPolicy = colleagues.DefaultPolicy;
				string[] array3 = array;
				foreach (string s2 in array3)
				{
					m_objLinks.Add(colleagues[int.Parse(s2, CultureInfo.InvariantCulture)]);
				}
				break;
			}
			case LinkType.Suggestion:
			{
				ColleagueManager colleagues2 = myProfile.Colleagues;
				m_groupList = colleagues2.GetGroupList();
				m_PrivacyPolicy = colleagues2.DefaultPolicy;
				break;
			}
			case LinkType.Membership:
			{
				MembershipManager memberships = myProfile.Memberships;
				m_groupList = memberships.GetGroupList();
				string[] array2 = array;
				foreach (string s in array2)
				{
					PrivacyItem privacyItem = memberships[int.Parse(s, CultureInfo.InvariantCulture)];
					m_PrivacyPolicy = privacyItem.Policy;
					m_objLinks.Add(memberships[int.Parse(s, CultureInfo.InvariantCulture)]);
				}
				txbUrl.Visible = false;
				new LabelLoc();
				break;
			}
			}
			phTitles.Controls.Clear();
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			foreach (PrivacyItem objLink in m_objLinks)
			{
				htmlGenericControl.InnerHtml += string.Format(CultureInfo.InvariantCulture, "{0}<br/>", new object[1] { HttpUtility.HtmlEncode(objLink.Title) });
			}
			phTitles.Controls.Add(htmlGenericControl);
		}
		catch (PrivacyItemNotFoundException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4350);
		}
		catch (PrivacyItemException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4347);
		}
		catch (UserProfileException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)2037);
		}
	}

	protected void SetReferer()
	{
		((Control)(object)this).ViewState[m_strReferrerUrlKey] = string.Empty;
		object value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "QuickLinksReturnUrl", (SPRequestParameterSource)1);
		if (value != null && value.ToString().Length > 0)
		{
			((Control)(object)this).ViewState[m_strReferrerUrlKey] = value.ToString();
			return;
		}
		string urlReferer = PageInfo.GetUrlReferer();
		if (urlReferer != null && urlReferer.Length > 0)
		{
			((Control)(object)this).ViewState[m_strReferrerUrlKey] = urlReferer;
		}
	}

	internal string GetReferer()
	{
		return ((Control)(object)this).ViewState[m_strReferrerUrlKey] as string;
	}

	protected void SetupPageElements(bool newItem)
	{
		switch (CurrentLinkType)
		{
		case LinkType.Link:
			lbxPrivacyLevel.LabelTextLocId = (LocStringId)7074;
			lbxPrivacyLevel.ToolTipLocId = (LocStringId)7074;
			m_DefaultRefererUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MyQuickLinks.aspx");
			if (newItem)
			{
				InputForm1.DescriptionLocId = (LocStringId)4282;
				Title1.LocId = (LocStringId)4281;
				if (Title2 != null)
				{
					Title2.LocId = (LocStringId)4281;
				}
			}
			else
			{
				InputForm1.DescriptionLocId = (LocStringId)4295;
				Title1.LocId = (LocStringId)4283;
				if (Title2 != null)
				{
					Title2.LocId = (LocStringId)4283;
				}
			}
			phTitles.LabelTextLocId = (LocStringId)7033;
			break;
		case LinkType.Membership:
			lbxPrivacyLevel.LabelTextLocId = (LocStringId)7075;
			lbxPrivacyLevel.ToolTipLocId = (LocStringId)7075;
			m_DefaultRefererUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MyMemberships.aspx");
			InputForm1.DescriptionLocId = (LocStringId)2075;
			Title1.LocId = (LocStringId)2074;
			if (Title2 != null)
			{
				Title2.LocId = (LocStringId)2074;
			}
			InputFormSectionHelpArea1.TitleLocId = (LocStringId)2076;
			InputFormSectionHelpText1.TextLocId = (LocStringId)2077;
			txbUrl.Enabled = false;
			txbTitle.Enabled = false;
			phTitles.LabelTextLocId = (LocStringId)7036;
			InputFormSectionHelpText5.TextLocId = (LocStringId)7037;
			InputFormSectionHelpText3.TextLocId = (LocStringId)6966;
			break;
		case LinkType.Colleague:
		{
			string[] array = new string[0];
			object value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "LinkID");
			if (value != null)
			{
				array = value.ToString().Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "NTName");
			if (string.IsNullOrEmpty(value2))
			{
				value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "AddColleaguesId", (SPRequestParameterSource)1);
			}
			rbYesGroup.Visible = true;
			rbNoGroup.Visible = true;
			InputForm1.Description = string.Empty;
			InputForm1.ShowRequiredText = false;
			m_DefaultRefererUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MyContactLinks.aspx");
			txbTitle.LabelTextLocId = (LocStringId)4320;
			rbYesGroup.LabelTextLocId = (LocStringId)4337;
			if (InputFormSectionHelpText5 != null)
			{
				InputFormSectionHelpText5.TextLocId = (LocStringId)6961;
			}
			if (string.IsNullOrEmpty(value2) && (newItem || array.Length > 1))
			{
				InputFormSectionHelpArea1.TitleLocId = (LocStringId)4306;
				InputFormSectionHelpText1.TextLocId = (LocStringId)4308;
				phTitles.LabelTextLocId = (LocStringId)7034;
				lbxPrivacyLevel.LabelTextLocId = (LocStringId)7072;
				lbxPrivacyLevel.ToolTipLocId = (LocStringId)7072;
				InputFormSectionHelpText3.TextLocId = (LocStringId)6963;
			}
			else
			{
				InputFormSectionHelpArea1.TitleLocId = (LocStringId)4307;
				InputFormSectionHelpText1.TextLocId = (LocStringId)4310;
				phTitles.LabelTextLocId = (LocStringId)7035;
				lbxPrivacyLevel.LabelTextLocId = (LocStringId)7073;
				lbxPrivacyLevel.ToolTipLocId = (LocStringId)7073;
				InputFormSectionHelpText3.TextLocId = (LocStringId)6964;
			}
			if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "LinkID") == null && string.IsNullOrEmpty(value2) && ((Control)(object)this).ViewState[m_strUserGuidKey] == null)
			{
				InputFormSectionHelpText1.TextLocId = (LocStringId)6959;
				if (InputFormSectionHelpText2 != null)
				{
					InputFormSectionHelpText2.TextLocId = (LocStringId)6960;
					InputFormSectionHelpText2.Visible = true;
				}
				PrivacyPolicyManager instance = PrivacyPolicyManager.GetInstance();
				_ = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesOnMySite];
				_ = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesRecommendations];
				((Control)(object)upSelectContact).Visible = true;
				((EntityEditor)upSelectContact).ValidatorEnabled = true;
				string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Data");
				if (!string.IsNullOrEmpty(value3))
				{
					string[] value4 = value3.Split(';');
					upSelectContact.CommaSeparatedAccounts = string.Join(",", value4);
					((EntityEditor)upSelectContact).Validate();
					((Control)(object)upSelectContact).Focus();
				}
				QuickLinks_Title_ReqFieldVal.Enabled = false;
				QuickLinks_Url_UriFieldVal.Enabled = false;
				QuickLinks_Url_ReqFieldVal.Enabled = false;
				txbTitle.Visible = false;
			}
			else
			{
				txbTitle.Enabled = false;
				if (!string.IsNullOrEmpty(value2))
				{
					txbTitle.Visible = false;
					QuickLinks_Title_ReqFieldVal.Enabled = false;
					UserDetails.Profile = ProfileLoader.GetProfileLoader().GetUserProfileManager().GetUserProfile(value2);
					UserDetails.Visible = true;
					((Control)(object)this).ViewState[m_strUserGuidKey] = UserDetails.Profile.ID;
				}
			}
			txbUrl.Visible = false;
			if (newItem)
			{
				Title1.LocId = (LocStringId)4286;
				if (Title2 != null)
				{
					Title2.LocId = (LocStringId)4286;
				}
			}
			else
			{
				Title1.LocId = (LocStringId)4292;
				if (Title2 != null)
				{
					Title2.LocId = (LocStringId)4292;
				}
			}
			break;
		}
		case LinkType.Suggestion:
			txbTitle.Visible = false;
			txbUrl.Visible = false;
			QuickLinks_Title_ReqFieldVal.Visible = false;
			QuickLinks_Url_ReqFieldVal.Visible = false;
			if (Colleague_Confirm != null)
			{
				Colleague_Confirm.Visible = true;
			}
			((Control)(object)suggestions).Visible = true;
			((Control)(object)suggestionWP).Visible = true;
			rbYesGroup.Visible = true;
			rbNoGroup.Visible = true;
			m_DefaultRefererUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "MyContactLinks.aspx");
			InputFormSectionHelpArea1.TitleLocId = (LocStringId)4288;
			InputFormSectionHelpText1.TextLocId = (LocStringId)4309;
			phTitles.LabelTextLocId = (LocStringId)7034;
			lbxPrivacyLevel.LabelTextLocId = (LocStringId)7072;
			lbxPrivacyLevel.ToolTipLocId = (LocStringId)7072;
			rbYesGroup.LabelTextLocId = (LocStringId)4337;
			if (InputFormSectionHelpText5 != null)
			{
				InputFormSectionHelpText5.TextLocId = (LocStringId)6961;
			}
			InputForm1.Description = string.Empty;
			InputForm1.ShowRequiredText = false;
			Title1.LocId = (LocStringId)4288;
			break;
		case LinkType.Document:
			break;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		UserProfile myProfile = ((IPersonalPage)((Control)(object)this).Page).MyProfile;
		if (!myProfile.CanPersonalize)
		{
			string text = ResourceFilePath.LayoutsPageUrlWithSubWeb("AccessDenied.aspx");
			SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		LoadQuickLink();
		SetupPageElements(m_objLinks.Count == 0);
		if (PageLevelError1.ErrorText.Length > 0)
		{
			return;
		}
		if (((Control)(object)this).ViewState[m_strReferrerUrlKey] == null)
		{
			SetReferer();
			PopulatePrivacyDropDownList();
			PopulateGroupDropDownList();
			if (m_objLinks.Count == 0)
			{
				SetupNewQuickLinkPage();
			}
			else
			{
				SetupEditQuickLinkPage();
			}
		}
		if (!rbNewGroup.Checked && !rbExistingGroup.Checked)
		{
			rbNewGroup.Checked = false;
			rbExistingGroup.Checked = true;
		}
		if (!rbYesGroup.Checked && !rbNoGroup.Checked && !rbMultipleGroup.Checked)
		{
			rbYesGroup.Checked = false;
			rbNoGroup.Checked = true;
			rbMultipleGroup.Checked = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__ToggleOptions__", "\r\n                function UpdateNewExisting(bNew)\r\n                {\r\n                    document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(lbxExistingGroup.ClientID) + "').disabled=bNew;\r\n                    document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txbNewGroup.ClientID) + "').disabled=!bNew;\r\n                }\r\n                ");
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private void PopulateGroupDropDownList()
	{
		bool flag = false;
		bool flag2 = false;
		string text = StringResourceManager.GetString((LocStringId)4339);
		if (m_objLinks.Count > 0)
		{
			string text2 = null;
			bool flag3 = false;
			foreach (PrivacyItem objLink in m_objLinks)
			{
				if (text2 == null)
				{
					text2 = objLink.Group;
					if (CurrentLinkType == LinkType.Colleague || CurrentLinkType == LinkType.Suggestion)
					{
						Colleague colleague = (Colleague)objLink;
						flag3 = colleague.IsInWorkGroup;
					}
				}
				if (text2 != objLink.Group)
				{
					flag = true;
				}
				if (CurrentLinkType == LinkType.Colleague || CurrentLinkType == LinkType.Suggestion)
				{
					Colleague colleague2 = (Colleague)objLink;
					if (colleague2.IsInWorkGroup != flag3)
					{
						flag2 = true;
					}
				}
			}
			text = (flag ? strLocalizedMultipleValues : m_objLinks[0].Group);
		}
		lbxExistingGroup.Items.Clear();
		if (flag)
		{
			lbxExistingGroup.Items.Add(text);
		}
		StringEnumerator enumerator2 = m_groupList.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current2 = enumerator2.Current;
				if (current2.Length != 0)
				{
					lbxExistingGroup.Items.Add(current2);
				}
			}
		}
		finally
		{
			if (enumerator2 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		foreach (ListItem item in lbxExistingGroup.Items)
		{
			if (item.Text == text)
			{
				rbNewGroup.Checked = false;
				rbExistingGroup.Checked = true;
				item.Selected = true;
				break;
			}
		}
		rbNewGroup.Attributes.Add("OnClick", "UpdateNewExisting(true);");
		rbExistingGroup.Attributes.Add("OnClick", "UpdateNewExisting(false);");
		if (CurrentLinkType != LinkType.Colleague && CurrentLinkType != LinkType.Suggestion)
		{
			return;
		}
		rbYesGroup.Visible = true;
		rbNoGroup.Visible = true;
		if (flag2)
		{
			rbMultipleGroup.Visible = true;
		}
		if (m_objLinks.Count <= 0)
		{
			return;
		}
		if (flag2)
		{
			rbMultipleGroup.Checked = true;
			return;
		}
		Colleague colleague3 = (Colleague)m_objLinks[0];
		if (colleague3.IsInWorkGroup)
		{
			rbYesGroup.Checked = true;
		}
		else
		{
			rbNoGroup.Checked = true;
		}
	}

	private bool CheckAllLinksPrivateEditable()
	{
		foreach (PrivacyItem objLink in m_objLinks)
		{
			if (!objLink.IsPrivacyLevelEditable)
			{
				return false;
			}
		}
		return true;
	}

	private void PopulatePrivacyDropDownList()
	{
		IPrivacyPolicyItem privacyPolicy = m_PrivacyPolicy;
		bool flag = false;
		Privacy privacy = Privacy.NotSet;
		for (int i = 0; i < m_objLinks.Count; i = checked(i + 1))
		{
			if (i == 0)
			{
				privacy = m_objLinks[i].PrivacyLevel;
			}
			if (privacy != m_objLinks[i].PrivacyLevel)
			{
				flag = true;
			}
		}
		lbxPrivacyLevel.Items.Clear();
		if (flag)
		{
			lbxPrivacyLevel.Items.Add(new ListItem(strLocalizedMultipleValues));
		}
		string selectedValue = strLocalizedMultipleValues;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPublicOrPrivateLocalizedString(Privacy.Public), UserProfileGlobal.GetPublicOrPrivateAsString(Privacy.Public)));
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPublicOrPrivateLocalizedString(Privacy.Private), UserProfileGlobal.GetPublicOrPrivateAsString(Privacy.Private)));
			if (!flag)
			{
				selectedValue = UserProfileGlobal.GetPublicOrPrivateAsString(privacyPolicy.DefaultPrivacy);
			}
		}
		else
		{
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Public, privacyPolicy.DefaultPrivacy), 1.ToString(CultureInfo.InvariantCulture)));
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Contacts, privacyPolicy.DefaultPrivacy), 2.ToString(CultureInfo.InvariantCulture)));
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Organization, privacyPolicy.DefaultPrivacy), 4.ToString(CultureInfo.InvariantCulture)));
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Manager, privacyPolicy.DefaultPrivacy), 8.ToString(CultureInfo.InvariantCulture)));
			lbxPrivacyLevel.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Private, privacyPolicy.DefaultPrivacy), 16.ToString(CultureInfo.InvariantCulture)));
			if (!flag)
			{
				selectedValue = ((int)privacyPolicy.DefaultPrivacy).ToString(CultureInfo.InvariantCulture);
			}
		}
		lbxPrivacyLevel.SelectedValue = selectedValue;
		if (!privacyPolicy.UserOverridePrivacy || !CheckAllLinksPrivateEditable())
		{
			lbxPrivacyLevel.Enabled = false;
		}
		else if (m_objLinks.Count > 0 && !flag)
		{
			lbxPrivacyLevel.SelectedIndex = -1;
			lbxPrivacyLevel.SelectedValue = ((int)m_objLinks[0].PrivacyLevel).ToString(CultureInfo.InvariantCulture);
		}
	}

	private void SetupNewQuickLinkPage()
	{
		txbUrl.Text = "http://";
		if (((Control)(object)this).Page.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
		{
			AutoFillQuickLink();
		}
	}

	private void AutoFillQuickLink()
	{
		string strTitle = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "QuickLinksTitle", (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(strTitle))
		{
			strTitle = SafeHtmlWrapper.StripHtmlToPlainText(strTitle).Trim();
		}
		string strUrl = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "QuickLinksUrl", (SPRequestParameterSource)1);
		string strContentClass = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "QuickLinksType", (SPRequestParameterSource)1) ?? string.Empty;
		Guid guid = SPRequestParameterUtility.TryGetValue<Guid>(((Control)(object)this).Page.Request, "QuickLinksGUID", (SPRequestParameterSource)1);
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "NTName");
		if (string.IsNullOrEmpty(value))
		{
			value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "AddColleaguesId", (SPRequestParameterSource)1);
		}
		if ((strUrl == null || strUrl.Length == 0) && guid != Guid.Empty)
		{
			try
			{
				AutoFillFromGuid(guid, ref strTitle, ref strUrl, ref strContentClass);
			}
			catch
			{
				switch (strContentClass)
				{
				case "urn:content-class:SPSPeople":
					PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4353);
					break;
				case "urn:content-classes:SPSCategory":
					PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4351);
					break;
				case "urn:content-classes:SPSListing":
					PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4352);
					break;
				}
			}
		}
		else if (!string.IsNullOrEmpty(value))
		{
			try
			{
				AutoFillPersonType(Guid.Empty, null, value, ref strTitle, ref strUrl);
			}
			catch
			{
				PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4353);
			}
		}
		else if (guid != Guid.Empty)
		{
			try
			{
				AutoFillFromGuid(guid, ref strTitle, ref strUrl, ref strContentClass);
			}
			catch
			{
				if (strContentClass == "urn:content-classes:SPSListing")
				{
					AutoFillFromPersonUrl(ref strTitle, ref strUrl);
				}
			}
		}
		if (strUrl != null && strUrl.StartsWith("/"))
		{
			Uri uri = new Uri(SPControl.GetContextWeb(HttpContext.Current).Url);
			strUrl = PersonalSpaceGlobal.EnsureNoTrailingSlash(uri.GetLeftPart(UriPartial.Authority)) + strUrl;
		}
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ServerTemplate", (SPRequestParameterSource)1)))
		{
			strContentClass = GetContentClassFromListType(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ServerTemplate", (SPRequestParameterSource)1));
		}
		txbTitle.Text = strTitle;
		txbUrl.Text = strUrl;
		if (strContentClass.Length > 0)
		{
			txbUrl.Enabled = false;
		}
		((Control)(object)this).ViewState[m_strContentClassKey] = strContentClass;
	}

	private void AutoFillFromGuid(Guid objGuid, ref string strTitle, ref string strUrl, ref string strContentClass)
	{
		switch (strContentClass)
		{
		case "urn:content-class:SPSPeople":
			AutoFillPersonType(objGuid, null, null, ref strTitle, ref strUrl);
			break;
		case "urn:content-classes:SPSCategory":
		case "urn:content-classes:SPSListing":
			throw new NotSupportedException("Obsolete content class '" + strContentClass + "' no longer supported!");
		}
	}

	private void AutoFillFromPersonUrl(ref string strTitle, ref string strUrl)
	{
		try
		{
			string text = "Person.aspx?sid=";
			int num = strUrl.ToUpperInvariant().IndexOf(text.ToUpperInvariant());
			if (num >= 0)
			{
				string strSID = strUrl.Substring(checked(num + text.Length));
				byte[] bSid = Helpers.ConvertStringToSid(strSID);
				AutoFillPersonType(Guid.Empty, bSid, null, ref strTitle, ref strUrl);
			}
		}
		catch
		{
		}
	}

	private void AutoFillPersonType(Guid objGuid, byte[] bSid, string accountName, ref string strTitle, ref string strUrl)
	{
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
		UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
		UserProfile userProfile = null;
		userProfile = ((objGuid != Guid.Empty) ? userProfileManager.GetUserProfile(objGuid) : ((bSid == null) ? userProfileManager.GetUserProfile(accountName) : userProfileManager.GetUserProfile(bSid)));
		strTitle = (string)userProfile["PreferredName"].Value;
		strUrl = UserProfileGlobal.GetUserProfileURL("?accountname=", (string)userProfile["AccountName"].Value);
		upSelectContact.CommaSeparatedAccounts = (string)userProfile["AccountName"].Value;
		((Control)(object)this).ViewState[m_strUserGuidKey] = userProfile.ID;
	}

	private void SetupEditQuickLinkPage()
	{
		if (m_objLinks.Count == 1 && m_objLinks[0].IsTitleEditable)
		{
			txbUrl.Text = m_objLinks[0].Url;
			txbTitle.Text = m_objLinks[0].Title;
			if (!m_objLinks[0].IsUrlEditable)
			{
				txbUrl.Enabled = false;
			}
			if (!m_objLinks[0].IsTitleEditable)
			{
				txbTitle.Enabled = false;
			}
		}
		else
		{
			txbTitle.Visible = false;
			txbUrl.Visible = false;
			phTitles.Visible = true;
			QuickLinks_Url_ReqFieldVal.Visible = false;
			QuickLinks_Url_ReqFieldVal.Enabled = false;
			QuickLinks_Title_ReqFieldVal.Visible = false;
			QuickLinks_Title_ReqFieldVal.Enabled = false;
			QuickLinks_Url_UriFieldVal.Visible = false;
			QuickLinks_Url_UriFieldVal.Enabled = false;
		}
	}

	protected bool ButtonSave()
	{
		try
		{
			((Control)(object)this).Page.Validate();
			if (((Control)(object)this).Page.IsValid && PageLevelError1.ErrorText.Length == 0)
			{
				return DoSaveAction();
			}
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4331);
		}
		catch (Exception)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4331);
		}
		return false;
	}

	private bool DoSaveAction()
	{
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		try
		{
			if (CurrentLinkType == LinkType.Link)
			{
				try
				{
					if (m_objLinks.Count == 1)
					{
						PrivacyItem.ValidatedUrl(txbUrl.Text, m_objLinks[0]);
					}
					else if (m_objLinks.Count == 0)
					{
						PrivacyItem.ValidatedUrl(txbUrl.Text, null);
					}
				}
				catch (PrivacyItemInvalidValueException)
				{
					QuickLinks_Url_UriFieldVal.ErrorMessageLocId = (LocStringId)4329;
					QuickLinks_Url_UriFieldVal.IsValid = false;
				}
			}
			bool flag = lbxPrivacyLevel.SelectedValue == strLocalizedMultipleValues;
			Privacy privacyLevel = Privacy.NotSet;
			if (!flag)
			{
				privacyLevel = (Privacy)int.Parse(lbxPrivacyLevel.SelectedValue, CultureInfo.InvariantCulture);
			}
			string text = (rbNewGroup.Checked ? txbNewGroup.Text : lbxExistingGroup.SelectedItem.Text);
			text = text.Trim();
			PrivacyItemGroupType groupTypeFromString = GetGroupTypeFromString(text);
			if (text.Length == 0)
			{
				QuickLinks_Group_ReqFieldVal.IsValid = false;
			}
			bool flag2 = rbMultipleGroup.Checked;
			bool flag3 = rbYesGroup.Checked;
			if (m_objLinks.Count == 0)
			{
				switch (CurrentLinkType)
				{
				case LinkType.Link:
				{
					string text2 = (string)((Control)(object)this).ViewState[m_strContentClassKey];
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					QuickLinkManager quickLinks = ProfileLoader.GetProfileLoader().GetUserProfile().QuickLinks;
					try
					{
						quickLinks.Create(txbTitle.Text, txbUrl.Text, (QuickLinkGroupType)groupTypeFromString, text, privacyLevel);
					}
					catch (PrivacyItemExistsException)
					{
						PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4302);
					}
					break;
				}
				case LinkType.Colleague:
				{
					UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
					ColleagueManager colleagues = ProfileLoader.GetProfileLoader().GetUserProfile().Colleagues;
					UserProfile userProfile = null;
					if (((Control)(object)upSelectContact).Visible)
					{
						((EntityEditor)upSelectContact).Validate();
						if (((EntityEditor)upSelectContact).IsValid)
						{
							bool flag4 = true;
							foreach (PickerEntity resolvedEntity in ((EntityEditor)upSelectContact).ResolvedEntities)
							{
								PickerEntity val = resolvedEntity;
								try
								{
									userProfile = userProfileManager.GetUserProfile(val.Key);
									colleagues.Create(userProfile, (ColleagueGroupType)groupTypeFromString, text, flag3, privacyLevel);
								}
								catch (PrivacyItemExistsException)
								{
								}
								catch (UserNotFoundException)
								{
									PageLevelError1.ErrorText = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7190), new object[1] { val.DisplayText });
								}
								catch (PrivacyItemException)
								{
								}
								if (flag4)
								{
									m_strAddedColleagues = string.Empty;
									flag4 = false;
								}
								else
								{
									m_strAddedColleagues += ",";
								}
								m_strAddedColleagues += userProfile["AccountName"].Value.ToString();
							}
						}
						else
						{
							PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4348);
						}
					}
					else
					{
						userProfile = userProfileManager.GetUserProfile((Guid)((Control)(object)this).ViewState[m_strUserGuidKey]);
						colleagues.Create(userProfile, (ColleagueGroupType)groupTypeFromString, text, flag3, privacyLevel);
					}
					break;
				}
				case LinkType.Suggestion:
					if (suggestions != null)
					{
						suggestions.AddSuggestions((ColleagueGroupType)groupTypeFromString, text, flag3, privacyLevel);
					}
					break;
				case LinkType.Membership:
					throw new PrivacyItemException("Creating new memberships on this page is not supported");
				case LinkType.Document:
					break;
				}
			}
			else
			{
				if (m_objLinks.Count == 1)
				{
					switch (CurrentLinkType)
					{
					case LinkType.Link:
						m_objLinks[0].Url = txbUrl.Text;
						m_objLinks[0].Title = txbTitle.Text;
						break;
					}
				}
				foreach (PrivacyItem objLink in m_objLinks)
				{
					switch (CurrentLinkType)
					{
					case LinkType.Link:
						objLink.GroupTypeInternal = (QuickLinkGroupType)groupTypeFromString;
						break;
					case LinkType.Colleague:
					case LinkType.Suggestion:
						objLink.GroupTypeInternal = (ColleagueGroupType)groupTypeFromString;
						if (!flag2)
						{
							((Colleague)objLink).IsInWorkGroup = flag3;
						}
						break;
					case LinkType.Membership:
						objLink.GroupTypeInternal = (MembershipGroupType)groupTypeFromString;
						break;
					}
					if (!flag)
					{
						objLink.PrivacyLevel = privacyLevel;
					}
					if (groupTypeFromString == PrivacyItemGroupType.UserSpecified && text != strLocalizedMultipleValues)
					{
						objLink.Group = text;
					}
				}
				((Control)(object)this).Page.Validate();
				if (((Control)(object)this).Page.IsValid && PageLevelError1.ErrorText.Length == 0)
				{
					foreach (PrivacyItem objLink2 in m_objLinks)
					{
						objLink2.Commit();
					}
				}
			}
		}
		catch (UserNotFoundException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)2034);
		}
		catch (UserProfileException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)2037);
		}
		catch
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)4347);
		}
		if (((Control)(object)this).Page.IsValid)
		{
			return PageLevelError1.ErrorText.Length == 0;
		}
		return false;
	}

	protected void ReDirect()
	{
		string text2 = default(string);
		if (((Control)(object)this).ViewState[m_strReferrerUrlKey] is string { Length: >0 } text && SPUtility.DetermineRedirectUrl(text, (SPRedirectFlags)64, HttpContext.Current, (string)null, ref text2))
		{
			SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect(m_DefaultRefererUrl, (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	private PrivacyItemGroupType GetGroupTypeFromString(string groupName)
	{
		PrivacyItemGroupType result = PrivacyItemGroupType.UserSpecified;
		if (groupName == QuickLinksConstants.LocString_DefaultGroup)
		{
			result = PrivacyItemGroupType.General;
		}
		if (CurrentLinkType == LinkType.Link)
		{
			if (groupName == QuickLinksConstants.LocString_BestBetGroup)
			{
				result = PrivacyItemGroupType.BestBet;
			}
			if (groupName == QuickLinksConstants.LocString_DocLibsGroup)
			{
				result = PrivacyItemGroupType.DocumentLibrary;
			}
			if (groupName == QuickLinksConstants.LocString_AssetLibsGroup)
			{
				result = PrivacyItemGroupType.AssetLibrary;
			}
			if (groupName == QuickLinksConstants.LocString_ProcRepsGroup)
			{
				result = PrivacyItemGroupType.ProcessRepository;
			}
		}
		return result;
	}

	private string GetContentClassFromListType(string strListType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		int num;
		try
		{
			num = int.Parse(strListType, CultureInfo.InvariantCulture);
		}
		catch
		{
			num = -1;
		}
		SPListTemplateType val = (SPListTemplateType)num;
		return (val - 101) switch
		{
			3 => "STS_List_Announcements", 
			4 => "STS_List_Contacts", 
			7 => "STS_List_DiscussionBoard", 
			0 => "STS_List_DocumentLibrary", 
			5 => "STS_List_Events", 
			2 => "STS_List_Links", 
			8 => "STS_List_PictureLibrary", 
			1 => "STS_List_Survey", 
			6 => "STS_List_Tasks", 
			_ => "STS_List", 
		};
	}

	public static string GetScriptForQuicklinkPopup(UserProfile profile)
	{
		string mySitePortalLayoutsUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(profile, "QuickLinksDialogForm.aspx");
		return "\r\n                function GetQuickLinkDialogFormUrl()\r\n                {\r\n                   return '" + SPHttpUtility.EcmaScriptStringLiteralEncode(mySitePortalLayoutsUrl) + "';\r\n                }\r\n            ";
	}
}
