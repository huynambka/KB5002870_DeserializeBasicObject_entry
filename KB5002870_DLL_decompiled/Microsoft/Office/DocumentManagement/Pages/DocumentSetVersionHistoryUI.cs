using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentSetVersionHistoryUI : LayoutsPageBase
{
	internal class VersionComparer : IComparer<DocumentSetVersion>
	{
		public int Compare(DocumentSetVersion x, DocumentSetVersion y)
		{
			return Convert.ToInt32(x.VersionLabel, CultureInfo.InvariantCulture) - Convert.ToInt32(y.VersionLabel, CultureInfo.InvariantCulture);
		}
	}

	internal class CreatedDateComparer : IComparer<DocumentSetVersion>
	{
		public int Compare(DocumentSetVersion x, DocumentSetVersion y)
		{
			return x.Created.CompareTo(y.Created);
		}
	}

	internal class CreatedByComparer : IComparer<DocumentSetVersion>
	{
		public int Compare(DocumentSetVersion x, DocumentSetVersion y)
		{
			try
			{
				SPUser val = x.ParentCollection.Folder.Item.Web.AllUsers[x.CreatedBy];
				SPUser val2 = y.ParentCollection.Folder.Item.Web.AllUsers[y.CreatedBy];
				return string.Compare(((SPPrincipal)val).Name, ((SPPrincipal)val2).Name, StringComparison.CurrentCulture);
			}
			catch
			{
				return string.Compare(x.CreatedBy, y.CreatedBy, StringComparison.CurrentCulture);
			}
		}
	}

	internal class CommentsComparer : IComparer<DocumentSetVersion>
	{
		public int Compare(DocumentSetVersion x, DocumentSetVersion y)
		{
			string text = x.Comments;
			string text2 = y.Comments;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = string.Empty;
			}
			return string.Compare(text, text2, StringComparison.CurrentCulture);
		}
	}

	private const int MaxTextFieldLength = 250;

	private string _source;

	private int _folderItemId = -1;

	private Guid _listId;

	private SPFolder _spFolder;

	private SPList _spList;

	private DocumentSetVersionCollection _snapshotCollection;

	private string _sortColumn;

	private bool _sortDescending;

	private List<DocumentSetVersion> _snapshotsList;

	private Hashtable _previousSnapshotMap;

	private IComparer<DocumentSetVersion> _versionComparer = new VersionComparer();

	private IComparer<DocumentSetVersion> _createdDateComparer = new CreatedDateComparer();

	private IComparer<DocumentSetVersion> _createdByComparer = new CreatedByComparer();

	private IComparer<DocumentSetVersion> _commentsComparer = new CommentsComparer();

	protected bool _canLookUpAuthorField;

	protected SPListItem _spItem;

	protected Dictionary<string, string> _userNameToDisplayValueMap;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4160;

	protected DocumentSetVersionCollection VersionCollection
	{
		get
		{
			if (_snapshotCollection == null)
			{
				DocumentSet documentSet = DocumentSet.GetDocumentSet(Folder, Item);
				_snapshotCollection = documentSet.VersionCollection;
			}
			return _snapshotCollection;
		}
	}

	protected List<DocumentSetVersion> SnapshotsList
	{
		get
		{
			if (_snapshotsList == null)
			{
				Sort();
			}
			return _snapshotsList;
		}
	}

	protected SPFolder Folder
	{
		get
		{
			if (_spFolder == null && Item != null)
			{
				_spFolder = Item.Folder;
			}
			return _spFolder;
		}
	}

	protected SPListItem Item
	{
		get
		{
			if (_spItem == null)
			{
				_spItem = List.GetItemById(FolderItemId);
			}
			return _spItem;
		}
	}

	private SPList List
	{
		get
		{
			if (_spList == null)
			{
				_spList = ((UnsecuredLayoutsPageBase)this).Web.Lists[ListId];
			}
			return _spList;
		}
	}

	private Guid ListId
	{
		get
		{
			if (_listId == Guid.Empty)
			{
				NameValueCollection nameValueCollection = ((Page)this).Request.Params;
				_listId = new Guid(nameValueCollection["list"]);
			}
			return _listId;
		}
	}

	private int FolderItemId
	{
		get
		{
			if (_folderItemId == -1)
			{
				NameValueCollection nameValueCollection = ((Page)this).Request.Params;
				_folderItemId = int.Parse(nameValueCollection["ID"], CultureInfo.InvariantCulture);
			}
			return _folderItemId;
		}
	}

	private string Source
	{
		get
		{
			if (_source == null)
			{
				NameValueCollection nameValueCollection = ((Page)this).Request.Params;
				_source = SPHttpUtility.UrlPathDecode(nameValueCollection["Source"], false);
			}
			return _source;
		}
	}

	protected string DocumentSetUrl => SPUrlUtility.CombineUrl(Folder.ParentWeb.Url, Folder.Url);

	protected bool EnableVersioning => List.EnableVersioning;

	protected string SortColumn => _sortColumn;

	protected Dictionary<string, string> UserNameToDisplayValueMap
	{
		get
		{
			if (_userNameToDisplayValueMap == null)
			{
				_userNameToDisplayValueMap = new Dictionary<string, string>();
			}
			return _userNameToDisplayValueMap;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SPListItem item = Folder.Item;
		((SPSecurableObject)item).CheckPermissions((SPBasePermissions)1);
		if (!EnableVersioning)
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MultPages_warning_versioningoff"));
		}
		_sortColumn = ((Page)this).Request.QueryString["col"];
		string text = ((Page)this).Request.QueryString["order"];
		if (string.IsNullOrEmpty(_sortColumn))
		{
			_sortColumn = "Version";
			_sortDescending = true;
		}
		if (text != "a")
		{
			_sortDescending = true;
		}
		_canLookUpAuthorField = ((SPItem)item).Fields.ContainsField("Author");
		string text2 = ((Page)this).Request.QueryString["op"];
		string versionLabel = ((Page)this).Request.QueryString["ver"];
		switch (text2)
		{
		case "DeleteAll":
			DeleteAll();
			break;
		case "Delete":
			Delete(versionLabel);
			break;
		case "Restore":
			Restore(versionLabel);
			break;
		default:
			Sort();
			break;
		}
	}

	private void Sort()
	{
		_snapshotsList = new List<DocumentSetVersion>(VersionCollection.Count);
		foreach (DocumentSetVersion item in VersionCollection)
		{
			_snapshotsList.Add(item);
		}
		_previousSnapshotMap = new Hashtable(VersionCollection.Count);
		for (int i = 0; i < VersionCollection.Count - 1; i++)
		{
			string versionLabel = _snapshotsList[i].VersionLabel;
			string versionLabel2 = _snapshotsList[i + 1].VersionLabel;
			_previousSnapshotMap.Add(versionLabel, versionLabel2);
		}
		switch (_sortColumn)
		{
		default:
			return;
		case "CreatedDate":
			_snapshotsList.Sort(_createdDateComparer);
			break;
		case "CreatedBy":
			_snapshotsList.Sort(_createdByComparer);
			break;
		case "Comments":
			_snapshotsList.Sort(_commentsComparer);
			break;
		case "Version":
			if (!_sortDescending)
			{
				_snapshotsList.Sort(_versionComparer);
				break;
			}
			return;
		}
		if (_sortDescending)
		{
			_snapshotsList.Reverse();
		}
	}

	protected string SortUrl(string column, bool isDescending)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "DocSetVersions.aspx");
		bool flag = true;
		if (List != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("list={");
			stringBuilder.Append(SPHttpUtility.NoEncode(ListId.ToString()));
			stringBuilder.Append("}");
			flag = false;
		}
		if (Folder.Item != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("ID=");
			stringBuilder.Append(SPHttpUtility.NoEncode(((SPItem)Folder.Item).ID.ToString(CultureInfo.InvariantCulture)));
			flag = false;
		}
		if (!string.IsNullOrEmpty(Source))
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(Source));
			flag = false;
		}
		if (!string.IsNullOrEmpty(column))
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("col=");
			stringBuilder.Append(SPHttpUtility.NoEncode(column));
			stringBuilder.Append("&");
			stringBuilder.Append("order=");
			if (isDescending)
			{
				stringBuilder.Append(SPHttpUtility.NoEncode("d"));
			}
			else
			{
				stringBuilder.Append(SPHttpUtility.NoEncode("a"));
			}
			flag = false;
		}
		string[] values = HttpContext.Current.Request.QueryString.GetValues("IsDlg");
		if (values != null && values[0] == "1")
		{
			stringBuilder.Append("&IsDlg=1");
		}
		return stringBuilder.ToString();
	}

	protected string SortUrl(string column)
	{
		bool isDescending = false;
		if (column == _sortColumn)
		{
			isDescending = !_sortDescending;
		}
		return SortUrl(column, isDescending);
	}

	protected string SortUrl()
	{
		return SortUrl(_sortColumn, _sortDescending);
	}

	protected string SortImage()
	{
		if (_sortDescending)
		{
			return "/" + SPUtility.ContextLayoutsFolder + "/images/rsort.gif";
		}
		return "/" + SPUtility.ContextLayoutsFolder + "/images/sort.gif";
	}

	protected string SortAlt()
	{
		if (_sortDescending)
		{
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetVersions_SortDescending_Alt");
		}
		return (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetVersions_SortAscending_Alt");
	}

	private void DeleteAll()
	{
		VersionCollection.DeleteAll();
		RefreshWithoutOperation();
	}

	private void Delete(string versionLabel)
	{
		DocumentSetVersion documentSetVersion = VersionCollection[versionLabel];
		documentSetVersion.Delete();
		RefreshWithoutOperation();
	}

	private void Restore(string versionLabel)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		BeginStatefulOperation val = null;
		try
		{
			string empty = string.Empty;
			string progressHtml = DocumentSet.ProgressHtml;
			if (val == null)
			{
				val = (BeginStatefulOperation)delegate(SPStatefulLongOperation longOperation)
				{
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0026: Expected O, but got Unknown
					Hashtable errorList = null;
					longOperation.Run((RunStatefulOperation)delegate(SPLongOperationState longOperationState)
					{
						errorList = VersionCollection.Restore(versionLabel, longOperationState);
					});
					if (errorList != null && errorList.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetVersions_Error_NotRestoredListTitle"));
						stringBuilder.Append("\n");
						foreach (DictionaryEntry item in errorList)
						{
							stringBuilder.Append("&nbsp;&nbsp;- ");
							stringBuilder.Append(item.Key.ToString()).Append(": ").Append(item.Value.ToString());
							stringBuilder.Append("\n");
						}
						stringBuilder.Append("\n");
						stringBuilder.Append((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetVersions_Error_NotRestoredListFooter"));
						SPUtility.TransferToErrorPage(stringBuilder.ToString() + "\n\n{0}", (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetVersions_Error_RedirectText"), SortUrl());
					}
					else
					{
						((SPLongOperation)longOperation).End(SortUrl());
					}
				};
			}
			SPStatefulLongOperation.Begin(empty, progressHtml, val);
		}
		catch (InvalidOperationException ex)
		{
			SPUtility.TransferToErrorPage(ex.Message + "\n\n{0}", (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetVersions_Error_RedirectText"), SortUrl());
		}
	}

	private void RefreshWithoutOperation()
	{
		SPUtility.Redirect(SortUrl(), (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	protected string GetTruncatedFieldValueAsHtml(DocumentSetVersionField field)
	{
		string formattedValue = field.FormattedValue;
		if (string.IsNullOrEmpty(formattedValue) || formattedValue.Length < 250)
		{
			return formattedValue;
		}
		bool flag = formattedValue.IndexOf("<div>", StringComparison.Ordinal) == 0;
		bool flag2 = formattedValue.IndexOf("<a href", StringComparison.Ordinal) == 0;
		bool flag3 = false;
		bool flag4 = false;
		int num = 0;
		for (int i = 0; i < formattedValue.Length; i++)
		{
			if (flag3)
			{
				if (formattedValue[i] == '>')
				{
					flag3 = false;
				}
			}
			else if (flag4)
			{
				if (formattedValue[i] == ';')
				{
					flag4 = false;
					num++;
				}
			}
			else if (formattedValue[i] == '<')
			{
				flag3 = true;
			}
			else if (formattedValue[i] == '&')
			{
				flag4 = true;
			}
			else
			{
				num++;
			}
			if (!flag3 && !flag4 && num > 250)
			{
				formattedValue = formattedValue.Substring(0, i + 1) + "...";
				if (flag)
				{
					formattedValue += "</div>";
				}
				if (flag2)
				{
					formattedValue += "</a>";
				}
				return formattedValue;
			}
		}
		return formattedValue;
	}

	protected string GetIconPath(string itemUrl, bool isLinkToDoc)
	{
		if (isLinkToDoc)
		{
			return "/" + SPUtility.ContextLayoutsFolder + "/images/DOCLINK.GIF";
		}
		return "/" + SPUtility.ContextLayoutsFolder + "/images/" + SPUtility.MapToIcon(((UnsecuredLayoutsPageBase)this).Web, itemUrl, string.Empty);
	}

	protected List<DocumentSetVersionField> GetChangedFields(DocumentSetVersion current)
	{
		if (current == null)
		{
			throw new ArgumentNullException("current");
		}
		DocumentSetVersion documentSetVersion = null;
		if (_previousSnapshotMap.Contains(current.VersionLabel))
		{
			documentSetVersion = VersionCollection[(string)_previousSnapshotMap[current.VersionLabel]];
		}
		List<DocumentSetVersionField> list = null;
		if (documentSetVersion == null)
		{
			return current.GetDisplayFields();
		}
		List<DocumentSetVersionField> displayFields = current.GetDisplayFields();
		List<DocumentSetVersionField> displayFields2 = documentSetVersion.GetDisplayFields();
		Hashtable snapshotFieldPositions = GetSnapshotFieldPositions(displayFields2);
		list = new List<DocumentSetVersionField>(displayFields.Count);
		foreach (DocumentSetVersionField item in displayFields)
		{
			if (item.IsFieldFound)
			{
				bool flag = false;
				if (snapshotFieldPositions.Contains(item.Id))
				{
					DocumentSetVersionField documentSetVersionField = displayFields2[(int)snapshotFieldPositions[item.Id]];
					flag = item.Title != documentSetVersionField.Title || (item.Value == null && documentSetVersionField.Value != null) || (item.Value != null && documentSetVersionField.Value == null) || (item.Value != null && documentSetVersionField.Value != null && item.Value.ToString() != documentSetVersionField.Value.ToString());
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private Hashtable GetSnapshotFieldPositions(List<DocumentSetVersionField> fields)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		Hashtable hashtable = new Hashtable(fields.Count);
		for (int i = 0; i < fields.Count; i++)
		{
			hashtable.Add(fields[i].Id, i);
		}
		return hashtable;
	}

	protected string GetCreatedByAsHtml(string createdByUserName)
	{
		if (_canLookUpAuthorField)
		{
			if (UserNameToDisplayValueMap.ContainsKey(createdByUserName))
			{
				return UserNameToDisplayValueMap[createdByUserName];
			}
			try
			{
				SPUser val = Folder.Item.Web.AllUsers[createdByUserName];
				string text = ((SPMember)val).ID + ";#" + ((SPPrincipal)val).Name;
				string fieldValueAsHtml = ((SPItem)Folder.Item).Fields.GetFieldByInternalName("Author").GetFieldValueAsHtml((object)text);
				UserNameToDisplayValueMap.Add(createdByUserName, fieldValueAsHtml);
			}
			catch (SPException)
			{
				UserNameToDisplayValueMap.Add(createdByUserName, createdByUserName);
			}
			return UserNameToDisplayValueMap[createdByUserName];
		}
		return createdByUserName;
	}

	protected string GetItemVersionLink(DocumentSetVersionItem item)
	{
		return SPUtility.GetWebLayoutsFolder(Folder.ParentWeb) + "versions.aspx?list=" + ListId.ToString("D") + "&FileName=" + SPHttpUtility.UrlKeyValueEncode(item.ItemUrl);
	}
}
