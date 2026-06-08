using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EditPropertyDisplayNames : WebControl
{
	private const string c_DisplayNamesXmlHiddenFieldId = "__PropDisplayNames__";

	private const string c_DisplayNameHiddenFieldId = "__PropDisplayNameMain__";

	private const string c_TextBoxIdPrefix = "txb";

	private const string c_DeleteButtonIdPrefix = "dellang";

	private const string c_TextBoxNewId = "txbNewLang";

	private const string c_DropDownNewId = "ddlNewLang";

	private const string c_DeleteButtonNewId = "btnDelNewLang";

	private const int numRowsFromBottomToAddNewLanguage = 2;

	private const int numRowsFromBottomToLanguageButton = 1;

	private bool m_bHasAddedNewLanguageRow;

	private ArrayList m_languages = new ArrayList();

	private Dictionary<int, string> m_htLanguages = new Dictionary<int, string>();

	private Dictionary<int, string> m_htDisplayNames;

	private Table m_Table;

	private bool m_bHasLoadedChildControls;

	private int MaxLength
	{
		get
		{
			if (!(SPRequestParameterUtility.GetValue<string>(Page.Request, "Mode") == "0"))
			{
				return 512;
			}
			return 50;
		}
	}

	private bool AllowNoDisplayNames => false;

	private bool IsAddButtonEnabled
	{
		get
		{
			object obj = ViewState["IsAddButtonEnabled"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["IsAddButtonEnabled"] = value;
		}
	}

	public bool AllLanguagesAreApplied
	{
		get
		{
			EnsureLanguageDisplayNames();
			foreach (int language in m_languages)
			{
				if (!m_htDisplayNames.ContainsKey(language))
				{
					return false;
				}
			}
			return true;
		}
	}

	private void SetErrorMessage(string errorMsg)
	{
		PageLevelError pageLevelError = (PageLevelError)ProfilePropertyLoader.FindControl(Page, typeof(PageLevelError));
		if (pageLevelError != null)
		{
			pageLevelError.ErrorText = errorMsg;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (m_htDisplayNames != null && Page.IsPostBack)
		{
			SPPageContentManager.RegisterHiddenField(Page, "__PropDisplayNames__", LocalizedStringManager.SerializeLocalizedStrings(m_htDisplayNames));
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (ValidateInput())
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "__SAVE__", "\r\n\t\t\t\t\twindow.parent.frameElement.commitPopup('" + SPHttpUtility.EcmaScriptStringLiteralEncode((m_htDisplayNames != null) ? LocalizedStringManager.SerializeLocalizedStrings(m_htDisplayNames) : "") + "');\r\n\t\t\t\t\t");
		}
	}

	protected override void OnLoad(EventArgs ea)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)Page.Master).OkButton.Click += OkButton_Click;
		if (!Page.IsPostBack)
		{
			string script = "\r\n<input type=hidden id='" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PropDisplayNames__") + "' name='" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PropDisplayNames__") + "'>\r\n<input type=hidden id='" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PropDisplayNameMain__") + "' name='" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PropDisplayNameMain__") + "'>\r\n<script>\r\nvar form = document.forms[0];\r\nvar args = window.parent.frameElement.dialogArgs;\r\nif (args != null)\r\n{\r\n\tvar xmlField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PropDisplayNames__") + "');\r\n\txmlField.value = args[0];\r\n\tvar dispField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("__PropDisplayNameMain__") + "');\r\n\tdispField.value = args[1];\r\n}\r\nform.submit();\r\n</script>\r\n";
			Page.ClientScript.RegisterStartupScript(GetType(), "__DIALOGREDIRECT__", script);
		}
		try
		{
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			int installedDefaultLanguage = proxy.InstalledDefaultLanguage;
			string text = SPRequestParameterUtility.GetValue<string>(Page.Request, "__PropDisplayNames__", (SPRequestParameterSource)1);
			if (text != null && text.Equals("undefined", StringComparison.OrdinalIgnoreCase))
			{
				text = null;
			}
			if (!string.IsNullOrEmpty(text))
			{
				m_htDisplayNames = LocalizedStringManager.DeserializeLocalizedStrings(text);
			}
			else if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "Name")))
			{
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Name");
				UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
				ProfileSubtypeProperty profileSubtypeProperty = userProfile.Properties.GetPropertyByName(value);
				if (profileSubtypeProperty == null)
				{
					profileSubtypeProperty = userProfile.Properties.GetSectionByName(value);
				}
				m_htDisplayNames = ((SPRequestParameterUtility.GetValue<string>(Page.Request, "Mode") == "0") ? profileSubtypeProperty.CoreProperty.DisplayNameLocalized.m_htStrings : profileSubtypeProperty.CoreProperty.DescriptionLocalized.m_htStrings);
				m_htDisplayNames[installedDefaultLanguage] = SPRequestParameterUtility.GetValue<string>(Page.Request, "__PropDisplayNameMain__", (SPRequestParameterSource)1);
			}
			else
			{
				if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "__PropDisplayNameMain__", (SPRequestParameterSource)1)))
				{
					SetErrorMessage(StringResourceManager.GetString((LocStringId)1923));
					return;
				}
				m_htDisplayNames = new Dictionary<int, string>();
				m_htDisplayNames[installedDefaultLanguage] = SPRequestParameterUtility.GetValue<string>(Page.Request, "__PropDisplayNameMain__", (SPRequestParameterSource)1);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593975u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error loading property display name xml: {0}.", ex);
			SetErrorMessage(StringResourceManager.GetString((LocStringId)1921));
			return;
		}
		EnsureChildControls();
		base.OnLoad(ea);
	}

	protected override void EnsureChildControls()
	{
		if (m_bHasLoadedChildControls || m_htDisplayNames == null)
		{
			return;
		}
		Controls.Clear();
		m_Table = new Table();
		m_Table.CssClass = "ms-vb";
		m_Table.CellSpacing = 2;
		m_Table.CellPadding = 2;
		Controls.Add(m_Table);
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		int installedDefaultLanguage = proxy.InstalledDefaultLanguage;
		string value = string.Empty;
		m_htDisplayNames.TryGetValue(installedDefaultLanguage, out value);
		m_Table.Rows.Add(BuildOneHeaderRow(StringResourceManager.GetString((LocStringId)1915)));
		m_Table.Rows.Add(BuildOneLanguageRow(installedDefaultLanguage, GetLanguageDisplayNameFromLcid(installedDefaultLanguage), value, bCanDelete: false));
		m_Table.Rows.Add(BuildOneSeparatorRow());
		m_Table.Rows.Add(BuildOneHeaderRow(StringResourceManager.GetString((LocStringId)1916)));
		EnsureLanguageDisplayNames();
		foreach (int language in m_languages)
		{
			if (language != installedDefaultLanguage && m_htDisplayNames.ContainsKey(language))
			{
				m_Table.Rows.Add(BuildOneLanguageRow(language, GetLanguageDisplayNameFromLcid(language), m_htDisplayNames[language], bCanDelete: true));
			}
		}
		if (IsAddButtonEnabled)
		{
			m_Table.Rows.Add(BuildAddNewLanguageRow());
			m_bHasAddedNewLanguageRow = true;
		}
		m_Table.Rows.Add(BuildOneAddLanguageButtonRow());
		m_bHasLoadedChildControls = true;
	}

	private static TableRow BuildOneSeparatorRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 5;
		Table table = new Table();
		table.CellSpacing = 0;
		table.CellPadding = 0;
		table.Width = new Unit(100.0, UnitType.Percentage);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		tableCell2.CssClass = "ms-sectionline";
		tableCell2.Height = new Unit(1.0, UnitType.Pixel);
		tableCell2.Controls.Add(new LiteralControl("<img src='/_layouts/images/blank.gif' alt='' height=1 width=1>"));
		tableRow2.Controls.Add(tableCell2);
		table.Rows.Add(tableRow2);
		tableCell.Controls.Add(table);
		tableRow.Controls.Add(tableCell);
		return tableRow;
	}

	private static TableRow BuildOneHeaderRow(string headerText)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: true));
		tableRow.Controls.Add(tableCell);
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: false));
		tableCell.ColumnSpan = 3;
		tableCell.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(headerText)));
		return tableRow;
	}

	private TableRow BuildOneAddLanguageButtonRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: true));
		tableRow.Controls.Add(tableCell);
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: false));
		LinkButton linkButton = new LinkButton();
		linkButton.ID = "btnAddLang";
		linkButton.CssClass = "ms-vb";
		linkButton.Command += AddNewLanguageButton_Click;
		linkButton.Text = SPHttpUtility.HtmlEncode("  " + StringResourceManager.GetString((LocStringId)1920) + "  ");
		tableCell.Controls.Add(linkButton);
		return tableRow;
	}

	public void AddNewLanguageButton_Click(object sender, CommandEventArgs e)
	{
		EnsureChildControls();
		if (ValidateInput())
		{
			_ = (DropDownList)RecursiveFindControl(this, "ddlNewLang");
			if (AllLanguagesAreApplied)
			{
				SetErrorMessage(StringResourceManager.GetString((LocStringId)1922));
			}
			else if (!m_bHasAddedNewLanguageRow)
			{
				m_Table.Rows.AddAt(checked(m_Table.Rows.Count - 1), BuildAddNewLanguageRow());
				m_bHasAddedNewLanguageRow = true;
				IsAddButtonEnabled = true;
			}
		}
	}

	private static TableCell BuildOneSpacerCell(bool leftSide)
	{
		TableCell tableCell = new TableCell();
		if (leftSide)
		{
			tableCell.Width = new Unit(12.0, UnitType.Pixel);
		}
		else
		{
			tableCell.Width = new Unit(25.0, UnitType.Pixel);
		}
		return tableCell;
	}

	private TableRow BuildOneLanguageRow(int lcid, string lcidDisplayName, string text, bool bCanDelete)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: true));
		tableRow.Controls.Add(tableCell);
		tableRow.Controls.Add(tableCell2);
		tableRow.Controls.Add(tableCell3);
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: false));
		tableCell.Width = new Unit(175.0, UnitType.Pixel);
		tableCell2.Width = new Unit(200.0, UnitType.Pixel);
		tableCell3.Width = new Unit(200.0, UnitType.Pixel);
		LiteralControl child = new LiteralControl(SPHttpUtility.HtmlEncode(lcidDisplayName));
		tableCell.CssClass = "ms-smallheader";
		tableCell.Controls.Add(child);
		TextBox textBox = new TextBox();
		textBox.ID = "txb" + lcid.ToString(CultureInfo.InvariantCulture);
		textBox.CssClass = "ms-vb";
		textBox.Style.Add(HtmlTextWriterStyle.Width, "200px");
		textBox.Text = text;
		textBox.MaxLength = MaxLength;
		textBox.Enabled = bCanDelete;
		tableCell2.Controls.Add(textBox);
		if (bCanDelete)
		{
			LinkButton linkButton = new LinkButton();
			linkButton.ID = "dellang" + lcid.ToString(CultureInfo.InvariantCulture);
			linkButton.CssClass = "ms-vb";
			linkButton.Command += DeleteLanguageText_Click;
			linkButton.Text = SPHttpUtility.HtmlEncode("  " + StringResourceManager.GetString((LocStringId)1817) + "  ");
			tableCell3.Controls.Add(linkButton);
		}
		return tableRow;
	}

	private TableRow BuildAddNewLanguageRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: true));
		tableRow.Controls.Add(tableCell);
		tableRow.Controls.Add(tableCell2);
		tableRow.Controls.Add(tableCell3);
		tableRow.Controls.Add(BuildOneSpacerCell(leftSide: false));
		DropDownList dropDownList = new DropDownList();
		dropDownList.Width = new Unit(175.0, UnitType.Pixel);
		dropDownList.ID = "ddlNewLang";
		tableCell.Controls.Add(dropDownList);
		RepopulateDropDownListLanguages(dropDownList);
		TextBox textBox = new TextBox();
		textBox.CssClass = "ms-vb";
		textBox.ID = "txbNewLang";
		textBox.Style.Add(HtmlTextWriterStyle.Width, "200px");
		textBox.MaxLength = MaxLength;
		tableCell2.Controls.Add(textBox);
		LinkButton linkButton = new LinkButton();
		linkButton.ID = "btnDelNewLang";
		linkButton.Width = new Unit(200.0, UnitType.Pixel);
		linkButton.CssClass = "ms-vb";
		linkButton.Text = SPHttpUtility.HtmlEncode("  " + StringResourceManager.GetString((LocStringId)1817) + "  ");
		linkButton.Command += DeleteLanguageText_Click;
		tableCell3.Controls.Add(linkButton);
		return tableRow;
	}

	private void DeleteLanguageText_Click(object sender, CommandEventArgs e)
	{
		EnsureChildControls();
		LinkButton linkButton = (LinkButton)sender;
		if (!linkButton.ID.Equals("btnDelNewLang"))
		{
			string s = linkButton.ID.Substring("dellang".Length);
			int key = int.Parse(s, CultureInfo.InvariantCulture);
			if (m_htDisplayNames.ContainsKey(key))
			{
				m_htDisplayNames.Remove(key);
			}
			DropDownList ddlLanguages = (DropDownList)RecursiveFindControl(this, "ddlNewLang");
			RepopulateDropDownListLanguages(ddlLanguages);
		}
		else
		{
			IsAddButtonEnabled = false;
		}
		HideContainingTableRow(linkButton);
	}

	private void HideContainingTableRow(Control ctrl)
	{
		TableRow tableRow = null;
		while (tableRow == null && ctrl != null)
		{
			tableRow = ctrl as TableRow;
			if (tableRow == null)
			{
				ctrl = ctrl.Parent;
			}
		}
		if (tableRow != null)
		{
			m_Table.Rows.Remove(tableRow);
		}
	}

	private bool ValidateInput()
	{
		try
		{
			if (IsAddButtonEnabled)
			{
				ValidateNewlyAddedLanguage();
			}
		}
		catch (Exception ex)
		{
			SetErrorMessage(StringResourceManager.GetString((LocStringId)1921));
			ULS.SendTraceTag(929593976u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error validating newly added language: {0}.", ex);
			return false;
		}
		try
		{
			ValidateExistingLanguagesRecursive(this);
		}
		catch (Exception ex2)
		{
			SetErrorMessage(StringResourceManager.GetString((LocStringId)1921));
			ULS.SendTraceTag(929593977u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error validating text for existing language: {0}.", ex2);
			return false;
		}
		return true;
	}

	private void ValidateNewlyAddedLanguage()
	{
		TextBox textBox = (TextBox)RecursiveFindControl(this, "txbNewLang");
		DropDownList dropDownList = (DropDownList)RecursiveFindControl(this, "ddlNewLang");
		if (textBox != null && dropDownList != null && IsAddButtonEnabled)
		{
			int num = int.Parse(dropDownList.SelectedValue, CultureInfo.InvariantCulture);
			string text = Validation.SqlStringValidate("DisplayName", textBox.Text, MaxLength, fTrimRequired: true, AllowNoDisplayNames, fIsURI: false);
			if (!string.IsNullOrEmpty(text))
			{
				m_htDisplayNames[num] = text;
			}
			TableRow row = BuildOneLanguageRow(num, dropDownList.SelectedItem.Text, text, bCanDelete: true);
			m_Table.Rows.AddAt(checked(m_Table.Rows.Count - 2), row);
			textBox.Text = string.Empty;
			RepopulateDropDownListLanguages(dropDownList);
		}
	}

	private void RepopulateDropDownListLanguages(DropDownList ddlLanguages)
	{
		if (ddlLanguages == null)
		{
			return;
		}
		ddlLanguages.Items.Clear();
		EnsureLanguageDisplayNames();
		foreach (int language in m_languages)
		{
			if (!m_htDisplayNames.ContainsKey(language))
			{
				ddlLanguages.Items.Add(new ListItem(m_htLanguages[language], language.ToString(CultureInfo.InvariantCulture)));
			}
		}
		if (ddlLanguages.Items.Count == 0)
		{
			HideContainingTableRow(ddlLanguages);
			IsAddButtonEnabled = false;
		}
	}

	private void ValidateExistingLanguagesRecursive(Control parent)
	{
		foreach (Control control in parent.Controls)
		{
			if (control is TextBox textBox && textBox.ID != "txbNewLang")
			{
				string text = textBox.ID.Substring("txb".Length);
				int key = int.Parse(text, CultureInfo.InvariantCulture);
				string value = Validation.SqlStringValidate(text, textBox.Text, MaxLength, fTrimRequired: true, AllowNoDisplayNames, fIsURI: false);
				if (!string.IsNullOrEmpty(value))
				{
					m_htDisplayNames[key] = value;
				}
			}
			ValidateExistingLanguagesRecursive(control);
		}
	}

	private Control RecursiveFindControl(Control parent, string idSuffix)
	{
		foreach (Control control3 in parent.Controls)
		{
			if (control3.ID != null && control3.ID.EndsWith(idSuffix, StringComparison.OrdinalIgnoreCase))
			{
				return control3;
			}
			Control control2 = RecursiveFindControl(control3, idSuffix);
			if (control2 != null)
			{
				return control2;
			}
		}
		return null;
	}

	private string GetLanguageDisplayNameFromLcid(int lcid)
	{
		EnsureLanguageDisplayNames();
		if (m_htLanguages.ContainsKey(lcid))
		{
			return m_htLanguages[lcid];
		}
		return StringResourceManager.GetString((LocStringId)1924);
	}

	private void EnsureLanguageDisplayNames()
	{
		if (m_languages.Count > 0)
		{
			return;
		}
		Dictionary<int, string> languages = Languages.GetLanguages();
		foreach (int key in languages.Keys)
		{
			m_languages.Add(key);
			m_htLanguages[key] = languages[key];
		}
	}
}
