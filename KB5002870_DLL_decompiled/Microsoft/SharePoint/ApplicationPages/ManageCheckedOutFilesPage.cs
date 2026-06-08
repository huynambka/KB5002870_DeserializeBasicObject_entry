using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageCheckedOutFilesPage : LayoutsPageBase, IPostBackEventHandler
{
	protected Repeater OthersCheckedOutFiles;

	protected Repeater MyCheckedOutFiles;

	protected HtmlTableRow noItemsMessage;

	protected HtmlInputHidden SelectedItems;

	private SPDocumentLibrary m_currentList;

	private static readonly char[] s_rgchDelim = new char[1] { '#' };

	protected Guid ListId
	{
		get
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
			if (!value.HasValue)
			{
				throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "List" }));
			}
			return value.Value;
		}
	}

	protected SPDocumentLibrary CurrentList
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			if (m_currentList != null)
			{
				return m_currentList;
			}
			m_currentList = (SPDocumentLibrary)((UnsecuredLayoutsPageBase)this).Web.Lists[ListId];
			return m_currentList;
		}
	}

	protected string RedirectPageUrl => ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/ManageCheckedOutFiles.aspx?List=" + ((SPList)CurrentList).ID.ToString();

	protected int MaxFileCount
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["CheckedOutFilesCount"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			((Control)(object)this).ViewState["CheckedOutFilesCount"] = value;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 1);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)CurrentList;
		if (!((Page)this).IsPostBack)
		{
			PrepareContent();
		}
	}

	protected void PrepareContent()
	{
		IList<SPCheckedOutFile> checkedOutFiles = CurrentList.CheckedOutFiles;
		if (checkedOutFiles.Count == 0)
		{
			noItemsMessage.Visible = true;
			OthersCheckedOutFiles.Visible = false;
			MyCheckedOutFiles.Visible = false;
			return;
		}
		MaxFileCount = checkedOutFiles.Count;
		noItemsMessage.Visible = false;
		OthersCheckedOutFiles.Visible = true;
		MyCheckedOutFiles.Visible = true;
		bool effectivePresenceEnabled = ((UnsecuredLayoutsPageBase)this).Web.EffectivePresenceEnabled;
		IDictionary<int, SPPrincipalInfo> dictionary = null;
		if (effectivePresenceEnabled)
		{
			Dictionary<int, object> dictionary2 = new Dictionary<int, object>();
			foreach (SPCheckedOutFile item in checkedOutFiles)
			{
				if (!dictionary2.ContainsKey(item.CheckedOutById))
				{
					dictionary2.Add(item.CheckedOutById, null);
				}
			}
			List<int> list = new List<int>();
			list.AddRange(dictionary2.Keys);
			dictionary = SPUtility.GetPrincipalInfoByIds(((UnsecuredLayoutsPageBase)this).Web, (IList<int>)list);
		}
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Url", typeof(string)));
		dataTable.Columns.Add(new DataColumn("IconHtml", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TitleLink", typeof(string)));
		dataTable.Columns.Add(new DataColumn("LocationLink", typeof(string)));
		dataTable.Columns.Add(new DataColumn("IMNControl", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Modified", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Size", typeof(string)));
		dataTable.Columns.Add(new DataColumn("CheckedOutBy", typeof(string)));
		DataTable dataTable2 = dataTable.Clone();
		int num = 0;
		foreach (SPCheckedOutFile item2 in checkedOutFiles)
		{
			DataRow dataRow;
			if (item2.CheckedOutById == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
			{
				dataRow = dataTable2.NewRow();
				dataTable2.Rows.Add(dataRow);
			}
			else
			{
				dataRow = dataTable.NewRow();
				dataTable.Rows.Add(dataRow);
			}
			dataRow["Url"] = item2.Url;
			if (item2.ImageUrl != null)
			{
				dataRow["IconHtml"] = "<IMG HEIGHT=\"16\" WIDTH=\"16\" BORDER=\"0\" ALT='" + SPHttpUtility.HtmlEncode(item2.LeafName) + "' SRC='" + SPHttpUtility.UrlPathEncode(item2.ImageUrl, false) + "' />";
			}
			SPForm val = ((SPList)CurrentList).Forms[(PAGETYPE)4];
			dataRow["Title"] = SPEncode.HtmlEncode(item2.LeafName);
			if (item2.CheckedOutById == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
			{
				dataRow["TitleLink"] = "<a href=\"" + SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(((UnsecuredLayoutsPageBase)this).Web.Url + "/" + val.Url, false) + "?ID=" + item2.ListItemId + "&Source=" + SPHttpUtility.UrlKeyValueEncode(RedirectPageUrl)) + "\">" + SPEncode.HtmlEncode(item2.LeafName) + "</a>";
			}
			else
			{
				dataRow["TitleLink"] = SPEncode.HtmlEncode(item2.LeafName);
			}
			dataRow["LocationLink"] = "<a href=\"/" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(item2.DirName, false)) + "\">/" + SPEncode.HtmlEncode(item2.DirName) + "</a>";
			dataRow["CheckedOutBy"] = SPEncode.HtmlEncode(item2.CheckedOutByName);
			if (effectivePresenceEnabled && dictionary != null && dictionary.ContainsKey(item2.CheckedOutById))
			{
				dataRow["IMNControl"] = SPUtility.GetImnPawnHtml(dictionary[item2.CheckedOutById].SIPAddress, dictionary[item2.CheckedOutById].Email);
				num++;
			}
			dataRow["Modified"] = SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, item2.TimeLastModified, (SPDateFormat)0);
			dataRow["Size"] = SPUtility.FormatSize(item2.Length);
		}
		if (dataTable.Rows.Count > 0)
		{
			OthersCheckedOutFiles.DataSource = dataTable;
		}
		else
		{
			OthersCheckedOutFiles.DataSource = null;
		}
		OthersCheckedOutFiles.DataBind();
		if (dataTable2.Rows.Count > 0)
		{
			MyCheckedOutFiles.DataSource = dataTable2;
		}
		else
		{
			MyCheckedOutFiles.DataSource = null;
		}
		MyCheckedOutFiles.DataBind();
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		string[] array = SPUtility.ParseMultiColumnValue(SelectedItems.Value).ToArray();
		if (array.Length > MaxFileCount)
		{
			throw new InvalidOperationException();
		}
		if (eventArgument == "TakeOver")
		{
			if (array.Length == 1)
			{
				CurrentList.TakeOverCheckedOutFile(array[0]);
			}
			else if (array.Length > 1)
			{
				CurrentList.TakeOverCheckedOutFiles((ICollection)array);
			}
			PrepareContent();
		}
	}
}
