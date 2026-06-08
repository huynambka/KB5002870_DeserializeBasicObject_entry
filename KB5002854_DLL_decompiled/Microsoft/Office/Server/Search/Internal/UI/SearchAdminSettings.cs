using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchAdminSettings : SearchObjectAdminPageBase
{
	internal const int TitleIndex = 1;

	internal const int UrlIndex = 2;

	internal const int DescriptionIndex = 3;

	internal const int LinkTargetIndex = 6;

	internal const int AudienceIndex = 7;

	internal const int MinimalChildLenght = 8;

	internal const int SEARCH_CENTER = 50;

	protected PageLevelError pageLevelError;

	protected HtmlAnchor levelUpScopeLink;

	protected InputFormTextBox urlTextBox;

	protected InputFormTextBox resultsPageTextBox;

	protected InputFormCheckBox inheritSettings;

	protected InputFormRadioButton customResultsPageButton;

	protected InputFormRadioButton defaultResultsPageButton;

	protected InputFormButtonAtBottom cmdOK;

	protected InputFormCheckBox inheritSearchVerticalsSettings;

	protected HtmlGenericControl navigationLinksContainer;

	protected HierarchicalListBox navigationLinks;

	protected Literal pageTitle;

	protected Literal pageHeader;

	private SPWeb _rootWeb;

	private static readonly string ULSLogPrefix = "Search.Internal.UI.SearchAdminSettings::";

	internal static readonly string DescriptionPropertyName = "linkDescription";

	internal static readonly string AudiencePropertyName = "audience";

	internal static readonly string LinkTargetPropertyName = "linkTarget";

	internal static readonly string CreatedPropertyName = "created";

	internal static readonly string ModifiedPropertyName = "modified";

	public bool IsSPFSKU => SearchAdminUtils.IsSPFSKU();

	public SearchAdminSettings()
	{
		_rootWeb = ((SPContext.Current == null || SPContext.Current.Site == null) ? null : SPContext.Current.Site.RootWeb);
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SPWeb val = null;
		SearchObjectLevel? pageLevel = _PageLevel;
		if (pageLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && pageLevel.HasValue)
		{
			val = SPContext.Current.Web;
			bool flag = UserVerification.IsSiteAuditor(SPContext.Current.Site);
			if (flag)
			{
				levelUpScopeLink.HRef = "enhancedSearch.aspx?level=" + SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.SPSite];
				levelUpScopeLink.InnerText = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EnhancedSearch_LevelUpScopeLink_Text));
				levelUpScopeLink.Visible = true;
			}
			ULS.SendTraceTag(4862925u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}Page_PreRender, SPWeb level, user is site auditor: {1}, page level: {2}", ULSLogPrefix, flag, _PageLevel);
		}
		pageTitle.Text = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EnhancedSearch_PageTitle_Text));
		pageHeader.Text = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EnhancedSearch_PageHeader_Text));
		if (SearchObjectAdminPageBase.IsCentralAdministrationSite(SPContext.Current.Site))
		{
			pageLevelError.ErrorText = StringResourceManager.GetString(LocStringId.SearchAdmin_AdminSite_Warning_Text);
		}
		if (val != null)
		{
			bool inheritSearchVerticals = false;
			((Control)(object)inheritSearchVerticalsSettings).Visible = false;
			if (!val.IsRootWeb && val.WebTemplateId != 50)
			{
				((Control)(object)inheritSearchVerticalsSettings).Visible = true;
				string str = val.GetProperty((object)"SRCH_VERT_SET_WEB") as string;
				SearchVerticalsSettings searchVerticalsSettings = SearchVerticalsSettings.Deserialize(str) ?? new SearchVerticalsSettings();
				PopulateVerticalsSettingsControls(searchVerticalsSettings);
				inheritSearchVerticals = searchVerticalsSettings.Inherit;
			}
			PopulateNavigationNodes(val, inheritSearchVerticals);
			if (!string.IsNullOrEmpty(val.AllProperties["SRCH_ENH_FTR_URL_WEB"] as string))
			{
				((TextBox)(object)urlTextBox).Text = val.AllProperties["SRCH_ENH_FTR_URL_WEB"] as string;
			}
			PopulateSharedSearchSettingsControls(val.GetProperty((object)"SRCH_SB_SET_WEB") as string);
		}
		else if (_rootWeb != null)
		{
			if (!string.IsNullOrEmpty(_rootWeb.AllProperties["SRCH_ENH_FTR_URL_SITE"] as string))
			{
				((TextBox)(object)urlTextBox).Text = _rootWeb.AllProperties["SRCH_ENH_FTR_URL_SITE"] as string;
			}
			else if (!string.IsNullOrEmpty(_rootWeb.AllProperties["SRCH_ENH_FTR_URL"] as string))
			{
				((TextBox)(object)urlTextBox).Text = _rootWeb.AllProperties["SRCH_ENH_FTR_URL"] as string;
			}
			PopulateSharedSearchSettingsControls(_rootWeb.GetProperty((object)"SRCH_SB_SET_SITE") as string);
		}
		else
		{
			ULS.SendTraceTag(4862926u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}Page_PreRender - both current web and root web are null.", ULSLogPrefix);
		}
		((WebControl)(object)cmdOK).Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
	}

	private void PopulateSharedSearchSettingsControls(string strSettings)
	{
		if (inheritSettings != null && customResultsPageButton != null && defaultResultsPageButton != null && resultsPageTextBox != null)
		{
			SharedSearchBoxSettings sharedSearchBoxSettings = SharedSearchBoxSettings.Deserialize(strSettings) ?? new SharedSearchBoxSettings();
			if (!string.IsNullOrEmpty(sharedSearchBoxSettings.ResultsPageAddress))
			{
				((TextBox)(object)resultsPageTextBox).Text = sharedSearchBoxSettings.ResultsPageAddress;
			}
			if (sharedSearchBoxSettings.ShowNavigation)
			{
				((CheckBox)(object)defaultResultsPageButton).Checked = true;
				((WebControl)(object)resultsPageTextBox).Enabled = false;
			}
			else
			{
				((CheckBox)(object)customResultsPageButton).Checked = true;
			}
			if (sharedSearchBoxSettings.Inherit)
			{
				((CheckBox)(object)inheritSettings).Checked = true;
				((WebControl)(object)customResultsPageButton).Enabled = false;
				((WebControl)(object)defaultResultsPageButton).Enabled = false;
				((WebControl)(object)resultsPageTextBox).Enabled = false;
			}
			((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__EnhancedSearchScripts__", $"<script language='javascript'>{ScriptToolPart.GetSetDisabledPropertyScript()}</script>");
			((WebControl)(object)inheritSettings).Attributes["onClick"] = string.Format("\r\n                SetDisabledProperty(\"{0};{1}\", this.checked);\r\n                SetDisabledProperty(\"{2}\", this.checked || document.getElementById(\"{1}\").checked);", SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)customResultsPageButton).ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)defaultResultsPageButton).ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)resultsPageTextBox).ClientID));
			((WebControl)(object)customResultsPageButton).Attributes["onClick"] = $"\r\n                SetDisabledProperty(\"{SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)resultsPageTextBox).ClientID)}\", !this.checked);";
			((WebControl)(object)defaultResultsPageButton).Attributes["onClick"] = $"\r\n                SetDisabledProperty(\"{SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)resultsPageTextBox).ClientID)}\", this.checked);";
		}
	}

	private void PopulateNavigationNodes(SPWeb web, bool inheritSearchVerticals)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		if (SearchAdminUtils.IsSPFSKU() || navigationLinksContainer == null)
		{
			return;
		}
		if (navigationLinks == null)
		{
			navigationLinks = new HierarchicalListBox();
		}
		navigationLinks.RegisterType("Root", "Root", "images/itdl.png", "images/itdl.png", true, false, false, false);
		navigationLinks.RegisterType(((object)(NodeTypes)448).ToString(), "Link", "images/link.gif", "images/link.gif", false, true, false, true);
		navigationLinks.RegisterType(((object)(NodeTypes)256).ToString(), "Link", "images/link.gif", "images/link.gif", false, true, false, true);
		SiteMapNode searchRootNode = SearchProvisionUtils.SearchRootNode;
		if (searchRootNode != null)
		{
			navigationLinks.AddNode((string)null, "Root", searchRootNode.Title, searchRootNode.Url, searchRootNode.Title, "Root", "visible");
		}
		else
		{
			navigationLinks.AddNode((string)null, "Root", "Root", "Root", "Root", "Root", "visible");
		}
		SPNavigationNodeCollection val = null;
		if (!inheritSearchVerticals)
		{
			val = ((UnsecuredLayoutsPageBase)this).Web.Navigation.SearchNav;
		}
		if ((val == null || ((SPBaseCollection)val).Count == 0) && ShouldDisplayDefaultNavigationNodesAsNavigationLinks(web))
		{
			AddDefaultNavigationNodes(navigationLinks, "Root", web);
		}
		if (val != null)
		{
			foreach (SPNavigationNode item in (SPBaseCollection)val)
			{
				SPNavigationNode val2 = item;
				string text = val2.Title;
				if (text.StartsWith("$Resource", StringComparison.OrdinalIgnoreCase))
				{
					text = Microsoft.Office.Server.Search.WebControls.SearchCommon.ResolveResource(text);
				}
				string text2 = val2.Properties[LinkTargetPropertyName] as string;
				string text3 = val2.Properties[AudiencePropertyName] as string;
				string text4 = val2.Properties[DescriptionPropertyName] as string;
				DateTime dateTime = (val2.Properties.ContainsKey(CreatedPropertyName) ? ((DateTime)val2.Properties[CreatedPropertyName]) : DateTime.Now);
				DateTime dateTime2 = (val2.Properties.ContainsKey(ModifiedPropertyName) ? ((DateTime)val2.Properties[ModifiedPropertyName]) : DateTime.Now);
				navigationLinks.AddNode("Root", val2.Id.ToString(), text, val2.Url, text4, ((object)(NodeTypes)448).ToString(), "visible", text2, text3, dateTime, dateTime2, false);
			}
		}
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__EnhancedSearchScriptsVerticals__", $"<script language='javascript'>{ScriptToolPart.GetSetVisibilityStylePropertyScript()}</script>");
		navigationLinks.RegisterCustomInitializationScript("\r\n                    var addHeading = $get(\"addHeading\");\r\n                    if (addHeading != null) {\r\n                        addHeading = addHeading.parentNode;\r\n                        addHeading.parentNode.removeChild(addHeading);\r\n                    }\r\n                    hierarchicalListBox.refreshView();" + (inheritSearchVerticals ? "SetVisibilityStyleProperty(\"HierarchicalListBox\", false);" : ""));
		navigationLinksContainer.Controls.Add((Control)(object)navigationLinks);
	}

	private void PopulateVerticalsSettingsControls(SearchVerticalsSettings settings)
	{
		if (inheritSearchVerticalsSettings != null)
		{
			if (settings.Inherit)
			{
				((CheckBox)(object)inheritSearchVerticalsSettings).Checked = true;
			}
			((WebControl)(object)inheritSearchVerticalsSettings).Attributes["onClick"] = string.Format("SetVisibilityStyleProperty(\"HierarchicalListBox\", !this.checked);", SPHttpUtility.EcmaScriptStringLiteralEncode(navigationLinksContainer.ClientID));
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		SPWeb val = null;
		SearchObjectLevel? pageLevel = _PageLevel;
		if (pageLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && pageLevel.HasValue)
		{
			val = SPContext.Current.Web;
		}
		SPWeb val2 = null;
		if (val != null)
		{
			if (val.IsRootWeb || val.WebTemplateId == 50)
			{
				UpdateNavigationNodes(val, null, null);
			}
			else
			{
				SearchVerticalsSettings searchVerticalsSettingsFromPage = GetSearchVerticalsSettingsFromPage();
				SearchVerticalsSettings existingOrDefaultVerticalsSettingsString = GetExistingOrDefaultVerticalsSettingsString(val);
				UpdateNavigationNodes(val, searchVerticalsSettingsFromPage, existingOrDefaultVerticalsSettingsString);
				val.SetProperty((object)"SRCH_VERT_SET_WEB", (object)searchVerticalsSettingsFromPage.Serialize());
			}
			val2 = val;
			SaveOtherPageProperties(val);
		}
		else if (_rootWeb != null)
		{
			string text = TrimUrl(((TextBox)(object)urlTextBox).Text);
			_rootWeb.AllProperties["SRCH_ENH_FTR_URL_SITE"] = (string.IsNullOrEmpty(text) ? null : text);
			_rootWeb.AllProperties["SRCH_ENH_FTR_URL"] = (string.IsNullOrEmpty(text) ? null : text);
			val2 = _rootWeb;
			string text2 = ModifySharedSearchSettings(_rootWeb.GetProperty((object)"SRCH_SB_SET_SITE") as string);
			if (!string.IsNullOrEmpty(text2))
			{
				_rootWeb.SetProperty((object)"SRCH_SB_SET_SITE", (object)text2);
			}
		}
		if (val2 != null)
		{
			GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				val2.Update();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}

	private void SaveOtherPageProperties(SPWeb curWeb)
	{
		string text = ((urlTextBox == null || ((TextBox)(object)urlTextBox).Text == null) ? null : TrimUrl(((TextBox)(object)urlTextBox).Text));
		curWeb.AllProperties["SRCH_ENH_FTR_URL_WEB"] = (string.IsNullOrEmpty(text) ? null : text);
		string text2 = ModifySharedSearchSettings(curWeb.GetProperty((object)"SRCH_SB_SET_WEB") as string);
		if (!string.IsNullOrEmpty(text2))
		{
			curWeb.SetProperty((object)"SRCH_SB_SET_WEB", (object)text2);
		}
	}

	private string ModifySharedSearchSettings(string strSettings)
	{
		if (inheritSettings == null || customResultsPageButton == null || defaultResultsPageButton == null || resultsPageTextBox == null)
		{
			return null;
		}
		SharedSearchBoxSettings sharedSearchBoxSettings = SharedSearchBoxSettings.Deserialize(strSettings) ?? new SharedSearchBoxSettings();
		if (((CheckBox)(object)inheritSettings).Checked)
		{
			sharedSearchBoxSettings.Inherit = true;
		}
		else
		{
			sharedSearchBoxSettings.Inherit = false;
			string a = ((Page)(object)this).Request.Form[((Control)(object)customResultsPageButton).NamingContainer.UniqueID + "$" + ((RadioButton)(object)customResultsPageButton).GroupName];
			if (string.Equals(a, ((Control)(object)customResultsPageButton).ID))
			{
				sharedSearchBoxSettings.ShowNavigation = false;
				string text = TrimUrl(((TextBox)(object)resultsPageTextBox).Text);
				if (!string.IsNullOrEmpty(text))
				{
					sharedSearchBoxSettings.ResultsPageAddress = text;
				}
			}
			else if (string.Equals(a, ((Control)(object)defaultResultsPageButton).ID))
			{
				sharedSearchBoxSettings.ShowNavigation = true;
			}
		}
		return sharedSearchBoxSettings.Serialize();
	}

	private SearchVerticalsSettings GetSearchVerticalsSettingsFromPage()
	{
		if (inheritSearchVerticalsSettings == null)
		{
			return null;
		}
		SearchVerticalsSettings searchVerticalsSettings = new SearchVerticalsSettings();
		searchVerticalsSettings.Inherit = ((CheckBox)(object)inheritSearchVerticalsSettings).Checked;
		return searchVerticalsSettings;
	}

	private SearchVerticalsSettings GetExistingOrDefaultVerticalsSettingsString(SPWeb curWeb)
	{
		string str = curWeb.GetProperty((object)"SRCH_VERT_SET_WEB") as string;
		return SearchVerticalsSettings.Deserialize(str) ?? new SearchVerticalsSettings();
	}

	private void UpdateNavigationNodes(SPWeb web, SearchVerticalsSettings newInheritVerticalsSettings, SearchVerticalsSettings curInheritVerticalsSettings)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		string text = ((Page)(object)this).Request.Form["nodes"];
		bool flag = !string.IsNullOrEmpty(text) && !string.Equals(text, "clean");
		List<SPNavigationNode> list = new List<SPNavigationNode>();
		if (web.IsRootWeb || web.WebTemplateId == 50)
		{
			if (flag)
			{
				StoreNavigationNodesFromList(web);
			}
		}
		else if (newInheritVerticalsSettings.Inherit)
		{
			SPNavigationNodeCollection searchVerticalsFromClosestAncestor = GetSearchVerticalsFromClosestAncestor(web);
			RemoveAllCurrentNavigationNodes(web);
			if (searchVerticalsFromClosestAncestor != null && ((SPBaseCollection)searchVerticalsFromClosestAncestor).Count != 0)
			{
				foreach (SPNavigationNode item in (SPBaseCollection)searchVerticalsFromClosestAncestor)
				{
					SPNavigationNode val = item;
					if (val != null)
					{
						web.Navigation.SearchNav.AddAsLast(val);
						list.Add(val);
					}
				}
			}
			UpdateInheritingChildrenWithNewNodes(web, list);
		}
		else
		{
			if (!newInheritVerticalsSettings.Inherit && curInheritVerticalsSettings.Inherit && !flag)
			{
				RemoveAllCurrentNavigationNodes(web);
				UpdateInheritingChildrenWithNewNodes(web, list);
			}
			if (flag)
			{
				StoreNavigationNodesFromList(web);
			}
		}
	}

	private void StoreNavigationNodesFromList(SPWeb web)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		string text = ((Page)(object)this).Request.Form["nodes"];
		SimpleTree val = HierarchicalListBox.DeserializeNodes(text);
		if (val == null)
		{
			return;
		}
		string[][][] children = val.GetChildren();
		SPNavigation navigation = web.Navigation;
		if (navigation == null)
		{
			return;
		}
		Dictionary<int, SPNavigationNode> dictionary = new Dictionary<int, SPNavigationNode>();
		List<SPNavigationNode> newNodes = new List<SPNavigationNode>();
		SPNavigationNodeCollection searchNav = navigation.SearchNav;
		if (searchNav == null && ShouldDisplayDefaultNavigationNodesAsNavigationLinks(web) && AreNavigationLinksSameAsDefaultNavigationNodes(children, web))
		{
			return;
		}
		if (searchNav != null)
		{
			foreach (SPNavigationNode item in (SPBaseCollection)searchNav)
			{
				SPNavigationNode val2 = item;
				if (val2 != null)
				{
					dictionary.Add(val2.Id, val2);
				}
			}
		}
		CreateAndUpdateNavigationNodesAccordingToNewSettings(children, dictionary, navigation, searchNav, newNodes);
		RemoveDeletedNodes(dictionary, navigation);
		UpdateInheritingChildrenWithNewNodes(web, newNodes);
	}

	internal static void RemoveDeletedNodes(Dictionary<int, SPNavigationNode> oldNodes, SPNavigation navigation)
	{
		foreach (SPNavigationNode item in oldNodes.Values.Select((SPNavigationNode toDelete) => navigation.GetNodeById(toDelete.Id)))
		{
			if (item != null)
			{
				item.Delete();
			}
		}
	}

	private void RemoveAllCurrentNavigationNodes(SPWeb web)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (((SPBaseCollection)web.Navigation.SearchNav).Count == 0)
		{
			return;
		}
		List<SPNavigationNode> list = new List<SPNavigationNode>();
		foreach (SPNavigationNode item in (SPBaseCollection)web.Navigation.SearchNav)
		{
			SPNavigationNode val = item;
			if (val != null)
			{
				list.Add(val);
			}
		}
		foreach (SPNavigationNode item2 in list.Select((SPNavigationNode toDelete) => web.Navigation.GetNodeById(toDelete.Id)))
		{
			if (item2 != null)
			{
				item2.Delete();
			}
		}
	}

	internal static void CreateAndUpdateNavigationNodesAccordingToNewSettings(string[][][] children, Dictionary<int, SPNavigationNode> oldNodes, SPNavigation navigation, SPNavigationNodeCollection childrenInDB, List<SPNavigationNode> newNodes)
	{
		if (children == null || children.Length <= 0)
		{
			return;
		}
		string[][] array = children[0];
		foreach (string[] array2 in array)
		{
			int result;
			SPNavigationNode value;
			if (array2.Length < 8)
			{
				ULS.SendTraceTag(4862927u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{1}Navigation child has less then {2} properties ({0}).", array2.Length, ULSLogPrefix, 8);
			}
			else if (int.TryParse(array2[0], out result) && oldNodes.TryGetValue(result, out value))
			{
				oldNodes.Remove(result);
				value = navigation.GetNodeById(value.Id);
				UpdateNodeWithNewSettings(value, array2, childrenInDB);
				value.MoveToLast(childrenInDB);
				newNodes?.Add(value);
			}
			else
			{
				childrenInDB = CreateNewNavigationNode(array2, navigation, childrenInDB, newNodes);
			}
		}
	}

	internal static SPNavigationNodeCollection CreateNewNavigationNode(string[] child, SPNavigation navigation, SPNavigationNodeCollection childrenInDB, List<SPNavigationNode> newNodes)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPNavigationNode val = new SPNavigationNode(child[1], child[2], true);
		navigation.AddToSearchNav(val);
		val.Properties.Add(CreatedPropertyName, DateTime.Now);
		if (!string.IsNullOrEmpty(child[3]))
		{
			val.Properties.Add(DescriptionPropertyName, child[3]);
		}
		if (!string.IsNullOrEmpty(child[6]))
		{
			val.Properties.Add(LinkTargetPropertyName, child[6]);
		}
		if (!string.IsNullOrEmpty(child[7]))
		{
			val.Properties.Add(AudiencePropertyName, child[7].ToString(CultureInfo.InvariantCulture));
		}
		childrenInDB = navigation.SearchNav;
		val.Update();
		newNodes?.Add(val);
		return childrenInDB;
	}

	internal static void UpdateNodeWithNewSettings(SPNavigationNode curNode, string[] child, SPNavigationNodeCollection childrenInDB)
	{
		if (curNode != null && curNode.Properties != null)
		{
			bool flag = false;
			if (!curNode.Title.Equals(child[1], StringComparison.InvariantCulture))
			{
				curNode.Title = child[1];
				flag = true;
			}
			if (!curNode.Url.Equals(child[2], StringComparison.InvariantCulture))
			{
				curNode.Url = child[2];
				flag = true;
			}
			if (curNode.Properties[DescriptionPropertyName] == null || !curNode.Properties[DescriptionPropertyName].ToString().Equals(child[3], StringComparison.InvariantCulture))
			{
				curNode.Properties[DescriptionPropertyName] = child[3];
				flag = true;
			}
			if (curNode.Properties[LinkTargetPropertyName] == null || !curNode.Properties[LinkTargetPropertyName].ToString().Equals(child[6], StringComparison.InvariantCulture))
			{
				curNode.Properties[LinkTargetPropertyName] = child[6];
				flag = true;
			}
			if (curNode.Properties[AudiencePropertyName] == null || !curNode.Properties[AudiencePropertyName].ToString().Equals(child[7].ToString(CultureInfo.InvariantCulture)))
			{
				curNode.Properties[AudiencePropertyName] = child[7].ToString(CultureInfo.InvariantCulture);
				flag = true;
			}
			if (flag)
			{
				curNode.Properties[ModifiedPropertyName] = DateTime.Now;
				curNode.Update();
			}
		}
		else if (curNode.Properties == null)
		{
			ULS.SendTraceTag(4862928u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}Current navigation node's (title: '{1}') properties are null.", ULSLogPrefix, curNode.Title);
		}
	}

	internal static bool ShouldDisplayDefaultNavigationNodesAsNavigationLinks(SPWeb web)
	{
		if (SPFarm.IsSPO)
		{
			return web.WebTemplateId != 50;
		}
		return false;
	}

	internal static bool AreNavigationLinksSameAsDefaultNavigationNodes(string[][][] navigationLinks, SPWeb web)
	{
		NavigationNode[] defaultNavigationCollection = NavigationNode.GetDefaultNavigationCollection();
		if (navigationLinks == null || navigationLinks.Length == 0 || navigationLinks.Length != defaultNavigationCollection.Length)
		{
			return false;
		}
		for (int i = 0; i < navigationLinks.Length; i++)
		{
			NavigationNode navigationNode = defaultNavigationCollection[i];
			string[] array = navigationLinks[0][i];
			if (!string.Equals(navigationNode.name, array[1], StringComparison.InvariantCulture))
			{
				return false;
			}
			if (!string.Equals(ExpandTokensIntoFullUrls(navigationNode.url, web.Url), array[2], StringComparison.InvariantCulture))
			{
				return false;
			}
			if (!string.Equals(navigationNode.promptString, array[3], StringComparison.InvariantCulture))
			{
				return false;
			}
			if (array[6] != null)
			{
				return false;
			}
			if (array[7] != null)
			{
				return false;
			}
		}
		return true;
	}

	internal static void AddDefaultNavigationNodes(HierarchicalListBox navigationLinks, string rootLabel, SPWeb web)
	{
		NavigationNode[] defaultNavigationCollection = NavigationNode.GetDefaultNavigationCollection();
		foreach (NavigationNode navigationNode in defaultNavigationCollection)
		{
			navigationLinks.AddNode(rootLabel, navigationNode.id.ToString(), navigationNode.name, ExpandTokensIntoFullUrls(navigationNode.url, web.Url), navigationNode.promptString, ((object)(NodeTypes)448).ToString(), "visible", (string)null, (string)null, DateTime.Now, DateTime.Now, false);
		}
	}

	private SPNavigationNodeCollection GetSearchVerticalsFromClosestAncestor(SPWeb curWeb)
	{
		SPWeb parentWeb = curWeb.ParentWeb;
		while (parentWeb != null && ((SPBaseCollection)parentWeb.Navigation.SearchNav).Count == 0)
		{
			parentWeb = parentWeb.ParentWeb;
		}
		if (parentWeb == null)
		{
			return null;
		}
		return parentWeb.Navigation.SearchNav;
	}

	private void UpdateInheritingChildrenWithNewNodes(SPWeb web, List<SPNavigationNode> newNodes)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SPWebCollection webs = web.Webs;
		if (webs == null)
		{
			return;
		}
		foreach (SPWeb item in (SPBaseCollection)webs)
		{
			SPWeb val = item;
			if (val == null)
			{
				continue;
			}
			string str = val.GetProperty((object)"SRCH_VERT_SET_WEB") as string;
			SearchVerticalsSettings searchVerticalsSettings = SearchVerticalsSettings.Deserialize(str);
			if (searchVerticalsSettings == null || !searchVerticalsSettings.Inherit)
			{
				continue;
			}
			RemoveAllCurrentNavigationNodes(val);
			foreach (SPNavigationNode newNode in newNodes)
			{
				if (newNode != null)
				{
					val.Navigation.SearchNav.AddAsLast(newNode);
				}
			}
			val.Update();
			UpdateInheritingChildrenWithNewNodes(val, newNodes);
		}
	}

	private static string ExpandTokensIntoFullUrls(string url, string webUrl)
	{
		if (url == null)
		{
			return null;
		}
		if (url.Contains("{searchcenterurl}"))
		{
			return url.Replace("{searchcenterurl}", Microsoft.Office.Server.Search.WebControls.SearchCommon.GetSearchCenterUrl());
		}
		if (SPUtility.WebRelativeUrlPrefix != null && webUrl != null && url.Contains(SPUtility.WebRelativeUrlPrefix))
		{
			return url.Replace(SPUtility.WebRelativeUrlPrefix.TrimEnd('/'), webUrl.TrimEnd('/'));
		}
		return url;
	}

	private static string TrimUrl(string url)
	{
		return url.Trim().TrimEnd('/');
	}
}
