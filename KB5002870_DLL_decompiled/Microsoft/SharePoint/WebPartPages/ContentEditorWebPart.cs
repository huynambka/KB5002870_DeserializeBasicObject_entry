using System;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
public sealed class ContentEditorWebPart : WebPart
{
	internal const string InputContentClientId = "content";

	private const string EmptyPanelHtmlV4 = "<A href=\"#\" title=\"{0}\" style=\"padding:8px 0px\" class=\"ms-toolbar ms-selectorlink\" >{0}</A>";

	private string _partContent;

	private string _contentLink;

	private string _content;

	private string _partStorage;

	private bool _contentHasToken;

	private HtmlGenericControl editableRegion = new HtmlGenericControl();

	private HtmlGenericControl emptyPanel = new HtmlGenericControl();

	internal new ContentEditorWebPart WebPartDefault => (ContentEditorWebPart)base.WebPartDefault;

	[Resources("ContentLinkLiteral", "Advanced", "ContentLink")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ContentLink", IsNullable = false)]
	public string ContentLink
	{
		get
		{
			return Utility.GetMemberString(_contentLink);
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
			{
				throw new ApplicationException();
			}
			if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, base.Web);
				if (text != null)
				{
					value = text;
				}
			}
			Utility.SetMemberString(ref _contentLink, value);
		}
	}

	[Multilingual]
	[Resources("", "Advanced", "Content")]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement("Content")]
	public XmlElement Content
	{
		get
		{
			return FrameworkClassesToolPart.GetDataAsXmlElement("Content", "http://schemas.microsoft.com/WebPart/v2/ContentEditor", _content);
		}
		set
		{
			string text = value?.InnerText;
			Utility.SetMemberString(ref _content, text);
			if (base.ShouldValidate)
			{
				ContentHasToken = Utility.ContainsTokens(text);
			}
		}
	}

	[Resources("PartStorageLiteral", "Advanced", "PartStorage")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("PartStorage", IsNullable = false)]
	public string PartStorage
	{
		get
		{
			return Utility.GetMemberString(_partStorage);
		}
		set
		{
			Utility.SetMemberString(ref _partStorage, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ContentHasToken", IsNullable = false)]
	public bool ContentHasToken
	{
		get
		{
			return _contentHasToken;
		}
		set
		{
			_contentHasToken = value;
		}
	}

	private string EncodedInvalidContentError
	{
		get
		{
			string text = "<a id=\"" + ID + "HelpLink\" href=\"javascript:HelpWindowUrl('" + SPHttpUtility.NoEncode("sts/html/dpvwpabt.htm") + "');\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("InvalidContentErrorHelpLink")) + "</a>";
			return "<p><div class=\"UserGeneric\">" + string.Format(format: SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString((Context == null || !Utility.BrowserIsIE(Context.Request.Browser)) ? "InvalidContentErrorDL" : "InvalidContentError")), provider: CultureInfo.InvariantCulture, args: new object[1] { text }) + "</div></p>";
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public ContentEditorWebPart()
	{
		base.PreRender += OnPreRender;
		if (Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("DefaultContentEditorWebPartTitle");
		}
		if (Description.Length == 0)
		{
			Description = WebPartPageResource.GetString("DefaultContentEditorWebPartDescription");
		}
	}

	public bool ShouldSerializeContentLink()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._contentLink != _contentLink;
		}
		return true;
	}

	public bool ShouldSerializeContent()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._content != _content;
		}
		return true;
	}

	public bool ShouldSerializePartStorage()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._partStorage != _partStorage;
		}
		return true;
	}

	public bool ShouldSerializeContentHasToken()
	{
		if (WebPartDefault._contentHasToken != _contentHasToken)
		{
			return !base.SerializeAll;
		}
		return false;
	}

	private bool inEditMode()
	{
		SPWebPartManager sPWebPartManager = (SPWebPartManager)System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
		if (sPWebPartManager == null || base.IsStandalone)
		{
			return false;
		}
		WebPartDisplayMode displayMode = sPWebPartManager.GetDisplayMode();
		return displayMode.AllowPageDesign;
	}

	internal bool ShowContentEditable()
	{
		if (SPContext.Current.Web.UIVersion > 3 && _partContent == null)
		{
			return inEditMode();
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		if (ContentHasToken)
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		Controls.Add(editableRegion);
		Controls.Add(emptyPanel);
		editableRegion.Visible = false;
		emptyPanel.Visible = false;
		base.OnLoad(e);
		if (Page != null && Page.IsPostBack)
		{
			try
			{
				if (!SPUtility.ValidateFormDigest())
				{
					throw new SPException(SPResource.GetString("PageSecurityValidationFailed"));
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ValidateFormDigest with the exception {0}", ex.Message);
				Label label = new Label();
				label.Text = ex.Message;
				Controls.Add(label);
			}
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, ClientID + "content", SPRequestParameterSource.Form);
		if (value != null && _content != value)
		{
			_content = value;
			try
			{
				SPWebPartManager sPWebPartManager = (SPWebPartManager)System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
				Guid storageKey = sPWebPartManager.GetStorageKey(this);
				sPWebPartManager.SaveChanges(storageKey);
			}
			catch (Exception ex2)
			{
				Label label2 = new Label();
				label2.Text = ex2.Message;
				Controls.Add(label2);
			}
		}
		if (ShowContentEditable())
		{
			string text = ((!ContentHasToken) ? _content : ReplaceTokens(_content));
			SPPageContentManager.RegisterHiddenField(Page, ClientID + "content", text);
			editableRegion.Visible = true;
			emptyPanel.Visible = true;
			emptyPanel.TagName = "DIV";
			emptyPanel.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
			emptyPanel.Controls.Add(new LiteralControl(getEmptyPanelHtml()));
			emptyPanel.Style.Add(HtmlTextWriterStyle.TextAlign, "center");
			base.Attributes["RteRedirect"] = editableRegion.ClientID;
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.UI.Rte.js", localizable: false);
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.js", localizable: false);
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.Runtime.js", localizable: false);
			editableRegion.TagName = "DIV";
			editableRegion.InnerHtml = text;
			editableRegion.Attributes["class"] = "ms-rtestate-write ms-rtestate-field";
			editableRegion.Attributes["contentEditable"] = "true";
			editableRegion.Attributes["InputFieldId"] = ClientID + "content";
			editableRegion.Attributes["EmptyPanelId"] = emptyPanel.ClientID;
			editableRegion.Attributes["ContentEditor"] = "True";
			editableRegion.Attributes["AllowScripts"] = "True";
			editableRegion.Attributes["AllowWebParts"] = "False";
			editableRegion.Attributes["AllowEmbedding"] = "True";
			string script = "RTE.RichTextEditor.transferContentsToInputField('" + SPHttpUtility.EcmaScriptStringLiteralEncode(editableRegion.ClientID) + "');";
			SPPageContentManager.RegisterOnSubmitStatement(Page, GetType(), "transfer" + editableRegion.ClientID, script);
			if (string.IsNullOrEmpty(_content))
			{
				emptyPanel.Style["display"] = "";
				editableRegion.Style["display"] = "none";
			}
			else
			{
				emptyPanel.Style["display"] = "none";
				editableRegion.Style["display"] = "";
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!ShowContentEditable())
		{
			return;
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			current.MakeTabAvailable("Ribbon.EditingTools.CPEditTab");
			current.MakeTabAvailable("Ribbon.Image.Image");
			current.MakeTabAvailable("Ribbon.EditingTools.CPInsert");
			current.MakeTabAvailable("Ribbon.Link.Link");
			current.MakeTabAvailable("Ribbon.Table.Layout");
			current.MakeTabAvailable("Ribbon.Table.Design");
			if (!(Page is WikiEditPage))
			{
				current.TrimRTEWikiControls();
			}
		}
	}

	private string getEmptyPanelHtml()
	{
		return string.Format(CultureInfo.InvariantCulture, "<A href=\"#\" title=\"{0}\" style=\"padding:8px 0px\" class=\"ms-toolbar ms-selectorlink\" >{0}</A>", new object[1] { WebPartPageResource.GetString("ContentEditorEmptyText") });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (ShowContentEditable() && base.WebPartManager.IsAllowedToScript(this))
		{
			base.RenderWebPart(writer);
			return;
		}
		bool flag = SPUtility.ContextCompatibilityLevel >= 15;
		if (flag)
		{
			writer.Write("<div class=\"ms-rtestate-field\">");
		}
		writer.Write(GetContent());
		if (flag)
		{
			writer.Write("</div>");
		}
	}

	private string GetContent()
	{
		if (_content == null && _contentLink == null)
		{
			if (base.RenderMode == RenderMode.Preview)
			{
				return "<img alt=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")) + "\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/cpvwRTL.gif" : "images/cpvw.gif")) + "\"/>";
			}
			if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
			{
				if (SPContext.Current.Web.UIVersion > 3)
				{
					if (base.WebPartManager.IsAllowedToScript(this))
					{
						if (Page is WikiEditPage)
						{
							return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("V4CEWPDefaultMessageWiki"));
						}
						return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("V4CEWPDefaultMessage"));
					}
					return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentEditorNotAllowed"));
				}
				if (base.WebPartManager != null && base.WebPartManager.WebParts.Count > 1)
				{
					return SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, Utility.BrowserIsIE(Context.Request.Browser) ? "ContentPartDefaultMessage" : "ContentPartDefaultMessageDL"));
				}
			}
		}
		else
		{
			if (_partContent != null)
			{
				if (!_inDesign && FrameworkClassesToolPart.HasInvalidContent(_partContent))
				{
					return SPHttpUtility.NoEncode(EncodedInvalidContentError);
				}
				return SPHttpUtility.NoEncode(ReplaceTokens(_partContent));
			}
			if (_content != null)
			{
				if (!_inDesign && FrameworkClassesToolPart.HasInvalidContent(_content))
				{
					return SPHttpUtility.NoEncode(EncodedInvalidContentError);
				}
				return SPHttpUtility.NoEncode(ContentHasToken ? ReplaceTokens(_content) : _content);
			}
		}
		return "";
	}

	private void OnPreRender(object sender, EventArgs e)
	{
		Uri fullURLPath = GetFullURLPath(_contentLink);
		if (!(fullURLPath != null))
		{
			return;
		}
		bool flag = false;
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(fullURLPath.ToString()))
		{
			flag = TryToGetFileFromDatabase(fullURLPath, out _partContent);
		}
		if (!flag)
		{
			ULS.SendTraceTag(943274344u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ASYNC: Begin Fetch: UniqueID={0}", UniqueID.ToString());
			SPMonitoredScope current = SPMonitoredScope.Current;
			Guid item = current?.Id ?? Guid.Empty;
			bool item2 = current?.IsDeveloperDashboardEnabled ?? false;
			ULSTraceLevel level = ULSTraceLevel.Unexpected;
			ULS.GetOverrideTraceLevel(ref level);
			object state = new Tuple<Guid, ULSTraceLevel, bool, SPContext>(item, level, item2, SPContext.Current);
			RegisterWebPartLoadTask(delegate
			{
				HttpAsyncCallback(state);
			});
		}
	}

	private void HttpAsyncCallback(object state)
	{
		Verify.ArgumentNotNullTag(2367697u, ULSCat.msoulscat_WSS_General, state, "state");
		Tuple<Guid, ULSTraceLevel, bool, SPContext> tuple = state as Tuple<Guid, ULSTraceLevel, bool, SPContext>;
		Guid item = tuple.Item1;
		ULSTraceLevel item2 = tuple.Item2;
		bool item3 = tuple.Item3;
		SPContext item4 = tuple.Item4;
		using (new SPAsyncThreadDiagnosticsContext(item, item2, item3))
		{
			ULS.SendTraceTag(943274345u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ASYNC: Http Callback: UniqueID={0}", UniqueID.ToString());
			if (HttpStatusCode.OK != GetHttpWebResponse(_contentLink, item4, out _partContent) && string.IsNullOrEmpty(_content))
			{
				_partContent = "<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("CannotRetrieveContent", WebPartPageResource.GetString("ContentLinkLiteral"))) + "</p>";
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		if ((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(Page) || base.WebPartManager.ForWebPartRender || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
		{
			if (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))
			{
				ContentToolpart contentToolpart = new ContentToolpart();
				return new ToolPart[2] { contentToolpart, webPartToolPart };
			}
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[1] { webPartToolPart };
		}
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("ContentToolPartCaption"), WebPartPageResource.GetString("ContentToolPartNoRights"));
		return new ToolPart[2] { messageToolPart, webPartToolPart };
	}
}
