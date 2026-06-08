using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class QuerySuggestionsToolPart : SearchResultsBaseToolPart
{
	private QuerySuggestionsWebPart _SelectedWebpart;

	protected CheckBox _LoadAsynchronouslyCheckBox;

	protected CheckBox _ShowLoadingImageCheckBox;

	protected TextBox _LoadingImageUrl;

	protected TextBox _QueryUrl;

	private string _InvalidQuerySuggestionsWebpartError = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_InvalidWebpart_Error);

	private string _LoadAsynchronouslyCheckBoxLabel = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_LoadAsynchronously_Label);

	private string _LoadAsynchronouslyCheckBoxTooltip = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_LoadAsynchronously_Tootip);

	private string _ShowLoadingImageCheckBoxLabel = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_ShowLoadingImage_Label);

	private string _ShowLoadingImageCheckBoxTooltip = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_ShowLoadingImage_Tootip);

	private string _LoadingImageUrlLabel = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_LoadingImageUrl_Label);

	private string _LoadingImageUrlTooltip = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_LoadingImage_Tootip);

	private string _QueryUrlLabel = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_QueryUrl_Label);

	private string _QueryUrlTooltip = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_QueryUrl_Tootip);

	private string _ToolPartTitle = StringResourceManager.GetString(LocStringId.QuerySuggestionsToolPart_Title_Label);

	protected override string ToolPartTitle => _ToolPartTitle;

	protected override string ToolPartQualifier => "QuerySuggestions";

	protected override void OnInit(EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		_SelectedWebpart = ((ToolPart)this).ParentToolPane.SelectedWebPart as QuerySuggestionsWebPart;
		if (_SelectedWebpart == null)
		{
			throw new WebPartPageUserException(_InvalidQuerySuggestionsWebpartError);
		}
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void CreateMoreResultsSection()
	{
	}

	protected override void PopulateMoreResultsSection()
	{
	}

	protected override void AddResultsDisplayPropertySectionControls(Table SectionTable)
	{
		if (SectionTable == null)
		{
			throw new ArgumentNullException("SectionTable");
		}
		_ResultsPerPageTextBox = new TextBox();
		_ResultsPerPageTextBox.MaxLength = 2;
		_ResultsPerPageTextBox.ToolTip = SPHttpUtility.HtmlEncode(_ResultsPerPageTooltip);
		AddToolPaneControl(SectionTable, _ResultPerPageLabel, _ResultsPerPageTextBox, ShowDottedLine: false);
		_LimitCharactersInSummaryCheckBox = SearchResultsBaseToolPart.CreateToolPaneCheckBox(ShouldBeChecked: false, _LimitCharactersInSummaryCheckBoxLabel, _LimitCharactersInSummaryToolTip);
		AddToolPaneControl(SectionTable, null, _LimitCharactersInSummaryCheckBox, ShowDottedLine: false);
		_CharactersInSummaryTextBox = new TextBox();
		_CharactersInSummaryTextBox.ToolTip = _CharactersInSummaryToolTip;
		_CharactersInSummaryTextBox.MaxLength = 5;
		AddToolPaneControl(SectionTable, _CharactersInSummaryLabel, _CharactersInSummaryTextBox, ShowDottedLine: false);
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
		_LoadAsynchronouslyCheckBox = SearchResultsBaseToolPart.CreateToolPaneCheckBox(ShouldBeChecked: false, _LoadAsynchronouslyCheckBoxLabel, _LoadAsynchronouslyCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _LoadAsynchronouslyCheckBox, ShowDottedLine: false);
		_ShowLoadingImageCheckBox = SearchResultsBaseToolPart.CreateToolPaneCheckBox(ShouldBeChecked: false, _ShowLoadingImageCheckBoxLabel, _ShowLoadingImageCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _ShowLoadingImageCheckBox, ShowDottedLine: false);
		_LoadingImageUrl = new TextBox();
		_LoadingImageUrl.ToolTip = _LoadingImageUrlTooltip;
		AddToolPaneControl(SectionTable, _LoadingImageUrlLabel, _LoadingImageUrl, ShowDottedLine: false);
		_QueryUrl = new TextBox();
		_QueryUrl.ToolTip = SPHttpUtility.HtmlEncode(_QueryUrlTooltip);
		AddToolPaneControl(SectionTable, _QueryUrlLabel, _QueryUrl, ShowDottedLine: false);
	}

	protected override void PopulateResultsDisplayPropertiesSection()
	{
		base.PopulateResultsDisplayPropertiesSection();
		if (_LoadAsynchronouslyCheckBox != null && (_ShowLoadingImageCheckBox != null || _LoadingImageUrl != null) && _QueryUrl != null)
		{
			_LoadAsynchronouslyCheckBox.Checked = _SelectedWebpart.LoadAsynchronously;
			_LoadAsynchronouslyCheckBox.Attributes["onClick"] = "SetDisabledPropertyOnChkBox('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowLoadingImageCheckBox.ClientID) + "', !this.checked); var ctrId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowLoadingImageCheckBox.ClientID) + "'; var ctrl = document.getElementById(ctrId); if(ctrl) { SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LoadingImageUrl.ClientID) + "', !(ctrl.checked && this.checked));}";
			_ShowLoadingImageCheckBox.Checked = _SelectedWebpart.ShowLoadingImage;
			_LoadingImageUrl.Text = _SelectedWebpart.LoadingImageUrl;
			_LoadingImageUrl.Enabled = _SelectedWebpart.LoadAsynchronously && _SelectedWebpart.ShowLoadingImage;
			_ShowLoadingImageCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LoadingImageUrl.ClientID) + "', !this.checked);";
			_QueryUrl.Text = _SelectedWebpart.QueryUrl;
			_XslButton.EditorValue = ((DataFormWebPart)_SelectedWebpart).Xsl;
			_XslButton.Enabled = true;
			_XslParametersButton.EditorValue = ((DataFormWebPart)_SelectedWebpart).ParameterBindings;
			_XslParametersButton.Enabled = true;
		}
	}

	protected override void ApplyResultsDisplayPropertiesSectionChanges()
	{
		base.ApplyResultsDisplayPropertiesSectionChanges();
		if (_LoadAsynchronouslyCheckBox != null)
		{
			_SelectedWebpart.LoadAsynchronously = _LoadAsynchronouslyCheckBox.Checked;
		}
		if (_ShowLoadingImageCheckBox != null)
		{
			_SelectedWebpart.ShowLoadingImage = _ShowLoadingImageCheckBox.Checked;
		}
		if (_LoadingImageUrl != null)
		{
			_SelectedWebpart.LoadingImageUrl = _LoadingImageUrl.Text;
		}
		if (_QueryUrl != null)
		{
			_SelectedWebpart.QueryUrl = _QueryUrl.Text;
		}
	}

	protected override void AddResultsQueryOptionsSectionControls(Table SectionTable)
	{
		_EnableStemmingCheckBox = SearchResultsBaseToolPart.CreateToolPaneCheckBox(ShouldBeChecked: false, _EnableStemmingCheckBoxLabel, _EnableStemmingCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _EnableStemmingCheckBox, ShowDottedLine: false);
	}
}
