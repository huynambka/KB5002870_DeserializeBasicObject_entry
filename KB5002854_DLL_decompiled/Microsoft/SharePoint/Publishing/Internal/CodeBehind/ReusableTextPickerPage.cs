using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ReusableTextPickerPage : UnsecuredLayoutsPageBase, IPostBackEventHandler
{
	protected Literal viewMenuLabel;

	protected Menu viewMenu;

	protected MenuTemplate viewMenuTemplate;

	protected SPToolBarButton manageListToolBarButton;

	protected SPToolBarButton moveUpOneFolderToolBarButton;

	protected SPToolBarButton refreshToolBarButton;

	protected SPGridView gridView;

	protected SPDataSource dataSource;

	private SPView currentView;

	private SPList reusableTextList;

	protected string CurrentViewName
	{
		get
		{
			return (string)((Control)(object)this).ViewState["CurrentViewName"];
		}
		set
		{
			((Control)(object)this).ViewState["CurrentViewName"] = value;
			currentView = null;
		}
	}

	protected SPView CurrentView
	{
		get
		{
			string currentViewName = CurrentViewName;
			if (currentView != null && currentView.Title == currentViewName)
			{
				return currentView;
			}
			SPList val = GetReusableTextList();
			if (!string.IsNullOrEmpty(currentViewName))
			{
				try
				{
					currentView = val.Views[currentViewName];
				}
				catch (ArgumentException)
				{
					currentView = null;
				}
			}
			if (currentView == null)
			{
				currentView = val.DefaultView;
				if (currentView == null)
				{
					currentView = val.Views[0];
				}
			}
			SPView val2 = currentView;
			CurrentViewName = currentView.Title;
			currentView = val2;
			return currentView;
		}
	}

	protected Guid CurrentFolderId
	{
		get
		{
			if (((Control)(object)this).ViewState["CurrentFolderId"] is string g)
			{
				return new Guid(g);
			}
			return Guid.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["CurrentFolderId"] = value.ToString();
		}
	}

	protected override void OnInit(EventArgs args)
	{
		gridView.AllowGrouping = true;
		dataSource.Selecting += DataSourceSelectingHandler;
		((SPLinkButton)moveUpOneFolderToolBarButton).Command += MoveUpOneFolderToolBarButtonCommandHandler;
		((SPLinkButton)refreshToolBarButton).Command += RefreshToolBarButtonCommandHandler;
		((SPLinkButton)refreshToolBarButton).CommandName = "Refresh";
		if (((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
		{
			HttpContext.Current.Items.Add("ThemeOverride", "none");
		}
		((UnsecuredLayoutsPageBase)this).OnInit(args);
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		MasterPage master = ((Control)(object)this).Page.Master;
		DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
		if (val != null)
		{
			Button okButton = val.OkButton;
			okButton.Attributes.Add("onclick", "OkButton_OnClick();");
			okButton.Enabled = false;
			val.StrictMode = SPUtility.IsCompatibilityLevel15Up;
		}
		SPList val2 = GetReusableTextList();
		Parameter parameter = new Parameter("ListId", TypeCode.String, val2.ID.ToString());
		dataSource.SelectParameters.Add(parameter);
		if (((SPBaseCollection)val2.Views).Count <= 0)
		{
			viewMenuLabel.Visible = false;
			((Control)(object)viewMenu).Visible = false;
			((Control)(object)viewMenuTemplate).Visible = false;
		}
		else
		{
			((SPLinkButton)manageListToolBarButton).OnClientClick = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(CurrentView.ServerRelativeUrl) + "', '_blank')";
			viewMenu.Text = CurrentViewName;
			foreach (SPView item in (SPBaseCollection)val2.Views)
			{
				SPView val3 = item;
				MenuItemTemplate val4 = new MenuItemTemplate(val3.Title);
				((Control)(object)val4).ID = val3.ID.ToString();
				((Control)(object)viewMenuTemplate).Controls.Add((Control)(object)val4);
				if (val3.Title == CurrentViewName)
				{
					viewMenu.CheckedMenuItems.Add(val4);
				}
				val4.ClientOnClickScript = ((Page)this).ClientScript.GetPostBackEventReference((Control)(object)this, "ChangeToView;" + val3.Title.Replace(";", "__%59__"));
			}
			ConfigureGridViewFromView(CurrentView);
		}
		((UnsecuredLayoutsPageBase)this).OnLoad(args);
	}

	protected void ConfigureGridViewFromView(SPView view)
	{
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		checked
		{
			for (int i = 0; i < ((GridView)(object)gridView).Columns.Count; i++)
			{
				if (((GridView)(object)gridView).Columns[i] is ReusableTextTemplateField reusableTextTemplateField)
				{
					reusableTextTemplateField.Visible = true;
					reusableTextTemplateField.HeaderText = RootProvisioner.ReusableTextListName;
				}
				else
				{
					((GridView)(object)gridView).Columns.RemoveAt(i);
					i--;
				}
			}
			SPViewUtility sPViewUtility = SPViewUtility.Create(view);
			((GridView)(object)gridView).AllowPaging = sPViewUtility.IsPaged;
			((GridView)(object)gridView).PageSize = sPViewUtility.PageSize;
			gridView.AllowGrouping = sPViewUtility.IsGrouped;
			SPList val = GetReusableTextList();
			if (sPViewUtility.IsGrouped)
			{
				string name = sPViewUtility.GroupByFields[0].Name;
				SPField fieldByInternalName = val.Fields.GetFieldByInternalName(name);
				gridView.GroupField = name;
				gridView.GroupFieldDisplayName = fieldByInternalName.Title;
			}
			string text = view.Query;
			if (text.IndexOf("<query>", StringComparison.OrdinalIgnoreCase) < 0)
			{
				text = "<query>" + text + "</query>";
			}
			dataSource.SelectCommand = text;
			bool flag = false;
			foreach (string item in (SPBaseCollection)view.ViewFields)
			{
				SPField fieldFromInternalName = SPFieldUtility.GetFieldFromInternalName(val.Fields, item);
				if (fieldFromInternalName == null)
				{
					continue;
				}
				if (fieldFromInternalName.InternalName == "ReusableText" || fieldFromInternalName.InternalName == "ReusableHtml")
				{
					flag = true;
					continue;
				}
				DataControlField dataControlField = null;
				if (fieldFromInternalName.Id == SPBuiltInFieldId.DocIcon)
				{
					ReusableTextBoundField reusableTextBoundField = new ReusableTextBoundField();
					((SPBoundField)reusableTextBoundField).DataField = fieldFromInternalName.InternalName;
					((DataControlField)(object)reusableTextBoundField).HeaderStyle.Width = new Unit("0 px", CultureInfo.InvariantCulture);
					((DataControlField)(object)reusableTextBoundField).ItemStyle.Width = new Unit("0 px", CultureInfo.InvariantCulture);
					dataControlField = (DataControlField)(object)reusableTextBoundField;
				}
				else if (fieldFromInternalName.Id == SPBuiltInFieldId.LinkTitle || fieldFromInternalName.Id == SPBuiltInFieldId.LinkTitleNoMenu)
				{
					ReusableTextBoundField reusableTextBoundField2 = new ReusableTextBoundField();
					((SPBoundField)reusableTextBoundField2).DataField = "__spName";
					((DataControlField)(object)reusableTextBoundField2).HeaderText = fieldFromInternalName.Title;
					dataControlField = (DataControlField)(object)reusableTextBoundField2;
				}
				else
				{
					SPBoundField val2 = new SPBoundField();
					val2.DataField = fieldFromInternalName.InternalName;
					((DataControlField)(object)val2).HeaderText = fieldFromInternalName.Title;
					dataControlField = (DataControlField)(object)val2;
				}
				if (flag)
				{
					((GridView)(object)gridView).Columns.Add(dataControlField);
				}
				else
				{
					((GridView)(object)gridView).Columns.Insert(((GridView)(object)gridView).Columns.Count - 1, dataControlField);
				}
			}
			if (!flag)
			{
				ReusableTextTemplateField reusableTextTemplateField2 = ((GridView)(object)gridView).Columns[((GridView)(object)gridView).Columns.Count - 1] as ReusableTextTemplateField;
				reusableTextTemplateField2.Visible = false;
			}
		}
	}

	protected void DataSourceSelectingHandler(object sender, EventArgs arguments)
	{
		if (CurrentFolderId != Guid.Empty)
		{
			dataSource.SelectParameters.Add(new Parameter("FolderId", TypeCode.String, CurrentFolderId.ToString()));
			((Control)(object)moveUpOneFolderToolBarButton).Visible = true;
			((SPLinkButton)moveUpOneFolderToolBarButton).CommandName = "UpToParent";
			((SPLinkButton)moveUpOneFolderToolBarButton).CommandArgument = CurrentFolderId.ToString();
			return;
		}
		checked
		{
			for (int i = 0; i < dataSource.SelectParameters.Count; i++)
			{
				Parameter parameter = dataSource.SelectParameters[i];
				if (parameter.Name == "FolderId")
				{
					dataSource.SelectParameters.RemoveAt(i);
					i--;
				}
			}
			((Control)(object)moveUpOneFolderToolBarButton).Visible = false;
		}
	}

	protected void MoveUpOneFolderToolBarButtonCommandHandler(object sender, CommandEventArgs arguments)
	{
		if (string.Compare(arguments.CommandName, "UpToParent", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ChangeToFolderOfParent(new Guid(arguments.CommandArgument.ToString()));
		}
	}

	protected void RefreshToolBarButtonCommandHandler(object sender, CommandEventArgs arguments)
	{
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		string[] array = eventArgument.Split(';');
		if (array.Length == 2)
		{
			string strA = array[0];
			string text = array[1];
			if (string.Compare(strA, "changetoview", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ChangeToView(text);
			}
			else if (string.Compare(strA, "movetofolder", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ChangeToFolder(new Guid(text));
			}
			else if (string.Compare(strA, "uptoparent", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ChangeToFolderOfParent(new Guid(text));
			}
		}
	}

	private void ChangeToView(string viewName)
	{
		CurrentViewName = viewName.Replace("__%59__", ";");
		viewMenu.Text = CurrentViewName;
		ConfigureGridViewFromView(CurrentView);
		viewMenu.CheckedMenuItems.Clear();
		foreach (Control control in ((Control)(object)viewMenuTemplate).Controls)
		{
			MenuItemTemplate val = (MenuItemTemplate)(object)((control is MenuItemTemplate) ? control : null);
			if (val != null && val.Text == CurrentView.Title)
			{
				viewMenu.CheckedMenuItems.Add(val);
				break;
			}
		}
		((Control)(object)gridView).DataBind();
	}

	private void ChangeToFolder(Guid newFolderId)
	{
		try
		{
			CurrentFolderId = newFolderId;
			((Control)(object)gridView).DataBind();
		}
		catch (FileNotFoundException)
		{
			CurrentFolderId = Guid.Empty;
		}
	}

	private static SPListItem TryGetItemByUniqueId(SPList list, Guid id)
	{
		try
		{
			return list.GetItemByUniqueId(id);
		}
		catch
		{
			return null;
		}
	}

	private static SPFolder TryGetFolderByUniqueId(SPList list, Guid folderId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		SPListItem val = TryGetItemByUniqueId(list, folderId);
		if (val != null && (int)val.FileSystemObjectType == 1)
		{
			return val.Folder;
		}
		return null;
	}

	private void ChangeToFolderOfParent(Guid childFolderId)
	{
		SPList list = GetReusableTextList();
		SPFolder val = TryGetFolderByUniqueId(list, childFolderId);
		SPFolder val2 = ((val != null) ? val.ParentFolder : null);
		if (val2 == null)
		{
			ChangeToFolder(Guid.Empty);
		}
		else if (val2.Item == null)
		{
			ChangeToFolder(Guid.Empty);
		}
		else
		{
			ChangeToFolder(val2.UniqueId);
		}
	}

	private SPList GetReusableTextList()
	{
		if (reusableTextList == null)
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Site.RootWeb);
			reusableTextList = CommonUtilities.GetListByInternalID(SPContext.Current.Site.RootWeb, publishingWeb.SiteCollectionReusableContentListId);
		}
		return reusableTextList;
	}
}
