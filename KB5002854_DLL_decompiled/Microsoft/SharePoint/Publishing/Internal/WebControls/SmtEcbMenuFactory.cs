using System;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtEcbMenuFactory
{
	private SmtEcbMenuFactory()
	{
	}

	internal static SmtEcbMenu CreateSmtEcbMenu(Control ownerTreeView, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent, string menuPrefix)
	{
		//IL_011e: Expected O, but got Unknown
		SmtEcbMenu smtEcbMenu = null;
		switch (treeViewObject.Type)
		{
		case "SPWeb":
			smtEcbMenu = new SmtWebEcbMenu(ownerTreeView, smtPageControl, treeViewObject, treeViewObjectParent, menuPrefix);
			smtEcbMenu.SetupMenuItems();
			break;
		case "Area":
			smtEcbMenu = new SmtWebEcbMenu(ownerTreeView, smtPageControl, treeViewObject, treeViewObjectParent, menuPrefix);
			smtEcbMenu.SetupMenuItems();
			break;
		case "SPList":
			smtEcbMenu = new SmtListEcbMenu(ownerTreeView, smtPageControl, treeViewObject, treeViewObjectParent, menuPrefix);
			smtEcbMenu.SetupMenuItems();
			break;
		case "SPFolder":
			try
			{
				SPFolder folder = treeViewObject.Folder;
				if (folder != null && folder.Exists)
				{
					SPList list;
					if (folder.Item != null)
					{
						smtEcbMenu = new SmtFolderEcbMenu(ownerTreeView, smtPageControl, treeViewObject, treeViewObjectParent, menuPrefix);
						smtEcbMenu.SetupMenuItems();
					}
					else if (CommonUtilities.TryGetListByUrl(folder.ParentWeb, folder.Url, out list))
					{
						ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(list);
						smtEcbMenu = new SmtListEcbMenu(ownerTreeView, smtPageControl, objectSerializer, ObjectSerializer.GetObjectSerializer(objectSerializer.Parent), menuPrefix);
						smtEcbMenu.SetupMenuItems();
					}
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(926442350u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtEcbMenuFactory.CreateSmtEcbMenu - SPException thrown because Folder Object has no Item: {0}", ((Exception)(object)ex2).Message);
				smtEcbMenu = null;
			}
			break;
		case "SPListItem":
			smtEcbMenu = new SmtListItemEcbMenu(ownerTreeView, smtPageControl, treeViewObject, treeViewObjectParent, menuPrefix);
			smtEcbMenu.SetupMenuItems();
			break;
		case "SPFile":
			smtEcbMenu = new SmtFileEcbMenu(ownerTreeView, smtPageControl, treeViewObject, treeViewObjectParent, menuPrefix);
			smtEcbMenu.SetupMenuItems();
			break;
		}
		if (smtEcbMenu != null)
		{
			string text = (((Menu)smtEcbMenu).ClientIdOverride = CommonUtilities.GetUniqueControlId("EcbEnabledTreeNode"));
			((Menu)smtEcbMenu).AlignmentElementOverrideClientId = text + "_t";
			((Menu)smtEcbMenu).Template.UseShortId = false;
		}
		return smtEcbMenu;
	}
}
