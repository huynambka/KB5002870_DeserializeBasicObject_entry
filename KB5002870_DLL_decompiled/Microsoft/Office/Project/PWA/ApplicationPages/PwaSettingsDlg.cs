using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class PwaSettingsDlg : LayoutsPageBase
{
	private const string savedEPTProperty = "ProjectTargetEPT";

	private const string TitleFieldName = "Title";

	private PwaSettings _settings;

	private List<int> _itemIds;

	protected HyperLink ReloadLink;

	protected Label ErrorLabel;

	protected Label ResultHeader;

	protected Label DetailString;

	protected Button OkButton;

	protected Button BtnCancel;

	protected Panel MappingPanel;

	protected TableHeaderCell HeaderCell1;

	protected TableHeaderCell HeaderCell2;

	protected TableHeaderCell HeaderCell3;

	protected HtmlContainerControl ResultsContainer;

	protected HtmlContainerControl ResultsWindow;

	public HyperLink CreateEPTLink { get; set; }

	public HyperLink CreateECFLink { get; set; }

	public Table MapTable { get; set; }

	public DropDownList ListEpts { get; set; }

	protected override void OnInit(EventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		_settings = new PwaSettings(this);
		CultureInfo locale = SPContext.Current.Web.Locale;
		if (((Page)this).Request.QueryString["items"] == null)
		{
			throw new SPException(SPResource.GetString(locale, "MissingRequiredQueryString", new object[1] { "items" }));
		}
		string[] array = ((Page)this).Request.QueryString["items"].ToString().Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 1)
		{
			throw new SPException(SPResource.GetString(locale, "InvalidQueryString", new object[1] { "items" }));
		}
		_itemIds = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out var result))
			{
				throw new SPException(SPResource.GetString(locale, "InvalidQueryString", new object[1] { "items" }));
			}
			_itemIds.Add(result);
		}
		string text = ValidateItems();
		if (!string.IsNullOrEmpty(text))
		{
			if (_itemIds.Count < 1)
			{
				PrepCloseWindow(text + PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_NO_UNPROM_ITEMS_SELECTED"));
			}
			else
			{
				DisplayError(text);
			}
		}
	}

	private string ValidateItems()
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPList list = SPContext.Current.List;
		List<int> list2 = new List<int>();
		foreach (int itemId in _itemIds)
		{
			SPListItem itemById = list.GetItemById(itemId);
			if (((SPItem)itemById).Fields.ContainsField("MSPWAPROJUID") && ((SPItem)itemById)["MSPWAPROJUID"] != null)
			{
				Guid guid = new Guid(((SPItem)itemById)["MSPWAPROJUID"] as string);
				if (guid != Guid.Empty)
				{
					stringBuilder.Append(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_REPROMOTE_ERR", itemById.Name));
					list2.Add(itemId);
				}
			}
		}
		foreach (int item in list2)
		{
			_itemIds.Remove(item);
		}
		return stringBuilder.ToString();
	}

	protected override void OnLoad(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (!_settings.CheckPermissions())
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		_settings.Dlg_Load();
		if (ListEpts.Items.Count == 0)
		{
			PrepCloseWindow(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_NO_EPTS"));
			return;
		}
		if (SPContext.Current.List.RootFolder.Properties.ContainsKey("ProjectTargetEPT"))
		{
			string text = (string)SPContext.Current.List.RootFolder.GetProperty((object)"ProjectTargetEPT");
			if (ListEpts.Items.FindByValue(text) != null)
			{
				ListEpts.SelectedValue = text;
			}
		}
		if (_itemIds.Count == 1)
		{
			OkButton.Text = PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_CREATE_ONE_PROJ_BTN");
		}
		((Page)this).MaintainScrollPositionOnPostBack = true;
		HorizontalAlign horizontalAlign = ((!SPContext.Current.RegionalSettings.IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		HeaderCell1.HorizontalAlign = horizontalAlign;
		HeaderCell2.HorizontalAlign = horizontalAlign;
		HeaderCell3.HorizontalAlign = horizontalAlign;
	}

	public void CreateProjectBtn_Click(object sender, EventArgs e)
	{
		string invalidMappings = _settings.GetInvalidMappings();
		string text = ValidateUniqueProjectNames();
		if (!string.IsNullOrEmpty(invalidMappings))
		{
			DisplayError(PJUtility.GetLocalizedString("PROJECT_PWASETTINGS_DOUBLE_MAP_ERR", invalidMappings));
			return;
		}
		if (!string.IsNullOrEmpty(text))
		{
			DisplayError(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_INVALID_PROJ_NAME", text));
			return;
		}
		_settings.SaveMappings();
		SPFolder rootFolder = SPContext.Current.List.RootFolder;
		if (rootFolder.Properties.ContainsKey("ProjectTargetEPT"))
		{
			rootFolder.SetProperty((object)"ProjectTargetEPT", (object)ListEpts.SelectedValue);
		}
		else
		{
			rootFolder.AddProperty((object)"ProjectTargetEPT", (object)ListEpts.SelectedValue);
		}
		rootFolder.Update();
		Guid listId = SPContext.Current.ListId;
		Guid selectedEptGuid = _settings.GetSelectedEptGuid();
		Guid iD = SPContext.Current.Web.ID;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		foreach (int itemId in _itemIds)
		{
			CreateProjectFromListItemResultInfo createProjectFromListItemResultInfo = _settings.CreateProjectFromListItem(iD, listId, itemId, selectedEptGuid);
			string projectName = createProjectFromListItemResultInfo.projectName;
			ICollection<string> warnings = createProjectFromListItemResultInfo.Warnings;
			ICollection<string> errors = createProjectFromListItemResultInfo.Errors;
			stringBuilder.Append("<dl><dt>");
			if (errors.Count() > 0)
			{
				stringBuilder.Append(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_SUMMARY_FAILURE", projectName));
				stringBuilder.Append("</dt>");
				foreach (string item in errors)
				{
					stringBuilder.Append("<dd>" + item + "</dd>");
				}
			}
			else if (warnings.Count() > 0)
			{
				num++;
				num2++;
				stringBuilder.Append(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_SUMMARY_SUCCESS_WARNINGS", projectName));
				stringBuilder.Append("</dt>");
				foreach (string item2 in warnings)
				{
					stringBuilder.Append("<dd>" + item2 + "</dd>");
				}
			}
			else
			{
				num++;
				stringBuilder.Append(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_SUMMARY_SUCCESS", projectName));
				stringBuilder.Append("</dt>");
			}
			stringBuilder.Append("</dl>");
		}
		PrepCloseWindow(string.Empty);
		if (num == 0)
		{
			ResultHeader.Text = PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_FAIL_RESULT_HEADER", _itemIds.Count);
		}
		else if (num2 > 0)
		{
			ResultHeader.Text = PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_WARNING_RESULT_HEADER", num, _itemIds.Count);
		}
		else
		{
			ResultHeader.Text = PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_SUCCESS_RESULT_HEADER", num, _itemIds.Count);
		}
		ResultsContainer.Style["display"] = "inline-block";
		ResultsWindow.InnerHtml = stringBuilder.ToString();
	}

	public void BtnCancel_Click(object sender, EventArgs e)
	{
		if (SPContext.Current != null && SPContext.Current.IsPopUI)
		{
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
	}

	private string ValidateUniqueProjectNames()
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPList list = SPContext.Current.List;
		string text = _settings.GetSPFieldMappedToPSField("PROJ_NAME");
		if (string.IsNullOrEmpty(text))
		{
			text = "Title";
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list2 = new List<string>();
		foreach (int itemId in _itemIds)
		{
			SPListItem itemById = list.GetItemById(itemId);
			if (((SPItem)itemById)[text] == null)
			{
				stringBuilder.AppendFormat(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_EMPTY_PROJ_NAME", itemById.Name));
				continue;
			}
			string text2 = ((SPItem)itemById)[text].ToString();
			if (dictionary.ContainsKey(text2))
			{
				if (!list2.Contains(dictionary[text2]))
				{
					stringBuilder.AppendFormat(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_DUPLICATE_PROJ_NAME", dictionary[text2], text2));
					list2.Add(dictionary[text2]);
				}
				stringBuilder.AppendFormat(PJUtility.GetLocalizedString("PROJECT_PWASETTINGSDLG_DUPLICATE_PROJ_NAME", itemById.Name, text2));
			}
			else
			{
				dictionary.Add(text2, itemById.Name);
			}
		}
		return stringBuilder.ToString();
	}

	private void DisplayError(string errMsg)
	{
		ErrorLabel.Text = HttpUtility.HtmlEncode(errMsg);
	}

	private void PrepCloseWindow(string errMsg)
	{
		OkButton.Visible = false;
		BtnCancel.Text = PJUtility.GetLocalizedString("SHARED_CLOSE_BTN_TEXT");
		MappingPanel.Enabled = false;
		ListEpts.Enabled = false;
		DisplayError(errMsg);
	}
}
