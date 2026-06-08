using System;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtListEcbMenu : SmtEcbMenu
{
	private const string ListMenuTemplate = "ListMenuTemplate";

	private const string ListNewItemUrl = "ListNewItemUrl";

	private const string ListPropertiesUrl = "ListPropertiesUrl";

	private const string ListNewFolderUrl = "ListNewFolderUrl";

	private const string ListNewPageUrl = "ListNewPageUrl";

	private const string ListNewVariationUrl = "ListNewVariationUrl";

	private const string VariationsPageBase = "VariationsPageBase";

	internal SmtListEcbMenu(Control ownerControl, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent, string menuPrefix)
		: base(ownerControl, smtPageControl, treeViewObject, treeViewObjectParent)
	{
		((Menu)this).TemplateId = menuPrefix + "ListMenuTemplate";
	}

	protected override void setupTypeSpecificMenu()
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		if (!treeViewObject.DoesObjectExist)
		{
			return;
		}
		base.setupTypeSpecificMenu();
		string webServerRelativeUrl = treeViewObject.WebServerRelativeUrl;
		StringBuilder stringBuilder = new StringBuilder();
		ICachedList cachedListFromObjectSerializer = SmtUrlGenerator.GetCachedListFromObjectSerializer(treeViewObject);
		if (cachedListFromObjectSerializer == null)
		{
			return;
		}
		ICachedArea cachedArea = cachedListFromObjectSerializer.Parent as ICachedArea;
		if (cachedArea.PagesListId == cachedListFromObjectSerializer.UniqueId)
		{
			((Menu)this).TokenNamesAndValues.Add("ListNewItemUrl", SmtUrlGenerator.GetCreatePublishingWebNewPageLink(webServerRelativeUrl));
		}
		else
		{
			string listNewItemLink = SmtUrlGenerator.GetListNewItemLink(treeViewObject);
			((Menu)this).TokenNamesAndValues.Add("ListNewItemUrl", listNewItemLink);
			if (listNewItemLink.Contains(SmtUrlGenerator.UploadPageRelativeUrl))
			{
				((Menu)this).TokenNamesAndValues.Remove("SourceParam");
				((Menu)this).TokenNamesAndValues.Add("SourceParam", sourceAbsoluteParam);
			}
		}
		((Menu)this).TokenNamesAndValues.Add("ListPropertiesUrl", SmtUrlGenerator.GetListPropertiesLink(cachedListFromObjectSerializer));
		((Menu)this).TokenNamesAndValues.Add("ListNewFolderUrl", SmtUrlGenerator.GetListNewFolderLink(treeViewObject));
		((Menu)this).TokenNamesAndValues.Add("ListNewPageUrl", SmtUrlGenerator.GetCreatePublishingWebNewPageLink(webServerRelativeUrl));
		((Menu)this).TokenNamesAndValues.Add("ListNewVariationUrl", SmtUrlGenerator.GetCreateListVariationLink(treeViewObject.Web));
		((Menu)this).TokenNamesAndValues.Add("VariationsPageBase", "VariationsPageBase=" + treeViewObject.Id);
		if (!cachedListFromObjectSerializer.UserHasRights(SPContext.Current.Web, (SPBasePermissions)2))
		{
			stringBuilder.Append("OLListNewFolder,OLListNewItem,OLListNewPage,");
		}
		else
		{
			if (cachedArea.PagesListId != cachedListFromObjectSerializer.UniqueId)
			{
				stringBuilder.Append("OLListNewPage,");
			}
			else
			{
				stringBuilder.Append("OLListNewItem,");
			}
			if (!cachedListFromObjectSerializer.EnableFolderCreation)
			{
				stringBuilder.Append("OLListNewFolder,");
			}
		}
		if (!treeViewObject.DeleteAllowed(checkPermissions: true))
		{
			stringBuilder.Append("OLListDelete,");
		}
		if (SPContext.Current.Site.CompatibilityLevel >= 15 && (!cachedArea.IsMarkedAsInVariationSourceHierarchy || !MultiLingualResourceList.IsValidResourceList(cachedListFromObjectSerializer.BaseType, cachedListFromObjectSerializer.ListTemplateType)))
		{
			stringBuilder.Append("OLListNewVar,");
		}
		if (stringBuilder.Length > 0)
		{
			string text = stringBuilder.ToString().Trim();
			int length = (text.EndsWith(",", StringComparison.OrdinalIgnoreCase) ? text.LastIndexOf(",", StringComparison.OrdinalIgnoreCase) : text.Length);
			string hiddenMenuItemIds = text.Substring(0, length);
			((Menu)this).HiddenMenuItemIds = hiddenMenuItemIds;
		}
	}
}
