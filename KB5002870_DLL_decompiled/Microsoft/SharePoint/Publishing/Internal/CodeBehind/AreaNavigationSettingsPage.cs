using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AreaNavigationSettingsPage : BasePublishingPage
{
	protected DelegateValidationControl overallValidation;

	protected HtmlInputHidden inheritTopNavHiddenField;

	protected HtmlInputHidden inheritLeftNavHiddenField;

	protected HtmlInputRadioButton inheritTopNavRadioButton;

	protected System.Web.UI.WebControls.Label inheritTopNavRadioLabel;

	protected HtmlInputRadioButton uniqueTopNavRadioButton;

	protected HtmlInputCheckBox globalIncludeSubSites;

	protected HtmlInputCheckBox globalIncludePages;

	protected HtmlInputText globalDynamicChildLimit;

	protected HtmlInputRadioButton managedTopNavRadioButton;

	protected HtmlTable managedTopNavVariationWarning;

	protected HtmlInputRadioButton inheritLeftNavRadioButton;

	protected System.Web.UI.WebControls.Label inheritLeftNavRadioLabel;

	protected HtmlInputRadioButton showSiblingsLeftNavRadioButton;

	protected HtmlInputRadioButton uniqueLeftNavRadioButton;

	protected HtmlInputCheckBox currentIncludeSubSites;

	protected HtmlInputCheckBox currentIncludePages;

	protected HtmlInputText currentDynamicChildLimit;

	protected HtmlInputRadioButton managedLeftNavRadioButton;

	protected HtmlTable managedLeftNavVariationWarning;

	protected TaxonomyItemPicker managedTaxonomyItemPicker;

	protected System.Web.UI.WebControls.Label managedCreateTermSetLabel;

	protected System.Web.UI.WebControls.Label showTermStoreManagerLabel;

	protected HtmlInputCheckBox newPageNavItemCheckBox;

	protected HtmlInputCheckBox newPageFriendlyUrlCheckBox;

	protected RadioButton automaticSortingRadioButton;

	protected RadioButton manualSortingRadioButton;

	protected CheckBox automaticPageSortingCheckBox;

	protected InputFormSection automaticSortingSection;

	protected DropDownList automaticSortingMethodDropDown;

	protected RadioButton ascendingRadioButton;

	protected RadioButton descendingRadioButton;

	protected RadioButton displayShowHideRibbonActionRadioButtonOptionYes;

	protected RadioButton displayShowHideRibbonActionRadioButtonOptionNo;

	protected HierarchicalListBox navigationChildren;

	protected Button topOKButton;

	protected Button bottomOKButton;

	private string ScriptToToggleNavControls
	{
		get
		{
			string[] array = new string[7] { automaticSortingRadioButton.ClientID, manualSortingRadioButton.ClientID, automaticPageSortingCheckBox.ClientID, automaticSortingMethodDropDown.ClientID, ascendingRadioButton.ClientID, descendingRadioButton.ClientID, navigationChildren.ClientID };
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var controlsToToggle = new Array();");
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				stringBuilder.AppendFormat("controlsToToggle[{0}] = \"{1}\";", i.ToString(CultureInfo.InvariantCulture), array[i]);
			}
			return stringBuilder.ToString();
		}
	}

	private void AddChildrenToControl(string parentId, PortalSiteMapNode node, int depth, int maxDepth)
	{
		if (node == null || depth > maxDepth)
		{
			return;
		}
		SiteMapNodeCollection siteMapNodeCollection = node.GetNavigationChildren(NodeTypes.Default, NodeTypes.Default, trimmingEnabled: false, OrderingMethod.Manual, AutomaticSortingMethod.Title, ascending: true, -1);
		foreach (PortalSiteMapNode item in siteMapNodeCollection)
		{
			string quickId = item.QuickId;
			if (quickId != null)
			{
				string text = null;
				text = ((item.Type != NodeTypes.Area && item.Type != NodeTypes.Page) ? item.Type.ToString() : ((item.PortalProvider.NavigationType != PortalNavigationType.Current) ? string.Concat(PortalNavigationType.Global, "_", item.Type.ToString()) : string.Concat(PortalNavigationType.Current, "_", item.Type.ToString())));
				navigationChildren.AddNode(parentId, quickId, item.InternalTitle, item.InternalUrl, item.Description, text, item.IsVisible ? "visible" : "hidden", item.Target, item.Audience, item.CreatedDate, item.LastModifiedDate, secondaryRoot: false);
				if (item.Type == NodeTypes.Heading)
				{
					AddChildrenToControl(quickId, item, checked(depth + 1), maxDepth);
				}
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(3539550u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Load edit navigation settings page.");
		base.OnLoad(e);
		((SPSecurableObject)base.CurrentPublishingWeb.Web).CheckPermissions((SPBasePermissions)2048);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		automaticSortingMethodDropDown.Items.Add(new ListItem(Resources.GetString("NavigationSortByTitle"), AutomaticSortingMethod.Title.ToString()));
		automaticSortingMethodDropDown.Items.Add(new ListItem(Resources.GetString("NavigationSortByCreatedDate"), AutomaticSortingMethod.CreatedDate.ToString()));
		automaticSortingMethodDropDown.Items.Add(new ListItem(Resources.GetString("NavigationSortByLastModifiedDate"), AutomaticSortingMethod.LastModifiedDate.ToString()));
		if (((UnsecuredLayoutsPageBase)this).Web.Features[FeatureIds.Publishing] == null)
		{
			globalIncludePages.Disabled = true;
			currentIncludePages.Disabled = true;
		}
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
		{
			WebNavigationSettings webNavigationSettings = new WebNavigationSettings(base.CurrentPublishingWeb.Web);
			if (webNavigationSettings.LoadError != null)
			{
				overallValidation.ErrorMessage = Resources.GetFormattedString("NavigationResettingSomeSettings", webNavigationSettings.LoadError.Message);
			}
			string text = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web), "termstoremanager.aspx");
			text += string.Format(CultureInfo.InvariantCulture, "?SiteUrlAndTermSetId={0}|{1}|{2}", new object[3]
			{
				((UnsecuredLayoutsPageBase)this).Web.ID,
				base.CurrentPublishingWeb.PagesListId,
				Guid.Empty
			});
			showTermStoreManagerLabel.Text = Resources.GetFormattedString("NavigationOpenTermStoreManager", HttpUtility.HtmlEncode(text));
			inheritTopNavRadioLabel.Text = GetInheritedNavigationCaption(webNavigationSettings.GlobalNavigation);
			inheritLeftNavRadioLabel.Text = GetInheritedNavigationCaption(webNavigationSettings.CurrentNavigation);
			inheritTopNavHiddenField.Value = GetInheritedNavigationHiddenFieldValue(webNavigationSettings.GlobalNavigation);
			inheritLeftNavHiddenField.Value = GetInheritedNavigationHiddenFieldValue(webNavigationSettings.CurrentNavigation);
			if (base.CurrentPublishingWeb.IsRoot)
			{
				inheritTopNavRadioButton.Disabled = true;
				inheritLeftNavRadioButton.Disabled = true;
				showSiblingsLeftNavRadioButton.Disabled = true;
			}
			switch (webNavigationSettings.GlobalNavigation.Source)
			{
			case StandardNavigationSource.InheritFromParentWeb:
				inheritTopNavRadioButton.Checked = true;
				break;
			case StandardNavigationSource.PortalProvider:
				uniqueTopNavRadioButton.Checked = true;
				break;
			case StandardNavigationSource.TaxonomyProvider:
				managedTopNavRadioButton.Checked = true;
				break;
			default:
				ULS.SendTraceTag(824904u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "WebNavigationSettings.GlobalNavigation is in an unsupported state");
				webNavigationSettings.GlobalNavigation.Source = StandardNavigationSource.InheritFromParentWeb;
				inheritTopNavRadioButton.Checked = true;
				break;
			}
			globalIncludeSubSites.Checked = base.CurrentPublishingWeb.Navigation.GlobalIncludeSubSites;
			globalIncludePages.Checked = base.CurrentPublishingWeb.Navigation.GlobalIncludePages;
			globalDynamicChildLimit.Value = base.CurrentPublishingWeb.Navigation.GlobalDynamicChildLimit.ToString(CultureInfo.CurrentUICulture);
			switch (webNavigationSettings.CurrentNavigation.Source)
			{
			case StandardNavigationSource.InheritFromParentWeb:
				inheritLeftNavRadioButton.Checked = true;
				break;
			case StandardNavigationSource.PortalProvider:
			{
				bool showSiblings = base.CurrentPublishingWeb.Navigation.ShowSiblings;
				uniqueLeftNavRadioButton.Checked = !showSiblings;
				showSiblingsLeftNavRadioButton.Checked = showSiblings;
				break;
			}
			case StandardNavigationSource.TaxonomyProvider:
				managedLeftNavRadioButton.Checked = true;
				break;
			default:
				ULS.SendTraceTag(824905u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "WebNavigationSettings.CurrentNavigation is in an unsupported state");
				webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.InheritFromParentWeb;
				inheritTopNavRadioButton.Checked = true;
				break;
			}
			currentIncludeSubSites.Checked = base.CurrentPublishingWeb.Navigation.CurrentIncludeSubSites;
			currentIncludePages.Checked = base.CurrentPublishingWeb.Navigation.CurrentIncludePages;
			currentDynamicChildLimit.Value = base.CurrentPublishingWeb.Navigation.CurrentDynamicChildLimit.ToString(CultureInfo.CurrentUICulture);
			managedTaxonomyItemPicker.TermStoreId = webNavigationSettings.GlobalNavigation.TermStoreId;
			managedTaxonomyItemPicker.TermSetId = webNavigationSettings.GlobalNavigation.TermSetId;
			newPageNavItemCheckBox.Checked = webNavigationSettings.AddNewPagesToNavigation;
			newPageFriendlyUrlCheckBox.Checked = webNavigationSettings.CreateFriendlyUrlsForNewPages;
		}
		else
		{
			if (base.CurrentPublishingWeb.IsRoot)
			{
				inheritTopNavRadioButton.Disabled = true;
				uniqueTopNavRadioButton.Disabled = true;
				inheritLeftNavRadioButton.Disabled = true;
				showSiblingsLeftNavRadioButton.Disabled = true;
				uniqueLeftNavRadioButton.Disabled = true;
			}
			inheritTopNavRadioButton.Checked = base.CurrentPublishingWeb.Navigation.InheritGlobal;
			uniqueTopNavRadioButton.Checked = !base.CurrentPublishingWeb.Navigation.InheritGlobal;
			globalIncludeSubSites.Checked = base.CurrentPublishingWeb.Navigation.GlobalIncludeSubSites;
			globalIncludePages.Checked = base.CurrentPublishingWeb.Navigation.GlobalIncludePages;
			globalDynamicChildLimit.Value = base.CurrentPublishingWeb.Navigation.GlobalDynamicChildLimit.ToString(CultureInfo.CurrentUICulture);
			inheritLeftNavRadioButton.Checked = base.CurrentPublishingWeb.Navigation.InheritCurrent;
			showSiblingsLeftNavRadioButton.Checked = base.CurrentPublishingWeb.Navigation.ShowSiblings;
			uniqueLeftNavRadioButton.Checked = !base.CurrentPublishingWeb.Navigation.InheritCurrent && !showSiblingsLeftNavRadioButton.Checked;
			currentIncludeSubSites.Checked = base.CurrentPublishingWeb.Navigation.CurrentIncludeSubSites;
			currentIncludePages.Checked = base.CurrentPublishingWeb.Navigation.CurrentIncludePages;
			currentDynamicChildLimit.Value = base.CurrentPublishingWeb.Navigation.CurrentDynamicChildLimit.ToString(CultureInfo.CurrentUICulture);
		}
		switch (base.CurrentPublishingWeb.Navigation.OrderingMethod)
		{
		case OrderingMethod.Automatic:
			automaticSortingRadioButton.Checked = true;
			break;
		case OrderingMethod.ManualWithAutomaticPageSorting:
			manualSortingRadioButton.Checked = true;
			automaticPageSortingCheckBox.Checked = true;
			break;
		case OrderingMethod.Manual:
			manualSortingRadioButton.Checked = true;
			break;
		}
		if (!globalIncludePages.Checked && !currentIncludePages.Checked)
		{
			automaticPageSortingCheckBox.Enabled = false;
		}
		switch (base.CurrentPublishingWeb.Navigation.AutomaticSortingMethod)
		{
		case AutomaticSortingMethod.Title:
			automaticSortingMethodDropDown.SelectedIndex = 0;
			break;
		case AutomaticSortingMethod.CreatedDate:
			automaticSortingMethodDropDown.SelectedIndex = 1;
			break;
		case AutomaticSortingMethod.LastModifiedDate:
			automaticSortingMethodDropDown.SelectedIndex = 2;
			break;
		}
		ascendingRadioButton.Checked = base.CurrentPublishingWeb.Navigation.SortAscending;
		descendingRadioButton.Checked = !base.CurrentPublishingWeb.Navigation.SortAscending;
		displayShowHideRibbonActionRadioButtonOptionYes.Checked = CommonUtilities.GetBooleanProperty(base.CurrentPublishingWeb.Web.AllProperties, "__DisplayShowHideRibbonActionId", defaultValue: true);
		displayShowHideRibbonActionRadioButtonOptionNo.Checked = !displayShowHideRibbonActionRadioButtonOptionYes.Checked;
		InitializeNavigationEditSort();
	}

	private string GetInheritedNavigationCaption(StandardNavigationSettings settings)
	{
		if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			return Resources.GetString("NavigationParentModeRootWeb");
		}
		return settings.GetInheritFromParentWebSource(((UnsecuredLayoutsPageBase)this).Web) switch
		{
			StandardNavigationSource.PortalProvider => Resources.GetString("NavigationParentModePortalNav"), 
			StandardNavigationSource.TaxonomyProvider => Resources.GetString("NavigationParentModeTaxonomyNav"), 
			_ => string.Empty, 
		};
	}

	private string GetInheritedNavigationHiddenFieldValue(StandardNavigationSettings settings)
	{
		if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			switch (settings.GetInheritFromParentWebSource(((UnsecuredLayoutsPageBase)this).Web))
			{
			case StandardNavigationSource.PortalProvider:
				return "S";
			case StandardNavigationSource.TaxonomyProvider:
				return "M";
			}
		}
		return "?";
	}

	protected void InitializeNavigationEditSort()
	{
		navigationChildren.RegisterType("Container", Resources.GetString("NavigationTypeContainer"), "images/itdl.png", "images/itdl.png", childrenAllowed: true, parentRequired: false, canShowHide: false, canDelete: false);
		navigationChildren.RegisterType(string.Concat(PortalNavigationType.Global, "_", NodeTypes.Area.ToString()), Resources.GetString("NavigationTypeSubSite"), "images/cat.gif", "images/hiddensite.gif", childrenAllowed: false, parentRequired: false, canShowHide: true, canDelete: false);
		navigationChildren.RegisterType(string.Concat(PortalNavigationType.Current, "_", NodeTypes.Area.ToString()), Resources.GetString("NavigationTypeSubSite"), "images/cat.gif", "images/hiddensite.gif", childrenAllowed: false, parentRequired: false, canShowHide: true, canDelete: false);
		navigationChildren.RegisterType(string.Concat(PortalNavigationType.Global, "_", NodeTypes.Page.ToString()), Resources.GetString("NavigationTypePage"), "images/page.gif", "images/hiddenpage.gif", childrenAllowed: false, parentRequired: false, canShowHide: true, canDelete: false);
		navigationChildren.RegisterType(string.Concat(PortalNavigationType.Current, "_", NodeTypes.Page.ToString()), Resources.GetString("NavigationTypePage"), "images/page.gif", "images/hiddenpage.gif", childrenAllowed: false, parentRequired: false, canShowHide: true, canDelete: false);
		navigationChildren.RegisterType(NodeTypes.Heading.ToString(), Resources.GetString("NavigationTypeHeading"), "images/folder.gif", "images/folder.gif", childrenAllowed: true, parentRequired: false, canShowHide: false, canDelete: true);
		navigationChildren.RegisterType(NodeTypes.AuthoredLinkPlain.ToString(), Resources.GetString("NavigationTypeLinkPlain"), "images/link.gif", "images/link.gif", childrenAllowed: false, parentRequired: false, canShowHide: false, canDelete: true);
		navigationChildren.RegisterType(NodeTypes.AuthoredLinkToWeb.ToString(), Resources.GetString("NavigationTypeLinkToSite"), "images/linktosite.gif", "images/linktosite.gif", childrenAllowed: false, parentRequired: false, canShowHide: false, canDelete: true);
		navigationChildren.RegisterType(NodeTypes.AuthoredLinkToPage.ToString(), Resources.GetString("NavigationTypeLinkToPage"), "images/linktopage.gif", "images/linktopage.gif", childrenAllowed: false, parentRequired: false, canShowHide: false, canDelete: true);
		PortalSiteMapProvider globalNavSiteMapProvider = PortalSiteMapProvider.GlobalNavSiteMapProvider;
		PortalSiteMapProvider currentNavSiteMapProvider = PortalSiteMapProvider.CurrentNavSiteMapProvider;
		PortalSiteMapNode node = (PortalSiteMapNode)globalNavSiteMapProvider.CurrentNode;
		PortalSiteMapNode portalSiteMapNode = (PortalSiteMapNode)currentNavSiteMapProvider.CurrentNode;
		navigationChildren.AddNode(null, "Root", portalSiteMapNode.Title, portalSiteMapNode.Url, portalSiteMapNode.Description, "Container", "visible", null, null, DateTime.Now, DateTime.Now, secondaryRoot: false);
		navigationChildren.AddNode("Root", "GlobalNav", Resources.GetString("GlobalNavigation"), string.Empty, string.Empty, "Container", "visible", null, null, DateTime.Now, DateTime.Now, secondaryRoot: true);
		navigationChildren.AddNode("Root", "CurrentNav", Resources.GetString("CurrentNavigation"), string.Empty, string.Empty, "Container", "visible", null, null, DateTime.Now, DateTime.Now, secondaryRoot: true);
		AddChildrenToControl("GlobalNav", node, 0, 1);
		AddChildrenToControl("CurrentNav", portalSiteMapNode, 0, 1);
		navigationChildren.RegisterCustomInitializationScript("showSubSitesPagesChanged();\ninheritGlobalChanged();\n");
	}

	private AutomaticSortingMethod GetAutomaticSortingMethodFromUI()
	{
		return (AutomaticSortingMethod)Enum.Parse(typeof(AutomaticSortingMethod), automaticSortingMethodDropDown.SelectedValue);
	}

	private OrderingMethod GetOrderingMethodFromUI()
	{
		if (automaticSortingRadioButton.Checked)
		{
			return OrderingMethod.Automatic;
		}
		if (automaticPageSortingCheckBox.Checked)
		{
			return OrderingMethod.ManualWithAutomaticPageSorting;
		}
		return OrderingMethod.Manual;
	}

	private bool IsVariationSourceTopWeb()
	{
		if (base.CurrentPublishingWeb.IsMarkedAsInVariationSourceHierarchy && base.CurrentPublishingWeb.Label != null)
		{
			return PublishingWeb.IsVariationTopLabelWeb(base.CurrentPublishingWeb, base.CurrentPublishingWeb.Label);
		}
		return false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!((Page)(object)this).IsPostBack)
		{
			string text = string.Empty;
			string text2;
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
			{
				text2 = "showHideGlobalManagedNavigationVariationWarning();\n";
				text = "toggleStructuralNavControls(false);\n";
			}
			else
			{
				text2 = string.Empty;
			}
			string text3 = string.Concat("function inheritGlobalChanged()\n{\nvar inheritTopNavRadioButton = document.getElementById('", inheritTopNavRadioButton.ClientID, "');\nif (inheritTopNavRadioButton)\n{\nhierarchicalListBox.root = inheritTopNavRadioButton.checked ?\nhierarchicalListBox.nodeMap['CurrentNav'] : hierarchicalListBox.nodeMap['Root'];\nhierarchicalListBox.selected = null;\n}\nhierarchicalListBox.refreshView();\n", text2, text, "}\nfunction showGlobalPages()\n{\nvar showPagesCheckBox = document.getElementById('", globalIncludePages.ClientID, "');\nif (showPagesCheckBox)\n{\nreturn showPagesCheckBox.checked;\n}\n}\nfunction showCurrentPages()\n{\nvar showPagesCheckBox = document.getElementById('", currentIncludePages.ClientID, "');\nif (showPagesCheckBox)\n{\nreturn showPagesCheckBox.checked;\n}\n}\nfunction showPages()\n{\nreturn showGlobalPages() || showCurrentPages();}\nfunction showSubSitesPagesChanged()\n{\nvar globalShowPagesCheckBox = document.getElementById('", globalIncludePages.ClientID, "');\nif (globalShowPagesCheckBox)\n{\nhierarchicalListBox.types['", PortalNavigationType.Global, "_", NodeTypes.Page, "'].hideAll = !globalShowPagesCheckBox.checked;\n}\nvar globalShowSubSitesCheckBox = document.getElementById('", globalIncludeSubSites.ClientID, "');\nif (globalShowSubSitesCheckBox)\n{\nhierarchicalListBox.types['", PortalNavigationType.Global, "_", NodeTypes.Area, "'].hideAll = !globalShowSubSitesCheckBox.checked;\n}\nvar currentShowPagesCheckBox = document.getElementById('", currentIncludePages.ClientID, "');\nif (globalShowPagesCheckBox)\n{\nhierarchicalListBox.types['", PortalNavigationType.Current, "_", NodeTypes.Page, "'].hideAll = !currentShowPagesCheckBox.checked;\n}\nvar currentShowSubSitesCheckBox = document.getElementById('", currentIncludeSubSites.ClientID, "');\nif (currentShowSubSitesCheckBox)\n{\nhierarchicalListBox.types['", PortalNavigationType.Current, "_", NodeTypes.Area, "'].hideAll = !currentShowSubSitesCheckBox.checked;\n}\nsortingChanged()\nif (!showAutomaticBlock())\n{\nhierarchicalListBox.refreshView();\n}\n}\nfunction sortAuto()\n{\nreturn document.getElementById('", automaticSortingRadioButton.ClientID, "').checked;\n}\nfunction sortPagesAuto()\n{\nreturn document.getElementById('", automaticPageSortingCheckBox.ClientID, "').checked;\n}\nfunction autoMethod()\n{\nreturn document.getElementById('", automaticSortingMethodDropDown.ClientID, "').value;\n}\nfunction sortAscending()\n{\nreturn document.getElementById('", ascendingRadioButton.ClientID, "').checked;\n}\nvar excludeTypes = new Array();\nexcludeTypes.push('", PortalNavigationType.Global, "_", NodeTypes.Area.ToString(), "');\nexcludeTypes.push('", PortalNavigationType.Current, "_", NodeTypes.Area.ToString(), "');\nexcludeTypes.push('", NodeTypes.Heading.ToString(), "');\nexcludeTypes.push('", NodeTypes.AuthoredLinkPlain.ToString(), "');\nexcludeTypes.push('", NodeTypes.AuthoredLinkToWeb.ToString(), "');\nexcludeTypes.push('", NodeTypes.AuthoredLinkToPage.ToString(), "');\nfunction sortingChanged()\n{\nshowHideAutomaticBlock();\nvar orderingMethod = null;\nif (sortAuto())\n{\norderingMethod = '", OrderingMethod.Automatic, "';\nhierarchicalListBox.enableAutomaticSorting(orderingMethod, autoMethod(), sortAscending());\n}\nelse if (showPages() && sortPagesAuto())\n{\norderingMethod = '", OrderingMethod.ManualWithAutomaticPageSorting, "';\nhierarchicalListBox.enableAutomaticSorting(orderingMethod, autoMethod(), sortAscending(), excludeTypes);\n}\nelse\n{\nhierarchicalListBox.disableAutomaticSorting();\n}\n}\nfunction showAutomaticBlock()\n{\nreturn (sortAuto() || (showPages() && sortPagesAuto()));\n}\nvar automaticSortingSection = null;\nfunction showHideAutomaticBlock()\n{\nif (automaticSortingSection == null)\n{\nautomaticSortingSection = document.getElementById('", ((Control)(object)automaticSortingSection).ClientID, "')}\nif (showAutomaticBlock() && automaticSortingSection != null)\n{\nautomaticSortingSection.style.display = '';\n}\nelse if (!showAutomaticBlock() && automaticSortingSection != null)\n{\nautomaticSortingSection.style.display = 'none';\n}\ndocument.getElementById('", automaticPageSortingCheckBox.ClientID, "').disabled = sortAuto() || !showPages();\n}\n");
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
			{
				string text4 = text3;
				text3 = text4 + "function showHideVariationWarning(warning)\n{\nif (warning.element == null)\n{\nwarning.element = document.getElementById(warning.clientId);\n}\nif (warning.enabled())\n{\nwarning.element.style.display = \"inline\";\n}\nelse\n{\nwarning.element.style.display = \"none\";\n}\n}\nfunction variationSource()\n{\nreturn " + (IsVariationSourceTopWeb() ? "true" : "false") + ";\n}\nfunction globalManagedNavigation()\n{\nreturn variationSource() && document.getElementById('" + managedTopNavRadioButton.ClientID + "').checked;\n}\nfunction currentManagedNavigation()\n{\nreturn variationSource() && document.getElementById('" + managedLeftNavRadioButton.ClientID + "').checked;\n}\nvar globalVariationWarning = { element:null, enabled:globalManagedNavigation, clientId:'" + managedTopNavVariationWarning.ClientID + "' };\nfunction showHideGlobalManagedNavigationVariationWarning()\n{\nshowHideVariationWarning(globalVariationWarning);\n}\nvar currentVariationWarning = { element:null, enabled:currentManagedNavigation, clientId:'" + managedLeftNavVariationWarning.ClientID + "' };\nfunction showHideCurrentManagedNavigationVariationWarning()\n{\nshowHideVariationWarning(currentVariationWarning);\n}\nfunction onGlobalNavChange()\n{\nshowHideGlobalManagedNavigationVariationWarning();\nvar managedLeftNav = document.getElementById('" + managedLeftNavRadioButton.ClientID + "').checked;\nif(managedLeftNav)\n{\n    toggleStructuralNavControls(true);\n}\n}\nfunction onCurrentNavChange()\n{\nshowHideCurrentManagedNavigationVariationWarning();\nvar managedTopNav = document.getElementById('" + managedTopNavRadioButton.ClientID + "').checked;\nif(managedTopNav)\n{\n    toggleStructuralNavControls(true);\n}\n}\nfunction enableStructuralNavControls()\n{\nshowHideCurrentManagedNavigationVariationWarning();\ntoggleStructuralNavControls(false);\n}\nfunction toggleStructuralNavControls(disableStructuralNav)\n{\nif(controlsToToggle != null)\n{\nfor(var i = 0; i < controlsToToggle.length; i++)\n{\nvar controlToToggle = document.getElementById(controlsToToggle[i]);\nif(controlToToggle != null)\n{\ncontrolToToggle.disabled = disableStructuralNav;\n}\n}\n}\nreturn false;\n}\n";
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AreaNavigationSettingsPage), ((Control)(object)this).ClientID + "_0", text3);
			}
			else
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AreaNavigationSettingsPage), ((Control)(object)this).ClientID + "_0", text3);
			}
			string text5 = "var control = document.getElementById('" + inheritTopNavRadioButton.ClientID + "');\nif (control)\n{\ncontrol.onclick = inheritGlobalChanged;\ncontrol = document.getElementById('" + uniqueTopNavRadioButton.ClientID + "');\ncontrol.onclick = inheritGlobalChanged;\n}\ndocument.getElementById('" + globalIncludeSubSites.ClientID + "').onclick = showSubSitesPagesChanged;\ndocument.getElementById('" + globalIncludePages.ClientID + "').onclick = showSubSitesPagesChanged;\ndocument.getElementById('" + currentIncludeSubSites.ClientID + "').onclick = showSubSitesPagesChanged;\ndocument.getElementById('" + currentIncludePages.ClientID + "').onclick = showSubSitesPagesChanged;\ndocument.getElementById('" + automaticSortingRadioButton.ClientID + "').onclick = sortingChanged;\ndocument.getElementById('" + automaticSortingMethodDropDown.ClientID + "').onchange = sortingChanged;\ndocument.getElementById('" + automaticPageSortingCheckBox.ClientID + "').onclick = sortingChanged;\ndocument.getElementById('" + manualSortingRadioButton.ClientID + "').onclick = sortingChanged;\ndocument.getElementById('" + ascendingRadioButton.ClientID + "').onclick = sortingChanged;\ndocument.getElementById('" + descendingRadioButton.ClientID + "').onclick = sortingChanged;\n";
			text5 += ScriptToToggleNavControls;
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
			{
				string text6 = text5;
				text5 = text6 + "document.getElementById('" + managedTopNavRadioButton.ClientID + "').onclick = onGlobalNavChange;\nshowHideGlobalManagedNavigationVariationWarning();\ndocument.getElementById('" + managedLeftNavRadioButton.ClientID + "').onclick = onCurrentNavChange;\nshowHideCurrentManagedNavigationVariationWarning();\ndocument.getElementById('" + inheritLeftNavRadioButton.ClientID + "').onclick = enableStructuralNavControls;\ndocument.getElementById('" + uniqueLeftNavRadioButton.ClientID + "').onclick = enableStructuralNavControls;\ndocument.getElementById('" + showSiblingsLeftNavRadioButton.ClientID + "').onclick = enableStructuralNavControls;\nupdateControlVisibility();\n";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AreaNavigationSettingsPage), ((Control)(object)this).ClientID + "_startup", text5);
			}
			else
			{
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AreaNavigationSettingsPage), ((Control)(object)this).ClientID + "_startup", text5);
			}
		}
	}

	private static void PopulateNavigationNodeDictionary(Dictionary<int, SPNavigationNode> dictionary, SPNavigationNodeCollection collection, int depth, int maxDepth)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		if (collection == null || depth > maxDepth)
		{
			return;
		}
		foreach (SPNavigationNode item in (SPBaseCollection)collection)
		{
			SPNavigationNode val = item;
			NodeTypes nodeTypes = NodeTypes.None;
			if (val.Properties.ContainsKey("NodeType"))
			{
				nodeTypes = (NodeTypes)Enum.Parse(typeof(NodeTypes), (string)val.Properties["NodeType"]);
			}
			if ((nodeTypes & NodeTypes.Default) != NodeTypes.None || nodeTypes == NodeTypes.None)
			{
				dictionary.Add(val.Id, val);
				if (nodeTypes == NodeTypes.Heading || nodeTypes == NodeTypes.None)
				{
					PopulateNavigationNodeDictionary(dictionary, val.Children, checked(depth + 1), maxDepth);
				}
			}
		}
	}

	protected void OKButton_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3539551u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Navigation settings saved.");
		SPContext context = SPContext.GetContext(HttpContext.Current);
		SPWeb web = context.Site.OpenWeb(context.Web.ServerRelativeUrl);
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		WebNavigationSettings webNavigationSettings = null;
		TaxonomySession taxonomySession = null;
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
		{
			webNavigationSettings = new WebNavigationSettings(web);
			taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(((UnsecuredLayoutsPageBase)this).Web);
			if (uniqueTopNavRadioButton.Checked)
			{
				webNavigationSettings.GlobalNavigation.Source = StandardNavigationSource.PortalProvider;
			}
			else if (managedTopNavRadioButton.Checked)
			{
				webNavigationSettings.GlobalNavigation.Source = StandardNavigationSource.TaxonomyProvider;
			}
			else
			{
				webNavigationSettings.GlobalNavigation.Source = StandardNavigationSource.InheritFromParentWeb;
			}
			publishingWeb.Navigation.GlobalIncludePages = globalIncludePages.Checked;
			publishingWeb.Navigation.GlobalIncludeSubSites = globalIncludeSubSites.Checked;
			if (int.TryParse(globalDynamicChildLimit.Value, NumberStyles.Integer, CultureInfo.CurrentUICulture, out var result))
			{
				publishingWeb.Navigation.GlobalDynamicChildLimit = result;
			}
			if (uniqueLeftNavRadioButton.Checked)
			{
				webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.PortalProvider;
				publishingWeb.Navigation.ShowSiblings = false;
			}
			else if (showSiblingsLeftNavRadioButton.Checked)
			{
				webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.PortalProvider;
				publishingWeb.Navigation.ShowSiblings = true;
			}
			else if (managedLeftNavRadioButton.Checked)
			{
				webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.TaxonomyProvider;
			}
			else
			{
				webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.InheritFromParentWeb;
			}
			publishingWeb.Navigation.CurrentIncludePages = currentIncludePages.Checked;
			publishingWeb.Navigation.CurrentIncludeSubSites = currentIncludeSubSites.Checked;
			if (int.TryParse(currentDynamicChildLimit.Value, NumberStyles.Integer, CultureInfo.CurrentUICulture, out var result2))
			{
				publishingWeb.Navigation.CurrentDynamicChildLimit = result2;
			}
			if ((webNavigationSettings.GlobalNavigation.Source == StandardNavigationSource.TaxonomyProvider || webNavigationSettings.CurrentNavigation.Source == StandardNavigationSource.TaxonomyProvider) && !(managedTaxonomyItemPicker.GetSelectedObject(taxonomySession) is TermSet))
			{
				overallValidation.IsValid = false;
				overallValidation.ErrorMessage = Resources.GetString("NavigationNoTermSetWasSelected");
				return;
			}
			webNavigationSettings.GlobalNavigation.TermStoreId = managedTaxonomyItemPicker.TermStoreId;
			webNavigationSettings.GlobalNavigation.TermSetId = managedTaxonomyItemPicker.TermSetId;
			webNavigationSettings.CurrentNavigation.TermStoreId = managedTaxonomyItemPicker.TermStoreId;
			webNavigationSettings.CurrentNavigation.TermSetId = managedTaxonomyItemPicker.TermSetId;
			webNavigationSettings.AddNewPagesToNavigation = newPageNavItemCheckBox.Checked;
			webNavigationSettings.CreateFriendlyUrlsForNewPages = newPageFriendlyUrlCheckBox.Checked;
		}
		else
		{
			publishingWeb.Navigation.InheritGlobal = inheritTopNavRadioButton.Checked;
			publishingWeb.Navigation.GlobalIncludePages = globalIncludePages.Checked;
			publishingWeb.Navigation.GlobalIncludeSubSites = globalIncludeSubSites.Checked;
			if (int.TryParse(globalDynamicChildLimit.Value, NumberStyles.Integer, CultureInfo.CurrentUICulture, out var result3))
			{
				publishingWeb.Navigation.GlobalDynamicChildLimit = result3;
			}
			publishingWeb.Navigation.InheritCurrent = inheritLeftNavRadioButton.Checked;
			publishingWeb.Navigation.ShowSiblings = showSiblingsLeftNavRadioButton.Checked;
			publishingWeb.Navigation.CurrentIncludePages = currentIncludePages.Checked;
			publishingWeb.Navigation.CurrentIncludeSubSites = currentIncludeSubSites.Checked;
			if (int.TryParse(currentDynamicChildLimit.Value, NumberStyles.Integer, CultureInfo.CurrentUICulture, out var result4))
			{
				publishingWeb.Navigation.CurrentDynamicChildLimit = result4;
			}
		}
		publishingWeb.Navigation.OrderingMethod = GetOrderingMethodFromUI();
		if (publishingWeb.Navigation.OrderingMethod != OrderingMethod.Manual)
		{
			publishingWeb.Navigation.AutomaticSortingMethod = GetAutomaticSortingMethodFromUI();
			publishingWeb.Navigation.SortAscending = ascendingRadioButton.Checked;
		}
		CommonUtilities.SetBooleanProperty(publishingWeb.Web.AllProperties, "__DisplayShowHideRibbonActionId", displayShowHideRibbonActionRadioButtonOptionYes.Checked);
		string text = ((Page)(object)this).Request.Form["nodes"];
		checked
		{
			if (!string.IsNullOrEmpty(text) && text != "clean")
			{
				SimpleTree simpleTree = HierarchicalListBox.DeserializeNodes(((Page)(object)this).Request.Form["nodes"]);
				string[] parents = simpleTree.GetParents();
				string[][][] children = simpleTree.GetChildren();
				Dictionary<int, SPNavigationNode> dictionary = new Dictionary<int, SPNavigationNode>();
				SPNavigationNodeCollection val = null;
				if (!publishingWeb.Navigation.InheritGlobal)
				{
					val = publishingWeb.Navigation.GlobalNavigationNodes;
					if (val != null)
					{
						PopulateNavigationNodeDictionary(dictionary, val, 0, 1);
					}
					else
					{
						ULS.SendTraceTag(947155761u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unable to retrieve TopNavigationBar SPNavigationNodeCollection from Web at: {0}. The SPNavigation store is likely corrupt.", publishingWeb.Url);
					}
				}
				val = publishingWeb.Navigation.CurrentNavigationNodes;
				if (val != null)
				{
					PopulateNavigationNodeDictionary(dictionary, val, 0, 1);
				}
				else
				{
					LogMissingQuickLaunchNodeCollection(publishingWeb.Url);
				}
				bool? flag = null;
				int num = 0;
				int num2 = 0;
				for (num = 0; num < parents.Length; num++)
				{
					if (string.Compare(parents[num], "Root", StringComparison.Ordinal) == 0)
					{
						continue;
					}
					if (string.Compare(parents[num], "GlobalNav", StringComparison.Ordinal) == 0)
					{
						val = publishingWeb.Navigation.GlobalNavigationNodes;
						flag = true;
					}
					else if (string.Compare(parents[num], "CurrentNav", StringComparison.Ordinal) == 0)
					{
						val = publishingWeb.Navigation.CurrentNavigationNodes;
						flag = false;
					}
					else
					{
						string[] array = parents[num].Split(',');
						int num3 = int.Parse(array[1], CultureInfo.InvariantCulture);
						val = publishingWeb.Web.Navigation.GetNodeById(num3).Children;
					}
					if (val == null || !flag.HasValue)
					{
						continue;
					}
					string[][] array2 = children[num];
					foreach (string[] array3 in array2)
					{
						string[] array4 = array3[0].Split(',');
						Guid guid = new Guid(array4[0]);
						int nodeId = int.Parse(array4[1], CultureInfo.InvariantCulture);
						string[] array5 = array3[4].Split('_');
						NodeTypes nodeTypes = ((array5.Length != 2) ? ((NodeTypes)Enum.Parse(typeof(NodeTypes), array5[0])) : ((NodeTypes)Enum.Parse(typeof(NodeTypes), array5[1])));
						string audience = array3[7].Replace("\r\n", "\n");
						SPNavigationNode val2 = SPNavigationSiteMapNode.HandleJavaScriptNavigationNode(guid, nodeId, array3[1], array3[2], array3[3], nodeTypes, array3[6], audience, val, dictionary);
						for (int i = num + 1; i < parents.Length; i++)
						{
							if (string.Compare(parents[i], array3[0], StringComparison.Ordinal) == 0)
							{
								parents[i] = Guid.Empty.ToString() + "," + val2.Id.ToString(CultureInfo.InvariantCulture);
								break;
							}
						}
						if ((nodeTypes & (NodeTypes.Area | NodeTypes.Page)) > NodeTypes.None)
						{
							if (string.Compare(array3[5], "hidden", StringComparison.Ordinal) == 0)
							{
								publishingWeb.Navigation.ExcludeFromNavigation(flag.Value, guid);
							}
							else
							{
								publishingWeb.Navigation.IncludeInNavigation(flag.Value, guid);
							}
						}
					}
				}
				foreach (SPNavigationNode value in dictionary.Values)
				{
					SPNavigationNode nodeById = value.Navigation.GetNodeById(value.Id);
					if (nodeById != null)
					{
						nodeById.Delete();
					}
				}
			}
			else
			{
				SPNavigationNodeCollection currentNavigationNodes = publishingWeb.Navigation.CurrentNavigationNodes;
				if (currentNavigationNodes != null)
				{
					currentNavigationNodes.Parent.Update();
				}
				else
				{
					LogMissingQuickLaunchNodeCollection(publishingWeb.Url);
				}
			}
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
			{
				try
				{
					publishingWeb.Web.Update();
					webNavigationSettings.Update(taxonomySession);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(824907u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Error saving WebNavigationSettings: " + ex.Message);
					overallValidation.IsValid = false;
					overallValidation.ErrorMessage = ex.Message;
					return;
				}
				LogStatus(publishingWeb, webNavigationSettings, displayShowHideRibbonActionRadioButtonOptionYes);
				if (((Control)(object)this).Page.IsValid)
				{
					RedirectToFinishUrl((SPRedirectFlags)0);
				}
			}
			else
			{
				publishingWeb.Web.Update();
				LogStatus(publishingWeb, webNavigationSettings, displayShowHideRibbonActionRadioButtonOptionYes);
				RedirectToFinishUrl((SPRedirectFlags)0);
			}
		}
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3539552u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Cancel Edit navigation settings.");
		RedirectToCancelUrl();
	}

	public void CreateTermSetButton_Click(object sender, EventArgs e)
	{
		managedCreateTermSetLabel.CssClass = "";
		managedCreateTermSetLabel.Text = "";
		try
		{
			TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(((UnsecuredLayoutsPageBase)this).Web);
			TermStore defaultSiteCollectionTermStore = taxonomySession.DefaultSiteCollectionTermStore;
			if (defaultSiteCollectionTermStore == null)
			{
				throw new InvalidOperationException(Resources.GetString("NavigationMissingDefaultSiteCollectionTermStore"));
			}
			if (!defaultSiteCollectionTermStore.IsOnline)
			{
				throw new InvalidOperationException(Resources.GetString("TaxonomyNavMetadataServiceOfflineTerse"));
			}
			defaultSiteCollectionTermStore.WorkingLanguage = TaxonomyNavigation.GetNavigationLcidForWeb(((UnsecuredLayoutsPageBase)this).Web);
			Group siteCollectionGroup = defaultSiteCollectionTermStore.GetSiteCollectionGroup(((UnsecuredLayoutsPageBase)this).Site, createIfMissing: true);
			if (siteCollectionGroup == null)
			{
				throw new InvalidOperationException(Resources.GetString("NavigationSiteCollectionGroupFailed"));
			}
			string text = TaxonomyItem.NormalizeName(Resources.GetFormattedString("NavigationCreateTermSetFormat", ((UnsecuredLayoutsPageBase)this).Web.Title).Trim());
			HashSet<string> hashSet = new HashSet<string>(siteCollectionGroup.TermSets.Select((TermSet ts) => ts.Name));
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(defaultSiteCollectionTermStore.WorkingLanguage);
			string text2 = text;
			for (int num = 2; num < 10000; num = checked(num + 1))
			{
				if (!hashSet.Contains(text2))
				{
					break;
				}
				text2 = Resources.GetFormattedString("NavigationFormatForAmbiguousTermSetName", text, num.ToString(cultureInfo));
			}
			TermSet termSet = siteCollectionGroup.CreateTermSet(text2);
			NavigationTermSet asResolvedByView = NavigationTermSet.GetAsResolvedByView(termSet, NavigationTermSetView.Empty);
			asResolvedByView.IsNavigationTermSet = true;
			defaultSiteCollectionTermStore.CommitAll();
			managedCreateTermSetLabel.Text = Resources.GetFormattedString("NavigationCreateTermSetSuccess", SPHttpUtility.HtmlEncode(text2));
			managedCreateTermSetLabel.CssClass = "ms-ContentAccent3-fontColor ms-italic";
			managedTaxonomyItemPicker.TermStoreId = defaultSiteCollectionTermStore.Id;
			managedTaxonomyItemPicker.TermSetId = termSet.Id;
			managedTaxonomyItemPicker.TermId = Guid.Empty;
		}
		catch (Exception ex)
		{
			managedCreateTermSetLabel.Text = Resources.GetFormattedString("NavigationCreateTermSetError", SPHttpUtility.HtmlEncode(ex.Message));
			managedCreateTermSetLabel.CssClass = "ms-error";
		}
	}

	private static void LogMissingQuickLaunchNodeCollection(string url)
	{
		ULS.SendTraceTag(947155762u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unable to retrieve QuickLaunch SPNavigationNodeCollection from Web at: {0}. The SPNavigation store is likely corrupt.", url);
	}

	private static void LogStatus(PublishingWeb area, WebNavigationSettings webNavigationSettings, RadioButton displayRibbonAction)
	{
		StringBuilder stringBuilder = new StringBuilder("Navigation settings saved-end #");
		bool isFirst = false;
		if (webNavigationSettings != null)
		{
			AddToLogMessage(stringBuilder, "AddNewPagesToNavigation", webNavigationSettings.AddNewPagesToNavigation, ref isFirst);
			AddToLogMessage(stringBuilder, "CreateFriendlyUrlsForNewPages", webNavigationSettings.CreateFriendlyUrlsForNewPages, ref isFirst);
		}
		if (area != null && area.Navigation != null)
		{
			AddToLogMessage(stringBuilder, "GlobalDynamicChildLimit", area.Navigation.GlobalDynamicChildLimit, ref isFirst);
			AddToLogMessage(stringBuilder, "OrderingMethod", area.Navigation.OrderingMethod, ref isFirst);
		}
		if (displayRibbonAction != null)
		{
			AddToLogMessage(stringBuilder, "ShowHideRibbonAction", displayRibbonAction.Checked, ref isFirst);
		}
		ULS.SendTraceTag(3539553u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, stringBuilder.ToString());
	}

	private static void AddToLogMessage(StringBuilder logBuilder, string name, object value, ref bool isFirst)
	{
		if (!isFirst)
		{
			logBuilder.Append(",");
		}
		isFirst = false;
		logBuilder.Append(name).Append(":").Append(value);
	}
}
