using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EntityEditorWithPicker : EntityEditor
{
	private const string strPickerDialogType = "PICKERDIALOGTYPE";

	private const int DefaultDialogWidth = 450;

	private const int DefaultDialogHeight = 500;

	private const string strCheckButtonImageName = "CHECKBUTTONIMAGENAME";

	private const string strCreateButtonText = "CREATEBUTTONTEXT";

	private const string strCreateButtonOnClientClick = "CREATEBUTTONONCLIENTCLICK";

	private const string strPickerDialogToolTip = "PICKERDIALOGTOOLTIP";

	private const string strCheckItemToolTip = "CHECKITEM";

	private const string strShowButtons = "SHOWBUTTONS";

	private const string strEnableBrowse = "EnableBrowse";

	private const string strPlaceButtonsUnderEntityEditor = "BUTTONPOSITION";

	private const string strShowErrorPlaceHolder = "SHOWERRORPLACEHOLDER";

	private const string strDoPostBackOnResolve = "DOPOSTBACKONRESOLVE";

	private HyperLink CheckNames;

	private HyperLink Browse;

	private HtmlInputButton CreateButton;

	private LiteralControl CreateButtonSeparator;

	private Label LabelInputDescription;

	private Control InputDescriptionContainer;

	private string NoMatches = SPResource.GetString("PickerDialogNoMatchingNames");

	private string MoreItems = SPResource.GetString("PickerDialogMoreNames");

	private string CheckItemText = SPResource.GetString("PeoplePickerCheckNamesToolTip");

	private string DefaultDisabledCheckNamesImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/disacnbk.gif";

	private string DefaultBrowseButtonImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/addressbook.gif";

	private string DefaultDisabledBrowseButtonImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/disadrbk.gif";

	private bool defaultShowErrorPlaceHolder = true;

	private bool defaultDoPostBackOnResolve;

	public Type PickerDialogType
	{
		get
		{
			return (Type)ViewState["PICKERDIALOGTYPE"];
		}
		set
		{
			ViewState["PICKERDIALOGTYPE"] = value;
		}
	}

	public virtual string DialogTitle
	{
		get
		{
			if (ViewState["DialogTitle"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["DialogTitle"] = value;
		}
	}

	public virtual string DialogImage
	{
		get
		{
			return (string)ViewState["DialogImage"];
		}
		set
		{
			ViewState["DialogImage"] = value;
		}
	}

	public virtual int DialogWidth
	{
		get
		{
			object obj = ViewState["DialogWidth"];
			if (obj == null)
			{
				string s = SPResource.GetString("PickerDialogWidth");
				int result = 0;
				if (int.TryParse(s, out result) && result > 0)
				{
					return result;
				}
				return 450;
			}
			return (int)obj;
		}
		set
		{
			ViewState["DialogWidth"] = value;
		}
	}

	public virtual int DialogHeight
	{
		get
		{
			object obj = ViewState["DialogHeight"];
			if (obj == null)
			{
				string s = SPResource.GetString("PickerDialogHeight");
				int result = 0;
				if (int.TryParse(s, out result) && result > 0)
				{
					return result;
				}
				return 500;
			}
			return (int)obj;
		}
		set
		{
			ViewState["DialogHeight"] = value;
		}
	}

	protected virtual string DefaultCheckButtonImageName => "/" + SPUtility.ContextLayoutsFolder + "/images/checkitems.gif";

	public string CheckButtonImageName
	{
		get
		{
			if (ViewState["CHECKBUTTONIMAGENAME"] == null)
			{
				return DefaultCheckButtonImageName;
			}
			return (string)ViewState["CHECKBUTTONIMAGENAME"];
		}
		set
		{
			ViewState["CHECKBUTTONIMAGENAME"] = value;
		}
	}

	public virtual string BrowseButtonImageName
	{
		get
		{
			if (ViewState["BrowseButtonImageName"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["BrowseButtonImageName"];
		}
		set
		{
			ViewState["BrowseButtonImageName"] = value;
		}
	}

	public virtual string DisabledBrowseButtonImageName
	{
		get
		{
			if (ViewState["DisabledBrowseButtonImageName"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["DisabledBrowseButtonImageName"];
		}
		set
		{
			ViewState["DisabledBrowseButtonImageName"] = value;
		}
	}

	public virtual string DisabledCheckNamesButtonImageName
	{
		get
		{
			if (ViewState["DisabledCheckNamesButtonImageName"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["DisabledCheckNamesButtonImageName"];
		}
		set
		{
			ViewState["DisabledCheckNamesButtonImageName"] = value;
		}
	}

	public virtual string BrowseButtonToolTip
	{
		get
		{
			if (ViewState["BrowseButtonToolTip"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["BrowseButtonToolTip"];
		}
		set
		{
			ViewState["BrowseButtonToolTip"] = value;
		}
	}

	public virtual string CreateButtonText
	{
		get
		{
			if (ViewState["CREATEBUTTONTEXT"] == null)
			{
				return SPResource.GetString("PickerDialogCreateButton");
			}
			return (string)ViewState["CREATEBUTTONTEXT"];
		}
		set
		{
			ViewState["CREATEBUTTONTEXT"] = value;
		}
	}

	public virtual string CreateButtonOnClientClick
	{
		get
		{
			return (string)ViewState["CREATEBUTTONONCLIENTCLICK"];
		}
		set
		{
			ViewState["CREATEBUTTONONCLIENTCLICK"] = value;
		}
	}

	public virtual string NoMatchesText => NoMatches;

	public virtual string MoreItemsText => MoreItems;

	public virtual string PickerDialogToolTip
	{
		get
		{
			if (ViewState["PICKERDIALOGTOOLTIP"] == null)
			{
				return SPResource.GetString("PeopleEditorTitle");
			}
			return (string)ViewState["PICKERDIALOGTOOLTIP"];
		}
		set
		{
			ViewState["PICKERDIALOGTOOLTIP"] = value;
		}
	}

	public virtual string CheckItemToolTip
	{
		get
		{
			if (ViewState["CHECKITEM"] == null)
			{
				return CheckItemText;
			}
			return (string)ViewState["CHECKITEM"];
		}
		set
		{
			ViewState["CHECKITEM"] = value;
		}
	}

	public bool ShowButtons
	{
		get
		{
			if (ViewState["SHOWBUTTONS"] == null)
			{
				return true;
			}
			return (bool)ViewState["SHOWBUTTONS"];
		}
		set
		{
			ViewState["SHOWBUTTONS"] = value;
		}
	}

	public string InputDescription
	{
		get
		{
			if (!(ViewState["InputDescription"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		set
		{
			ViewState["InputDescription"] = value;
		}
	}

	public bool EnableBrowse
	{
		get
		{
			if (ViewState["EnableBrowse"] == null)
			{
				return true;
			}
			return (bool)ViewState["EnableBrowse"];
		}
		set
		{
			ViewState["EnableBrowse"] = value;
		}
	}

	public bool PlaceButtonsUnderEntityEditor
	{
		get
		{
			object obj = ViewState["BUTTONPOSITION"];
			if (obj == null)
			{
				return DefaultPlaceButtonsUnderEntityEditor;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["BUTTONPOSITION"] = value;
		}
	}

	protected virtual bool DefaultPlaceButtonsUnderEntityEditor => false;

	public bool ShowErrorPlaceHolder
	{
		get
		{
			object obj = ViewState["SHOWERRORPLACEHOLDER"];
			if (obj == null)
			{
				return defaultShowErrorPlaceHolder;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["SHOWERRORPLACEHOLDER"] = value;
		}
	}

	public bool DoPostBackOnResolve
	{
		get
		{
			object obj = ViewState["DOPOSTBACKONRESOLVE"];
			if (obj == null)
			{
				return defaultDoPostBackOnResolve;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["DOPOSTBACKONRESOLVE"] = value;
		}
	}

	internal bool IsBrowseButtonEnabled
	{
		get
		{
			if (Browse != null)
			{
				return Browse.Enabled;
			}
			return false;
		}
	}

	internal string BrowseButtonAbsoluteId
	{
		get
		{
			if (Browse != null)
			{
				return Browse.ClientID;
			}
			return string.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("nowrap", "true");
		tableCell.VerticalAlign = VerticalAlign.Top;
		CheckNames = new HyperLink();
		CheckNames.ID = "checkNames";
		tableCell.Style.Add("padding-left", "5px");
		tableCell.Style.Add("float", "right");
		tableCell.Controls.Add(CheckNames);
		tableCell.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode(SPResource.GetString("PickerSpace"))));
		Browse = new HyperLink();
		Browse.ID = "browse";
		tableCell.Controls.Add(Browse);
		CreateButtonSeparator = new LiteralControl(SPHttpUtility.NoEncode(SPResource.GetString("PickerSpace")));
		tableCell.Controls.Add(CreateButtonSeparator);
		CreateButton = new HtmlInputButton();
		CreateButton.Attributes.Add("accesskey", SPResource.GetString("PickerDialogCreateButtonAccessKey"));
		CreateButton.ID = "CreateItem";
		CreateButton.Attributes.Add("class", "ms-buttonheightwidth");
		CreateButton.CausesValidation = false;
		CreateButton.Attributes.Add("tabindex", InternalTabIndex.ToString(CultureInfo.InvariantCulture));
		tableCell.Controls.Add(CreateButton);
		TableCell tableCell2 = new TableCell();
		LabelInputDescription = new Label();
		LabelInputDescription.Font.Size = FontUnit.Point(8);
		tableCell2.Controls.Add(LabelInputDescription);
		if (PlaceButtonsUnderEntityEditor)
		{
			if (ShowButtons)
			{
				tableCell2.VerticalAlign = VerticalAlign.Top;
				tableCell.VerticalAlign = VerticalAlign.Top;
				Table table = new Table();
				table.CellPadding = 0;
				table.CellSpacing = 0;
				table.Width = Unit.Percentage(100.0);
				TableRow tableRow = new TableRow();
				tableCell2.Width = Unit.Percentage(88.0);
				tableRow.Cells.Add(tableCell2);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				TableRow tableRow2 = new TableRow();
				TableCell tableCell3 = new TableCell();
				tableCell3.Controls.Add(table);
				tableRow2.Cells.Add(tableCell3);
				tableRow2.Style.Add(HtmlTextWriterStyle.PaddingTop, "2");
				TableLayout.Rows.Add(tableRow2);
			}
			return;
		}
		TableRow tableRow3 = TableLayout.Rows[0];
		if (ShowButtons)
		{
			tableRow3.Cells[0].Width = Unit.Percentage(88.0);
		}
		tableRow3.VerticalAlign = VerticalAlign.Bottom;
		if (ShowButtons)
		{
			tableRow3.Cells.Add(tableCell);
			tableCell.HorizontalAlign = HorizontalAlign.Center;
		}
		if (!string.IsNullOrEmpty(base.CannotBeBlankErrorMessage))
		{
			TableCell tableCell4 = new TableCell();
			tableCell4.ID = "asterixCell";
			tableCell4.HorizontalAlign = HorizontalAlign.Right;
			tableCell4.VerticalAlign = VerticalAlign.Top;
			tableCell4.Attributes.Add("nowrap", "true");
			tableCell4.Style.Add("padding-left", "2px");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlGenericControl.Attributes.Add("display", "inline");
			htmlGenericControl.Attributes.Add("position", "absolute");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div style=\"display: inline-block; vertical-align:top;overflow: hidden; width: 9px; position: relative;height: 10px\"> ");
			stringBuilder.Append("<img style=\"left: -46px; position: absolute; top: -10px\" alt=\"\" src=\"/");
			stringBuilder.Append(SPUtility.ContextLayoutsFolder);
			stringBuilder.Append("/inc/MergedImage1.gif\"/></div>");
			htmlGenericControl.InnerHtml = stringBuilder.ToString();
			tableCell4.Controls.Add(htmlGenericControl);
			tableRow3.Cells.Add(tableCell4);
			if (PreferContentEditableDiv)
			{
				base.UpLevelDiv.Attributes.Add("isBlankRuleSet", "true");
			}
			else if (base.UseContentEditableControl)
			{
				base.UpLevelDiv.Attributes.Add("isBlankRuleSet", "true");
			}
			else
			{
				base.DownLevelTextBox.Attributes.Add("isBlankRuleSet", "true");
			}
		}
		tableRow3 = TableLayout.Rows[1];
		if (ShowButtons)
		{
			tableRow3.Cells[0].ColumnSpan = 3;
		}
		tableRow3 = new TableRow();
		tableRow3.Cells.Add(tableCell2);
		if (ShowButtons)
		{
			tableCell2.ColumnSpan = 3;
		}
		TableLayout.Rows.Add(tableRow3);
		InputDescriptionContainer = tableRow3;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.Validated)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		base.Validate();
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.CssClass = "ms-error";
		if (IsIE55Plus() || !ShowErrorPlaceHolder)
		{
			table.Visible = false;
		}
		if (ErrorPlaceHolder != null)
		{
			ErrorPlaceHolder.Controls.Add(table);
		}
		foreach (PickerEntity entity in base.Entities)
		{
			if (entity.IsResolved)
			{
				continue;
			}
			if (ErrorPlaceHolder != null)
			{
				TableRow tableRow = new TableRow();
				TableCell tableCell = new TableCell();
				tableRow.Controls.Add(tableCell);
				Image image = new Image();
				image.ImageUrl = contextWeb.Url + "/" + SPUtility.ContextLayoutsFolder + "/images/crit_16.gif";
				tableCell.Controls.Add(image);
				tableCell = new TableCell();
				tableRow.Controls.Add(tableCell);
				tableCell.CssClass = "ms-error";
				Literal literal = new Literal();
				literal.Text = "<span style='color:red;'>" + SPHttpUtility.HtmlEncode(entity.Key) + ": " + SPHttpUtility.HtmlEncode(entity.Description) + "</span>";
				tableCell.Controls.Add(literal);
				table.Controls.Add(tableRow);
			}
			PickerEntity[] array = ResolveErrorBySearch(entity.Key);
			ArrayList arrayList = new ArrayList();
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					arrayList.Add(array[i]);
					if (arrayList.Count == 10)
					{
						break;
					}
				}
			}
			entity.MultipleMatches.Clear();
			entity.MultipleMatches.AddRange(arrayList);
		}
		if (base.IsValid)
		{
			base.ErrorMessage = string.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.Attributes["NoMatchesText"] = NoMatchesText;
		base.Attributes["MoreItemsText"] = MoreItemsText;
		base.Attributes["RemoveText"] = SPResource.GetString("PickerDialogRemove");
		EnsureChildControls();
		CheckNames.NavigateUrl = "javascript:";
		CheckNames.ToolTip = CheckItemToolTip;
		CheckNames.Text = CheckItemToolTip;
		CheckNames.ImageUrl = CheckButtonImageName;
		CheckNames.Visible = ShowButtons;
		CheckNames.TabIndex = InternalTabIndex;
		CheckNames.TabIndex = InternalTabIndex;
		CheckNames.Enabled = Enabled;
		if (CheckNames.Enabled)
		{
			CheckNames.Attributes["onclick"] = " if(!ValidatePickerControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "')){ ShowValidationError(); return false;} var arg=getUplevel('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "'); var ctx='" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "';EntityEditorSetWaitCursor(ctx);" + Page.ClientScript.GetCallbackEventReference(this, "arg", "EntityEditorHandleCheckNameResult", "ctx", "EntityEditorHandleCheckNameError", useAsync: true) + (DoPostBackOnResolve ? ";schedulePostBack()" : "") + ";return false;";
		}
		else
		{
			CheckNames.Attributes["onclick"] = "return false;";
		}
		if (!Enabled)
		{
			CreateButton.Attributes.Add("disabled", "disabled");
			CheckNames.ImageUrl = (string.IsNullOrEmpty(DisabledCheckNamesButtonImageName) ? DefaultDisabledCheckNamesImageName : DisabledCheckNamesButtonImageName);
		}
		else
		{
			CreateButton.Attributes.Remove("disabled");
		}
		Browse.Enabled = Enabled && EnableBrowse;
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(EntityEditorWithPicker), "__Dialog__" + ClientID))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			string serverRelativeUrl = contextWeb.ServerRelativeUrl;
			SPPageContentManager.RegisterClientScriptBlock(this, typeof(EntityEditorWithPicker), "__Dialog__" + ClientID, "\r\n                    " + PickerDialog.PickerActivateScript(this, serverRelativeUrl, DialogTitle, DialogImage));
		}
		ScriptLink.RegisterCore(Page, defer: true);
		HtcMenuClientFiles.RegisterScript(Page);
		ScriptLink.RegisterScriptAfterUI(this, Page, "ie55up.js", SPUtility.ContextCompatibilityLevel < 15);
		PickerDialog.RegisterPickerReturnValueHiddenFields(Page);
		Browse.ToolTip = (string.IsNullOrEmpty(BrowseButtonToolTip) ? SPResource.GetString("PickerDialogBrowseButtonToolTip") : BrowseButtonToolTip);
		Browse.Text = Browse.ToolTip;
		if (Browse.Enabled)
		{
			Browse.NavigateUrl = "javascript:";
			Browse.Attributes["onclick"] = "__Dialog__" + ClientID + "(); return false;";
			Browse.ImageUrl = (string.IsNullOrEmpty(BrowseButtonImageName) ? DefaultBrowseButtonImageName : BrowseButtonImageName);
		}
		else
		{
			Browse.ImageUrl = (string.IsNullOrEmpty(DisabledBrowseButtonImageName) ? DefaultDisabledBrowseButtonImageName : DisabledBrowseButtonImageName);
			Browse.Attributes["onclick"] = "return false;";
		}
		Browse.TabIndex = InternalTabIndex;
		CheckNames.Visible = ShowButtons;
		Browse.Visible = ShowButtons;
		CreateButton.Value = CreateButtonText;
		if (!string.IsNullOrEmpty(CreateButtonOnClientClick))
		{
			CreateButton.Attributes.Add("onclick", CreateButtonOnClientClick);
		}
		CreateButton.Visible = ShowButtons && !string.IsNullOrEmpty(CreateButtonOnClientClick);
		CreateButtonSeparator.Visible = CreateButton.Visible;
		if (!base.IsValid)
		{
			ErrorLabel.Text = (base.DoEncodeErrorMessage ? SPHttpUtility.HtmlEncode(base.ErrorMessage) : SPHttpUtility.NoEncode(base.ErrorMessage));
			ErrorLabel.Visible = true;
		}
		if (base.AllowTypeIn && !string.IsNullOrEmpty(InputDescription))
		{
			LabelInputDescription.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(InputDescription);
		}
		else if (InputDescriptionContainer != null)
		{
			InputDescriptionContainer.Visible = false;
		}
		base.OnPreRender(e);
	}
}
