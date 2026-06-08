using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UniqPerm : CBaseAclPage
{
	private const int MAX_ITEM_TO_RETURN = 100;

	private const int MAX_ITEM_TO_RETURN_LARGE_LIST = 50;

	protected const string colSecObjName = "Name";

	protected const string colSecObjUrl = "ViewUrl";

	protected const string colSecObjImgUrl = "ImgUrl";

	protected const string colSecObjMngUrl = "PermManageUrl";

	protected const string colSecObjMngName = "PermManageName";

	protected const int InvalidItemId = 0;

	protected Literal litPageTitle;

	protected Label lbPageTitleInTitleArea;

	protected Label lbUniqueListsTitle;

	protected Label lbUniqueItemListsTitle;

	protected Label lbNoUniqueLists;

	protected Label lbNoUniqueItemLists;

	protected HtmlTableRow trUniqueItemListsTitle;

	protected HtmlTableRow trUniqueListsTitle;

	protected SPGridView rptrUniqueLists;

	protected SPGridView rptrUniqueItemLists;

	protected override void InitPage()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!Securable.DoesUserHavePermissions((SPBasePermissions)33554432))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		string text = string.Empty;
		if (Securable is SPWeb)
		{
			ShowUniqueLists();
			text = ((SPWeb)Securable).Title;
		}
		else if (Securable is SPList)
		{
			ShowUniqueItemsInList();
			text = ((SPList)Securable).Title;
		}
		litPageTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_exceptpagetitle", new object[0]) + text);
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			lbPageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_exceptpagetitle", new object[0]) + text);
		}
	}

	private void ShowUniqueLists()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		if (!(Securable is SPWeb))
		{
			throw new InvalidOperationException();
		}
		uint num = 0u;
		uint num2 = 0u;
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		FillColumns(dataTable);
		FillColumns(dataTable2);
		SPListCollection val = new SPListCollection((SPWeb)Securable, true);
		foreach (SPList item in (SPBaseCollection)val)
		{
			SPList val2 = item;
			if ((int)val2.BaseTemplate != 111 && (int)val2.BaseTemplate != 113 && (int)val2.BaseTemplate != 114 && (int)val2.BaseTemplate != 121 && (int)val2.BaseTemplate != 112 && (int)val2.BaseTemplate != 116 && !val2.Hidden)
			{
				if (((SPSecurableObject)val2).HasUniqueRoleAssignments)
				{
					num++;
					AddUniqueListToDT(val2, dataTable);
				}
				else if (!((SPSecurableObject)val2).HasUniqueRoleAssignments && val2.HasUniqueScopes)
				{
					num2++;
					AddUniqueListToDT(val2, dataTable2);
				}
			}
		}
		if (num != 0)
		{
			dataTable.DefaultView.Sort = "Name ASC";
			((BaseDataBoundControl)(object)rptrUniqueLists).DataSource = dataTable;
			((Control)(object)rptrUniqueLists).DataBind();
			((Control)(object)rptrUniqueLists).Visible = true;
			lbNoUniqueLists.Visible = false;
			trUniqueListsTitle.Visible = true;
			lbUniqueListsTitle.Visible = true;
		}
		else
		{
			((Control)(object)rptrUniqueLists).Visible = false;
			trUniqueListsTitle.Visible = false;
			lbUniqueListsTitle.Visible = false;
			lbNoUniqueLists.Visible = false;
		}
		if (num2 != 0)
		{
			dataTable2.DefaultView.Sort = "Name ASC";
			((BaseDataBoundControl)(object)rptrUniqueItemLists).DataSource = dataTable2;
			((Control)(object)rptrUniqueItemLists).DataBind();
			((Control)(object)rptrUniqueItemLists).Visible = true;
			lbNoUniqueItemLists.Visible = false;
			trUniqueItemListsTitle.Visible = true;
			lbUniqueItemListsTitle.Visible = true;
		}
		else
		{
			((Control)(object)rptrUniqueItemLists).Visible = false;
			lbNoUniqueItemLists.Visible = false;
			trUniqueItemListsTitle.Visible = false;
			lbUniqueItemListsTitle.Visible = false;
		}
		if (num == 0 && num2 == 0)
		{
			lbNoUniqueLists.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_nouniqlistsanditems", new object[0]));
			lbNoUniqueLists.Visible = true;
		}
	}

	private void FillColumns(DataTable dt)
	{
		if (dt == null)
		{
			throw new ArgumentException();
		}
		dt.Columns.Add(new DataColumn("Name", typeof(string)));
		dt.Columns.Add(new DataColumn("ViewUrl", typeof(string)));
		dt.Columns.Add(new DataColumn("ImgUrl", typeof(string)));
		dt.Columns.Add(new DataColumn("PermManageUrl", typeof(string)));
		dt.Columns.Add(new DataColumn("PermManageName", typeof(string)));
	}

	private void AddUniqueListToDT(SPList list, DataTable dt)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		if (list == null || dt == null)
		{
			throw new ArgumentException();
		}
		DataRow dataRow = dt.NewRow();
		string text = SPHttpUtility.UrlKeyValueEncode(list.ID.ToString("B").ToUpper());
		string empty = string.Empty;
		try
		{
			empty = list.DefaultViewUrl;
		}
		catch
		{
			empty = "";
		}
		if (string.IsNullOrEmpty(empty))
		{
			empty = "ListEdit.aspx?List=" + text;
		}
		dataRow["Name"] = SPHttpUtility.HtmlEncode(list.Title);
		dataRow["ViewUrl"] = SPHttpUtility.UrlPathEncode(empty, true, false);
		dataRow["ImgUrl"] = SPHttpUtility.UrlPathEncode(list.ImageUrl, true, false);
		string empty2 = string.Empty;
		string text2 = "user.aspx";
		if (!((SPSecurableObject)list).HasUniqueRoleAssignments && list.HasUniqueScopes)
		{
			text2 = "uniqperm.aspx";
		}
		empty2 = (((int)list.BaseType != 1) ? (text2 + "?obj=" + text + ",list&List=" + text) : (text2 + "?obj=" + text + ",doclib&List=" + text));
		dataRow["PermManageUrl"] = SPHttpUtility.UrlPathEncode(empty2, true, false);
		if (((SPSecurableObject)list).HasUniqueRoleAssignments)
		{
			dataRow["PermManageName"] = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_secobjuniqlist", new object[0]);
		}
		else if (list.HasUniqueScopes)
		{
			dataRow["PermManageName"] = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_secobjuniqitemlist", new object[0]);
		}
		dt.Rows.Add(dataRow);
	}

	internal void ShowUniqueItemsInList()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected I4, but got Unknown
		if (!(Securable is SPList))
		{
			throw new InvalidOperationException();
		}
		uint num = 0u;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ViewUrl", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ImgUrl", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PermManageUrl", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PermManageName", typeof(string)));
		SPList val = (SPList)Securable;
		int num2 = ((val != null && val.IsThrottled) ? 50 : 100);
		SPListItemCollection uniqueItems = SPUtility.GetUniqueItems(val, num2);
		if (uniqueItems != null)
		{
			foreach (SPListItem item in (SPBaseCollection)uniqueItems)
			{
				SPListItem val2 = item;
				if (val2.DoesUserHavePermissionsForUI((SPBasePermissions)1))
				{
					DataRow dataRow = dataTable.NewRow();
					string name = val2.Name;
					SetOneRowForGridView(dataRow, val, ((SPItem)val2).ID, name, (int)val2.FileSystemObjectType, (string)((SPItem)val2)["ProgId"]);
					dataTable.Rows.Add(dataRow);
					num++;
				}
			}
		}
		if (num != 0)
		{
			dataTable.DefaultView.Sort = "Name ASC";
			((BaseDataBoundControl)(object)rptrUniqueLists).DataSource = dataTable;
			((Control)(object)rptrUniqueLists).DataBind();
			((Control)(object)rptrUniqueLists).Visible = true;
			if (((SPBaseCollection)uniqueItems).Count >= num2)
			{
				lbUniqueListsTitle.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_uniqitemstitle_ifMoreThanDisplayedExceptions", new object[0]) + ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_uniqitemstitle", new object[0]);
			}
			else
			{
				lbUniqueListsTitle.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_uniqitemstitle", new object[0]);
			}
			lbNoUniqueLists.Visible = false;
		}
		else
		{
			((Control)(object)rptrUniqueLists).Visible = false;
			lbNoUniqueLists.Visible = true;
			lbNoUniqueLists.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_nouniqitems", new object[0]);
			lbUniqueListsTitle.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_uniqitemstitle", new object[0]);
		}
		((Control)(object)rptrUniqueItemLists).Visible = false;
		lbUniqueItemListsTitle.Visible = false;
		trUniqueItemListsTitle.Visible = false;
		lbNoUniqueItemLists.Visible = false;
	}

	private void SetOneRowForGridView(DataRow dt, SPList curList, int itemId, string itemTitle, int itemType, string itemProgId)
	{
		if (dt != null && curList != null)
		{
			string text = SPHttpUtility.UrlKeyValueEncode(curList.ID.ToString("B").ToUpper());
			if (string.IsNullOrEmpty(itemTitle))
			{
				itemTitle = itemId + " ";
			}
			dt["Name"] = SPHttpUtility.HtmlEncode(itemTitle);
			string text2 = string.Empty;
			if (curList.Forms[(PAGETYPE)4] != null)
			{
				text2 = curList.Forms[(PAGETYPE)4].ServerRelativeUrl + "?ID=" + itemId;
			}
			dt["ViewUrl"] = SPHttpUtility.UrlPathEncode(text2, true, false);
			string text3 = "/" + SPUtility.ContextLayoutsFolder + "/images/";
			text3 = ((itemType != 1) ? (text3 + SPUtility.MapToIcon(curList.ParentWeb, itemTitle, itemProgId)) : (text3 + "folder.gif"));
			dt["ImgUrl"] = SPHttpUtility.UrlPathEncode(text3, true, false);
			string empty = string.Empty;
			empty = "user.aspx?obj=" + text + "," + itemId + ",listitem&List=" + text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(GetUsersPage("user.aspx"));
			dt["PermManageUrl"] = SPHttpUtility.UrlPathEncode(empty, true, false);
			dt["PermManageName"] = ((UnsecuredLayoutsPageBase)this).GetResourceString("uniqperm_secobjuniqlist", new object[0]);
		}
	}
}
