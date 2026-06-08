using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Html")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtmlEditor : WebControl, INamingContainer, IPostBackEventHandler
{
	[DataContract]
	internal class JsonRcaInfo
	{
		[DataMember]
		internal bool enabled;

		[DataMember]
		internal bool pageWritable;

		[DataMember]
		internal bool intranetMode;

		[DataMember]
		internal string updateFromSourceMessage;

		[DataMember]
		internal string updateFromSourceFn;

		[DataMember]
		internal string sourceDocumentUrl;

		[DataMember]
		internal string sourceDocumentProgId;
	}

	internal const string RcaEditViewState = "RcaEditState";

	private const string RcaRepublishPostBackArg = "RcaRepublish";

	private const string SelectorToolbarBeginHtml = "<div width=\"100%\">";

	private const string SelectorToolbarSeparatorHtml = "<DIV class=\"ms-toolbarItem ms-separator\">|</DIV>";

	private const string SelectorToolbarEndHtml = "</div>";

	private const string DontBubbleClickScript = "if (window.event) { window.event.returnValue = false; window.event.cancelBubble = true; } return false;";

	private const string EmptyPanelHtmlV4 = "<A href=\"#\" onclick=\"return false;\" title=\"{1}\" style=\"padding:8px 0px;\" class=\"ms-toolbar ms-selectorlink\" >{0}</A>";

	private const string EmptyPanelHtmlV15 = "<A href=\"#\" onclick=\"return false;\" title=\"{1}\" style=\"padding:8px 0px;\" >{0}</A>";

	private const string ReusableContentListNameKey = "RootSite-ReusableContentListNameKey";

	private const string UpdateDisplayScriptV1 = "\r\n                var {0}_oldOnReadyStateChange = document.onreadystatechange;\r\n                document.onreadystatechange = function()\r\n                {{\r\n                    if ('complete' == document.readyState)\r\n                    {{\r\n                        var hiddenField = document.getElementById('{0}_hiddenDisplay');\r\n                        var displayField = document.getElementById('{0}_displayContent');\r\n                        displayField.innerHTML = hiddenField.value;\r\n                    }}\r\n\r\n                    if ({0}_oldOnReadyStateChange)\r\n                    {{\r\n                        {0}_oldOnReadyStateChange.call();\r\n                    }}\r\n                }};";

	private const string HtmlEditorScriptsLoadingScriptKey = "PublishingHTMLEditorScriptsLoadingScriptKey";

	private string resourcePathUrl = "/_layouts/";

	private string localizedResourcePathUrl;

	private string rcaSourceDocumentUrl;

	private string rcaSourceDocumentProgId;

	private bool rcaSourceDocumentReadable;

	private bool rcaTargetPageWritable;

	private bool useIntranetMode = true;

	private RichHtmlField field;

	internal HtmlGenericControl container = new HtmlGenericControl("DIV");

	private HtmlGenericControl emptyPanel = new HtmlGenericControl("DIV");

	internal HtmlInputHidden inputField = new HtmlInputHidden();

	private HtmlInputHidden storageField = new HtmlInputHidden();

	private ToolbarWithStatus toolBar;

	private PlaceHolder toolbarPlaceHolder;

	private HtmlGenericControl validationInvalidRuler;

	private static string htmlEditorScriptsLoadingScript;

	public string Html
	{
		get
		{
			return storageField.Value;
		}
		set
		{
			storageField.Value = ((value == null) ? value : value.Replace("\u00a0", "&nbsp;"));
		}
	}

	internal string ResourcePathUrl => resourcePathUrl;

	internal string LocalizedResourcePathUrl
	{
		get
		{
			if (string.IsNullOrEmpty(localizedResourcePathUrl))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				string text = contextWeb.Language.ToString(CultureInfo.InvariantCulture);
				localizedResourcePathUrl = ResourcePathUrl + text + "/";
			}
			return localizedResourcePathUrl;
		}
	}

	public string RcaSourceDocumentUrl
	{
		get
		{
			return rcaSourceDocumentUrl;
		}
		set
		{
			rcaSourceDocumentUrl = value;
		}
	}

	public string RcaSourceDocumentProgId
	{
		get
		{
			return rcaSourceDocumentProgId;
		}
		set
		{
			rcaSourceDocumentProgId = value;
		}
	}

	public bool RcaSourceDocumentReadable
	{
		get
		{
			return rcaSourceDocumentReadable;
		}
		set
		{
			rcaSourceDocumentReadable = value;
		}
	}

	public bool RcaTargetPageWritable
	{
		get
		{
			return rcaTargetPageWritable;
		}
		set
		{
			rcaTargetPageWritable = value;
		}
	}

	public bool RcaTargetPageEdited
	{
		get
		{
			return ViewState["RcaEditState"] != null;
		}
		set
		{
			if (value)
			{
				ViewState["RcaEditState"] = "1";
			}
			else
			{
				ViewState["RcaEditState"] = null;
			}
		}
	}

	public bool UseIntranetMode
	{
		get
		{
			return useIntranetMode;
		}
		set
		{
			useIntranetMode = value;
		}
	}

	public RichHtmlField Field
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	private NameValueCollection parameters
	{
		get
		{
			string serverRelativeWebUrl = SiteAdminUrls.GetServerRelativeWebUrl(encodeUrlPath: true);
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("AllowWebParts", "True");
			nameValueCollection.Add("AllowFonts", Field.AllowFonts.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowReusableContent", Field.AllowReusableContent.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowHeadings", Field.AllowHeadings.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowHyperlinks", field.AllowHyperlinks.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowImages", field.AllowImages.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowInsert", field.AllowInsert.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowLists", field.AllowLists.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowTables", field.AllowTables.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowTextMarkup", field.AllowTextMarkup.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowEmbedding", field.AllowEmbedding.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("IsRequired", field.ValidationContext.IsRequired.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("RestrictUrlsToSiteCollection", field.ValidationContext.RestrictUrlsToSiteCollection.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("GuidOfThisSiteCollection", field.ValidationContext.GuidOfThisSiteCollection.ToString());
			nameValueCollection.Add("ValidationContext", field.ValidationContext.SerializedValidationSettings);
			nameValueCollection.Add("CurrentWebBaseUrl", serverRelativeWebUrl);
			nameValueCollection.Add("DefaultAssetLocation", Field.DefaultAssetLocation);
			nameValueCollection.Add("DefaultAssetImageLocation", Field.DefaultAssetImageLocation);
			nameValueCollection.Add("AllowHtmlSourceEditing", Field.AllowHtmlSourceEditing.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowStyles", Field.AllowStyles.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowTableStyles", Field.AllowTableStyles.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowImageStyles", Field.AllowImageStyles.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowStandardFonts", Field.AllowStandardFonts.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowThemeFonts", Field.AllowThemeFonts.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontsMenu", Field.AllowFontsMenu.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowParagraphFormatting", Field.AllowParagraphFormatting.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowImageFormatting", Field.AllowImageFormatting.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowImagePositioning", Field.AllowImagePositioning.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontColorsMenu", Field.AllowFontColorsMenu.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontCustomColors", Field.AllowFontCustomColors.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontStandardColors", Field.AllowFontStandardColors.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontThemeColors", Field.AllowFontThemeColors.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontStandardSizes", Field.AllowFontStandardSizes.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowFontSizesMenu", Field.AllowFontSizesMenu.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("AllowDragDrop", Field.AllowDragDrop.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("UseInlineStyle", Field.UseInlineStyle.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("EnableExtensions", Field.EnableExtensions.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("DisableCustomStyles", Field.DisableCustomStyles.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("DisableBasicFormattingButtons", Field.DisableBasicFormattingButtons.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("PrefixStyleSheet", Field.PrefixStyleSheet.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("StyleSheet", Field.EvaluatedStyleSheet.ToString(CultureInfo.InvariantCulture));
			nameValueCollection.Add("HasInitialFocus", Field.HasInitialFocus.ToString());
			return nameValueCollection;
		}
	}

	private bool IsRcaContent => !string.IsNullOrEmpty(rcaSourceDocumentUrl);

	internal string V4RTEClientId
	{
		get
		{
			EnsureChildControls();
			return container.ClientID;
		}
	}

	internal HtmlInputHidden HiddenInput
	{
		get
		{
			EnsureChildControls();
			return inputField;
		}
	}

	private string assetEditHtmlButtonImageUrl => ResourcePathUrl + "images/RTE2EDIT.GIF";

	private string assetEditSourceButtonImageUrl => ResourcePathUrl + "images/CMSEditSourceDoc.GIF";

	private string assetRepublishSourceButtonImageUrl => ResourcePathUrl + "images/CMSUpdateContents.GIF";

	private string assetAutoCorrectImageUrl => ResourcePathUrl + "images/RTE2AutoCorrect.gif";

	private static string EmptyPanelPromptString => Resources.GetString("HtmlEditorPromptLinkText");

	private static string HtmlEditorScriptsLoadingScript
	{
		get
		{
			if (htmlEditorScriptsLoadingScript == null)
			{
				string scriptInfoList = string.Format(CultureInfo.InvariantCulture, "\r\n[['SP.Ribbon.js', 'SP.Ribbon', true],\r\n['SP.UI.Rte.js', 'RTE', true],\r\n{0}\r\n['SP.Publishing.Resources.resx', 'SP.Publishing.Resources', false],\r\n['SP.UI.Rte.Publishing.js', 'RTE.PublishingCanvas', true]]", new object[1] { SPUtility.IsCompatibilityLevel15Up ? string.Empty : "['AssetPickers.js', 'AP_IsEmpty', true]," });
				htmlEditorScriptsLoadingScript = PublishingRibbon.GetScriptLoadingScriptCode("EnsurePublishingHTMLEditorScripts", scriptInfoList, "PublishingRibbonUpdateRibbon");
			}
			return htmlEditorScriptsLoadingScript;
		}
	}

	public event EventHandler ContentChanged;

	public event EventHandler UpdateFromSourceDocument;

	public HtmlEditor()
		: base(HtmlTextWriterTag.Div)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		string text;
		if ((text = eventArgument) != null && text == "RcaRepublish")
		{
			DoRcaRepublish();
		}
		else
		{
			OnContentChanged(EventArgs.Empty);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostDataChangedEvent()
	{
		OnContentChanged(EventArgs.Empty);
	}

	protected virtual void OnContentChanged(EventArgs e)
	{
		if (this.ContentChanged != null)
		{
			this.ContentChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		ValidateField();
		base.OnLoad(e);
		if (!string.IsNullOrEmpty(Field.EvaluatedStyleSheet))
		{
			CssRegistration.Register(Field.EvaluatedStyleSheet);
		}
	}

	private void ValidateField()
	{
		EnsureChildControls();
		if (Page != null && Page.IsPostBack)
		{
			((BaseFieldControl)Field).Validate();
		}
		validationInvalidRuler.Visible = !((BaseFieldControl)Field).IsValid;
		if (!((BaseFieldControl)Field).IsValid && !string.IsNullOrEmpty(Field.ValidatedHtml))
		{
			toolbarPlaceHolder.Controls.Add(getToolbar());
			toolbarPlaceHolder.Visible = true;
		}
		else
		{
			toolbarPlaceHolder.Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		RegisterRichTextTabs(Page);
	}

	internal static void RegisterRichTextTabs(Page page)
	{
		SPRibbon current = SPRibbon.GetCurrent(page);
		if (current != null)
		{
			current.MakeRTEContextualTabsAvailable("WSSRTE");
			((Ribbon)(object)current).EnableVisibilityContext("WSSRTE");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.RcaTabGroup.Rca");
		}
	}

	internal void UpdateHtmlWithWebParts()
	{
		if (Field != null)
		{
			string text = Field.RenderHtmlWithWebPartsForInput(inputField.Value);
			inputField.Value = text;
			container.InnerHtml = text;
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (Page != null && Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		inputField.Value = getDisplayHtml();
		container.InnerHtml = inputField.Value;
		if (!string.IsNullOrEmpty(inputField.Value))
		{
			emptyPanel.Style["display"] = "none";
			container.Style["display"] = "";
		}
		else
		{
			emptyPanel.Style["display"] = "";
			container.Style["display"] = "none";
		}
		base.OnPreRender(e);
		if ((int)((FormComponent)Field).ControlMode != 1)
		{
			RegisterScriptsV2();
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			string initialTabId = ((Ribbon)(object)current).InitialTabId;
			if (initialTabId == null || !"Ribbon.DocLibListForm.Edit".Equals(initialTabId, StringComparison.InvariantCulture))
			{
				((Ribbon)(object)current).SetInitialTabId("Ribbon.EditingTools.CPEditTab", "WSSRTE");
				((Ribbon)(object)current).ServerRendered = true;
				((Ribbon)(object)current).Minimized = false;
			}
		}
	}

	private void RegisterScriptsV2()
	{
		DownloadPubRteFilesOnDemand(Page);
		RTE2PUEditor.ReadHtmlEditorExtensionsConfigFile(Page);
		string text = "transfer_" + ClientID;
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
		{
			string text2 = "try { RTE.PublishingRichTextEditor.transferContents('" + SPHttpUtility.EcmaScriptStringLiteralEncode(container.ClientID) + "'); } catch(e) {}";
			SPPageContentManager.RegisterOnSubmitStatement(Page, GetType(), text, text2);
		}
		string text3 = "load_" + ClientID;
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text3))
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), text3, getLoadScriptFragmentV2());
		}
		if (Field.AllowReusableContent)
		{
			string text4 = "reusableContent";
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text4))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text4, getReusableContentFragment());
			}
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Add(inputField);
		Controls.Add(storageField);
		storageField.Name = "hiddenStorage";
		inputField.Name = "hiddenDisplay";
		inputField.ID = "hiddenDisplay";
		container.ID = "displayContent";
		emptyPanel.ID = "EmptyHtmlPanel";
		storageField.ID = "hiddenStorage";
		CreateChildControlsV2();
		emptyPanel.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		emptyPanel.Controls.Add(new LiteralControl(getEmptyPanelHtml()));
		emptyPanel.Style.Add(HtmlTextWriterStyle.TextAlign, "center");
		validationInvalidRuler = new HtmlGenericControl("HR");
		validationInvalidRuler.ID = "hr";
		validationInvalidRuler.Style.Add(HtmlTextWriterStyle.Color, "red");
		validationInvalidRuler.Style.Add(HtmlTextWriterStyle.Height, "1px");
		Controls.Add(validationInvalidRuler);
		base.CreateChildControls();
	}

	private void CreateChildControlsV2()
	{
		JsonRcaInfo jsonRcaInfo = new JsonRcaInfo();
		jsonRcaInfo.enabled = IsRcaContent;
		jsonRcaInfo.intranetMode = UseIntranetMode;
		jsonRcaInfo.pageWritable = RcaTargetPageWritable;
		if (RcaTargetPageWritable)
		{
			jsonRcaInfo.updateFromSourceFn = Page.ClientScript.GetPostBackEventReference(this, "RcaRepublish");
			if (RcaTargetPageEdited)
			{
				jsonRcaInfo.updateFromSourceMessage = Resources.GetString("HtmlEditorWarnBeforeRepublishWhenEdited");
			}
			else
			{
				jsonRcaInfo.updateFromSourceMessage = Resources.GetString("HtmlEditorWarnBeforeRepublish");
			}
		}
		jsonRcaInfo.sourceDocumentProgId = RcaSourceDocumentProgId;
		jsonRcaInfo.sourceDocumentUrl = RcaSourceDocumentUrl;
		jsonRcaInfo.OutputJson(Page, "rca");
		toolbarPlaceHolder = new PlaceHolder();
		Controls.Add(toolbarPlaceHolder);
		Controls.Add(container);
		if (!string.IsNullOrEmpty(Field.MinimumEditHeight))
		{
			container.Style["min-height"] = Field.MinimumEditHeight;
			emptyPanel.Style["height"] = Field.MinimumEditHeight;
			emptyPanel.Style["line-height"] = Field.MinimumEditHeight;
		}
		container.Attributes["class"] = "ms-rtestate-write";
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("DIV");
		htmlGenericControl.Style["Clear"] = "both";
		htmlGenericControl.Attributes["class"] = "ms-rteclear";
		Controls.Add(htmlGenericControl);
		emptyPanel.Style["position"] = "relative";
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			emptyPanel.Attributes["class"] = "ms-selectorlink";
		}
		Controls.Add(emptyPanel);
		container.Attributes["EmptyPanelId"] = emptyPanel.ClientID;
		string value = "RTE.Canvas.moveToRedirectIfItExist(this);";
		emptyPanel.Attributes.Add("onclick", value);
		emptyPanel.Attributes.Add("ondragenter", "this.onclick()");
		if (Field.EditorBackgroundColor != Color.Empty)
		{
			container.Style[HtmlTextWriterStyle.BackgroundColor] = ColorTranslator.ToHtml(Field.EditorBackgroundColor);
		}
		((RichTextField)Field).HideWikiLabel = false;
	}

	private Control getToolbar()
	{
		toolBar = new ToolbarWithStatus();
		((RepeatedControls)toolBar).HeaderHtml = "<div width=\"100%\">";
		((RepeatedControls)toolBar).FooterHtml = "</div>";
		((RepeatedControls)toolBar).SeparatorHtml = "<DIV class=\"ms-toolbarItem ms-separator\">|</DIV>";
		toolBar.StatusBarClientId = ClientID + "_StatusBar";
		if (!((BaseFieldControl)Field).IsValid && !string.IsNullOrEmpty(Field.ValidatedHtml))
		{
			SelectorToolbarButton selectorToolbarButton = new SelectorToolbarButton();
			selectorToolbarButton.ID = "autoCorrect";
			selectorToolbarButton.SelectorClientID = ClientID;
			selectorToolbarButton.ImageUrl = assetAutoCorrectImageUrl;
			selectorToolbarButton.ButtonText = Resources.GetString("HtmlEditorAutoCorrectButtonText");
			selectorToolbarButton.ActionUrl = "RTE.PublishingRichTextEditor.replaceContent('" + container.ClientID + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(HtmlEditorInternal.ConvertStorageFormatToViewFormat(Field.ValidatedHtml)) + "');RTE.PublishingRichTextEditor.hideValidationError('" + container.ClientID + "');if (window.event) { window.event.returnValue = false; window.event.cancelBubble = true; } return false;";
			((Control)(object)toolBar).Controls.Add(selectorToolbarButton);
		}
		return (Control)(object)toolBar;
	}

	private string getDisplayHtml()
	{
		return HtmlEditorInternal.ConvertStorageFormatToViewFormat(Html);
	}

	private string getEmptyPanelHtml()
	{
		string text = null;
		text = (SPUtility.IsCompatibilityLevel15Up ? "<A href=\"#\" onclick=\"return false;\" title=\"{1}\" style=\"padding:8px 0px;\" >{0}</A>" : "<A href=\"#\" onclick=\"return false;\" title=\"{1}\" style=\"padding:8px 0px;\" class=\"ms-toolbar ms-selectorlink\" >{0}</A>");
		if (!Field.PopupEditorMode)
		{
			return string.Format(CultureInfo.InvariantCulture, text, new object[2] { EmptyPanelPromptString, EmptyPanelPromptString });
		}
		return string.Format(CultureInfo.InvariantCulture, text, new object[2]
		{
			EmptyPanelPromptString,
			Resources.GetString("HtmlEditorEditHtmlButtonTooltip")
		});
	}

	private static string GetReusableContentListName(ICacheManager cm)
	{
		if (cm.RootWebItemCache.TryGetValue("RootSite-ReusableContentListNameKey", out var value))
		{
			return value as string;
		}
		ICachedList childListByUrl = cm.ObjectFactory.RootArea.GetChildListByUrl(RootProvisioner.ReusableTextListUrlName);
		if (childListByUrl != null)
		{
			string valueForUICulture = childListByUrl.TitleResource.GetValueForUICulture(null);
			cm.RootWebItemCache["RootSite-ReusableContentListNameKey"] = valueForUICulture;
			return valueForUICulture;
		}
		return null;
	}

	private static string getReusableContentFragment()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.Append("var reusableContent = new Array();");
		ICacheManager manager = CacheManagerFactory.GetManager(SPContext.Current.Site);
		ICachedArea rootArea = manager.ObjectFactory.RootArea;
		SPQuery val = new SPQuery();
		string text = "<FieldRef Name=\"ShowInRibbon\" />";
		val.Query = "<Where><Eq>" + text + "<Value Type=\"Boolean\">1</Value></Eq></Where>";
		val.RowLimit = 200u;
		List<ICachedObjectWrapper> itemsFetched = new List<ICachedObjectWrapper>();
		string reusableContentListName = GetReusableContentListName(manager);
		if (!string.IsNullOrEmpty(reusableContentListName))
		{
			List<ICachedListItem> childForListByQuery = rootArea.GetChildForListByQuery(reusableContentListName, val, SPContext.Current.Web, onlyPopulateCache: false, ref itemsFetched);
			foreach (ICachedListItem item in childForListByQuery)
			{
				if (item.UserHasRights(SPContext.Current.Web, (SPBasePermissions)1))
				{
					string text2 = null;
					string text3 = null;
					string text4 = null;
					try
					{
						text2 = HtmlEditorInternal.GetReusableTextFieldValue(item);
					}
					catch (KeyNotFoundException)
					{
						text2 = null;
					}
					try
					{
						text3 = HtmlEditorInternal.GetReusableTextFieldTitle(item);
					}
					catch (KeyNotFoundException)
					{
						text3 = null;
					}
					try
					{
						text4 = HtmlEditorInternal.GetReusableTextFieldAutomaticUpdate(item);
					}
					catch (KeyNotFoundException)
					{
						text4 = null;
					}
					stringBuilder.Append("{");
					stringBuilder.Append("var reusableItem = new Object();");
					stringBuilder.Append("reusableItem.id = '" + SPEncode.ScriptEncode(item.Url) + "';");
					stringBuilder.Append("reusableItem.title = '" + SPEncode.ScriptEncode(text3) + "';");
					stringBuilder.Append("reusableItem.html = '" + SPEncode.ScriptEncode(text2) + "';");
					stringBuilder.Append("reusableItem.automaticUpdate = '" + SPEncode.ScriptEncode(text4) + "';");
					stringBuilder.Append("reusableContent.push(reusableItem);");
					stringBuilder.Append("}");
				}
			}
		}
		return stringBuilder.ToString();
	}

	private string getLoadScriptFragmentV1()
	{
		StringBuilder stringBuilder = new StringBuilder("var params=new Array();");
		NameValueCollection nameValueCollection = parameters;
		string[] allKeys = nameValueCollection.AllKeys;
		foreach (string text in allKeys)
		{
			stringBuilder.Append(" params[params.length] = new Array('" + SPEncode.ScriptEncode(text) + "', '" + SPEncode.ScriptEncode(nameValueCollection[text]) + "');");
		}
		stringBuilder.Append(" RTE2_LaunchEditor(params, '");
		stringBuilder.Append(SPEncode.ScriptEncode(ClientID));
		stringBuilder.Append("', '");
		stringBuilder.Append(SPEncode.ScriptEncode(container.ClientID));
		stringBuilder.Append("', '");
		stringBuilder.Append(SPEncode.ScriptEncode(emptyPanel.ClientID));
		stringBuilder.Append("', '");
		stringBuilder.Append(SPEncode.ScriptEncode(storageField.ClientID));
		stringBuilder.Append("', encodeURI('");
		stringBuilder.Append(SPEncode.ScriptEncode(SPContext.Current.Web.ServerRelativeUrl));
		stringBuilder.Append("'), '");
		stringBuilder.Append(SPEncode.ScriptEncode(Field.PopupEditorMode.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("');");
		return stringBuilder.ToString();
	}

	private string getLoadScriptFragmentV2()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(");
		stringBuilder.Append("function() {");
		stringBuilder.Append("var eR = document.getElementById('" + SPEncode.ScriptEncode(container.ClientID) + "');");
		NameValueCollection nameValueCollection = parameters;
		string[] allKeys = nameValueCollection.AllKeys;
		foreach (string text in allKeys)
		{
			stringBuilder.Append("eR['" + SPEncode.ScriptEncode(text) + "'] = '" + SPEncode.ScriptEncode(nameValueCollection[text]) + "';");
		}
		stringBuilder.Append("eR['InputFieldId'] = '" + SPEncode.ScriptEncode(inputField.ClientID) + "';");
		stringBuilder.Append("eR['StorageFieldId'] = '" + SPEncode.ScriptEncode(storageField.ClientID) + "';");
		stringBuilder.Append("eR['ServerRelativeUrl'] = encodeURI('" + SPEncode.ScriptEncode(SPContext.Current.Web.ServerRelativeUrl) + "');");
		stringBuilder.Append("eR['EmptyPanelId'] = '" + SPEncode.ScriptEncode(emptyPanel.ClientID) + "';");
		stringBuilder.Append("RTE.Canvas.resetCacheRestriction();");
		stringBuilder.Append("RTE.PublishingRichTextEditor.onLoad('" + SPEncode.ScriptEncode(container.ClientID) + "');");
		stringBuilder.Append("}, 'sp.ui.rte.publishing.js');");
		return stringBuilder.ToString();
	}

	private void DoRcaRepublish()
	{
		this.UpdateFromSourceDocument(this, null);
	}

	internal static void DownloadPubRteFilesOnDemand(Page page)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		dictionary.Add("SP.Ribbon.js", value: false);
		dictionary.Add("SP.UI.Rte.js", value: false);
		dictionary.Add("SP.UI.Rte.Publishing.js", value: false);
		dictionary.Add("AssetPickers.js", SPUtility.ContextCompatibilityLevel < 15);
		dictionary.Add("SP.Publishing.Resources.resx", value: false);
		Dictionary<string, bool> scriptList = dictionary;
		PublishingRibbon.RegisterFilesOnDemand(page, typeof(HtmlEditor), scriptList, "PublishingHTMLEditorScriptsLoadingScriptKey", HtmlEditorScriptsLoadingScript);
	}
}
