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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DA5 RID: 11685
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
	[SupportsAttributeMarkup(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ContentEditorWebPart : WebPart
	{
		// Token: 0x0601C578 RID: 116088 RVA: 0x009A9A10 File Offset: 0x009A7C10
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public ContentEditorWebPart()
		{
			base.PreRender += this.OnPreRender;
			if (this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("DefaultContentEditorWebPartTitle");
			}
			if (this.Description.Length == 0)
			{
				this.Description = WebPartPageResource.GetString("DefaultContentEditorWebPartDescription");
			}
		}

		// Token: 0x17009383 RID: 37763
		// (get) Token: 0x0601C579 RID: 116089 RVA: 0x009A9A85 File Offset: 0x009A7C85
		internal new ContentEditorWebPart WebPartDefault
		{
			get
			{
				return (ContentEditorWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x17009384 RID: 37764
		// (get) Token: 0x0601C57B RID: 116091 RVA: 0x009A9AF8 File Offset: 0x009A7CF8
		// (set) Token: 0x0601C57A RID: 116090 RVA: 0x009A9A94 File Offset: 0x009A7C94
		[XmlElement("ContentLink", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		[Resources("ContentLinkLiteral", "Advanced", "ContentLink")]
		public string ContentLink
		{
			get
			{
				return Utility.GetMemberString(this._contentLink);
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
				Utility.SetMemberString(ref this._contentLink, value);
			}
		}

		// Token: 0x0601C57C RID: 116092 RVA: 0x009A9B05 File Offset: 0x009A7D05
		public bool ShouldSerializeContentLink()
		{
			return base.SerializeAll || this.WebPartDefault._contentLink != this._contentLink;
		}

		// Token: 0x17009385 RID: 37765
		// (get) Token: 0x0601C57E RID: 116094 RVA: 0x009A9B62 File Offset: 0x009A7D62
		// (set) Token: 0x0601C57D RID: 116093 RVA: 0x009A9B28 File Offset: 0x009A7D28
		[XmlAnyElement("Content")]
		[Resources("", "Advanced", "Content")]
		[WebPartStorage(Storage.Shared)]
		[Multilingual]
		public XmlElement Content
		{
			get
			{
				return FrameworkClassesToolPart.GetDataAsXmlElement("Content", "http://schemas.microsoft.com/WebPart/v2/ContentEditor", this._content);
			}
			set
			{
				string text = ((value == null) ? null : value.InnerText);
				Utility.SetMemberString(ref this._content, text);
				if (base.ShouldValidate)
				{
					this.ContentHasToken = Utility.ContainsTokens(text);
				}
			}
		}

		// Token: 0x0601C57F RID: 116095 RVA: 0x009A9B79 File Offset: 0x009A7D79
		public bool ShouldSerializeContent()
		{
			return base.SerializeAll || this.WebPartDefault._content != this._content;
		}

		// Token: 0x17009386 RID: 37766
		// (get) Token: 0x0601C581 RID: 116097 RVA: 0x009A9BA9 File Offset: 0x009A7DA9
		// (set) Token: 0x0601C580 RID: 116096 RVA: 0x009A9B9B File Offset: 0x009A7D9B
		[Resources("PartStorageLiteral", "Advanced", "PartStorage")]
		[XmlElement("PartStorage", IsNullable = false)]
		[WebPartStorage(Storage.Personal)]
		public string PartStorage
		{
			get
			{
				return Utility.GetMemberString(this._partStorage);
			}
			set
			{
				Utility.SetMemberString(ref this._partStorage, value);
			}
		}

		// Token: 0x0601C582 RID: 116098 RVA: 0x009A9BB6 File Offset: 0x009A7DB6
		public bool ShouldSerializePartStorage()
		{
			return base.SerializeAll || this.WebPartDefault._partStorage != this._partStorage;
		}

		// Token: 0x17009387 RID: 37767
		// (get) Token: 0x0601C583 RID: 116099 RVA: 0x009A9BD8 File Offset: 0x009A7DD8
		// (set) Token: 0x0601C584 RID: 116100 RVA: 0x009A9BE0 File Offset: 0x009A7DE0
		[XmlElement("ContentHasToken", IsNullable = false)]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public bool ContentHasToken
		{
			get
			{
				return this._contentHasToken;
			}
			set
			{
				this._contentHasToken = value;
			}
		}

		// Token: 0x0601C585 RID: 116101 RVA: 0x009A9BE9 File Offset: 0x009A7DE9
		public bool ShouldSerializeContentHasToken()
		{
			return this.WebPartDefault._contentHasToken != this._contentHasToken && !base.SerializeAll;
		}

		// Token: 0x17009388 RID: 37768
		// (get) Token: 0x0601C586 RID: 116102 RVA: 0x009A9C0C File Offset: 0x009A7E0C
		private string EncodedInvalidContentError
		{
			get
			{
				string text = string.Concat(new string[]
				{
					"<a id=\"",
					this.ID,
					"HelpLink\" href=\"javascript:HelpWindowUrl('",
					SPHttpUtility.NoEncode("sts/html/dpvwpabt.htm"),
					"');\">",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("InvalidContentErrorHelpLink")),
					"</a>"
				});
				string text2;
				if (this.Context != null && Utility.BrowserIsIE(this.Context.Request.Browser))
				{
					text2 = "InvalidContentError";
				}
				else
				{
					text2 = "InvalidContentErrorDL";
				}
				return "<p><div class=\"UserGeneric\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString(text2)), new object[] { text }) + "</div></p>";
			}
		}

		// Token: 0x0601C587 RID: 116103 RVA: 0x009A9CCC File Offset: 0x009A7ECC
		private bool inEditMode()
		{
			SPWebPartManager spwebPartManager = (SPWebPartManager)global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page);
			if (spwebPartManager == null || base.IsStandalone)
			{
				return false;
			}
			WebPartDisplayMode displayMode = spwebPartManager.GetDisplayMode();
			return displayMode.AllowPageDesign;
		}

		// Token: 0x0601C588 RID: 116104 RVA: 0x009A9D04 File Offset: 0x009A7F04
		internal bool ShowContentEditable()
		{
			return SPContext.Current.Web.UIVersion > 3 && this._partContent == null && this.inEditMode();
		}

		// Token: 0x0601C589 RID: 116105 RVA: 0x009A9D28 File Offset: 0x009A7F28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return this.ContentHasToken;
		}

		// Token: 0x0601C58A RID: 116106 RVA: 0x009A9D38 File Offset: 0x009A7F38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.Controls.Add(this.editableRegion);
			this.Controls.Add(this.emptyPanel);
			this.editableRegion.Visible = false;
			this.emptyPanel.Visible = false;
			base.OnLoad(e);
			if (this.Page != null && this.Page.IsPostBack)
			{
				try
				{
					if (!SPUtility.ValidateFormDigest())
					{
						throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ValidateFormDigest with the exception {0}", new object[] { ex.Message });
					Label label = new Label();
					label.Text = ex.Message;
					this.Controls.Add(label);
				}
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.ClientID + "content", SPRequestParameterSource.Form);
			if (value != null && this._content != value)
			{
				this._content = value;
				try
				{
					SPWebPartManager spwebPartManager = (SPWebPartManager)global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page);
					Guid storageKey = spwebPartManager.GetStorageKey(this);
					spwebPartManager.SaveChanges(storageKey);
				}
				catch (Exception ex2)
				{
					Label label2 = new Label();
					label2.Text = ex2.Message;
					this.Controls.Add(label2);
				}
			}
			if (this.ShowContentEditable())
			{
				string text;
				if (this.ContentHasToken)
				{
					text = base.ReplaceTokens(this._content);
				}
				else
				{
					text = this._content;
				}
				SPPageContentManager.RegisterHiddenField(this.Page, this.ClientID + "content", text);
				this.editableRegion.Visible = true;
				this.emptyPanel.Visible = true;
				this.emptyPanel.TagName = "DIV";
				this.emptyPanel.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
				this.emptyPanel.Controls.Add(new LiteralControl(this.getEmptyPanelHtml()));
				this.emptyPanel.Style.Add(HtmlTextWriterStyle.TextAlign, "center");
				base.Attributes["RteRedirect"] = this.editableRegion.ClientID;
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.UI.Rte.js", false);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.js", false);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.Runtime.js", false);
				this.editableRegion.TagName = "DIV";
				this.editableRegion.InnerHtml = text;
				this.editableRegion.Attributes["class"] = "ms-rtestate-write ms-rtestate-field";
				this.editableRegion.Attributes["contentEditable"] = "true";
				this.editableRegion.Attributes["InputFieldId"] = this.ClientID + "content";
				this.editableRegion.Attributes["EmptyPanelId"] = this.emptyPanel.ClientID;
				this.editableRegion.Attributes["ContentEditor"] = "True";
				this.editableRegion.Attributes["AllowScripts"] = "True";
				this.editableRegion.Attributes["AllowWebParts"] = "False";
				this.editableRegion.Attributes["AllowEmbedding"] = "True";
				string text2 = "RTE.RichTextEditor.transferContentsToInputField('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.editableRegion.ClientID) + "');";
				SPPageContentManager.RegisterOnSubmitStatement(this.Page, base.GetType(), "transfer" + this.editableRegion.ClientID, text2);
				if (string.IsNullOrEmpty(this._content))
				{
					this.emptyPanel.Style["display"] = "";
					this.editableRegion.Style["display"] = "none";
					return;
				}
				this.emptyPanel.Style["display"] = "none";
				this.editableRegion.Style["display"] = "";
			}
		}

		// Token: 0x0601C58B RID: 116107 RVA: 0x009AA168 File Offset: 0x009A8368
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.ShowContentEditable())
			{
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					current.MakeTabAvailable("Ribbon.EditingTools.CPEditTab");
					current.MakeTabAvailable("Ribbon.Image.Image");
					current.MakeTabAvailable("Ribbon.EditingTools.CPInsert");
					current.MakeTabAvailable("Ribbon.Link.Link");
					current.MakeTabAvailable("Ribbon.Table.Layout");
					current.MakeTabAvailable("Ribbon.Table.Design");
					if (!(this.Page is WikiEditPage))
					{
						current.TrimRTEWikiControls();
					}
				}
			}
		}

		// Token: 0x0601C58C RID: 116108 RVA: 0x009AA1E8 File Offset: 0x009A83E8
		private string getEmptyPanelHtml()
		{
			return string.Format(CultureInfo.InvariantCulture, "<A href=\"#\" title=\"{0}\" style=\"padding:8px 0px\" class=\"ms-toolbar ms-selectorlink\" >{0}</A>", new object[] { WebPartPageResource.GetString("ContentEditorEmptyText") });
		}

		// Token: 0x0601C58D RID: 116109 RVA: 0x009AA21C File Offset: 0x009A841C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			if (this.ShowContentEditable() && base.WebPartManager.IsAllowedToScript(this))
			{
				base.RenderWebPart(writer);
				return;
			}
			bool flag = SPUtility.ContextCompatibilityLevel >= 15;
			if (flag)
			{
				writer.Write("<div class=\"ms-rtestate-field\">");
			}
			writer.Write(this.GetContent());
			if (flag)
			{
				writer.Write("</div>");
			}
		}

		// Token: 0x0601C58E RID: 116110 RVA: 0x009AA27C File Offset: 0x009A847C
		private string GetContent()
		{
			if (this._content == null && this._contentLink == null)
			{
				if (base.RenderMode == RenderMode.Preview)
				{
					return string.Concat(new string[]
					{
						"<img alt=\"",
						SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")),
						"\" src=\"",
						SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/cpvwRTL.gif" : "images/cpvw.gif")),
						"\"/>"
					});
				}
				if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
				{
					if (SPContext.Current.Web.UIVersion > 3)
					{
						if (!base.WebPartManager.IsAllowedToScript(this))
						{
							return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ContentEditorNotAllowed"));
						}
						if (this.Page is WikiEditPage)
						{
							return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("V4CEWPDefaultMessageWiki"));
						}
						return SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("V4CEWPDefaultMessage"));
					}
					else if (base.WebPartManager != null && base.WebPartManager.WebParts.Count > 1)
					{
						return SPHttpUtility.NoEncode(FrameworkClassesToolPart.CreateDefaultMessage(this, Utility.BrowserIsIE(this.Context.Request.Browser) ? "ContentPartDefaultMessage" : "ContentPartDefaultMessageDL"));
					}
				}
			}
			else if (this._partContent == null)
			{
				if (this._content != null)
				{
					if (!this._inDesign && FrameworkClassesToolPart.HasInvalidContent(this._content))
					{
						return SPHttpUtility.NoEncode(this.EncodedInvalidContentError);
					}
					return SPHttpUtility.NoEncode(this.ContentHasToken ? base.ReplaceTokens(this._content) : this._content);
				}
			}
			else
			{
				if (!this._inDesign && FrameworkClassesToolPart.HasInvalidContent(this._partContent))
				{
					return SPHttpUtility.NoEncode(this.EncodedInvalidContentError);
				}
				return SPHttpUtility.NoEncode(base.ReplaceTokens(this._partContent));
			}
			return "";
		}

		// Token: 0x0601C58F RID: 116111 RVA: 0x009AA46C File Offset: 0x009A866C
		private void OnPreRender(object sender, EventArgs e)
		{
			Uri fullURLPath = base.GetFullURLPath(this._contentLink);
			if (fullURLPath != null)
			{
				bool flag = false;
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(fullURLPath.ToString()))
				{
					flag = base.TryToGetFileFromDatabase(fullURLPath, out this._partContent);
				}
				if (!flag)
				{
					ULS.SendTraceTag(943274344U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ASYNC: Begin Fetch: UniqueID={0}", new object[] { this.UniqueID.ToString() });
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					Guid guid = ((spmonitoredScope == null) ? Guid.Empty : spmonitoredScope.Id);
					bool flag2 = spmonitoredScope != null && spmonitoredScope.IsDeveloperDashboardEnabled;
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
					ULS.GetOverrideTraceLevel(ref ulstraceLevel);
					object state = new Tuple<Guid, ULSTraceLevel, bool, SPContext>(guid, ulstraceLevel, flag2, SPContext.Current);
					base.RegisterWebPartLoadTask(delegate
					{
						this.HttpAsyncCallback(state);
					});
				}
			}
		}

		// Token: 0x0601C590 RID: 116112 RVA: 0x009AA56C File Offset: 0x009A876C
		private void HttpAsyncCallback(object state)
		{
			Verify.ArgumentNotNullTag(2367697U, ULSCat.msoulscat_WSS_General, state, "state");
			Tuple<Guid, ULSTraceLevel, bool, SPContext> tuple = state as Tuple<Guid, ULSTraceLevel, bool, SPContext>;
			Guid item = tuple.Item1;
			ULSTraceLevel item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			SPContext item4 = tuple.Item4;
			using (new SPAsyncThreadDiagnosticsContext(item, item2, item3))
			{
				ULS.SendTraceTag(943274345U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ASYNC: Http Callback: UniqueID={0}", new object[] { this.UniqueID.ToString() });
				if (HttpStatusCode.OK != base.GetHttpWebResponse(this._contentLink, item4, out this._partContent) && string.IsNullOrEmpty(this._content))
				{
					this._partContent = "<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("CannotRetrieveContent", new object[] { WebPartPageResource.GetString("ContentLinkLiteral") })) + "</p>";
				}
			}
		}

		// Token: 0x0601C591 RID: 116113 RVA: 0x009AA670 File Offset: 0x009A8870
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x0601C592 RID: 116114 RVA: 0x009AA68C File Offset: 0x009A888C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			if ((base.WebPartManager == null || !base.WebPartManager.CustomizationMode) && !Utility.CheckForCustomToolpane(this.Page) && !base.WebPartManager.ForWebPartRender && SPWebPartManager.GetSPWebPartType(this) != WebPartType.OnlyForMe)
			{
				webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
				MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("ContentToolPartCaption"), WebPartPageResource.GetString("ContentToolPartNoRights"));
				return new ToolPart[] { messageToolPart, webPartToolPart };
			}
			if (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))
			{
				ContentToolpart contentToolpart = new ContentToolpart();
				return new ToolPart[] { contentToolpart, webPartToolPart };
			}
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[] { webPartToolPart };
		}

		// Token: 0x04017939 RID: 96569
		internal const string InputContentClientId = "content";

		// Token: 0x0401793A RID: 96570
		private const string EmptyPanelHtmlV4 = "<A href=\"#\" title=\"{0}\" style=\"padding:8px 0px\" class=\"ms-toolbar ms-selectorlink\" >{0}</A>";

		// Token: 0x0401793B RID: 96571
		private string _partContent;

		// Token: 0x0401793C RID: 96572
		private string _contentLink;

		// Token: 0x0401793D RID: 96573
		private string _content;

		// Token: 0x0401793E RID: 96574
		private string _partStorage;

		// Token: 0x0401793F RID: 96575
		private bool _contentHasToken;

		// Token: 0x04017940 RID: 96576
		private HtmlGenericControl editableRegion = new HtmlGenericControl();

		// Token: 0x04017941 RID: 96577
		private HtmlGenericControl emptyPanel = new HtmlGenericControl();
	}
}
