using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RichHtmlField : BaseRichField
{
	internal class RcaUpdateContext : LongRunningOperationJob
	{
		public string webUrl;

		public SPUserToken userToken;

		public int listItemId;

		private void SetErrorState(Exception ex)
		{
			base.WaitMessage = string.Empty;
			SetError(ex);
			base.RedirectWhenFinished = false;
			base.StatusDescription = SPHttpUtility.HtmlEncode(ex.Message);
		}

		private void SetErrorState(DocumentToPublishingPageConversionException ex)
		{
			base.WaitMessage = string.Empty;
			SetError(ex);
			base.RedirectWhenFinished = false;
			base.StatusDescription = SPHttpUtility.HtmlEncode(ex.Message) + "<br />" + SPHttpUtility.NoEncode(ex.TransformWarnings) + "<br />" + SPHttpUtility.HtmlEncode(Resources.GetString("CreatePageFromDocPartialFailureSuffix"));
		}

		public override void DoWork()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0044: Expected O, but got Unknown
			SPSite val = new SPSite(webUrl, userToken);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val2);
					PublishingPage publishingPage = publishingWeb.GetPublishingPage(listItemId);
					try
					{
						publishingPage.UpdateContentFromSourceDocument(PageConversionPriority.Immediately);
					}
					catch (ArgumentException errorState)
					{
						SetErrorState(errorState);
					}
					catch (SPException ex)
					{
						SPException errorState2 = ex;
						SetErrorState((Exception)(object)errorState2);
					}
					catch (DocumentToPublishingPageConversionException errorState3)
					{
						SetErrorState(errorState3);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private HtmlEditor mylclHtmlEditor;

	private SPPreviewValueSize previewValueSize = (SPPreviewValueSize)2;

	private string mylclMinimumEditHeight;

	private bool? mylclHasInitialFocus;

	private bool mylclAllowHtmlSourceEditing = true;

	private bool allowFontCustomColors = true;

	private bool allowInsert = true;

	private bool allowFontThemeColors = true;

	private bool allowFontStandardColors = true;

	private bool allowFontColorsMenu = true;

	private bool allowStyles = true;

	private bool allowTableStyles = true;

	private bool allowImageStyles = true;

	private bool allowFontStandardSizes = true;

	private bool allowFontSizesMenu = true;

	private bool allowStandardFonts = true;

	private bool allowThemeFonts = true;

	private bool allowFontsMenu = true;

	private bool allowParagraphFormatting = true;

	private bool allowImageFormatting = true;

	private bool allowImagePositioning = true;

	private bool useInlineStyle;

	private bool mylclEnableExtensions = true;

	private Color mylclEditorBackgroundColor = Color.Empty;

	private string mylclEditorPrefixStyleSheet = "ms-rte";

	private string mylclEditorStyleSheet;

	private bool mylclPopupEditorMode;

	private string validatedHtml = string.Empty;

	private string reusableContentHeader = string.Empty;

	private string mylclEditorEvaluatedStyleSheet;

	private bool forceDisallowReusableContent;

	private bool mylclDisableBasicFormattingButtons;

	private bool mylclAllowDragDrop = true;

	private string mylclDefaultAssetImageLocation;

	private bool mylclDisableCustomStyles;

	protected virtual HtmlEditor ChildHtmlEditor
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			((Control)(object)this).EnsureChildControls();
			if (mylclHtmlEditor == null)
			{
				mylclHtmlEditor = new HtmlEditor();
				mylclHtmlEditor.ID = "DefaultDataHolderHtmlEditorControl";
				mylclHtmlEditor.Field = this;
				((Control)(object)this).Controls.Add(mylclHtmlEditor);
			}
			return mylclHtmlEditor;
		}
	}

	public override string V4RTEClientId => ChildHtmlEditor.V4RTEClientId;

	public override HtmlInputHidden HiddenInput => ChildHtmlEditor.HiddenInput;

	public virtual string Html
	{
		get
		{
			return ChildHtmlEditor.Html;
		}
		set
		{
			SetInternalHtml(value, encodeForEdit: true);
		}
	}

	public override string Text
	{
		get
		{
			return Html;
		}
		set
		{
			Html = value;
		}
	}

	protected override string DefaultTemplateName => "RichHtmlField";

	public SPPreviewValueSize PreviewValueSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return previewValueSize;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			previewValueSize = value;
		}
	}

	public override object ItemFieldValue
	{
		get
		{
			object obj = ((BaseFieldControl)this).ItemFieldValue;
			SPWeb web = ((TemplateBasedControl)this).Web;
			if (web != null && obj is string html)
			{
				obj = TaxonomyNavUrlFixup.DecodeFixupUrlsInHtml(web.Site, html);
			}
			return obj;
		}
		set
		{
			object obj = value;
			SPWeb web = ((TemplateBasedControl)this).Web;
			if (web != null && obj is string html)
			{
				obj = TaxonomyNavUrlFixup.EncodeFixupUrlsInHtml(web.Site, html);
			}
			((BaseFieldControl)this).ItemFieldValue = obj;
		}
	}

	[Browsable(true)]
	[DefaultValue(null)]
	public string MinimumEditHeight
	{
		get
		{
			return mylclMinimumEditHeight;
		}
		set
		{
			mylclMinimumEditHeight = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(null)]
	public bool? HasInitialFocus
	{
		get
		{
			return mylclHasInitialFocus;
		}
		set
		{
			mylclHasInitialFocus = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowHtmlSourceEditing
	{
		get
		{
			return mylclAllowHtmlSourceEditing;
		}
		set
		{
			mylclAllowHtmlSourceEditing = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontCustomColors
	{
		get
		{
			return allowFontCustomColors;
		}
		set
		{
			allowFontCustomColors = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowInsert
	{
		get
		{
			return allowInsert;
		}
		set
		{
			allowInsert = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontThemeColors
	{
		get
		{
			return allowFontThemeColors;
		}
		set
		{
			allowFontThemeColors = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontStandardColors
	{
		get
		{
			return allowFontStandardColors;
		}
		set
		{
			allowFontStandardColors = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontColorsMenu
	{
		get
		{
			if (!AllowFontStandardColors && !AllowFontThemeColors && !AllowFontCustomColors)
			{
				return false;
			}
			return allowFontColorsMenu;
		}
		set
		{
			allowFontColorsMenu = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowStyles
	{
		get
		{
			return allowStyles;
		}
		set
		{
			allowStyles = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowTableStyles
	{
		get
		{
			return allowTableStyles;
		}
		set
		{
			allowTableStyles = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowImageStyles
	{
		get
		{
			return allowImageStyles;
		}
		set
		{
			allowImageStyles = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontStandardSizes
	{
		get
		{
			return allowFontStandardSizes;
		}
		set
		{
			allowFontStandardSizes = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontSizesMenu
	{
		get
		{
			return allowFontSizesMenu;
		}
		set
		{
			allowFontSizesMenu = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowStandardFonts
	{
		get
		{
			return allowStandardFonts;
		}
		set
		{
			allowStandardFonts = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowThemeFonts
	{
		get
		{
			return allowThemeFonts;
		}
		set
		{
			allowThemeFonts = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowFontsMenu
	{
		get
		{
			if (!AllowStandardFonts && !AllowThemeFonts)
			{
				return false;
			}
			return allowFontsMenu;
		}
		set
		{
			allowFontsMenu = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowParagraphFormatting
	{
		get
		{
			return allowParagraphFormatting;
		}
		set
		{
			allowParagraphFormatting = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowImageFormatting
	{
		get
		{
			return allowImageFormatting;
		}
		set
		{
			allowImageFormatting = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool AllowImagePositioning
	{
		get
		{
			return allowImagePositioning;
		}
		set
		{
			allowImagePositioning = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	public bool UseInlineStyle
	{
		get
		{
			return useInlineStyle;
		}
		set
		{
			useInlineStyle = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(true)]
	public bool EnableExtensions
	{
		get
		{
			return mylclEnableExtensions;
		}
		set
		{
			mylclEnableExtensions = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(typeof(Color), "")]
	public Color EditorBackgroundColor
	{
		get
		{
			return mylclEditorBackgroundColor;
		}
		set
		{
			mylclEditorBackgroundColor = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(typeof(string), "ms-rte")]
	public string PrefixStyleSheet
	{
		get
		{
			return mylclEditorPrefixStyleSheet;
		}
		set
		{
			mylclEditorPrefixStyleSheet = value;
		}
	}

	[Browsable(true)]
	public string StyleSheet
	{
		get
		{
			return mylclEditorStyleSheet;
		}
		set
		{
			mylclEditorStyleSheet = value;
			mylclEditorEvaluatedStyleSheet = null;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	public bool PopupEditorMode
	{
		get
		{
			return mylclPopupEditorMode;
		}
		set
		{
			mylclPopupEditorMode = value;
		}
	}

	internal string ValidatedHtml
	{
		get
		{
			return validatedHtml;
		}
		set
		{
			validatedHtml = value;
		}
	}

	private bool ValueHasChanged
	{
		get
		{
			string text = (((BaseFieldControl)this).ItemFieldValue as string) ?? string.Empty;
			string value = (((BaseFieldControl)this).Value as string) ?? string.Empty;
			return !text.Equals(value, StringComparison.CurrentCulture);
		}
	}

	internal string EvaluatedStyleSheet
	{
		get
		{
			if (mylclEditorEvaluatedStyleSheet == null)
			{
				string text = StyleSheet;
				if (text == null && SPUtility.ContextCompatibilityLevel < 15)
				{
					text = "~sitecollection/Style Library/~language/Themable/Core Styles/controls.css";
				}
				if (text != null)
				{
					mylclEditorEvaluatedStyleSheet = SPUrlExpressionBuilder.EvaluateUrlExpression(text) as string;
				}
				mylclEditorEvaluatedStyleSheet = mylclEditorEvaluatedStyleSheet ?? string.Empty;
			}
			return mylclEditorEvaluatedStyleSheet;
		}
	}

	protected override Type ExpectedEditControlClassType => typeof(HtmlEditor);

	protected override Type ExpectedSPFieldClassType => typeof(HtmlField);

	public override object Value
	{
		get
		{
			return Html;
		}
		set
		{
			if (!(value is string))
			{
				Html = string.Empty;
			}
			else
			{
				Html = (string)value;
			}
		}
	}

	[Browsable(true)]
	public bool AllowExternalUrls
	{
		get
		{
			return !base.ValidationContext.RestrictUrlsToSiteCollection;
		}
		set
		{
			if (value)
			{
				base.ValidationContext.RestrictUrlsToSiteCollection = false;
				base.ValidationContext.GuidOfThisSiteCollection = Guid.Empty;
			}
			else
			{
				base.ValidationContext.RestrictUrlsToSiteCollection = true;
			}
		}
	}

	[Browsable(true)]
	public bool AllowFonts
	{
		get
		{
			return base.ValidationContext.AllowFonts;
		}
		set
		{
			base.ValidationContext.AllowFonts = value;
		}
	}

	[Browsable(true)]
	public bool AllowReusableContent
	{
		get
		{
			return base.ValidationContext.AllowReusableContent;
		}
		set
		{
			if (value)
			{
				if (forceDisallowReusableContent)
				{
					value = false;
				}
				if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.SiteFeatures[FeatureIds.PublishingResources] == null)
				{
					value = false;
				}
			}
			base.ValidationContext.AllowReusableContent = value;
		}
	}

	[Browsable(true)]
	public bool AllowHeadings
	{
		get
		{
			return base.ValidationContext.AllowHeadings;
		}
		set
		{
			base.ValidationContext.AllowHeadings = value;
		}
	}

	[Browsable(true)]
	public bool AllowHyperlinks
	{
		get
		{
			return base.ValidationContext.AllowHyperlinks;
		}
		set
		{
			base.ValidationContext.AllowHyperlinks = value;
		}
	}

	[Browsable(true)]
	public bool AllowImages
	{
		get
		{
			return base.ValidationContext.AllowImages;
		}
		set
		{
			base.ValidationContext.AllowImages = value;
		}
	}

	[Browsable(true)]
	public bool AllowLists
	{
		get
		{
			return base.ValidationContext.AllowLists;
		}
		set
		{
			base.ValidationContext.AllowLists = value;
		}
	}

	[Browsable(true)]
	public bool AllowTables
	{
		get
		{
			return base.ValidationContext.AllowTables;
		}
		set
		{
			base.ValidationContext.AllowTables = value;
		}
	}

	[Browsable(true)]
	public bool AllowTextMarkup
	{
		get
		{
			return base.ValidationContext.AllowTextMarkup;
		}
		set
		{
			base.ValidationContext.AllowTextMarkup = value;
		}
	}

	[Browsable(true)]
	public bool AllowEmbedding
	{
		get
		{
			return base.ValidationContext.AllowEmbedding;
		}
		set
		{
			base.ValidationContext.AllowEmbedding = value;
		}
	}

	[Browsable(true)]
	public bool DisableBasicFormattingButtons
	{
		get
		{
			return mylclDisableBasicFormattingButtons;
		}
		set
		{
			mylclDisableBasicFormattingButtons = value;
		}
	}

	[Browsable(true)]
	public bool AllowDragDrop
	{
		get
		{
			return mylclAllowDragDrop;
		}
		set
		{
			mylclAllowDragDrop = value;
		}
	}

	[Browsable(true)]
	public string DefaultAssetImageLocation
	{
		get
		{
			return mylclDefaultAssetImageLocation;
		}
		set
		{
			mylclDefaultAssetImageLocation = value;
		}
	}

	[Browsable(true)]
	public bool DisableCustomStyles
	{
		get
		{
			return mylclDisableCustomStyles;
		}
		set
		{
			mylclDisableCustomStyles = value;
		}
	}

	public RichHtmlField()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (HttpContext.Current != null)
		{
			ConsoleUtilities.FormContextMode = ConsoleUtilities.GetContextualFormModeFromPostedForm();
		}
	}

	private void SetInternalHtml(string value, bool encodeForEdit)
	{
		ChildHtmlEditor.Html = ((encodeForEdit && ((FieldMetadata)this).Field != null) ? ((FieldMetadata)this).Field.GetFieldValueForEdit((object)value) : value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		((BaseFieldControl)this).OnInit(e);
		if (!((BaseFieldControl)this).IsFieldValueCached && ((FieldMetadata)this).Field != null)
		{
			((SPFieldMultiLineText)(HtmlField)(object)((FieldMetadata)this).Field).PreviewValueSize = PreviewValueSize;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		((RichTextField)this).OnLoad(e);
		if (!string.IsNullOrEmpty(EvaluatedStyleSheet))
		{
			CssRegistration.Register(EvaluatedStyleSheet);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((FormComponent)this).ControlMode == 1)
		{
			((Control)(object)this).Controls.Clear();
		}
		((RichTextField)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((FormComponent)this).ControlMode == 2 && mylclHtmlEditor != null)
		{
			mylclHtmlEditor.UpdateHtmlWithWebParts();
		}
		base.Render(output);
	}

	internal string RenderHtmlWithWebPartsForInput(string html)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			HtmlTextWriter htmlTextWriter = CreateHtmlTextWriter(((Control)(object)this).Context, textWriter);
			((RichTextField)this).RenderHtmlForInput(htmlTextWriter, html);
			htmlTextWriter.Close();
		}
		return stringBuilder.ToString();
	}

	private static HtmlTextWriter CreateHtmlTextWriter(HttpContext context, TextWriter textWriter)
	{
		HtmlTextWriter htmlTextWriter = null;
		if (context.Request != null && context.Request.Browser != null)
		{
			htmlTextWriter = context.Request.Browser.CreateHtmlTextWriter(textWriter);
		}
		if (htmlTextWriter == null)
		{
			htmlTextWriter = new Html32TextWriter(textWriter);
		}
		return htmlTextWriter;
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		if (((BaseFieldControl)this).ItemFieldValue is string storageHtml)
		{
			bool canCacheResults = true;
			string text = HtmlEditorInternal.ConvertStorageFormatToViewFormat(storageHtml, out canCacheResults);
			string fieldValueAsHtml = ((FieldMetadata)this).Field.GetFieldValueAsHtml((object)text);
			((RichTextField)this).RenderHtmlForDisplay(output, fieldValueAsHtml);
			if (!canCacheResults)
			{
				((BaseFieldControl)this).CanCacheRenderedFieldValue = false;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		string text = ((BaseFieldControl)this).Value as string;
		if (((BaseFieldControl)this).IsValid && (ValueHasChanged || (((FieldMetadata)this).Field != null && ((FieldMetadata)this).Field.Required && string.IsNullOrEmpty(text))) && ((FieldMetadata)this).Field is HtmlField htmlField)
		{
			HtmlValidationContext htmlValidationContext = base.ValidationContext;
			HtmlValidationContext htmlValidationContext2 = new HtmlValidationContext();
			bool allowIframes = (htmlValidationContext.AllowIframes = ((SPFieldMultiLineText)htmlField).RichText && (int)((SPFieldMultiLineText)htmlField).RichTextMode == 1);
			htmlValidationContext2.AllowIframes = allowIframes;
			bool tagsWereDropped = false;
			bool urlsWereDropped = false;
			string value = htmlValidationContext2.ValidateHtml(text, out tagsWereDropped, out urlsWereDropped);
			SetInternalHtml(value, encodeForEdit: false);
			text = RemoveReusableContentHeader(text);
			string text2 = htmlValidationContext.ValidateHtml(text, out tagsWereDropped, out urlsWereDropped);
			text2 = AddReusableContentHeader(text2);
			if (tagsWereDropped || urlsWereDropped)
			{
				((BaseFieldControl)this).IsValid = false;
				((BaseFieldControl)this).ErrorMessage = htmlValidationContext.AllowedTagsSettingsMessage + Resources.GetString("FieldControlsValidationClickAutoCorrect");
				ValidatedHtml = text2;
			}
			else if (string.IsNullOrEmpty(text2) && ((SPField)htmlField).Required)
			{
				((BaseFieldControl)this).IsValid = false;
				((BaseFieldControl)this).ErrorMessage = Resources.GetString("FieldControlsValidationRequiredContent");
				ValidatedHtml = string.Empty;
			}
			else
			{
				((BaseFieldControl)this).IsValid = true;
				((BaseFieldControl)this).ErrorMessage = string.Empty;
			}
			if (!((BaseFieldControl)this).IsValid)
			{
				ULS.SendTraceTag(926442343u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0} OSafe validation failed by dropping tags[{1}] or urls[{2}] or emptyRequiredValue[{3}]. TagSettings[{4}] URLSettings[{5}].", base.tracingIdentifier, tagsWereDropped.ToString(CultureInfo.InvariantCulture), urlsWereDropped.ToString(CultureInfo.InvariantCulture), (string.IsNullOrEmpty(text2) && ((SPField)htmlField).Required).ToString(CultureInfo.InvariantCulture), htmlValidationContext.AllowedTagsSettingsMessage, HtmlValidationContext.ValidSiteSettingMessage);
			}
		}
	}

	private string RemoveReusableContentHeader(string inputHtml)
	{
		HtmlEditorInternal.GetStorageIdSectionIndexes(inputHtml, out var storageIdSectionIndex, out var storageIdSectionSuffixIndex);
		if (storageIdSectionIndex >= 0 && storageIdSectionSuffixIndex >= 0)
		{
			reusableContentHeader = inputHtml.Substring(0, storageIdSectionSuffixIndex);
			return inputHtml.Substring(storageIdSectionSuffixIndex);
		}
		reusableContentHeader = string.Empty;
		return inputHtml;
	}

	private string AddReusableContentHeader(string validatedHtml)
	{
		return reusableContentHeader + validatedHtml;
	}

	protected override void PopulateEditControlFields(object editControl)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		HtmlEditor htmlEditor = editControl as HtmlEditor;
		htmlEditor.Field = this;
		mylclHtmlEditor = htmlEditor;
		((Control)(object)this).Controls.Add(mylclHtmlEditor);
		if (((FieldMetadata)this).Field != null)
		{
			_ = ((FieldMetadata)this).Field.Id;
			if (((FieldMetadata)this).Field.Id == FieldId.ReusableHtml)
			{
				AllowReusableContent = false;
				forceDisallowReusableContent = true;
			}
		}
		if (AllowReusableContent)
		{
			AllowReusableContent = true;
		}
		if (base.ValidationContext.RestrictUrlsToSiteCollection)
		{
			base.ValidationContext.GuidOfThisSiteCollection = BaseRichField.DefaultValidSiteId(((TemplateBasedControl)this).Web.Site);
		}
		SPListItem listItem = ((FormComponent)this).ListItem;
		Guid guid = Guid.Empty;
		object obj = listItem.Properties["RcaContentField"];
		if (obj != null)
		{
			try
			{
				guid = new Guid(obj.ToString());
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(913274740u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "the GUID {0} in the page property {1} is invalid - ignoring", obj.ToString(), "RcaContentField");
			}
		}
		if (!(guid != Guid.Empty) || guid.CompareTo(((FieldMetadata)this).Field.Id) != 0)
		{
			return;
		}
		CrossSiteIdentifier crossSiteIdentifier = new CrossSiteIdentifier();
		if (!crossSiteIdentifier.InitializeFromPropertiesOfItem(listItem, "RcaSourceDocId"))
		{
			return;
		}
		SPSite site = SPContext.GetContext(HttpContext.Current).Site;
		try
		{
			SPSite val = new SPSite(crossSiteIdentifier.SiteId, site.Zone);
			try
			{
				SPWeb val2 = val.OpenWeb(crossSiteIdentifier.WebId);
				try
				{
					SPFile file = val2.GetFile(crossSiteIdentifier.ItemId);
					RcaUtilities.PagificationState pagificationState = RcaUtilities.GetPagificationState(listItem);
					if (file != null && file.Exists)
					{
						mylclHtmlEditor.RcaSourceDocumentProgId = file.ProgID;
						mylclHtmlEditor.RcaSourceDocumentUrl = CommonUtilities.ConvertToAbsoluteUrl(file.ServerRelativeUrl, val);
						mylclHtmlEditor.RcaSourceDocumentReadable = ((SPSecurableObject)file.Item).DoesUserHavePermissions((SPBasePermissions)32);
						mylclHtmlEditor.RcaTargetPageWritable = ((SPSecurableObject)((FormComponent)this).ListItem).DoesUserHavePermissions((SPBasePermissions)4);
						mylclHtmlEditor.UseIntranetMode = ((SPSecurableObject)((FormComponent)this).ListItem).DoesUserHavePermissions((SPBasePermissions)68719476736L);
						mylclHtmlEditor.RcaTargetPageEdited = pagificationState == RcaUtilities.PagificationState.HandEdited;
						mylclHtmlEditor.UpdateFromSourceDocument += PerformUpdateFromSourceDocument;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(1090578u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "exception {0} trying to get the source file that page {1} was generated from - may have been deleted", ex2.ToString(), CommonUtilities.CurrentUri.AbsolutePath);
		}
	}

	internal void PerformUpdateFromSourceDocument(object sender, EventArgs e)
	{
		RcaUpdateContext rcaUpdateContext = new RcaUpdateContext();
		rcaUpdateContext.listItemId = ((SPItem)((FormComponent)this).ListItem).ID;
		rcaUpdateContext.webUrl = ((TemplateBasedControl)this).Web.Url;
		rcaUpdateContext.userToken = ((TemplateBasedControl)this).Web.CurrentUser.UserToken;
		rcaUpdateContext.NavigateWhenDoneUrl = SPHttpUtility.UrlPathDecode(((SPControl)this).PageUri.AbsoluteUri, false);
		rcaUpdateContext.RedirectWhenFinished = true;
		rcaUpdateContext.UserCanCancel = false;
		rcaUpdateContext.TotalOperationsToBePerformed = 0;
		rcaUpdateContext.OperationsPerformed = 0;
		rcaUpdateContext.MillisecondsToWaitForFinish = 1000;
		rcaUpdateContext.WaitMessage = Resources.GetString("CreatePageFromDocWaitMessage");
		rcaUpdateContext.Title = Resources.GetString("LroUpdatingRcaPage");
		string text = rcaUpdateContext.Start(SPContext.Current.Web);
		SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
	}

	public override void UpdateFieldValueInItem()
	{
		if (!string.IsNullOrEmpty(mylclHtmlEditor.RcaSourceDocumentUrl))
		{
			string text = ((BaseFieldControl)this).ItemFieldValue as string;
			((RichTextField)this).UpdateFieldValueInItem();
			if (text != null && !text.Equals(((BaseFieldControl)this).ItemFieldValue as string, StringComparison.Ordinal))
			{
				RcaUtilities.SetPagificationState(((FormComponent)this).ListItem, RcaUtilities.PagificationState.HandEdited);
			}
		}
		else
		{
			((RichTextField)this).UpdateFieldValueInItem();
		}
	}
}
