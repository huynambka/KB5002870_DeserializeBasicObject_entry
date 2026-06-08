using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CreateVersionUI : LayoutsPageBase
{
	protected Label PageTitleLabel;

	protected Label PageDescriptionLabel;

	protected Literal PageTitleLabel1;

	protected PlaceHolder Warnings;

	protected PlaceHolder VersionOptions;

	protected PlaceHolder VersionType;

	private string _source;

	private int _folderItemId = -1;

	private Guid _listId;

	private SPFolder _spFolder;

	private DocumentSetVersionCollection _snapshotCollection;

	private SPList _spList;

	private bool _areItemsCheckedOut;

	private bool _canUserViewCheckedOutItems;

	private StringBuilder _checkedOutItemWarnings;

	protected SPListItem _spItem;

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

	private DocumentSetVersionCollection VersionCollection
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

	private bool IsPagePostBack
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["PostBack"];
			return text == "true";
		}
	}

	private bool IsLastMajor
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["IsLastMajor"];
			return text == "true";
		}
	}

	private string Comments
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["CreateComments"];
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return text;
		}
	}

	private bool EnableMinorVersions
	{
		get
		{
			if (List == null)
			{
				return false;
			}
			return List.EnableMinorVersions;
		}
	}

	private bool AreVersionsLimited
	{
		get
		{
			if (List.MajorVersionLimit == 0)
			{
				return List.MajorWithMinorVersionsLimit != 0;
			}
			return true;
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

	protected bool EnableVersioning => List.EnableVersioning;

	protected string Warning
	{
		get
		{
			if (_areItemsCheckedOut)
			{
				if (_canUserViewCheckedOutItems)
				{
					_checkedOutItemWarnings.Insert(0, SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_warning_itemscheckedout_generic")));
					return _checkedOutItemWarnings.ToString();
				}
				return SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_warning_itemscheckedout_generic"));
			}
			if (AreVersionsLimited)
			{
				return SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_warning_versionlimit"));
			}
			return "";
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		((SPSecurableObject)Folder.Item).CheckPermissions((SPBasePermissions)4);
		if (!EnableVersioning)
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "MultPages_warning_versioningoff"));
		}
		if (!IsPagePostBack)
		{
			PageTitleLabel.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_title"));
			PageTitleLabel1.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_title"));
			PageDescriptionLabel.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_description_create"));
			PlaceHolder versionOptions = VersionOptions;
			bool visible = (VersionType.Visible = EnableMinorVersions);
			versionOptions.Visible = visible;
			_areItemsCheckedOut = CheckItemsAreCheckedOut();
			Warnings.Visible = _areItemsCheckedOut || AreVersionsLimited;
			return;
		}
		VersionCollection.Add(IsLastMajor, Comments);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUtility.GetWebLayoutsFolder(Folder.ParentWeb) + "DocSetVersions.aspx");
		stringBuilder.Append("?List={").Append(ListId.ToString()).Append("}");
		stringBuilder.Append("&ID=").Append(FolderItemId);
		if (Source != null)
		{
			stringBuilder.Append("&").Append(SPHttpUtility.UrlKeyValueEncode("Source", Source));
		}
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private bool CheckItemsAreCheckedOut()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		bool itemsAreCheckedOut = false;
		SPUser user = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		CommonUtilities.RunWithElevatedSiteAndWebEx(List.ParentWeb.Site, List.ParentWeb, false, false, (ElevatedSiteAndWebProcessor)delegate(SPSite superUserSite, SPWeb superUserWeb, bool isNewUserToken)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected O, but got Unknown
			SPList val = superUserWeb.Lists[List.ID];
			SPFolder folder = val.GetItemById(((SPItem)Folder.Item).ID).Folder;
			SPQuery val2 = new SPQuery();
			val2.Folder = folder;
			val2.Query = "<Where><IsNotNull><FieldRef Name='CheckoutUser'/></IsNotNull></Where>" + ContentIterator.ItemEnumerationOrderByPath;
			val2.ViewFields = ContentIterator.ItemCoreViewFields;
			val2.ViewFieldsOnly = true;
			SPListItemCollection items = val.GetItems(val2);
			itemsAreCheckedOut = ((SPBaseCollection)items).Count != 0;
			string value = SPUrlUtility.CombineUrl(((UnsecuredLayoutsPageBase)this).Web.Url, List.Forms[(PAGETYPE)4].Url) + "?ID=";
			_checkedOutItemWarnings = new StringBuilder();
			_checkedOutItemWarnings.Append("<BR>");
			_checkedOutItemWarnings.Append(SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "CreateDocSetVersion_warning_itemscheckedout_list")));
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val3 = item;
				if (val3.DoesUserHavePermissions(user, (SPBasePermissions)1))
				{
					_canUserViewCheckedOutItems = true;
					_checkedOutItemWarnings.Append("<li><a href=\"").Append(value).Append(((SPItem)val3).ID.ToString(CultureInfo.InvariantCulture))
						.Append("\">");
					_checkedOutItemWarnings.Append(Path.GetFileNameWithoutExtension(val3.Name));
					_checkedOutItemWarnings.Append("</a></li>");
				}
			}
		});
		return itemsAreCheckedOut;
	}
}
