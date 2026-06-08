using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.OfficialFileWSProxy;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchAndAddToHold : LayoutsPageBase, IPostBackEventHandler
{
	private const string ButtonClickEvent = "__ButtonClick__";

	private const string NewHoldAddedEvent = "__AddNewHoldClick__";

	private const string s_strSearchQueryXml = "<query><keyword>{0}</keyword><constraint>{1}</constraint></query>";

	private const string strSettingsPage = "settings.aspx";

	protected Button m_btnPicker;

	protected Button m_btnPreviewResults;

	protected InputFormTextBox m_tbSelectedLocation;

	protected InputFormTextBox m_tbSearchString;

	protected InputFormRequiredFieldValidator m_ifSelectedLocationValidator;

	protected InputFormControl m_ifcCurrentSiteText;

	protected InputFormControl m_ifcSiteSelectionControl;

	protected RadioButton m_rbClawHolds;

	protected RadioButton m_rbNonClawHolds;

	protected InputFormControl m_ifcSearchClawSettingText;

	protected RadioButton m_rbLocalHolds;

	protected RadioButton m_rbExportHolds;

	protected DropDownList m_ddExportLocation;

	protected InputFormRequiredFieldValidator m_ifExportLocationDropDownValidator;

	protected DropDownList m_ddHoldList;

	protected DropDownList m_ddHoldListGhost;

	protected InputFormControl m_ifcHoldDescription;

	protected InputFormRequiredFieldValidator m_ifHoldsDropDownValidator;

	protected HyperLink m_lnkAddNewHold;

	protected DropDownList m_CachedExternalHoldsList;

	protected DropDownList m_CachedExternalHoldsListGhost;

	protected DropDownList m_CachedLocalHoldsList;

	protected DropDownList m_CachedLocalHoldsListGhost;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPList holdsList = Hold.GetHoldsList(((UnsecuredLayoutsPageBase)this).Web);
		CheckPermissions(holdsList);
		InitializeScripts(holdsList);
		if (!((Page)this).IsPostBack)
		{
			OneTimeInitialization();
			PopulateLocalHolds(m_ddHoldList, m_ddHoldListGhost);
			PopulateLocations(m_ddExportLocation);
		}
	}

	private static void CheckPermissions(SPList currentHoldsList)
	{
		((SPSecurableObject)currentHoldsList).CheckPermissions((SPBasePermissions)1);
	}

	private void OneTimeInitialization()
	{
		string errorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_invalidsearchlocation");
		((TextBox)(object)m_tbSelectedLocation).Text = ((UnsecuredLayoutsPageBase)this).Web.Url;
		((BaseValidator)(object)m_ifSelectedLocationValidator).ErrorMessage = errorMessage;
		m_rbLocalHolds.Checked = true;
		m_ddExportLocation.Enabled = false;
		if (((UnsecuredLayoutsPageBase)this).Web.ID == ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb.ID && Hold.IsEdiscoverySubscriptionHub(((UnsecuredLayoutsPageBase)this).Web.Site))
		{
			m_btnPicker.Enabled = false;
			((WebControl)(object)m_tbSelectedLocation).Enabled = false;
			((WebControl)(object)m_ifSelectedLocationValidator).Enabled = false;
		}
	}

	private void InitializeScripts(SPList currentHoldsList)
	{
		string text = SPUrlUtility.CombineUrl(currentHoldsList.ParentWeb.Url, SPResourcePath.ToDecodedUrl(currentHoldsList.RootFolder.Path));
		string text2 = "NewForm.aspx";
		string text3 = "RootFolder";
		string text4 = HttpUtility.UrlEncode(SPResourcePath.ToDecodedUrl(currentHoldsList.RootFolder.Path));
		string text5 = SPHttpUtility.UrlPathEncode(SPUrlUtility.CombineUrl(text, text2), false) + "?" + text3 + text4;
		string postBackEventReference = ((Control)(object)this).Page.ClientScript.GetPostBackEventReference((Control)(object)this, "__ButtonClick__");
		string postBackEventReference2 = ((Control)(object)this).Page.ClientScript.GetPostBackEventReference((Control)(object)this, "__AddNewHoldClick__");
		m_btnPicker.Attributes.Add("onclick", "return ShowLocationPickerOnBrowseClick();");
		m_rbLocalHolds.AutoPostBack = true;
		m_rbLocalHolds.CheckedChanged += InPlaceExportRadioChanged;
		m_rbExportHolds.AutoPostBack = true;
		m_rbExportHolds.CheckedChanged += InPlaceExportRadioChanged;
		m_rbClawHolds.Attributes.Add("onclick", "RadioButtonClawHolds_Changed();");
		m_rbNonClawHolds.Attributes.Add("onclick", "RadioButtonClawHolds_Changed();");
		m_ddHoldList.AutoPostBack = true;
		m_ddHoldList.TextChanged += HoldsDropDownSelectedTextChanged;
		m_ddExportLocation.AutoPostBack = true;
		m_ddExportLocation.TextChanged += LocationSelectorDropDownSelectedTextChanged;
		bool flag = ((UnsecuredLayoutsPageBase)this).Web.ID == ((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb.ID && Hold.IsEdiscoverySubscriptionHub(((UnsecuredLayoutsPageBase)this).Web.Site);
		string s = string.Empty;
		if (flag)
		{
			s = Hold.RetrieveSearchScopeOnHub(((UnsecuredLayoutsPageBase)this).Web.Site);
		}
		string text6 = "OSSSearchResults.aspx";
		m_btnPreviewResults.OnClientClick = "return OpenNewWindow_MossSearch('" + text6 + "','" + HttpUtility.HtmlEncode(s) + "');";
		eDiscoveryHubDependantSettings(flag);
		string text7 = "\r\n            function GotoAddNewHold()\r\n            {\r\n                 SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.commonModalDialogOpen',\r\n                      function()\r\n                      {\r\n                           var callback = function()\r\n                           {\r\n                                " + postBackEventReference2 + ";\r\n                           };\r\n                           var AddNewHoldItemDlgUrl = '" + text5 + "';\r\n                           var AddNewHoldItemDlgOptions = {width:800, height:400};\r\n                           SP.UI.ModalDialog.commonModalDialogOpen(AddNewHoldItemDlgUrl, AddNewHoldItemDlgOptions, callback, null);\r\n                      });\r\n            }\r\n            ";
		string text8 = "\r\n            function GotoHoldsList()\r\n            {\r\n                 window.top.open('" + SPHttpUtility.UrlPathEncode(text, false) + "');\r\n            }\r\n            ";
		string text9 = SmtUtilities.SerializedWebId(((UnsecuredLayoutsPageBase)this).Web);
		string text10 = SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.Site.Url, false);
		string text11 = " \r\n            function ShowLocationPickerOnBrowseClick()\r\n            {\r\n                var callback = function(arr)\r\n                {\r\n                    if (arr != null)\r\n                    {\r\n                        // arr[0] contains the ObjectSerializerId\r\n                        var isValid = ValidateLocationTarget(arr[1]);\r\n                       if(isValid) " + postBackEventReference + ";\r\n                    }\r\n                };\r\n                LaunchPickerTreeDialog(\r\n                    'LocationSelectorTitle',\r\n                    'SiteSelectorForEdiscoveryText',\r\n                    'websOnly',\r\n                    '" + text9 + "', \r\n                    '" + text10 + "', \r\n                    '" + text9 + "',\r\n                    '',\r\n                    '',\r\n                    '/" + SPUtility.GetLayoutsFolder(currentHoldsList.ParentWeb) + "/images/generic.gif',\r\n                    '',\r\n                    callback, /* Callback which is called after the  selection is done */\r\n                    '', \r\n                    ''\r\n                    ); \r\n\r\n                 return false;\r\n            }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "GotoAddNewHold", text7);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "GotoHoldsList", text8);
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ShowLocationPickerOnBrowseClick", text11);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.Core.js", false);
	}

	private void eDiscoveryHubDependantSettings(bool isHub)
	{
		if (isHub)
		{
			((Control)(object)m_ifcCurrentSiteText).Visible = false;
			if (!((Page)this).IsPostBack)
			{
				m_rbClawHolds.Checked = true;
				((WebControl)(object)m_tbSelectedLocation).Enabled = false;
				((WebControl)(object)m_ifSelectedLocationValidator).Enabled = false;
				m_btnPicker.Enabled = false;
			}
			else if (m_rbNonClawHolds.Checked)
			{
				((WebControl)(object)m_tbSelectedLocation).Enabled = true;
				((WebControl)(object)m_ifSelectedLocationValidator).Enabled = true;
				m_btnPicker.Enabled = true;
			}
		}
		else
		{
			((Control)(object)m_ifcSearchClawSettingText).Visible = false;
			m_rbClawHolds.Visible = false;
			m_rbNonClawHolds.Visible = false;
		}
	}

	private void PopulateLocations(DropDownList locationsDropDown)
	{
		ICollection<SPOfficialFileHost> officialFileHosts = Microsoft.Office.DocumentManagement.CommonUtility.GetOfficialFileHosts(((UnsecuredLayoutsPageBase)this).Web.Site);
		if (officialFileHosts.Count > 0)
		{
			foreach (SPOfficialFileHost item2 in officialFileHosts)
			{
				ListItem item = new ListItem(item2.OfficialFileName, HttpUtility.UrlEncode(item2.OfficialFileUrl.AbsoluteUri));
				locationsDropDown.Items.Add(item);
			}
			return;
		}
		locationsDropDown.Enabled = false;
		m_rbExportHolds.Enabled = false;
	}

	protected void LocationSelectorDropDownSelectedTextChanged(object sender, EventArgs e)
	{
		m_ddExportLocation.Enabled = true;
		HandleExportLocations();
	}

	protected void InPlaceExportRadioChanged(object sender, EventArgs e)
	{
		if (m_rbLocalHolds.Checked)
		{
			m_ddExportLocation.Enabled = false;
			m_lnkAddNewHold.Visible = true;
			if (m_CachedLocalHoldsList == null)
			{
				PopulateLocalHolds(m_ddHoldList, m_ddHoldListGhost);
			}
			else
			{
				m_ddHoldList = m_CachedLocalHoldsList;
				m_ddHoldListGhost = m_CachedLocalHoldsListGhost;
			}
		}
		else
		{
			m_ddExportLocation.Enabled = true;
			m_lnkAddNewHold.Visible = false;
			if (m_CachedExternalHoldsList == null)
			{
				HandleExportLocations();
			}
			else
			{
				m_ddHoldList = m_CachedExternalHoldsList;
				m_ddHoldListGhost = m_CachedExternalHoldsListGhost;
			}
		}
		SetHoldDescription();
	}

	private void HandleExportLocations()
	{
		if (m_ddExportLocation.SelectedIndex != 0)
		{
			string value = m_ddExportLocation.Items[m_ddExportLocation.SelectedIndex].Value;
			value = HttpUtility.UrlDecode(value);
			try
			{
				HoldInfo[] externalHoldsInfo = Hold.GetExternalHoldsInfo(value);
				PopulateExternalHolds(m_ddHoldList, m_ddHoldListGhost, externalHoldsInfo);
			}
			catch (WebException)
			{
				((BaseValidator)(object)m_ifExportLocationDropDownValidator).ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_nopermissiontotargetsite");
				((BaseValidator)(object)m_ifExportLocationDropDownValidator).IsValid = false;
				return;
			}
		}
		else
		{
			ClearHoldDropDowns(m_ddHoldList, m_ddHoldListGhost);
		}
		m_CachedExternalHoldsList = m_ddHoldList;
		m_CachedExternalHoldsListGhost = m_ddHoldListGhost;
	}

	private static void PopulateExternalHolds(DropDownList holdsDropDown, DropDownList holdsDropDownGhost, HoldInfo[] allholdsInfo)
	{
		ClearHoldDropDowns(holdsDropDown, holdsDropDownGhost);
		for (int i = 0; i < allholdsInfo.Length; i++)
		{
			string text = allholdsInfo[i].RepositoryName + " : " + allholdsInfo[i].Title;
			ListItem item = new ListItem(text, HttpUtility.UrlEncode(allholdsInfo[i].Url));
			holdsDropDown.Items.Add(item);
			string value = ((allholdsInfo[i].Description == null) ? string.Empty : allholdsInfo[i].Description);
			item = new ListItem(allholdsInfo[i].Id.ToString(CultureInfo.InvariantCulture), value);
			holdsDropDownGhost.Items.Add(item);
		}
	}

	private void PopulateLocalHolds(DropDownList holdsDropDown, DropDownList holdsDropDownGhost)
	{
		using Hold.HoldsListCache holdsListCache = Hold.GetApplicableHoldsListsInternal(((UnsecuredLayoutsPageBase)this).Web);
		if (holdsListCache == null || holdsListCache.HoldsLists.Count == 0)
		{
			string errorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_noholdsavailable");
			((BaseValidator)(object)m_ifHoldsDropDownValidator).ErrorMessage = errorMessage;
			((BaseValidator)(object)m_ifHoldsDropDownValidator).IsValid = false;
			return;
		}
		holdsDropDown.Enabled = true;
		Dictionary<string, SPList>.Enumerator enumerator = holdsListCache.HoldsLists.GetEnumerator();
		ClearHoldDropDowns(holdsDropDown, holdsDropDownGhost);
		while (enumerator.MoveNext())
		{
			SPList value = enumerator.Current.Value;
			if (value.ItemCount <= 0)
			{
				continue;
			}
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(value, delegate(SPListItem hold)
			{
				if (((SPItem)hold)[Hold.HoldsListColumn_HoldStatusInternal] == null)
				{
					string text = Hold.HoldItemDisplayName(hold, withWeb: true);
					ListItem item = new ListItem(text, Hold.GetHoldSpecificUrl(((UnsecuredLayoutsPageBase)this).Web.Site, hold));
					holdsDropDown.Items.Add(item);
					string value2 = string.Empty;
					if (((SPItem)hold)[Hold.HoldsListColumn_Description] != null)
					{
						value2 = (string)((SPItem)hold)[Hold.HoldsListColumn_Description];
					}
					item = new ListItem(text, value2);
					holdsDropDownGhost.Items.Add(item);
				}
			}, (SPListItem item, Exception ex) => false);
		}
	}

	protected void HoldsDropDownSelectedTextChanged(object sender, EventArgs e)
	{
		SetHoldDescription();
	}

	private void SetHoldDescription()
	{
		ListItem listItem = m_ddHoldListGhost.Items[m_ddHoldList.SelectedIndex];
		m_ifcHoldDescription.LabelText = listItem.Value;
	}

	private static void ClearHoldDropDowns(DropDownList holdsDropDown, DropDownList holdsDropDownGhost)
	{
		ListItem item = holdsDropDown.Items[0];
		holdsDropDown.Items.Clear();
		holdsDropDown.Items.Add(item);
		item = holdsDropDownGhost.Items[0];
		holdsDropDownGhost.Items.Clear();
		holdsDropDownGhost.Items.Add(item);
	}

	protected void ButtonOkUpdateSettings_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		string text = ((TextBox)(object)m_tbSearchString).Text;
		bool flag = m_rbClawHolds.Checked;
		string text2 = string.Empty;
		string strRepositoryName = string.Empty;
		if (!flag)
		{
			text2 = ((TextBox)(object)m_tbSelectedLocation).Text;
			if (string.IsNullOrEmpty(text2) || !text2.StartsWith(((UnsecuredLayoutsPageBase)this).Web.Url, StringComparison.Ordinal))
			{
				((BaseValidator)(object)m_ifSelectedLocationValidator).ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_invalidsearchlocation");
				((BaseValidator)(object)m_ifSelectedLocationValidator).IsValid = false;
				return;
			}
			try
			{
				SPSite val = new SPSite(text2);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						if (val2.Url != text2)
						{
							((BaseValidator)(object)m_ifSelectedLocationValidator).ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_invalidsearchlocation");
							((BaseValidator)(object)m_ifSelectedLocationValidator).IsValid = false;
							return;
						}
						strRepositoryName = val2.Title;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch
			{
				((BaseValidator)(object)m_ifSelectedLocationValidator).ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_invalidsearchlocation");
				((BaseValidator)(object)m_ifSelectedLocationValidator).IsValid = false;
				return;
			}
		}
		bool flag2 = !m_rbExportHolds.Checked;
		if (string.IsNullOrEmpty(text))
		{
			m_tbSearchString.ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_nosearchterms");
			m_tbSearchString.IsValid = false;
			return;
		}
		if (m_ddHoldList.SelectedIndex == 0)
		{
			((BaseValidator)(object)m_ifHoldsDropDownValidator).ErrorMessage = (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_errors_noholdsselected");
			((BaseValidator)(object)m_ifHoldsDropDownValidator).IsValid = false;
			return;
		}
		SPSite hubSite = null;
		SPWeb web = null;
		try
		{
			SearchAndProcessItem searchAndProcessItem = GetSearchAndProcessItem(text, text2, strRepositoryName);
			string empty = string.Empty;
			if (flag2)
			{
				SPListItem val3 = null;
				val3 = Hold.GetHoldFromUrl(((UnsecuredLayoutsPageBase)this).Web.Site, ref hubSite, m_ddHoldList.SelectedValue, out web);
				CreateLocalHoldSapiJob(val3, searchAndProcessItem);
				empty = val3.Title;
			}
			else
			{
				string holdDisplayUrl = HttpUtility.UrlDecode(m_ddHoldList.Items[m_ddHoldList.SelectedIndex].Value);
				string text3 = m_ddHoldList.Items[m_ddHoldList.SelectedIndex].Text;
				string officialFileWsUrl = HttpUtility.UrlDecode(m_ddExportLocation.Items[m_ddExportLocation.SelectedIndex].Value);
				string text4 = m_ddHoldListGhost.Items[m_ddHoldList.SelectedIndex].Text;
				CreateExportHoldSapiJob(searchAndProcessItem, holdDisplayUrl, text4, officialFileWsUrl);
				empty = text3;
			}
			SPUtility.TransferToSuccessPage(string.Format(format: (!m_rbClawHolds.Checked) ? (((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "searchandaddtohold_Success") as string) : (((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "searchandaddtohold_claw_Success") as string), provider: CultureInfo.InvariantCulture, args: new object[1] { empty }));
		}
		finally
		{
			if (web != null)
			{
				web.Dispose();
				web = null;
			}
			if (hubSite != null)
			{
				hubSite.Dispose();
				hubSite = null;
			}
		}
	}

	private SearchAndProcessItem GetSearchAndProcessItem(string strKeywordQuery, string strContextualScopeUrl, string strRepositoryName)
	{
		SearchAndProcessItem searchAndProcessItem = new SearchAndProcessItem(strKeywordQuery, string.Empty, SearchAndProcessItem.GetAssemblyName(), "Microsoft.Office.RecordsManagement.Internal.AddToHold");
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		searchAndProcessItem.UsersToNotify = currentUser.Email;
		searchAndProcessItem.ContextualScopeUrl = strContextualScopeUrl;
		string displayName = (searchAndProcessItem.DisplayName = string.Format(CultureInfo.InvariantCulture, ((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_DisplayName") as string, new object[1] { strRepositoryName }));
		searchAndProcessItem.DisplayName = displayName;
		return searchAndProcessItem;
	}

	private void CreateExportHoldSapiJob(SearchAndProcessItem sapi, string holdDisplayUrl, string holdIdString, string officialFileWsUrl)
	{
		string text = string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_HoldDesc"), new object[1] { string.Format(CultureInfo.InvariantCulture, "<query><keyword>{0}</keyword><constraint>{1}</constraint></query>", new object[2]
		{
			string.IsNullOrEmpty(sapi.KeywordQuery) ? string.Empty : sapi.KeywordQuery,
			string.IsNullOrEmpty(sapi.ContextualScopeUrl) ? string.Empty : sapi.ContextualScopeUrl
		}) });
		sapi.MethodArgs = new string[10]
		{
			((UnsecuredLayoutsPageBase)this).Web.ID.ToString(),
			holdIdString,
			text,
			string.Empty,
			string.Empty,
			Hold.HoldProcessingType.export.ToString(),
			sapi.KeywordQuery,
			sapi.ContextualScopeUrl,
			officialFileWsUrl,
			holdDisplayUrl
		};
		ScheduleSearchAndProcessJob(sapi, m_rbClawHolds.Checked);
	}

	private void CreateLocalHoldSapiJob(SPListItem hold, SearchAndProcessItem sapi)
	{
		string text = string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcPolicy", "searchandaddtohold_HoldDesc"), new object[1] { string.Format(CultureInfo.InvariantCulture, "<query><keyword>{0}</keyword><constraint>{1}</constraint></query>", new object[2]
		{
			string.IsNullOrEmpty(sapi.KeywordQuery) ? string.Empty : sapi.KeywordQuery,
			string.IsNullOrEmpty(sapi.ContextualScopeUrl) ? string.Empty : sapi.ContextualScopeUrl
		}) });
		sapi.MethodArgs = new string[8]
		{
			((UnsecuredLayoutsPageBase)this).Web.ID.ToString(),
			((SPItem)hold).ID.ToString(CultureInfo.InvariantCulture),
			text,
			hold.Web.ID.ToString(),
			hold.Web.Site.ID.ToString(),
			Hold.HoldProcessingType.local.ToString(),
			sapi.KeywordQuery,
			sapi.ContextualScopeUrl
		};
		ScheduleSearchAndProcessJob(sapi, m_rbClawHolds.Checked);
	}

	private void ScheduleSearchAndProcessJob(SearchAndProcessItem sapi, bool bForClaw)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		CommonUtilities.RunWithElevatedSiteAndWebEx(((UnsecuredLayoutsPageBase)this).Web.Site, ((UnsecuredLayoutsPageBase)this).Web, true, true, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			if (!bForClaw)
			{
				sapi.Add(webElev, DateTime.UtcNow, ((UnsecuredLayoutsPageBase)this).Web.ID, 1, fRememberWebId: true, Guid.Empty, Guid.Empty, ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID);
			}
			else
			{
				SPSiteSubscription siteSubscription = siteElev.SiteSubscription;
				SPSiteSubscriptionSiteCollection sites = siteSubscription.Sites;
				IEnumerator<SPSite> typedEnumerator = ((SPBaseCollection)sites).GetTypedEnumerator<SPSite>();
				while (typedEnumerator.MoveNext())
				{
					SPUser val = typedEnumerator.Current.RootWeb.EnsureUser(((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName);
					sapi.ContextualScopeUrl = typedEnumerator.Current.Url;
					sapi.Add(typedEnumerator.Current.RootWeb, DateTime.UtcNow, typedEnumerator.Current.RootWeb.ID, 1, fRememberWebId: true, Guid.Empty, Guid.Empty, ((SPMember)val).ID);
				}
			}
		});
	}

	public void CancelButton_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void BtnPreviewResults_Click(object sender, EventArgs e)
	{
	}

	protected void BtnPicker_Click(object sender, EventArgs e)
	{
		string text = ((Page)this).Request.Form["LocationID"];
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				SPWeb val = ((UnsecuredLayoutsPageBase)this).Web.Site.OpenWeb(text);
				text = val.Url;
				val.Close();
				((TextBox)(object)m_tbSelectedLocation).Text = SPHttpUtility.HtmlEncode(text);
			}
			catch
			{
				((TextBox)(object)m_tbSelectedLocation).Text = string.Empty;
			}
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "__ButtonClick__")
		{
			BtnPicker_Click(this, new EventArgs());
		}
		if (eventArgument == "__AddNewHoldClick__" && m_rbLocalHolds.Checked)
		{
			PopulateLocalHolds(m_ddHoldList, m_ddHoldListGhost);
		}
	}
}
