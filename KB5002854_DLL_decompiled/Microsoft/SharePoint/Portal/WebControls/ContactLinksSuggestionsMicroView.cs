using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:contactlinkssuggestions")]
public class ContactLinksSuggestionsMicroView : PrivacyItemView, IPostBackEventHandler
{
	private const string strToggleboxName = "qcbToggleUsers";

	private const string FIELD_DONTSUGGEST = "hiddenDontSuggest";

	private const string FIELD_ALLSUGGEST = "hiddenAllSuggest";

	private const string FIELD_ALLVISITED = "hiddenAllVisited";

	private const string strCheckboxName = "cbAddSuggested";

	private const string strInWorkgroupName = "lbxWorkgroup";

	private const string strPrivacyName = "lbxPrivacy";

	private const double DefaultWeight_Messenger = 5.0;

	private const double DefaultWeight_Outlook = 1.0;

	private const double MinThresholdWeight = 1.5;

	private const int MaxVisibleSuggestions = 3;

	private const string HiddenField_SuggestionsCache = "__SUGGESTIONSCACHE__";

	private const string SourceMask_ColumnName = "SourceMask";

	private const int SourceMask_Messenger = 1;

	private const int SourceMask_Outlook = 2;

	private const int SourceMask_Membership = 4;

	private Hashtable m_OutlookEmails;

	private Hashtable m_MessengerEmails;

	private PrivacyPolicyItem m_masterPolicy;

	private PrivacyPolicyItem m_recommendationsPolicy;

	private bool m_ShowMore;

	private StringBuilder m_strJavascript = new StringBuilder();

	public int CheckedSuggestionsCount
	{
		get
		{
			int result = 0;
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "cbAddSuggested", (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value))
			{
				string[] array = value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				result = array.Length;
			}
			return result;
		}
	}

	protected bool IsInitialPostBack
	{
		get
		{
			if (((Control)(object)this).Page.IsPostBack)
			{
				return string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__SUGGESTIONSCACHE__", (SPRequestParameterSource)1));
			}
			return false;
		}
	}

	internal bool IsFollowupPostBack
	{
		get
		{
			if (((Control)(object)this).Page.IsPostBack)
			{
				return !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__SUGGESTIONSCACHE__", (SPRequestParameterSource)1));
			}
			return false;
		}
	}

	public ContactLinksSuggestionsMicroView()
		: base(new ContactLinkProvider())
	{
		((DataResultBase)this).ResultListID = "SPS_CLSUGGWIZ";
	}

	public static ContactLinksSuggestionsMicroView GetInstance(Control ctrl)
	{
		if (ctrl == null)
		{
			return null;
		}
		if (ctrl is ContactLinksSuggestionsMicroView)
		{
			return (ContactLinksSuggestionsMicroView)(object)ctrl;
		}
		foreach (Control control in ctrl.Controls)
		{
			ContactLinksSuggestionsMicroView instance = GetInstance(control);
			if (instance != null)
			{
				return instance;
			}
		}
		return null;
	}

	public void AddSuggestions(ColleagueGroupType groupType, string strGroup, bool bIsInWorkgroup, Privacy privacyLevel)
	{
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
		UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
		UserProfile userProfile = profileLoader.GetUserProfile();
		ColleagueManager colleagues = userProfile.Colleagues;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hiddenAllVisited", (SPRequestParameterSource)1);
		Hashtable hashtable = new Hashtable();
		string[] array = value.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (!hashtable.ContainsKey(text))
			{
				hashtable.Add(text, text);
			}
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hiddenDontSuggest", (SPRequestParameterSource)1);
		bool flag = !string.IsNullOrEmpty(value2);
		string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "cbAddSuggested", (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value3))
		{
			string[] array2 = value3.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				try
				{
					if (value2 != null && !value2.Contains(text2))
					{
						colleagues.Create(userProfileManager.GetUserProfile(text2), groupType, strGroup, bIsInWorkgroup, privacyLevel);
						if (hashtable.ContainsKey(text2))
						{
							hashtable.Remove(text2);
						}
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(929593964u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "My Site: Warning, there was an error while trying to add suggested colleagues, silently ignored: {0}, {1}.", text2, ex);
				}
			}
		}
		if (flag && hashtable.Count > 0)
		{
			foreach (string key in hashtable.Keys)
			{
				userProfile.Suggestions.Add(SuggestionType.Colleague, key, 0.0, SuggestionStatus.Rejected);
			}
		}
		string value4 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hiddenAllSuggest", (SPRequestParameterSource)1);
		if (flag && !string.IsNullOrEmpty(value4) && value4.Equals("1"))
		{
			try
			{
				userProfile["SPS-LastColleagueAdded"].Value = DateTime.UtcNow;
				userProfile.Commit();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1681420654u, ULSCat.msoulscat_quicklinks_cs, ULSTraceLevel.Medium, "ContactLinksSuggestionsMicroView: Error while updating LastColleagueAdded data for user {0}: {1}.", userProfile.ID, ex2);
			}
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		ParseEmails();
		((DataResultBase)this).SupportGroupBy = false;
		((DataResultBase)this).GroupByList = null;
		((DataResultBase)this).IncludeManagementControls = false;
		((DataResultBase)this).FixLayout = false;
		((DataResultBase)this).TopPadding = 8;
		((DataResultBase)this).ColumnWidths = "100%;";
		((DataResultBase)this).ColumnDisplayNames = ";;";
		((DataResultBase)this).ColumnURIs = "PreferredName; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Privacy; ";
		((DataResultBase)this).ColumnNumberForEachItem = 2;
		((DataResultBase)this).IconColumnWidth = "13px";
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportActionsMenu = false;
		((DataResultBase)this).SpacingStyleSheetID = 41;
		((DataResultBase)this).MaxMatchingItemsNumber = 0;
		((DataResultBase)this).SupportItemIcon = true;
		((DataResultBase)this).UseAlternatingColors = true;
		((DataResultBase)this).AlternatingCssClass = "ms-suggestalt";
		((DataResultBase)this).LocIdForNoResults = (LocStringId)1975;
		PrivacyPolicyManager instance = PrivacyPolicyManager.GetInstance();
		m_masterPolicy = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesOnMySite];
		m_recommendationsPolicy = (PrivacyPolicyItem)instance[PrivacyPolicyIdConstants.MyColleaguesRecommendations];
		if (m_masterPolicy.PrivacyPolicy == PrivacyPolicy.Disabled || m_recommendationsPolicy.PrivacyPolicy == PrivacyPolicy.Disabled)
		{
			((WebPart)(object)this).Hidden = true;
		}
		((QueryResultBase)this).OnInit(sender, e);
	}

	private Hashtable ParseEmails(string emailList, bool isMessenger)
	{
		Hashtable hashtable = new Hashtable();
		if (emailList == null || emailList.Length == 0)
		{
			return hashtable;
		}
		string[] array = emailList.Split(new string[1] { ";;" }, StringSplitOptions.RemoveEmptyEntries);
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string key = array[i];
				if (isMessenger)
				{
					hashtable[key] = 5.0;
					continue;
				}
				double num = 1.0;
				try
				{
					num = double.Parse(array[i + 1], NumberFormatInfo.CurrentInfo);
					i++;
				}
				catch
				{
				}
				hashtable[key] = num;
			}
			return hashtable;
		}
	}

	private void ParseEmails()
	{
		if (IsInitialPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "fclMail", (SPRequestParameterSource)1);
			string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "fclMsgr", (SPRequestParameterSource)1);
			m_OutlookEmails = ParseEmails(value, isMessenger: false);
			m_MessengerEmails = ParseEmails(value2, isMessenger: true);
		}
	}

	private void AppendJavascriptFunctions()
	{
		m_strJavascript.Append("\r\nfunction switchDropdowns(chkbox)\r\n{\r\n    var ddlPrivacy = document.getElementById('lbxPrivacy' + chkbox.value);\r\n    var ddlWkgrp = document.getElementById('lbxWorkgroup' + chkbox.value);\r\n\r\n    if (ddlPrivacy != null)\r\n        ddlPrivacy.disabled = !chkbox.checked;\r\n    if (ddlWkgrp != null)\r\n        ddlWkgrp.disabled = !chkbox.checked;\r\n}\r\n\r\nfunction hideSpacer(row)\r\n{\r\n  if(row!=null && row.id!='')\r\n  {\r\n    if(row && row.style)\r\n        row.style.display='none';\r\n  }\r\n}\r\n\r\nfunction dontSuggest(link, id)\r\n{\r\n    var row;\r\n    if(link.parentElement)\r\n      row=link.parentElement.parentElement;\r\n    else\r\n      row=link.parentNode.parentNode;\r\n    row.style.display = 'none';\r\n    hideSpacer(row.nextSibling);\r\n    hideSpacer(row.previousSibling);\r\n    var hiddenDontSuggest= document.getElementById('hiddenDontSuggest');\r\n    hiddenDontSuggest.value += ';' + id;\r\n\r\n    //Toggle the class on all reamaining rows\r\n    var cls=row.className;\r\n    var cls2='';\r\n    var nextRow=row.nextSibling;\r\n    while(nextRow!=null)\r\n    {\r\n      if(nextRow.id!='')\r\n      {\r\n        if(cls==cls2 && nextRow.className!=cls)\r\n        {\r\n          cls2=nextRow.className;\r\n        }\r\n\r\n        if(nextRow.className==cls)\r\n          nextRow.className=cls2;\r\n        else\r\n          nextRow.className=cls;\r\n      }\r\n      nextRow=nextRow.nextSibling;\r\n    }\r\n}\r\n\r\nfunction ShowNext(startIndex, endIndex, control)\r\n{\r\n    var start = endIndex + 1;\r\n    var end = start + " + 3 + " - 1;\r\n    control.onclick = new Function('ShowNext(' + start + ',' + end + ', this);');\r\n\r\n    for (var i = startIndex; i <= endIndex; i++)\r\n    {\r\n       var div = document.getElementById('colleaguesuggestion_' + i);\r\n       if (div)\r\n       {\r\n          div.style.display = 'none';\r\n       }\r\n    }\r\n\r\n    for (var i = start; i <= end; i++)\r\n    {\r\n       var row = document.getElementById('colleaguesuggestion_' + i);\r\n       if (row)\r\n       {\r\n          row.style.display = '';\r\n          AddToAllVisited(row.getAttribute('colleague'));\r\n       }\r\n       else break;\r\n    }\r\n\r\n    // check if this is the last page\r\n   var nextrow = document.getElementById('colleaguesuggestion_' + end + 1);\r\n   if (nextrow == null)\r\n   {          \r\n       control.style.display = 'none';\r\n       var hiddenAllSuggest = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("hiddenAllSuggest") + "');\r\n       hiddenAllSuggest = '1';\r\n   }\r\n}\r\n\r\nfunction AddToAllVisited(accountName)\r\n{\r\n  var hiddenAllVisited = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("hiddenAllVisited") + "');\r\n  hiddenAllVisited.value += ';' + accountName;\r\n}\r\n\r\n");
	}

	private Hashtable GetUserProfilesForEmailAddresses()
	{
		List<string> list = new List<string>(checked(m_MessengerEmails.Count + m_OutlookEmails.Count));
		foreach (string key in m_MessengerEmails.Keys)
		{
			list.Add(key);
		}
		foreach (string key2 in m_OutlookEmails.Keys)
		{
			if (!m_MessengerEmails.ContainsKey(key2))
			{
				list.Add(key2);
			}
		}
		Hashtable result = new Hashtable();
		if (list.Count > 0)
		{
			ColleagueManager colleagues = ProfileLoader.GetProfileLoader().GetUserProfile().Colleagues;
			result = colleagues.GetSuggestionsFromEmail(list);
		}
		return result;
	}

	private Hashtable TranslateEmailToProfile(Hashtable htEmailBased, Hashtable htEmailToProfile)
	{
		Hashtable hashtable = new Hashtable();
		foreach (string key in htEmailBased.Keys)
		{
			UserProfile userProfile = (UserProfile)htEmailToProfile[key];
			if (userProfile != null)
			{
				hashtable[userProfile] = htEmailBased[key];
			}
		}
		return hashtable;
	}

	private void CombineSuggestionWeights(Hashtable htAllSuggestions, Hashtable htSuggestionsToAdd)
	{
		foreach (UserProfile key in htSuggestionsToAdd.Keys)
		{
			if (htAllSuggestions.ContainsKey(key))
			{
				htAllSuggestions[key] = (double)htAllSuggestions[key] + (double)htSuggestionsToAdd[key];
			}
			else
			{
				htAllSuggestions[key] = (double)htSuggestionsToAdd[key];
			}
		}
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		((QueryResultBase)this).OnPreRender(sender, e);
		AppendJavascriptFunctions();
		string text = m_strJavascript.ToString();
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__SUGGESTIONSOURCE__", text);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "hiddenDontSuggest", SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hiddenDontSuggest", (SPRequestParameterSource)1));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "hiddenAllSuggest", SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hiddenAllSuggest", (SPRequestParameterSource)1));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "hiddenAllVisited", SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hiddenAllVisited", (SPRequestParameterSource)1));
	}

	protected override DataSet GetDataSet()
	{
		((WebPartLoc)(object)this).StopProcessingRequestIfNotNeeded();
		if (!((Control)(object)this).Page.IsPostBack || ((WebPart)(object)this).Hidden)
		{
			return null;
		}
		DataSet dataSet = new DataSet();
		DataTable dataTable = dataSet.Tables.Add();
		dataTable.Columns.Add("PreferredName", typeof(string));
		dataTable.Columns.Add("Weight", typeof(double));
		dataTable.Columns.Add("UserID", typeof(string));
		dataTable.Columns.Add("Email", typeof(string));
		dataTable.Columns.Add("PageURL", typeof(string));
		dataTable.Columns.Add("PictureURL", typeof(string));
		dataTable.Columns.Add("Title", typeof(string));
		dataTable.Columns.Add("Department", typeof(string));
		dataTable.Columns.Add("SourceMask", typeof(int));
		if (IsInitialPostBack)
		{
			PopulateDataSetFromSuggestions(dataSet);
		}
		else
		{
			PopulateDataSetFromCache(dataSet);
		}
		m_strJavascript.AppendLine("var user = new Object();");
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			string text = (string)row["UserID"];
			int num = (int)row["SourceMask"];
			m_strJavascript.Append("user['");
			m_strJavascript.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			m_strJavascript.Append("'] = ");
			m_strJavascript.Append(num.ToString(CultureInfo.CurrentCulture));
			m_strJavascript.AppendLine(";");
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		dataSet.WriteXml(stringWriter);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__SUGGESTIONSCACHE__", stringWriter.ToString());
		return dataSet;
	}

	protected void PopulateDataSetFromCache(DataSet ds)
	{
		PopulateDataSetFromSuggestions(ds);
	}

	private void CheckDontSuggestList(UserProfile profile, Hashtable suggestions)
	{
		List<UserProfile> list = new List<UserProfile>();
		Hashtable hashtable = new Hashtable();
		Microsoft.Office.Server.UserProfiles.Suggestion[] suggestions2 = profile.Suggestions.GetSuggestions(SuggestionType.Colleague, SuggestionStatus.Rejected);
		Microsoft.Office.Server.UserProfiles.Suggestion[] array = suggestions2;
		foreach (Microsoft.Office.Server.UserProfiles.Suggestion suggestion in array)
		{
			if (!hashtable.ContainsKey(suggestion.Value.ToUpperInvariant()))
			{
				hashtable.Add(suggestion.Value.ToUpperInvariant(), true);
			}
		}
		foreach (UserProfile key in suggestions.Keys)
		{
			if (hashtable.ContainsKey(key["AccountName"].Value.ToString().ToUpperInvariant()))
			{
				list.Add(key);
			}
		}
		foreach (UserProfile item in list)
		{
			suggestions.Remove(item);
		}
	}

	private void PrioritizeUsersFromQueryString(Hashtable suggestions)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Data");
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		List<UserProfile> list = new List<UserProfile>();
		string[] array = value.Split(';');
		Hashtable hashtable = new Hashtable();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!hashtable.ContainsKey(text.ToUpperInvariant()))
			{
				hashtable.Add(text.ToUpperInvariant(), true);
			}
		}
		foreach (UserProfile key in suggestions.Keys)
		{
			if (hashtable.ContainsKey(key["AccountName"].Value.ToString().ToUpperInvariant()))
			{
				list.Add(key);
			}
		}
		foreach (UserProfile item in list)
		{
			suggestions[item] = 9.223372036854776E+18;
		}
	}

	protected void PopulateDataSetFromSuggestions(DataSet ds)
	{
		Hashtable userProfilesForEmailAddresses = GetUserProfilesForEmailAddresses();
		Hashtable hashtable = TranslateEmailToProfile(m_OutlookEmails, userProfilesForEmailAddresses);
		Hashtable hashtable2 = TranslateEmailToProfile(m_MessengerEmails, userProfilesForEmailAddresses);
		Hashtable suggestionsFromMemberships = ProfileLoader.GetProfileLoader().GetUserProfile().Colleagues.GetSuggestionsFromMemberships();
		Hashtable suggestionFromKeywords = GetSuggestionFromKeywords();
		Hashtable hashtable3 = new Hashtable();
		CombineSuggestionWeights(hashtable3, suggestionsFromMemberships);
		CombineSuggestionWeights(hashtable3, hashtable);
		CombineSuggestionWeights(hashtable3, hashtable2);
		CombineSuggestionWeights(hashtable3, suggestionFromKeywords);
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		hashtable3.Remove(userProfile);
		CheckDontSuggestList(userProfile, hashtable3);
		PrioritizeUsersFromQueryString(hashtable3);
		object[] array = new object[hashtable3.Count];
		object[] array2 = new object[hashtable3.Count];
		hashtable3.Keys.CopyTo(array, 0);
		hashtable3.Values.CopyTo(array2, 0);
		Array.Sort(array2, array);
		Hashtable displayContacts = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page).DisplayContacts;
		DataTable dataTable = ds.Tables[0];
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				UserProfile userProfile2 = (UserProfile)array[array.Length - 1 - i];
				double num = (double)array2[array.Length - 1 - i];
				if (!displayContacts.ContainsKey(userProfile2.ID) && !userProfile.Colleagues.IsColleague(userProfile2.ID))
				{
					if (num < 1.5)
					{
						break;
					}
					int num2 = 0;
					if (hashtable2.ContainsKey(userProfile2))
					{
						num2++;
					}
					if (hashtable.ContainsKey(userProfile2))
					{
						num2 += 2;
					}
					if (suggestionsFromMemberships.ContainsKey(userProfile2))
					{
						num2 += 4;
					}
					DataRow dataRow = dataTable.NewRow();
					string value = userProfile2["AccountName"].Value.ToString();
					dataRow["PreferredName"] = userProfile2["PreferredName"].Value;
					dataRow["Weight"] = num;
					dataRow["UserID"] = value;
					dataRow["Email"] = userProfile2["WorkEmail"].Value;
					dataRow["PictureURL"] = userProfile2["PictureURL"].Value;
					dataRow["PageURL"] = userProfile2.PublicUrl.AbsoluteUri;
					dataRow["Title"] = userProfile2["Title"].Value;
					dataRow["Department"] = userProfile2["Department"].Value;
					dataRow["SourceMask"] = num2;
					dataTable.Rows.Add(dataRow);
				}
			}
			if (dataTable.Rows.Count == 0)
			{
				try
				{
					userProfile["SPS-LastColleagueAdded"].Value = DateTime.UtcNow;
					userProfile.Commit();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1681094247u, ULSCat.msoulscat_quicklinks_cs, ULSTraceLevel.Medium, "ContactLinksSuggestionsMicroView.PopulateDataSetFromSuggestion: Error while updating LastColleagueAdded data for user {0}: {1}.", userProfile.ID, ex);
				}
			}
			m_ShowMore = dataTable.Rows.Count > 3;
			ds.AcceptChanges();
		}
	}

	private static Hashtable GetSuggestionFromKeywords()
	{
		SuggestionManager suggestions = ProfileLoader.GetProfileLoader().GetUserProfile().Suggestions;
		Microsoft.Office.Server.UserProfiles.Suggestion[] suggestions2 = suggestions.GetSuggestions(SuggestionType.Colleague, SuggestionStatus.Suggested);
		Hashtable hashtable = new Hashtable();
		Microsoft.Office.Server.UserProfiles.Suggestion[] array = suggestions2;
		foreach (Microsoft.Office.Server.UserProfiles.Suggestion suggestion in array)
		{
			UserProfile userProfile = null;
			try
			{
				userProfile = ProfileLoader.GetProfileLoader().GetUserProfileManager().GetUserProfile(suggestion.Value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630823737u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Silently ignored: failed to retrieve userprofile for {0}: {1}.", suggestion.Value, ex);
			}
			if (userProfile != null && !hashtable.ContainsKey(userProfile))
			{
				hashtable.Add(userProfile, suggestion.Weight);
			}
		}
		return hashtable;
	}

	internal override void GenerateHtmlResultHeader(StringBuilder sbReturn)
	{
		sbReturn.Append("<tr><TH colspan='4' nowrap class='ms-vh2-nograd' valign='middle'>");
		sbReturn.Append(((DataResultBase)this).GenerateHtmlResultHeaderForItemIcon());
		sbReturn.Append("</TH></tr>");
	}

	internal override string GenerateHtmlResultFooter()
	{
		string result = string.Empty;
		if (m_ShowMore)
		{
			string text = StringResourceManager.GetString((LocStringId)8033);
			result = "<tr><td/><td class='ms-vb2' colspan=3><div><div style='float:right'><a href='#' onclick='ShowNext(0, 2, this);'>" + SPHttpUtility.HtmlEncode(text) + "</a></div></div></td><td/></tr>";
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
		profileLoader.GetUserProfileManager();
		UserProfile userProfile = profileLoader.GetUserProfile();
		string text = UserProfileGlobal.GetMySitePortalLayoutsUrl(userProfile, "QuickLinks.aspx") + "?Mode=" + m_LinkProvider.LinkMode;
		if (((Control)(object)this).Page.Master.FindControl("PlaceholderMain") is ContentPlaceHolder contentPlaceHolder && contentPlaceHolder.FindControl("upSelectContact") is InputFormPeopleEditor inputFormPeopleEditor)
		{
			((EntityEditor)inputFormPeopleEditor).Validate();
			StringBuilder stringBuilder = new StringBuilder(512);
			int num = 0;
			foreach (PickerEntity entity in ((EntityEditor)inputFormPeopleEditor).Entities)
			{
				PickerEntity val = entity;
				stringBuilder.Append(val.Key);
				num = checked(num + 1);
				if (num < ((EntityEditor)inputFormPeopleEditor).Entities.Count)
				{
					stringBuilder.Append(";");
				}
			}
			text = text + "&Data=" + SPHttpUtility.UrlKeyValueEncode(stringBuilder.ToString());
		}
		if (((Control)(object)this).Page is QuickLinksBasePage quickLinksBasePage)
		{
			string referer = quickLinksBasePage.GetReferer();
			if (!string.IsNullOrEmpty(referer))
			{
				text = text + "&QuickLinksReturnUrl=" + SPHttpUtility.UrlKeyValueEncode(referer);
			}
		}
		SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
	}

	protected override string GenerateHtmlForItemIcon(DataRow oneDataRow, int iIndexOfItemInDataSet, int iIndexOfItemInGroup, string strElemIDPrefix)
	{
		bool flag = false;
		string text = oneDataRow["UserID"].ToString();
		if (IsFollowupPostBack)
		{
			flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "cbAddSuggested", (SPRequestParameterSource)1)) && SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "cbAddSuggested", (SPRequestParameterSource)1).Contains(text);
		}
		return "<input align=middle type=checkbox name=\"cbAddSuggested\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(text) + "\" title=\"" + HttpEncodingUtility.HtmlAttributeEncode(oneDataRow["PreferredName"].ToString()) + "\" weight=\"" + HttpEncodingUtility.HtmlAttributeEncode(oneDataRow["Weight"].ToString()) + "\" onclick=\"switchDropdowns(this);\" id=\"cbAddSuggested\"" + (flag ? " checked" : "") + "/>";
	}

	internal override void GenerateHtmlOneRowForOneItem(object oneDataRow, StringBuilder sbRenderRowHtml, int rowID, string strStyleClass, int iIndexOfItemInDataSet, int iIndexOfItemInGroup)
	{
		DataRow dataRow = (DataRow)oneDataRow;
		string text = (string)dataRow["UserID"];
		string strPrefName = dataRow["PreferredName"].ToString();
		string strPublicUrl = dataRow["PageURL"].ToString();
		string strEmail = dataRow["Email"].ToString();
		string strTitle = dataRow["Title"].ToString();
		string strDept = dataRow["Department"].ToString();
		string text2 = dataRow["PictureURL"].ToString();
		text2 = (string.IsNullOrEmpty(text2) ? ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL) : UserProfileGlobal.GetSmallThumbnailUrl(text2));
		string value = ContactLinksMacroView.GenerateUserDisplayString(strPrefName, strPublicUrl, text2, strEmail, strTitle, strDept);
		sbRenderRowHtml.Append("<td colleague='" + HttpEncodingUtility.HtmlAttributeEncode(text) + "' id='colleaguesuggestion_" + iIndexOfItemInDataSet + "' colspan='4' class='ms-vb2 ms-srchAlignTop'");
		if (iIndexOfItemInDataSet >= 3)
		{
			sbRenderRowHtml.Append("style='display:none;'");
		}
		sbRenderRowHtml.Append("><div style='float:left; width: 10%'>");
		sbRenderRowHtml.Append(((DataResultBase)this).GenerateHtmlForItemIcon(oneDataRow, iIndexOfItemInDataSet, iIndexOfItemInGroup, "checkbox_" + rowID));
		sbRenderRowHtml.Append("</div>");
		sbRenderRowHtml.Append("<div style='float:left; width:85%'>");
		sbRenderRowHtml.Append(value);
		sbRenderRowHtml.Append("</div>");
		sbRenderRowHtml.Append("<div style='float:right; width:5%'>");
		sbRenderRowHtml.Append("<input type='image' src='/_layouts/images/closeI.gif' onclick='dontSuggest(this, \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "\");return false;' onmouseover='this.src = \"/_layouts/images/closeA.gif\"' onmouseout='this.src = \"/_layouts/images/closeI.gif\"'/>");
		sbRenderRowHtml.Append("</div>");
		sbRenderRowHtml.Append("</td>");
		if (iIndexOfItemInDataSet < 3)
		{
			m_strJavascript.Append("AddToAllVisited('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');");
		}
	}
}
