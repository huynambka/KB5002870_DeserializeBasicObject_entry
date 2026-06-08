using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtFolderEcbMenu : SmtEcbMenu
{
	private const string FolderMenuTemplate = "FolderMenuTemplate";

	private const string FolderDisplayPropertiesUrl = "FolderDisplayPropertiesUrl";

	private const string FolderNewFolderUrl = "FolderNewFolderUrl";

	private const string FolderNewItemUrl = "FolderNewItemUrl";

	private const string FolderNewPageUrl = "FolderNewPageUrl";

	private const string FolderEditPropertiesUrl = "FolderEditPropertiesUrl";

	private const string FolderManagePermsUrl = "FolderManagePermsUrl";

	private const string FolderVersionHistoryUrl = "FolderVersionHistoryUrl";

	internal SmtFolderEcbMenu(Control ownerControl, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent, string menuPrefix)
		: base(ownerControl, smtPageControl, treeViewObject, treeViewObjectParent)
	{
		((Menu)this).TemplateId = menuPrefix + "FolderMenuTemplate";
	}

	protected override void setupTypeSpecificMenu()
	{
		//IL_024c: Expected O, but got Unknown
		if (!treeViewObject.DoesObjectExist)
		{
			return;
		}
		base.setupTypeSpecificMenu();
		SPFolder folder = treeViewObject.Folder;
		StringBuilder stringBuilder = new StringBuilder("OLFolderCheckIn,OLFolderCheckOut,OLFolderUndoCheckOut,OLFolderPublish,OLFolderUnPublish,OLFolderSubmitApproval");
		stringBuilder.Append(",");
		try
		{
			if (folder.Exists && (folder.Item != null || folder.ContainingDocumentLibrary != Guid.Empty))
			{
				SPListItem item = folder.Item;
				if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)2))
				{
					stringBuilder.Append("OLFolderNewFolder,OLFolderNewItem,OLFolderNewPage,");
				}
				else
				{
					((Menu)this).TokenNamesAndValues.Add("FolderNewFolderUrl", SmtUrlGenerator.GetFolderNewFolderLink(folder));
					if (SmtUrlGenerator.IsPagesFolder(folder))
					{
						stringBuilder.Append("OLFolderNewItem,");
						((Menu)this).TokenNamesAndValues.Add("FolderNewPageUrl", SmtUrlGenerator.GetFolderNewPublishingPageLink(folder, folder.ParentWeb.ServerRelativeUrl));
					}
					else
					{
						stringBuilder.Append("OLFolderNewPage,");
						((Menu)this).TokenNamesAndValues.Add("FolderNewItemUrl", SmtUrlGenerator.GetFolderNewItemLink(folder));
					}
				}
				if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)8))
				{
					stringBuilder.Append("OLFolderDelete,");
				}
				if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)33554432))
				{
					stringBuilder.Append("OLFolderManagePerms,");
				}
				else
				{
					string listItemManagePermsLink = SmtUrlGenerator.GetListItemManagePermsLink(folder.Item);
					if (!string.IsNullOrEmpty(listItemManagePermsLink))
					{
						((Menu)this).TokenNamesAndValues.Add("FolderManagePermsUrl", listItemManagePermsLink);
					}
				}
				if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)64))
				{
					stringBuilder.Append("OLFolderVersionHistory,");
				}
				else
				{
					string listItemVersionsPageLink = SmtUrlGenerator.GetListItemVersionsPageLink(folder.Item);
					if (!string.IsNullOrEmpty(listItemVersionsPageLink))
					{
						((Menu)this).TokenNamesAndValues.Add("FolderVersionHistoryUrl", listItemVersionsPageLink);
					}
				}
				if (!item.ParentList.EnableModeration || !((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)16))
				{
					stringBuilder.Append("OLFolderSubmitApproval,OLFolderApprove,OLFolderDeny");
					stringBuilder.Append(",");
				}
				((Menu)this).TokenNamesAndValues.Add("FolderEditPropertiesUrl", SmtUrlGenerator.GetFolderPropertiesLink(folder, readOnlyView: false));
				((Menu)this).TokenNamesAndValues.Add("FolderDisplayPropertiesUrl", SmtUrlGenerator.GetFolderPropertiesLink(folder, readOnlyView: true));
				if (stringBuilder.Length > 0)
				{
					string text = stringBuilder.ToString().Trim();
					int length = (text.EndsWith(",", StringComparison.OrdinalIgnoreCase) ? text.LastIndexOf(",", StringComparison.OrdinalIgnoreCase) : text.Length);
					string hiddenMenuItemIds = text.Substring(0, length);
					((Menu)this).HiddenMenuItemIds = hiddenMenuItemIds;
				}
			}
			else
			{
				((Menu)this).HiddenMenuItemIds = "OLFolderCheckIn,OLFolderCheckOut,OLFolderUndoCheckOut,OLFolderPublish,OLFolderUnPublish,OLFolderSubmitApproval,OLFolderApprove,OLFolderDeny,OLFolderManagePerms,OLFolderVersionHistory";
				((WebControl)(object)this).Enabled = false;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(913799032u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtFolderEcbMenu has a folder {0} with no item property - threw SPException {1}", folder.Name, ((Exception)(object)ex2).Message);
			((Menu)this).HiddenMenuItemIds = "OLFolderCheckIn,OLFolderCheckOut,OLFolderUndoCheckOut,OLFolderPublish,OLFolderUnPublish,OLFolderSubmitApproval,OLFolderApprove,OLFolderDeny,OLFolderManagePerms,OLFolderVersionHistory";
			((WebControl)(object)this).Enabled = false;
		}
	}
}
