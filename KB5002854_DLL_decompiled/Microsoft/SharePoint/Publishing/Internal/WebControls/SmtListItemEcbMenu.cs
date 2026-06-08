using System;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtListItemEcbMenu : SmtEcbMenu
{
	private const string ListItemMenuTemplate = "ListItemMenuTemplate";

	private const string ListItemDisplayPropertiesUrl = "ListItemDisplayPropertiesUrl";

	private const string ListItemEditPropertiesUrl = "ListItemEditPropertiesUrl";

	private const string ListItemPageSettingsUrl = "ListItemPageSettingsUrl";

	private const string ListItemNewPageUrl = "ListItemNewPageUrl";

	private const string ListItemManagePermsUrl = "ListItemManagePermsUrl";

	private const string ListItemVersionHistoryUrl = "ListItemVersionHistoryUrl";

	private const string VariationsPageBase = "VariationsPageBase";

	private const string Source = "Source";

	private const string CancelSourceParam = "CancelSourceParam";

	private const string CopyMoveErrorFlag = "CopyMoveErrorFlag";

	private const string RootFolder = "RootFolder";

	internal SmtListItemEcbMenu(Control ownerControl, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent, string menuPrefix)
		: base(ownerControl, smtPageControl, treeViewObject, treeViewObjectParent)
	{
		((Menu)this).TemplateId = menuPrefix + "ListItemMenuTemplate";
	}

	protected override void setupTypeSpecificMenu()
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Invalid comparison between Unknown and I4
		base.setupTypeSpecificMenu();
		string text = "false";
		SPListItem listItem = treeViewObject.ListItem;
		SPList parentList = listItem.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		string serverRelativeUrl = parentWeb.ServerRelativeUrl;
		string pageUrl = CommonUtilities.ConcatUrls(serverRelativeUrl, listItem.Url);
		string text2 = SPHttpUtility.UrlKeyValueEncode(PublishingPage.getServerRelativeFolderUrlFromServerRelativePageUrl(pageUrl));
		text = ((treeViewObject.FileCheckedOutBy != null) ? "true" : "false");
		StringBuilder stringBuilder = new StringBuilder();
		((Menu)this).TokenNamesAndValues.Add("ListItemEditPropertiesUrl", SmtUrlGenerator.GetListItemPropertiesLink(listItem));
		((Menu)this).TokenNamesAndValues.Add("ListItemPageSettingsUrl", SmtUrlGenerator.GetListItemPropertiesLink(listItem));
		((Menu)this).TokenNamesAndValues.Add("Source", SmtUrlGenerator.GetRedirectUrlLink());
		string value = SPHttpUtility.HtmlUrlAttributeEncode(SmtUrlGenerator.GetCreatePublishingWebNewPageLink(serverRelativeUrl));
		((Menu)this).TokenNamesAndValues.Add("ListItemNewPageUrl", value);
		((Menu)this).TokenNamesAndValues.Add("ListItemManagePermsUrl", SmtUrlGenerator.GetListItemManagePermsLink(listItem));
		((Menu)this).TokenNamesAndValues.Add("ListItemVersionHistoryUrl", SmtUrlGenerator.GetListItemVersionsPageLink(listItem));
		((Menu)this).TokenNamesAndValues.Add("VariationsPageBase", "VariationsPageBase=" + treeViewObject.Id);
		((Menu)this).TokenNamesAndValues.Add("ListItemDisplayPropertiesUrl", SmtUrlGenerator.GetListItemPropertiesLink(listItem, readOnlyView: true));
		((Menu)this).TokenNamesAndValues.Add("CopyMoveErrorFlag", text);
		((Menu)this).TokenNamesAndValues.Add("RootFolder", "RootFolder=" + text2);
		if (smtPageControl is SMObjectList { Purpose: "ViewRelated" } || (int)parentList.BaseTemplate != 101)
		{
			stringBuilder.Append("OLListItemViewRelated,");
		}
		if (!SmtUrlGenerator.IsPagesList(parentList))
		{
			stringBuilder.Append("OLItemNewVariationsPage,");
			stringBuilder.Append("OLListItemPageSettings,");
		}
		else
		{
			stringBuilder.Append("OLListItemEditProperties,");
			if (parentWeb != null && PublishingWeb.IsPublishingWeb(parentWeb))
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(parentWeb);
				if (!publishingWeb.IsMarkedAsInVariationSourceHierarchy)
				{
					stringBuilder.Append("OLItemNewVariationsPage,");
				}
			}
		}
		if (!((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)4))
		{
			stringBuilder.Append("OLListItemEditProperties,");
		}
		else if (listItem.ParentList.ForceCheckout && !treeViewObject.IsCheckedOut)
		{
			stringBuilder.Append("OLListItemEditProperties,");
		}
		if (!((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)1))
		{
			stringBuilder.Append("OLListItemViewProperties,");
		}
		if (!treeViewObject.DeleteAllowed(checkPermissions: true))
		{
			stringBuilder.Append("OLListItemDelete,OLListItemMove,");
		}
		if (!((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)33554432))
		{
			stringBuilder.Append("OLListItemManagePerms,");
		}
		string text3 = SmtEcbMenu.TrimEcbMenuDocumentOperations(treeViewObject.ListItem.File);
		if (!string.IsNullOrEmpty(text3))
		{
			stringBuilder.Append(text3);
			if (text3.LastIndexOf(",", StringComparison.OrdinalIgnoreCase) != checked(text3.Length - 1))
			{
				stringBuilder.Append(",");
			}
		}
		if (treeViewObject.IsCheckedOut || !treeViewObject.HasCheckedInVersions)
		{
			stringBuilder.Append("OLListItemCopy,OLListItemMove,");
		}
		else if (!((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)1174863872))
		{
			stringBuilder.Append("OLListItemMove,");
		}
		if (stringBuilder.Length > 0)
		{
			string text4 = stringBuilder.ToString().Trim();
			int length = (text4.EndsWith(",", StringComparison.OrdinalIgnoreCase) ? text4.LastIndexOf(",", StringComparison.OrdinalIgnoreCase) : text4.Length);
			string hiddenMenuItemIds = text4.Substring(0, length);
			((Menu)this).HiddenMenuItemIds = hiddenMenuItemIds;
		}
	}
}
