using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class SearchResultsBaseToolPart : ToolPart
{
	private SearchResultsBaseWebPart _SelectedWebpart;

	protected TextBox _ResultsPerPageTextBox;

	protected CheckBox _LimitCharactersInSummaryCheckBox;

	protected TextBox _CharactersInSummaryTextBox;

	protected CheckBox _LimitCharactersInUrlCheckBox;

	protected TextBox _CharactersInUrlTextBox;

	protected HtmlGenericControl _ResultsDisplaySection;

	protected string _ResultsDisplaySectionId;

	protected CheckBox _UseLocationVisualisation;

	protected TextBox _PropertiesToRetrieveXmlTexBox;

	internal ButtonWithEditor _XslButton;

	internal ButtonWithEditor _XslParametersButton;

	protected CheckBox _RemoveDuplicatesCheckBox;

	protected CheckBox _EnableStemmingCheckBox;

	protected CheckBox _IgnoreNoiseWordsCheckBox;

	protected TextBox _FixedQueryTextBox;

	protected TextBox _AppendedQueryTextBox;

	protected HtmlGenericControl _ResultsQueryOptionsSection;

	protected string _ResultsQueryOptionsSectionId;

	protected CheckBox _ShowMoreLinkCheckBox;

	protected HtmlGenericControl _MoreLinkSection;

	protected TextBox _MoreLinkLabelTextBox;

	protected string _MoreLinkSectionId;

	protected string _InvalidWebpartError = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_InvalidWebpart_Error);

	protected string _InvalidResultsPerPageError = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_InvalidResultsPerPage_Error);

	protected string _InvalidCharactersInSummaryError = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_InvalidCharactersInSummary_Error);

	protected string _InvalidCharactersInUrlError = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_InvalidCharactersInUrl_Error);

	protected string _ExpandToggleSwitchTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ExpandToggleSwitch_Tooltip);

	protected string _CollapseToggleSwitchTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_CollapseToggleSwitch_Tooltip);

	protected string _ResultsDisplayViewsSectionLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_DisplayPropertiesSection_Label);

	protected string _ResultsQueryOptionsSectionLabel = StringResourceManager.GetString(LocStringId.SearchResults_CRQueryOptions);

	protected string _MoreResultsLinkSectionLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_MoreResultsSection_Label);

	protected string _ResultPerPageLabel = StringResourceManager.GetString(LocStringId.SearchResults_CRPerPage);

	protected string _ResultsPerPageTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ResultsPerPage_ToolTip);

	protected string _LimitCharactersInSummaryCheckBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_LimitCharactersInSummary_Label);

	protected string _LimitCharactersInSummaryToolTip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_LimitCharactersInSummary_Tooltip);

	protected string _CharactersInSummaryLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_CharactersInSummary_Label);

	protected string _CharactersInSummaryToolTip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_CharactersInSummary_Tooltip);

	protected string _LimitCharactersInUrlCheckBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_LimitCharactersInUrl_Label);

	protected string _LimitCharactersInUrlToolTip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_LimitCharactersInUrl_Tooltip);

	protected string _CharactersInUrlLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_CharactersInUrl_Label);

	protected string _CharactersInUrlToolTip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_CharactersInUrl_Tooltip);

	protected string _UseLocationVisualisationLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_UseLocationVisualization_Label);

	protected string _UseLocationVisualisationTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_UseLocationVisualization_Tooltip);

	protected string _PropertiesToRetrieveTextBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_PropertiesToRetrieve_Label);

	protected string _PropertiesToRetrieveTextBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_PropertiesToRetrieve_Tooltip);

	protected string _XslEditorLiteral = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_XslEditorLiteral);

	protected string _XslEditorDescription = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_XslEditorInstruction);

	protected string _XslEditorButtonLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_XslEditorButtonLabel);

	protected string _ParameterBindingsEditorLiteral = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ParameterBindingsEditorLiteral);

	protected string _ParameterBindingsEditorDescription = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ParameterBindingsEditorInstruction);

	protected string _ParameterBindingsEditorButtonLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ParameterBindingsEditorButtonLabel);

	protected string _RemoveDuplicatesCheckBoxLabel = StringResourceManager.GetString(LocStringId.SearchResults_CRRemoveDuplicates);

	protected string _RemoveDuplicatesCheckBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResults_CRRemoveDuplicates_ToolTip);

	protected string _EnableStemmingCheckBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_EnableStemming);

	protected string _EnableStemmingCheckBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResults_CREnableStemming_ToolTip);

	protected string _IgnoreNoiseWordsCheckBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_IgnoreNoiseWords_Label);

	protected string _IgnoreNoiseWordsCheckBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_IgnoreNoiseWords_Tooltip);

	protected string _FixedQueryTextBoxLabel = StringResourceManager.GetString(LocStringId.SearchResults_CRFixedQuery);

	protected string _FixedQueryTextBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResults_CRFixedQuery_ToolTip);

	protected string _AppendedQueryTextBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_AppendedQuery_Label);

	protected string _AppenededQueryTextBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_AppendedQuery_Tooltip);

	protected string _ShowMoreLinkCheckBoxLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ShowMoreLink_Label);

	protected string _ShowMoreLinkCheckBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_ShowMoreLink_Tooltip);

	protected string _MoreLinkLabelTextBoxLabel = StringResourceManager.GetString(LocStringId.SearchResults_CRMoreLabel);

	protected string _MoreLinkLabelTextBoxTooltip = StringResourceManager.GetString(LocStringId.SearchResults_CRMoreLabel_ToolTip);

	protected LocationType _LocationType;

	private bool _HasQueryOptions = true;

	protected abstract string ToolPartTitle { get; }

	protected abstract string ToolPartQualifier { get; }

	internal bool ISFast => _LocationType == LocationType.FASTSearch;

	internal bool HasQueryOptions
	{
		get
		{
			return _HasQueryOptions;
		}
		set
		{
			_HasQueryOptions = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		((Part)(object)this).Title = ToolPartTitle;
		_SelectedWebpart = ((ToolPart)this).ParentToolPane.SelectedWebPart as SearchResultsBaseWebPart;
		if (_SelectedWebpart == null)
		{
			throw new WebPartPageUserException(_InvalidWebpartError);
		}
		((ToolPart)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(typeof(SearchResultsBaseToolPart), "SearchResultsBaseToolPartScripts"))
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(typeof(SearchResultsBaseToolPart), "SearchResultsBaseToolPartScripts", GetScripts());
		}
		ApplyStateField(_ResultsDisplaySection, _ResultsDisplaySectionId, isExpandedByDefault: false);
		ApplyStateField(_ResultsQueryOptionsSection, _ResultsQueryOptionsSectionId, isExpandedByDefault: false);
		ApplyStateField(_MoreLinkSection, _MoreLinkSectionId, isExpandedByDefault: false);
		((EditorPart)this).OnPreRender(e);
	}

	protected void ApplyStateField(Control sectionContainerControl, string id, bool isExpandedByDefault)
	{
		if (sectionContainerControl != null)
		{
			string text = ((Control)(object)this).Page.Request.Form[sectionContainerControl.ClientID + "_STATEFIELD"];
			if ("1" == text || isExpandedByDefault)
			{
				text = "1";
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(typeof(SearchResultsBaseToolPart), "stateFieldClick" + id, "<script type=\"text/javascript\" language=\"javascript\"> mso_onclick" + id + "();</script>", addScriptTags: false);
			}
			((Control)(object)this).Page.ClientScript.RegisterHiddenField(sectionContainerControl.ClientID + "_STATEFIELD", text);
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		ApplyResultsDisplayPropertiesSectionChanges();
		ApplyResultsQueryOptionsSectionChanges();
		ApplyMoreResultsSectionChanges();
		((ToolPart)this).ApplyChanges();
	}

	protected static HtmlGenericControl CreateToolPartToggleSwitch(Control toolPart, string expandToolTip, string collapseToolTip, string displayText, string id, string helpTopic)
	{
		return CreateToolPartToggleSwitch(toolPart, expandToolTip, collapseToolTip, displayText, id, helpTopic, hidden: false);
	}

	protected static HtmlGenericControl CreateToolPartToggleSwitch(Control toolPart, string expandToolTip, string collapseToolTip, string displayText, string id, string helpTopic, bool hidden)
	{
		DataVerification.ThrowIfNull(toolPart, "toolPart");
		Table table = new Table();
		table.CellSpacing = 0;
		table.CellPadding = 0;
		table.Style.Add(HtmlTextWriterStyle.Width, "100%");
		if (hidden)
		{
			table.Visible = false;
		}
		toolPart.Controls.Add(table);
		TableRow tableRow = new TableRow();
		table.Controls.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Controls.Add(tableCell);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.ID = id;
		if (hidden)
		{
			htmlGenericControl.Visible = false;
		}
		toolPart.Controls.Add(htmlGenericControl);
		HyperLink hyperLink = new HyperLink();
		hyperLink.ID = id + "_IMAGEANCHOR";
		hyperLink.Attributes.Add("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event);");
		hyperLink.Attributes.Add("TabIndex", "0");
		hyperLink.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		Image image = new Image();
		image.ID = id + "_IMAGE";
		HyperLink hyperLink2 = new HyperLink();
		hyperLink2.Attributes.Add("onkeydown", "MSOMenu_KeyboardClick(this, 13, 32);");
		hyperLink2.Attributes.Add("TabIndex", "-1");
		hyperLink2.ID = id + "_ANCHOR";
		hyperLink2.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		string text = " &nbsp;" + SPHttpUtility.HtmlEncode(displayText);
		hyperLink2.Text = text;
		Table table2 = new Table();
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		table2.Width = Unit.Percentage(100.0);
		table2.CellSpacing = 0;
		table2.CellPadding = 0;
		tableCell.Controls.Add(table2);
		table2.Controls.Add(tableRow2);
		tableRow2.Controls.Add(tableCell2);
		tableRow2.Controls.Add(tableCell3);
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		htmlGenericControl2.Attributes.Add("class", "UserSectionTitle");
		tableCell2.Controls.Add(htmlGenericControl2);
		htmlGenericControl2.Controls.Add(hyperLink);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		hyperLink.Controls.Add(image);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		htmlGenericControl2.Controls.Add(hyperLink2);
		if (!string.IsNullOrEmpty(helpTopic))
		{
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
			htmlGenericControl3.Attributes.Add("class", "UserSectionTitle");
			tableCell3.Controls.Add(htmlGenericControl3);
			if (string.Compare(SPResource.GetString("AlignRight", new object[0]), "Right", StringComparison.OrdinalIgnoreCase) == 0)
			{
				tableCell3.HorizontalAlign = HorizontalAlign.Right;
			}
			else
			{
				tableCell3.HorizontalAlign = HorizontalAlign.Left;
			}
			HyperLink hyperLink3 = new HyperLink();
			hyperLink3.NavigateUrl = "javascript:HelpWindowKey('" + helpTopic + "');";
			hyperLink3.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_Help_Text));
			htmlGenericControl3.Controls.Add(hyperLink3);
		}
		hyperLink.Attributes.Add("name", hyperLink.ClientID);
		image.Attributes.Add("name", image.ClientID);
		string script = string.Format(CultureInfo.InvariantCulture, "function mso_onclick{0}() {{ MSOTlPn_ToggleDisplay('{1}', '{2}', '{3}', '{4}', '{5}', '{6}'); }}", id, SPHttpUtility.EcmaScriptStringLiteralEncode(htmlGenericControl.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(image.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(hyperLink2.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(expandToolTip), SPHttpUtility.EcmaScriptStringLiteralEncode(collapseToolTip), SPHttpUtility.EcmaScriptStringLiteralEncode(hyperLink.ClientID));
		toolPart.Page.ClientScript.RegisterClientScriptBlock(typeof(SearchResultsBaseToolPart), "mso_onclick" + id, script, addScriptTags: true);
		hyperLink.Attributes.Add("onclick", "javascript:mso_onclick" + id + "();");
		hyperLink2.Attributes.Add("onclick", "javascript:mso_onclick" + id + "();");
		hyperLink2.Attributes.Add("title", expandToolTip);
		image.Attributes.Add("alt", expandToolTip);
		image.ImageUrl = "/_layouts/images/TPMax2.gif";
		htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "none");
		return htmlGenericControl;
	}

	protected override void CreateChildControls()
	{
		IdentifyAndSetLocationType();
		CreateResultsDisplayPropertiesSection();
		PopulateResultsDisplayPropertiesSection();
		CreateResultsQueryOptionsSection();
		PopulateResultsQueryOptionsSection();
		CreateMoreResultsSection();
		PopulateMoreResultsSection();
		((Control)this).CreateChildControls();
	}

	internal void IdentifyAndSetLocationType()
	{
		object selectedWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart;
		string text = null;
		if (selectedWebPart is CoreResultsWebPart)
		{
			text = ((CoreResultsWebPart)selectedWebPart).Location;
		}
		if (!string.IsNullOrEmpty(text))
		{
			new FullResultLocationList();
			LocationConfiguration configuration = null;
			if (!LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations.TryGetLocationConfigurationByInternalName(text, out configuration))
			{
				ULS.SendTraceTag(1684944229u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchResultsBaseToolpart: Couldnt find location with internal name {0}", text);
			}
			else
			{
				Location location = new Location(text, (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current));
				_LocationType = location.Config.Type;
			}
		}
	}

	protected virtual void CreateResultsDisplayPropertiesSection()
	{
		Table table = CreateSectionTable();
		AddResultsDisplayPropertySectionControls(table);
		_ResultsDisplaySectionId = ToolPartQualifier + "_ResultsDisplaySection";
		_ResultsDisplaySection = CreateToolPartToggleSwitch((Control)(object)this, string.Format(_ExpandToggleSwitchTooltip, _ResultsDisplayViewsSectionLabel), string.Format(_CollapseToggleSwitchTooltip, _ResultsDisplayViewsSectionLabel), _ResultsDisplayViewsSectionLabel, _ResultsDisplaySectionId, null, !HasQueryOptions);
		_ResultsDisplaySection.Controls.Add(table);
	}

	protected virtual void AddResultsDisplayPropertySectionControls(Table SectionTable)
	{
		AddOOBResultsDisplayPropertySectionControls(SectionTable);
	}

	protected virtual void PopulateResultsDisplayPropertiesSection()
	{
		if (_ResultsPerPageTextBox == null)
		{
			ULS.SendTraceTag(1684944230u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "_ResultsPerPageTextBox is null. Not populating this section.");
			return;
		}
		_ResultsPerPageTextBox.Text = _SelectedWebpart.ResultsPerPage.ToString(CultureInfo.InvariantCulture);
		if (_LimitCharactersInSummaryCheckBox == null || _CharactersInSummaryTextBox == null)
		{
			ULS.SendTraceTag(1684944231u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "_LimitCharactersInSummaryCheckBox or _CharactersInSummaryTextBox is null. Not populating this section.");
			return;
		}
		int charactersInSummary = _SelectedWebpart.CharactersInSummary;
		_LimitCharactersInSummaryCheckBox.Checked = charactersInSummary >= 0;
		_LimitCharactersInSummaryCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_CharactersInSummaryTextBox.ClientID) + "', !this.checked);";
		_CharactersInSummaryTextBox.Enabled = _LimitCharactersInSummaryCheckBox.Checked;
		if (_LimitCharactersInSummaryCheckBox.Checked)
		{
			_CharactersInSummaryTextBox.Text = charactersInSummary.ToString(CultureInfo.InvariantCulture);
		}
		if (_LimitCharactersInUrlCheckBox == null || _CharactersInUrlTextBox == null)
		{
			ULS.SendTraceTag(1684944232u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "_LimitCharactersInUrlCheckBox or _CharactersInUrlTextBox is null. Not populating this section.");
			return;
		}
		int charactersInUrl = _SelectedWebpart.CharactersInUrl;
		_LimitCharactersInUrlCheckBox.Checked = charactersInUrl >= 0;
		_LimitCharactersInUrlCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_CharactersInUrlTextBox.ClientID) + "', !this.checked);";
		_CharactersInUrlTextBox.Enabled = _LimitCharactersInUrlCheckBox.Checked;
		if (_LimitCharactersInUrlCheckBox.Checked)
		{
			_CharactersInUrlTextBox.Text = charactersInUrl.ToString(CultureInfo.InvariantCulture);
		}
		if (_UseLocationVisualisation == null || _PropertiesToRetrieveXmlTexBox == null || _XslButton == null || _XslParametersButton == null)
		{
			ULS.SendTraceTag(1684944233u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "One of the location visualization control is null. Not populating this section.");
			return;
		}
		_UseLocationVisualisation.Checked = _SelectedWebpart.UseLocationVisualization;
		_UseLocationVisualisation.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_PropertiesToRetrieveXmlTexBox.ClientID) + "', this.checked);SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_XslButton.ClientID) + "', this.checked);SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_XslParametersButton.ClientID) + "', this.checked);";
		_PropertiesToRetrieveXmlTexBox.Text = _SelectedWebpart.PropertiesToRetrieve;
		_PropertiesToRetrieveXmlTexBox.Enabled = !_UseLocationVisualisation.Checked;
		_XslButton.EditorValue = ((DataFormWebPart)_SelectedWebpart).Xsl;
		_XslButton.Enabled = !_UseLocationVisualisation.Checked;
		_XslParametersButton.EditorValue = ((DataFormWebPart)_SelectedWebpart).ParameterBindings;
		_XslParametersButton.Enabled = !_UseLocationVisualisation.Checked;
	}

	protected virtual void ApplyResultsDisplayPropertiesSectionChanges()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (_ResultsPerPageTextBox != null)
		{
			try
			{
				_SelectedWebpart.ResultsPerPage = Convert.ToInt16(_ResultsPerPageTextBox.Text);
			}
			catch (InvalidCastException ex)
			{
				ULS.SendTraceTag(1684944234u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Invalid results per page value: {0}", ex.GetType());
				throw new WebPartPageUserException(_InvalidResultsPerPageError, (Exception)ex);
			}
		}
		if (_LimitCharactersInSummaryCheckBox != null && _CharactersInSummaryTextBox != null && _LimitCharactersInSummaryCheckBox.Checked)
		{
			try
			{
				_SelectedWebpart.CharactersInSummary = Convert.ToInt32(_CharactersInSummaryTextBox.Text);
			}
			catch (InvalidCastException ex2)
			{
				ULS.SendTraceTag(1684944235u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Invalid characters in summary value: {0}", ex2.GetType());
				throw new WebPartPageUserException(_InvalidCharactersInSummaryError, (Exception)ex2);
			}
		}
		if (_LimitCharactersInUrlCheckBox != null && _CharactersInUrlTextBox != null && _LimitCharactersInUrlCheckBox.Checked)
		{
			try
			{
				_SelectedWebpart.CharactersInUrl = Convert.ToInt32(_CharactersInUrlTextBox.Text);
			}
			catch (InvalidCastException ex3)
			{
				ULS.SendTraceTag(1684944236u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Invalid characters in url value: {0}", ex3.GetType());
				throw new WebPartPageUserException(_InvalidCharactersInUrlError, (Exception)ex3);
			}
		}
		if (_UseLocationVisualisation != null)
		{
			_SelectedWebpart.UseLocationVisualization = _UseLocationVisualisation.Checked;
		}
		if (_PropertiesToRetrieveXmlTexBox != null)
		{
			_SelectedWebpart.PropertiesToRetrieve = _PropertiesToRetrieveXmlTexBox.Text;
		}
		if (_XslButton != null)
		{
			((DataFormWebPart)_SelectedWebpart).Xsl = _XslButton.EditorValue;
		}
		if (_XslParametersButton != null)
		{
			((DataFormWebPart)_SelectedWebpart).ParameterBindings = _XslParametersButton.EditorValue;
		}
	}

	protected virtual void CreateResultsQueryOptionsSection()
	{
		Table table = CreateSectionTable();
		AddResultsQueryOptionsSectionControls(table);
		_ResultsQueryOptionsSectionId = ToolPartQualifier + "_ResultsQueryOptionsSection";
		_ResultsQueryOptionsSection = CreateToolPartToggleSwitch((Control)(object)this, string.Format(_ExpandToggleSwitchTooltip, _ResultsQueryOptionsSectionLabel), string.Format(_CollapseToggleSwitchTooltip, _ResultsQueryOptionsSectionLabel), _ResultsQueryOptionsSectionLabel, _ResultsQueryOptionsSectionId, null, !HasQueryOptions);
		_ResultsQueryOptionsSection.Controls.Add(table);
	}

	protected virtual void AddResultsQueryOptionsSectionControls(Table SectionTable)
	{
		AddOOBResultsQueryOptionsSectionControls(SectionTable);
	}

	protected virtual void ApplyResultsQueryOptionsSectionChanges()
	{
		if (_RemoveDuplicatesCheckBox != null)
		{
			_SelectedWebpart.RemoveDuplicates = _RemoveDuplicatesCheckBox.Checked;
		}
		if (_EnableStemmingCheckBox != null)
		{
			_SelectedWebpart.EnableStemming = _EnableStemmingCheckBox.Checked;
		}
		if (!ISFast && _IgnoreNoiseWordsCheckBox != null)
		{
			_SelectedWebpart.IgnoreNoise = _IgnoreNoiseWordsCheckBox.Checked;
		}
		if (_FixedQueryTextBox != null)
		{
			_SelectedWebpart.FixedQuery = _FixedQueryTextBox.Text;
		}
		if (_AppendedQueryTextBox != null)
		{
			_SelectedWebpart.AppendedQuery = _AppendedQueryTextBox.Text;
		}
	}

	protected virtual void PopulateResultsQueryOptionsSection()
	{
		if (_RemoveDuplicatesCheckBox != null)
		{
			_RemoveDuplicatesCheckBox.Checked = _SelectedWebpart.RemoveDuplicates;
		}
		if (_EnableStemmingCheckBox != null)
		{
			_EnableStemmingCheckBox.Checked = _SelectedWebpart.EnableStemming;
		}
		if (!ISFast && _IgnoreNoiseWordsCheckBox != null)
		{
			_IgnoreNoiseWordsCheckBox.Checked = _SelectedWebpart.IgnoreNoise;
		}
		if (_FixedQueryTextBox != null)
		{
			_FixedQueryTextBox.Text = _SelectedWebpart.FixedQuery;
		}
		if (_AppendedQueryTextBox != null)
		{
			_AppendedQueryTextBox.Text = _SelectedWebpart.AppendedQuery;
		}
	}

	protected virtual void CreateMoreResultsSection()
	{
		Table table = CreateSectionTable();
		AddResultsMoreResultsSectionControls(table);
		_MoreLinkSectionId = ToolPartQualifier + "_MoreResultsSection";
		_MoreLinkSection = CreateToolPartToggleSwitch((Control)(object)this, string.Format(_ExpandToggleSwitchTooltip, _MoreResultsLinkSectionLabel), string.Format(_CollapseToggleSwitchTooltip, _MoreResultsLinkSectionLabel), _MoreResultsLinkSectionLabel, _MoreLinkSectionId, null, !HasQueryOptions);
		_MoreLinkSection.Controls.Add(table);
	}

	protected virtual void AddResultsMoreResultsSectionControls(Table SectionTable)
	{
		AddOOBMoreResultsSectionControls(SectionTable);
	}

	protected virtual void PopulateMoreResultsSection()
	{
		if (_ShowMoreLinkCheckBox == null || _MoreLinkLabelTextBox == null)
		{
			ULS.SendTraceTag(1684944237u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "_MoreLinkLabelTextBox or _ShowMoreLinkCheckBox is null. Skipping populating this section");
			return;
		}
		_ShowMoreLinkCheckBox.Checked = _SelectedWebpart.ShowMoreLink;
		_MoreLinkLabelTextBox.Text = (string.IsNullOrEmpty(_SelectedWebpart.MoreLinkLabel) ? string.Empty : _SelectedWebpart.MoreLinkLabel);
		_MoreLinkLabelTextBox.Enabled = _SelectedWebpart.ShowMoreLink;
		_ShowMoreLinkCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_MoreLinkLabelTextBox.ClientID) + "', !this.checked);";
	}

	protected virtual void ApplyMoreResultsSectionChanges()
	{
		if (_ShowMoreLinkCheckBox != null && _MoreLinkLabelTextBox != null)
		{
			_SelectedWebpart.ShowMoreLink = _ShowMoreLinkCheckBox.Checked;
			_SelectedWebpart.MoreLinkLabel = _MoreLinkLabelTextBox.Text;
		}
	}

	internal static Table CreateSectionTable()
	{
		Table table = new Table();
		table.CellPadding = 2;
		table.CellSpacing = 2;
		table.Style["border-collapse"] = "collapse";
		return table;
	}

	internal static CheckBox CreateToolPaneCheckBox(bool ShouldBeChecked, string Label, string ToolTip)
	{
		CheckBox checkBox = new CheckBox();
		checkBox.Text = SPHttpUtility.HtmlEncode(Label);
		checkBox.Checked = ShouldBeChecked;
		checkBox.ToolTip = SPHttpUtility.NoEncode(ToolTip);
		return checkBox;
	}

	internal void AddToolPaneControl(Table SectionTable, string LabelText, Control NewControl, bool ShowDottedLine)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (!string.IsNullOrEmpty(LabelText))
		{
			tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode(LabelText);
			tableCell.Controls.Add(label);
			tableCell.Controls.Add(new LiteralControl("</div>"));
		}
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><nobr>"));
		tableCell.Controls.Add(NewControl);
		tableCell.Controls.Add(new LiteralControl("</nobr></div>"));
		if (ShowDottedLine)
		{
			tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		}
		tableRow.Cells.Add(tableCell);
		SectionTable.Rows.Add(tableRow);
	}

	internal void AddOOBResultsDisplayPropertySectionControls(Table SectionTable)
	{
		if (SectionTable == null)
		{
			throw new ArgumentNullException("SectionTable");
		}
		_ResultsPerPageTextBox = new TextBox();
		_ResultsPerPageTextBox.MaxLength = 2;
		_ResultsPerPageTextBox.ToolTip = _ResultsPerPageTooltip;
		AddToolPaneControl(SectionTable, _ResultPerPageLabel, _ResultsPerPageTextBox, ShowDottedLine: false);
		_LimitCharactersInSummaryCheckBox = CreateToolPaneCheckBox(ShouldBeChecked: false, _LimitCharactersInSummaryCheckBoxLabel, _LimitCharactersInSummaryToolTip);
		AddToolPaneControl(SectionTable, null, _LimitCharactersInSummaryCheckBox, ShowDottedLine: false);
		_CharactersInSummaryTextBox = new TextBox();
		_CharactersInSummaryTextBox.ToolTip = _CharactersInSummaryToolTip;
		_CharactersInSummaryTextBox.MaxLength = 5;
		AddToolPaneControl(SectionTable, _CharactersInSummaryLabel, _CharactersInSummaryTextBox, ShowDottedLine: false);
		_LimitCharactersInUrlCheckBox = CreateToolPaneCheckBox(ShouldBeChecked: false, _LimitCharactersInUrlCheckBoxLabel, _LimitCharactersInUrlToolTip);
		AddToolPaneControl(SectionTable, null, _LimitCharactersInUrlCheckBox, ShowDottedLine: false);
		_CharactersInUrlTextBox = new TextBox();
		_CharactersInUrlTextBox.ToolTip = _CharactersInUrlToolTip;
		_CharactersInUrlTextBox.MaxLength = 4;
		AddToolPaneControl(SectionTable, _CharactersInUrlLabel, _CharactersInUrlTextBox, ShowDottedLine: false);
		_UseLocationVisualisation = CreateToolPaneCheckBox(ShouldBeChecked: false, _UseLocationVisualisationLabel, _UseLocationVisualisationTooltip);
		AddToolPaneControl(SectionTable, null, _UseLocationVisualisation, ShowDottedLine: false);
		_PropertiesToRetrieveXmlTexBox = new TextBox();
		_PropertiesToRetrieveXmlTexBox.ToolTip = _PropertiesToRetrieveTextBoxTooltip;
		AddToolPaneControl(SectionTable, _PropertiesToRetrieveTextBoxLabel, _PropertiesToRetrieveXmlTexBox, ShowDottedLine: false);
		_XslButton = new ButtonWithEditor();
		_XslButton.Title = _XslEditorLiteral;
		_XslButton.Description = _XslEditorDescription;
		_XslButton.Text = _XslEditorButtonLabel;
		_XslButton.EditorValueIdSuffix = "Xsl";
		AddToolPaneControl(SectionTable, string.Empty, _XslButton, ShowDottedLine: false);
		_XslParametersButton = new ButtonWithEditor();
		_XslParametersButton.Title = _ParameterBindingsEditorLiteral;
		_XslParametersButton.Description = _ParameterBindingsEditorDescription;
		_XslParametersButton.Text = _ParameterBindingsEditorButtonLabel;
		_XslParametersButton.EditorValueIdSuffix = "PB";
		AddToolPaneControl(SectionTable, string.Empty, _XslParametersButton, ShowDottedLine: false);
	}

	internal void AddOOBResultsQueryOptionsSectionControls(Table SectionTable)
	{
		_RemoveDuplicatesCheckBox = CreateToolPaneCheckBox(ShouldBeChecked: false, _RemoveDuplicatesCheckBoxLabel, _RemoveDuplicatesCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _RemoveDuplicatesCheckBox, ShowDottedLine: false);
		_EnableStemmingCheckBox = CreateToolPaneCheckBox(ShouldBeChecked: false, _EnableStemmingCheckBoxLabel, _EnableStemmingCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _EnableStemmingCheckBox, ShowDottedLine: false);
		if (!ISFast)
		{
			_IgnoreNoiseWordsCheckBox = CreateToolPaneCheckBox(ShouldBeChecked: false, _IgnoreNoiseWordsCheckBoxLabel, _IgnoreNoiseWordsCheckBoxTooltip);
			AddToolPaneControl(SectionTable, null, _IgnoreNoiseWordsCheckBox, ShowDottedLine: false);
		}
		_FixedQueryTextBox = new TextBox();
		_FixedQueryTextBox.ToolTip = _FixedQueryTextBoxTooltip;
		AddToolPaneControl(SectionTable, _FixedQueryTextBoxLabel, _FixedQueryTextBox, ShowDottedLine: false);
		_AppendedQueryTextBox = new TextBox();
		_AppendedQueryTextBox.ToolTip = _AppenededQueryTextBoxTooltip;
		AddToolPaneControl(SectionTable, _AppendedQueryTextBoxLabel, _AppendedQueryTextBox, ShowDottedLine: false);
	}

	internal void AddOOBMoreResultsSectionControls(Table SectionTable)
	{
		_ShowMoreLinkCheckBox = CreateToolPaneCheckBox(ShouldBeChecked: false, _ShowMoreLinkCheckBoxLabel, _ShowMoreLinkCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _ShowMoreLinkCheckBox, ShowDottedLine: false);
		_MoreLinkLabelTextBox = new TextBox();
		_MoreLinkLabelTextBox.ToolTip = _MoreLinkLabelTextBoxTooltip;
		AddToolPaneControl(SectionTable, _MoreLinkLabelTextBoxLabel, _MoreLinkLabelTextBox, ShowDottedLine: false);
	}

	private string GetScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n<script type=\"text/javascript\" language=\"javascript\">\r\nfunction SetDisabledProperty(ctlId, value)\r\n{\r\n   if (ctlId == null)\r\n     return;\r\n   var ctrl = document.getElementById(ctlId);\r\n   if (ctrl == null)\r\n     return;\r\n   ctrl.disabled = value;\r\n}\r\n</script>\r\n            ");
		return stringBuilder.ToString();
	}
}
