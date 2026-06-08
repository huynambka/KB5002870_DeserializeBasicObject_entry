using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeleteMultipleItemPage : LayoutsPageBase
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	private void DeleteListItemsAccordingToIds(SPDocumentLibrary list, string[] ids)
	{
		List<int> list2 = new List<int>();
		for (int i = 0; i < ids.Length; i++)
		{
			try
			{
				int item = (int)uint.Parse(ids[i]);
				list2.Add(item);
			}
			catch (FormatException)
			{
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		bool recycleBinEnabled = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.RecycleBinEnabled;
		foreach (int item2 in list2)
		{
			try
			{
				SPListItem itemById = ((SPList)list).GetItemById(item2);
				if (recycleBinEnabled)
				{
					itemById.Recycle();
				}
				else
				{
					((SPItem)itemById).Delete();
				}
			}
			catch (SPException)
			{
			}
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		Guid guid = ((!SPRequestParameterUtility.HasParameter(((Page)this).Request, "List")) ? SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "ListId") : SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "List"));
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SelectedIds");
		SPDocumentLibrary val = null;
		try
		{
			SPList obj = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid];
			val = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
		}
		catch (ArgumentException)
		{
		}
		if (val == null)
		{
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		DeleteListItemsAccordingToIds(val, value.Split(';'));
		SPUtility.Redirect(((SPList)val).DefaultViewUrl, (SPRedirectFlags)17, ((Control)(object)this).Context);
	}
}
