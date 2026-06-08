using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CategoryWebPartToolPart : LevelHierarchyToolPart, ICallbackEventHandler
{
	private const string SourceDataSectionId = "sourceDataSection";

	private string categoryWebPartToolpartTitle = StringResourceManager.GetString((LocStringId)6344);

	private string listLabelText = StringResourceManager.GetString((LocStringId)7234);

	private string showPickerBrowseButtonLabelText = StringResourceManager.GetString((LocStringId)7235);

	private string browseListSmtButtonAccessibilityLabelText = StringResourceManager.GetString((LocStringId)7236);

	private string viewDropDownLabelText = StringResourceManager.GetString((LocStringId)7237);

	private CategoryWebPart catWP;

	private HtmlGenericControl SourceDataSection;

	private Table mainTable;

	private TableRow row;

	private TableCell cell;

	private Label listLabel;

	private Label listUrlLabel;

	private HtmlInputButton browseListSmtButton;

	private Label viewDropDownLabel;

	private HtmlSelect viewDropDown;

	private HtmlInputHidden hiddenWebUrlTextBox;

	private HtmlInputHidden hiddenListNameTextBox;

	private SPList SDList;

	private string _eventArgument;

	protected override string ToolPartTitle => categoryWebPartToolpartTitle;

	protected override string ToolPartQualifier => "CategoryWebPartToolPart";

	protected override int MaxColumns => 9;

	protected override void OnInit(EventArgs e)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Part)(object)this).Title = ((LevelHierarchyToolPart)this).ToolPartTitle;
		catWP = ((ToolPart)this).ParentToolPane.SelectedWebPart as CategoryWebPart;
		if (catWP == null)
		{
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7238));
		}
		((ToolPart)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(((Control)(object)this).Page, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15, true);
		((LevelHierarchyToolPart)this).ApplyStateField((Control)base.presentationSection, "presentationSection");
		addListSmtPickerControlClientScript();
		RegisterViewsDDClientCallBackCode();
		((EditorPart)this).OnPreRender(e);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		((LevelHierarchyToolPart)this).ApplyPresentationSectionChanges();
		ApplySourceDataSectionChanges();
		((ToolPart)this).ApplyChanges();
	}

	private void ApplySourceDataSectionChanges()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected I4, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		string value = hiddenWebUrlTextBox.Value;
		string value2 = hiddenListNameTextBox.Value;
		if (!string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value))
		{
			SPList list = GetList(value, value2);
			if (list == null)
			{
				throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7240));
			}
			int num = (int)list.BaseTemplate;
			if (num != 300)
			{
				throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7239));
			}
			catWP.WebUrl = value;
			catWP.SourceListName = value2;
		}
		foreach (string key in ((Control)(object)this).Page.Request.Form.Keys)
		{
			if (key.Contains("ViewDropDown") && SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1) != null)
			{
				catWP.ViewID = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1);
				break;
			}
		}
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		_eventArgument = eventArgument;
	}

	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(_eventArgument);
	}

	private static string InvokeCallbackEvent(string eventArg)
	{
		string[] array = eventArg.Split('|');
		string text = "";
		string text2 = "";
		string result = "";
		if (array.Length == 2)
		{
			text = array[0];
			text2 = array[1];
			result = GetViews(text, text2);
		}
		return result;
	}

	private static string GetViews(string webUrl, string listName)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		SPList list = GetList(webUrl, listName);
		if (list != null)
		{
			foreach (SPView item in (SPBaseCollection)list.Views)
			{
				SPView val = item;
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(val.Title));
				stringBuilder.Append("#;#");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(val.ID.ToString()));
				stringBuilder.Append("?");
			}
		}
		return stringBuilder.ToString();
	}

	private static SPList GetList(string webUrl, string listName)
	{
		//IL_0050: Expected O, but got Unknown
		try
		{
			SPSite site = SPContext.Current.Site;
			SPWeb val = null;
			val = site.OpenWeb(webUrl);
			return val.Lists[listName];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(946108535u, ULSCat.msoulscat_categorywebparttoolbar_cs, ULSTraceLevel.Medium, "Category WebPart ToolPart: Exception trying to get selected list. " + ex.StackTrace);
			return null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(946108536u, ULSCat.msoulscat_categorywebparttoolbar_cs, ULSTraceLevel.Medium, "Category WebPart ToolPart: Exception trying to get selected list. " + ((Exception)(object)ex3).StackTrace);
			return null;
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(946108537u, ULSCat.msoulscat_categorywebparttoolbar_cs, ULSTraceLevel.Medium, "Category WebPart ToolPart: Exception trying to get selected list. " + ex4.StackTrace);
			return null;
		}
	}

	private static SPList GetSDList(string url)
	{
		//IL_009c: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected I4, but got Unknown
		try
		{
			SPWeb val = SPControl.GetContextSite(HttpContext.Current).OpenWeb(url);
			SPListCollection lists = val.Lists;
			SPList result = null;
			if (lists != null)
			{
				foreach (SPList item in (SPBaseCollection)lists)
				{
					SPList val2 = item;
					if (val2 != null)
					{
						int num = (int)val2.BaseTemplate;
						if (num == 300)
						{
							result = val2;
							break;
						}
					}
				}
			}
			return result;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(946433390u, ULSCat.msoulscat_categorywebparttoolbar_cs, ULSTraceLevel.Medium, "Category WebPart ToolPart: Exception trying to get Sites list. " + ex.StackTrace);
			return null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(946433391u, ULSCat.msoulscat_categorywebparttoolbar_cs, ULSTraceLevel.Medium, "Category WebPart ToolPart: Exception trying to get Sites list. " + ((Exception)(object)ex3).StackTrace);
			return null;
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(946433392u, ULSCat.msoulscat_categorywebparttoolbar_cs, ULSTraceLevel.Medium, "Category WebPart ToolPart: Exception trying to get Sites list. " + ex4.StackTrace);
			return null;
		}
	}

	protected override void CreateChildControls()
	{
		((LevelHierarchyToolPart)this).CreatePresentationSection();
		((LevelHierarchyToolPart)this).PopulatePresentationSection();
		CreateSourceDataSection();
		PopulateSourceDataSection();
		((Control)this).CreateChildControls();
	}

	private void CreateSourceDataSection()
	{
		mainTable = new Table();
		mainTable.CellPadding = 2;
		mainTable.CellSpacing = 2;
		mainTable.Style["border-collapse"] = "collapse";
		listLabel = new Label();
		listLabel.Text = SPHttpUtility.HtmlEncode(listLabelText);
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(listLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		listUrlLabel = new Label();
		listUrlLabel.Width = Unit.Pixel(300);
		listUrlLabel.ID = ((LevelHierarchyToolPart)this).ToolPartQualifier + "ListNameTextBox";
		if (string.IsNullOrEmpty(catWP.SourceListName))
		{
			if (!string.IsNullOrEmpty(catWP.WebUrl))
			{
				SDList = GetSDList(catWP.WebUrl);
				if (SDList != null)
				{
					listUrlLabel.Text = SPHttpUtility.HtmlEncode(StringUtils.ConcatUrls(catWP.WebUrl, SDList.Title));
				}
			}
		}
		else if (!string.IsNullOrEmpty(catWP.WebUrl))
		{
			listUrlLabel.Text = SPHttpUtility.HtmlEncode(StringUtils.ConcatUrls(catWP.WebUrl, catWP.SourceListName));
		}
		browseListSmtButton = new HtmlInputButton();
		browseListSmtButton.Attributes.Add("Title", browseListSmtButtonAccessibilityLabelText);
		browseListSmtButton.ID = ((LevelHierarchyToolPart)this).ToolPartQualifier + "browseListSmtButton";
		browseListSmtButton.Attributes.Add("onClick", "mso_launchListSmtPicker()");
		browseListSmtButton.Value = showPickerBrowseButtonLabelText;
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div>"));
		tableCell.Controls.Add(listUrlLabel);
		tableCell.Controls.Add(browseListSmtButton);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		row = new TableRow();
		row.Cells.Add(tableCell);
		mainTable.Rows.Add(row);
		viewDropDownLabel = new Label();
		viewDropDownLabel.Text = SPHttpUtility.HtmlEncode(viewDropDownLabelText);
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(viewDropDownLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		viewDropDown = new HtmlSelect();
		viewDropDown.ID = ((LevelHierarchyToolPart)this).ToolPartQualifier + "ViewDropDown";
		viewDropDown.EnableViewState = false;
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(viewDropDown);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		hiddenWebUrlTextBox = new HtmlInputHidden();
		hiddenWebUrlTextBox.ID = ((LevelHierarchyToolPart)this).ToolPartQualifier + "HiddenWebUrlTextBox";
		if (!string.IsNullOrEmpty(catWP.WebUrl))
		{
			hiddenWebUrlTextBox.Value = catWP.WebUrl;
		}
		hiddenListNameTextBox = new HtmlInputHidden();
		hiddenListNameTextBox.ID = ((LevelHierarchyToolPart)this).ToolPartQualifier + "HiddenListNameTextBox";
		if (!string.IsNullOrEmpty(((DataFormWebPart)catWP).ListName))
		{
			hiddenListNameTextBox.Value = ((DataFormWebPart)catWP).ListName;
		}
		SourceDataSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, StringResourceManager.GetString((LocStringId)7320), StringResourceManager.GetString((LocStringId)7321), StringResourceManager.GetString((LocStringId)7322), "sourceDataSection", string.Empty, true);
		SourceDataSection.Controls.Add(mainTable);
		SourceDataSection.Controls.Add(hiddenWebUrlTextBox);
		SourceDataSection.Controls.Add(hiddenListNameTextBox);
		RegisterViewsDDClientCallBackCode();
	}

	private void PopulateSourceDataSection()
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		viewDropDown.Items.Clear();
		ListItem listItem = null;
		string text = hiddenWebUrlTextBox.Value;
		string text2 = hiddenListNameTextBox.Value;
		SPView val = null;
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(catWP.WebUrl))
		{
			text = catWP.WebUrl;
		}
		if (string.IsNullOrEmpty(text2))
		{
			if (!string.IsNullOrEmpty(catWP.SourceListName))
			{
				text2 = catWP.SourceListName;
			}
			else
			{
				if (SDList == null)
				{
					SDList = GetSDList(catWP.WebUrl);
				}
				if (SDList != null)
				{
					val = SDList.Views[SiteDirectoryUtil.CategoriesViewDisplayName];
				}
			}
		}
		if (SDList == null && val == null && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			SDList = GetList(text, text2);
		}
		if (SDList == null)
		{
			return;
		}
		foreach (SPView item in (SPBaseCollection)SDList.Views)
		{
			SPView val2 = item;
			listItem = new ListItem(val2.Title, val2.ID.ToString());
			if (!string.IsNullOrEmpty(catWP.ViewID))
			{
				listItem.Selected = val2.ID.ToString().Equals(catWP.ViewID, StringComparison.OrdinalIgnoreCase);
			}
			else if (val != null)
			{
				listItem.Selected = val2.ID.Equals(val.ID);
			}
			viewDropDown.Items.Add(listItem);
		}
	}

	private void addListSmtPickerControlClientScript()
	{
		string text = "\r\n                function mso_launchListSmtPicker()\r\n                {\r\n                    if (!document.getElementById) return;\r\n                    \r\n                    var listTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(listUrlLabel.ClientID) + "');\r\n                    if (listTextBox == null) return;\r\n                    var serverUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Site.ServerRelativeUrl) + "';\r\n                    var hiddenWebUrlTextbox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(hiddenWebUrlTextBox.ClientID) + "');\r\n                    var hiddenListNameTextbox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(hiddenListNameTextBox.ClientID) + "');\r\n                    var callback = function(results)\r\n                    {\r\n                        if (results == null \r\n                        || results[1] == null\r\n                        || results[2] == null) return;\r\n                    \r\n                        var listUrl = '/';\r\n                        if (results[1].charAt(0) == '/') results[1] = results[1].substring(1);\r\n                        listUrl = listUrl + results[1];\r\n                        \r\n                        hiddenWebUrlTextbox.value = listUrl;                        \r\n                        hiddenListNameTextbox.value = results[2];\r\n\r\n                        if (listUrl.substring(listUrl.length-1) != '/') listUrl = listUrl + '/';\r\n                        if (results[2].charAt(0) == '/') results[2] = results[2].substring(1);\r\n                        listUrl = listUrl + results[2];\r\n                        listTextBox.innerText = listUrl;\r\n                    };\r\n                    LaunchPickerTreeDialog('CategoryWebPartPickerSelectListTitle','CategoryWebPartPickerSelectListText','websLists','', serverUrl,'','','','/_layouts/images/smt_icon.gif','', callback, '', '');\r\n                    \r\n                    var viewDropDown = document.getElementById(\"" + viewDropDown.ClientID + "\");\r\n                    viewDropDown.length = 0;\r\n\r\n                    PopulateViewDD(hiddenWebUrlTextbox.value + '|' +  hiddenListNameTextbox.value, 'context');\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(CategoryWebPartToolPart), "mso_launchListSmtPicker", text);
	}

	private void RegisterViewsDDClientCallBackCode()
	{
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "evntArg", "PopulateViewDDClientCallback", "context", "PopulateViewDDClientCallbackError", useAsync: true);
		string text = "function PopulateViewDD(evntArg, context) { " + callbackEventReference + "; }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(CategoryWebPartToolPart), "PopulateViewDD", text);
		string text2 = "\r\n                function PopulateViewDDClientCallback(result,context)\r\n                {\r\n                    var viewDropDown = document.getElementById(\"" + viewDropDown.ClientID + "\");\r\n                    if(!viewDropDown)\r\n                        return;\r\n                    viewDropDown.length = 0;\r\n                    if(!result)\r\n                        return;\r\n                    var rows = result.split('?'); \r\n                    if(rows.length == 2)\r\n                    {\r\n                        var option = document.createElement(\"OPTION\");\r\n                        option.innerText = '';\r\n                        option.value= '';\r\n                        viewDropDown.appendChild(option);\r\n                    }\r\n                    for (var i = 0; i < (rows.length -1 ); ++i)\r\n                    {\r\n                        var values = rows[i].split('#;#');\r\n                        var option = document.createElement(\"OPTION\");\r\n                        option.text = unescapeProperly(values[0]);     \r\n                        option.value = unescapeProperly(values[1]);\r\n                        viewDropDown.options.add(option);\r\n                    }\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(CategoryWebPartToolPart), "RegisterViewsDDClientCallBackCode", text2);
		string text3 = "\r\n            function PopulateViewDDClientCallbackError(result, clientsideString)\r\n            { \r\n                alert(result);               \r\n            }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(CategoryWebPartToolPart), "PopulateViewDDClientCallbackError", text3);
	}
}
