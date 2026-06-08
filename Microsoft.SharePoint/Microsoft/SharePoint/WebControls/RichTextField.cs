using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A0 RID: 8864
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RichTextField : NoteField
	{
		// Token: 0x1700677F RID: 26495
		// (get) Token: 0x06015C3B RID: 89147 RVA: 0x00855AD5 File Offset: 0x00853CD5
		private WebPartInFieldHelper WpHelper
		{
			get
			{
				if (this.m_wpifh == null)
				{
					this.m_wpifh = new WebPartInFieldHelper(this);
				}
				return this.m_wpifh;
			}
		}

		// Token: 0x17006780 RID: 26496
		// (get) Token: 0x06015C3C RID: 89148 RVA: 0x00855AF1 File Offset: 0x00853CF1
		internal override bool WpcmEnabled
		{
			get
			{
				return this.WpHelper.WpcmEnabled;
			}
		}

		// Token: 0x17006781 RID: 26497
		// (get) Token: 0x06015C3D RID: 89149 RVA: 0x00855AFE File Offset: 0x00853CFE
		protected override string DefaultTemplateName
		{
			get
			{
				return "RichTextField";
			}
		}

		// Token: 0x17006782 RID: 26498
		// (get) Token: 0x06015C3E RID: 89150 RVA: 0x00855B05 File Offset: 0x00853D05
		private bool UseV4RTE
		{
			get
			{
				return this.Web.UIVersion > 3 && (this.Field == null || SPRichTextMode.Compatible != ((SPFieldMultiLineText)this.Field).RichTextMode);
			}
		}

		// Token: 0x17006783 RID: 26499
		// (get) Token: 0x06015C3F RID: 89151 RVA: 0x00855B37 File Offset: 0x00853D37
		public virtual string V4RTEClientId
		{
			get
			{
				if (this.textBox != null)
				{
					return this.textBox.ClientID + "_inplacerte";
				}
				return null;
			}
		}

		// Token: 0x17006784 RID: 26500
		// (get) Token: 0x06015C40 RID: 89152 RVA: 0x00855B58 File Offset: 0x00853D58
		// (set) Token: 0x06015C41 RID: 89153 RVA: 0x00855B60 File Offset: 0x00853D60
		public bool HideWikiLabel
		{
			get
			{
				return this.m_hideWikiLabel;
			}
			set
			{
				this.m_hideWikiLabel = value;
			}
		}

		// Token: 0x17006785 RID: 26501
		// (get) Token: 0x06015C42 RID: 89154 RVA: 0x00855B69 File Offset: 0x00853D69
		public virtual HtmlInputHidden HiddenInput
		{
			get
			{
				if (this.hiddenInput == null)
				{
					this.hiddenInput = (HtmlInputHidden)this.TemplateContainer.FindControl("TextField_spSave");
				}
				return this.hiddenInput;
			}
		}

		// Token: 0x06015C43 RID: 89155 RVA: 0x00855B94 File Offset: 0x00853D94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (this.Field.Required && !string.IsNullOrEmpty(this.Text) && SPUtility.IsEmptyRichText(this.Text))
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
			}
		}

		// Token: 0x17006786 RID: 26502
		// (get) Token: 0x06015C44 RID: 89156 RVA: 0x00855BFD File Offset: 0x00853DFD
		// (set) Token: 0x06015C45 RID: 89157 RVA: 0x00855C05 File Offset: 0x00853E05
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (this.Page.IsPostBack)
				{
					SPUtility.ValidateFormDigest();
				}
				if (!string.IsNullOrEmpty(value))
				{
					base.Text = value.Replace("\u00a0", "&#160;");
					return;
				}
				base.Text = value;
			}
		}

		// Token: 0x17006787 RID: 26503
		// (get) Token: 0x06015C46 RID: 89158 RVA: 0x00855C40 File Offset: 0x00853E40
		// (set) Token: 0x06015C47 RID: 89159 RVA: 0x00855C48 File Offset: 0x00853E48
		public string DefaultPasteModeResolver { get; set; }

		// Token: 0x06015C48 RID: 89160 RVA: 0x00855C51 File Offset: 0x00853E51
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.m_bSetFocus = true;
		}

		// Token: 0x06015C49 RID: 89161 RVA: 0x00855C64 File Offset: 0x00853E64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				this.CssClass += " ms-rtestate-field";
			}
			if (base.HandleTextField && this.Page.IsPostBack && base.ControlMode != SPControlMode.Display && this.HiddenInput != null && !string.IsNullOrEmpty(this.HiddenInput.Value))
			{
				string text = this.HiddenInput.Value;
				if (this.WpHelper.MayHaveWebParts)
				{
					text = this.WpHelper.RemoveWebPartsRendering(text);
				}
				this.Text = text;
				this.HiddenInput.Value = string.Empty;
			}
			if (this.UseV4RTE && base.ControlMode != SPControlMode.Display)
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.UI.Rte.js", false, true);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.js", false, true);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.Runtime.js", false, true);
				if (SPRibbon.GetCurrent(this.Page) != null)
				{
					SPRibbon.GetCurrent(this.Page).CommandUIVisible = true;
				}
				if (this.Page.IsPostBack && base.HandleTextField)
				{
					string text2 = SPHttpUtility.HtmlEncode(this.V4RTEClientId);
					this.Text = this.ModifyEditableLayoutsZoneAttributes(this.Text, text2);
					SPUtility.SetRteRenderingFlag();
				}
			}
			if (this.WpHelper.WpcmEnabled && base.ControlMode != SPControlMode.Display)
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "wpcm.js", false);
				this.WpHelper.Wpmgr.WebPartDeleted += this.WpHelper.OnWebPartDeleted;
			}
			base.OnLoad(e);
		}

		// Token: 0x17006788 RID: 26504
		// (get) Token: 0x06015C4A RID: 89162 RVA: 0x00855E02 File Offset: 0x00854002
		private string ClientRteFocusElementId
		{
			get
			{
				if (this.Page.IsPostBack)
				{
					return SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ms-rtefocuselementid", SPRequestParameterSource.Form);
				}
				return string.Empty;
			}
		}

		// Token: 0x06015C4B RID: 89163 RVA: 0x00855E2D File Offset: 0x0085402D
		internal static string RemoveRteCursor(string strValue)
		{
			return Regex.Replace(strValue, "<span id=\"ms-rterange[^-]*-(end|start)\"[^\\>]*>(?<other>[^\\>\\<]*)</span>", "${other}");
		}

		// Token: 0x06015C4C RID: 89164 RVA: 0x00855E40 File Offset: 0x00854040
		protected void RenderHtmlForInput(HtmlTextWriter output, string html)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (string.IsNullOrEmpty(html))
			{
				return;
			}
			string text = SPHttpUtility.HtmlEncode(this.V4RTEClientId);
			string text2 = html.Replace("id=\"layoutsData\"", "id=\"" + text + "_layoutsData\"");
			text2 = text2.Replace("id=\"layoutsTable\"", "id=\"" + text + "_layoutsTable\"");
			text2 = Regex.Replace(text2, "<div(?<other>[^\\>]+)class=\"ms-rte-layoutszone-inner\"", "<div${other}class=\"ms-rte-layoutszone-inner-editable ms-rtestate-write\"");
			text2 = Regex.Replace(text2, "<div\\s+([^\\>]*\\s+)?class=\"ms-rtestate-read ms-rte-wpbox\"[^\\>]*>", "<div class=\"ms-rtestate-read ms-rte-wpbox\" contentEditable=\"false\">");
			if (this.ClientRteFocusElementId != this.V4RTEClientId)
			{
				text2 = RichTextField.RemoveRteCursor(text2);
			}
			if (this.WpHelper.MayHaveWebParts)
			{
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(text2))
				{
					this.WpHelper.RenderHtmlWithWebParts(output, spchunkedStringBuffer);
					return;
				}
			}
			output.Write(text2);
		}

		// Token: 0x06015C4D RID: 89165 RVA: 0x00855F2C File Offset: 0x0085412C
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)this.Field;
			if (spfieldMultiLineText == null)
			{
				return;
			}
			string text = null;
			if (!string.IsNullOrEmpty(spfieldMultiLineText.Direction) && !spfieldMultiLineText.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				text = spfieldMultiLineText.Direction;
			}
			else if (base.List != null && !base.List.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				text = base.List.Direction;
			}
			if (this.textBox != null && !string.IsNullOrEmpty(text))
			{
				this.textBox.Attributes["dir"] = SPHttpUtility.HtmlEncode(text);
			}
			if (this.UseV4RTE && base.HandleTextField)
			{
				this.textBox.Style.Add(HtmlTextWriterStyle.Display, "none");
				this.textBox.Style.Add(HtmlTextWriterStyle.Visibility, "hidden");
				this.textBox.Visible = false;
				string text2 = SPHttpUtility.HtmlEncode(this.V4RTEClientId);
				int num = spfieldMultiLineText.NumberOfLines * 14;
				string text3 = ((this.WpHelper.MayHaveWebParts && base.ControlMode == SPControlMode.New) ? "300px" : (num.ToString(CultureInfo.InvariantCulture) + "px"));
				string text4 = "";
				string text5 = "";
				string text6 = (base.IsInInlineEditMode ? "ms-rtestate-field ms-rtefield2" : "ms-rtestate-field ms-rtefield");
				string text7 = "";
				if (base.List == null || SPListTemplateType.WebPageLibrary != base.List.BaseTemplate)
				{
					text5 += " ms-rtestate-write";
					text4 = " contentEditable='true' ";
				}
				else
				{
					text7 = "border: none; ";
				}
				int num2 = 0;
				if ((this.m_bSetFocus && string.IsNullOrEmpty(this.ClientRteFocusElementId)) || this.ClientRteFocusElementId == this.V4RTEClientId)
				{
					num2 |= RichTextField.RTEFlags.RteInitialFocus;
				}
				text5 = text5 + " ms-rteflags-" + num2.ToString();
				string text8 = string.Format(CultureInfo.InvariantCulture, "<div class='{0}' style='{3}'><div id='{2}_label' style='display:none'>{5}</div><div class='{1}' id='{2}' style='min-height:{4}' aria-labelledby='{2}_label' {6}>", new object[]
				{
					text6,
					text5,
					text2,
					text7,
					text3,
					SPHttpUtility.HtmlEncode(SPResource.GetString("RTELabel", new object[0]) + ' ' + base.FieldTitle),
					text4
				});
				output.Write(text8);
				this.RenderHtmlForInput(output, this.Text);
				output.Write("</div>");
				output.Write("<div style=\"clear:both;\"></div>");
				output.Write("</div>");
			}
			base.RenderFieldForInput(output);
			if (!this.UseV4RTE && base.HandleTextField)
			{
				SPRichTextMode sprichTextMode = (this.Field as SPFieldMultiLineText).RichTextMode;
				if (sprichTextMode == SPRichTextMode.ThemeHtml)
				{
					sprichTextMode = SPRichTextMode.HtmlAsXml;
				}
				string text9 = SPUtility.TextAreaToRichTextClientScript(output, this.textBox.ClientID, spfieldMultiLineText.RestrictedMode, spfieldMultiLineText.AllowHyperlink, text, (uint)Thread.CurrentThread.CurrentUICulture.LCID, sprichTextMode, this.m_bSetFocus, this.Web.ServerRelativeUrl, true);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(RichTextField), "fieldScript" + Guid.NewGuid(), text9);
			}
		}

		// Token: 0x17006789 RID: 26505
		// (get) Token: 0x06015C4E RID: 89166 RVA: 0x00856254 File Offset: 0x00854454
		// (set) Token: 0x06015C4F RID: 89167 RVA: 0x008562B3 File Offset: 0x008544B3
		private bool ValueHasChanged
		{
			get
			{
				if (!SPKillSwitch.IsActivated(RichTextField.RteNewValueChangeKillSwitch, "08/26/2016", "ValueHasChanged property of RichTextField is evaluated during field value update"))
				{
					return this.m_valueHasChanged;
				}
				string text = (this.ItemFieldValue as string) ?? string.Empty;
				string text2 = (this.Value as string) ?? string.Empty;
				return !text.Equals(text2, StringComparison.CurrentCulture);
			}
			set
			{
				this.m_valueHasChanged = value;
			}
		}

		// Token: 0x06015C50 RID: 89168 RVA: 0x008562BC File Offset: 0x008544BC
		public override void UpdateFieldValueInItem()
		{
			if (!SPKillSwitch.IsActivated(RichTextField.RteNewValueChangeKillSwitch, "08/26/2016", "ValueHasChanged property of RichTextField is evaluated during field value update"))
			{
				string text = ((this.ItemFieldValue != null) ? (HttpUtility.HtmlDecode(this.ItemFieldValue as string) ?? string.Empty) : string.Empty);
				string text2 = ((this.Value != null) ? (HttpUtility.HtmlDecode(this.Value as string) ?? string.Empty) : string.Empty);
				this.ValueHasChanged = !text.Equals(text2, StringComparison.CurrentCulture);
			}
			base.UpdateFieldValueInItem();
		}

		// Token: 0x06015C51 RID: 89169 RVA: 0x00856348 File Offset: 0x00854548
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (this.Visible && base.ControlMode != SPControlMode.Display)
			{
				if (this.UseV4RTE && this.V4RTEClientId != null)
				{
					this.WpHelper.RegisterScriptsForWebParts();
					this.RegisterScripts();
					if (this.Page.Items["rte-canvas-state-registered"] == null)
					{
						this.Page.Items["rte-canvas-state-registered"] = true;
						SPPageContentManager.RegisterHiddenField(this.Page, "ms-rtefocuselementid", "");
						string text = string.Empty;
						if (this.Page.IsPostBack)
						{
							text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ms-rtedirtybit", SPRequestParameterSource.Form);
							if (text == null)
							{
								text = string.Empty;
							}
						}
						SPPageContentManager.RegisterHiddenField(this.Page, "ms-rtedirtybit", text);
					}
					if (this.Page != null && (this.Page.IsPostBack || this.Page.IsCallback) && !SPPageContentManager.IsStartupScriptRegistered(this.Page, base.GetType(), "RTERegionIsDirty") && this.ValueHasChanged)
					{
						SPPageContentManager.RegisterStartupScript(this, base.GetType(), "RTERegionIsDirty", "var rteRegionIsDirty = true;");
					}
				}
				else
				{
					if (this.textBox != null)
					{
						SPUtility.RegisterRichTextOnSubmitClientScript(this.Page, this.textBox.ClientID);
					}
					CssRegistration.Register(this, "forms.css");
				}
				if (this.WpHelper.MayHaveWebParts)
				{
					this.WpHelper.RegisterScriptsForWebPartUpdates();
				}
				else if (current != null)
				{
					current.TrimById("Ribbon.EditingTools.CPInsert.WebParts");
				}
			}
			if (base.RequiredFieldValidator != null)
			{
				base.RequiredFieldValidator.EnableClientScript = false;
			}
			if (current != null && SPPageStateControl.GetCurrent(this.Page) == null)
			{
				current.MakeRTETabsAvailable();
			}
			base.OnPreRender(e);
		}

		// Token: 0x06015C52 RID: 89170 RVA: 0x00856508 File Offset: 0x00854708
		private void RegisterScripts()
		{
			Control control = this.Context.Items["WikiField"] as Control;
			if (control == null)
			{
				control = this.Page;
			}
			if (!(this.Page is WikiEditPage))
			{
				ScriptManager.RegisterOnSubmitStatement(control, typeof(RichTextField), this.V4RTEClientId, "RTE.RichTextEditor.transferContentsToInputField('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.V4RTEClientId) + "');");
			}
			else
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(WikiEditPage), "markElemForSaving_" + this.V4RTEClientId, "_markElemForSaving('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.V4RTEClientId) + "');");
			}
			string text;
			if (this.Field is SPFieldMultiLineText && ((SPFieldMultiLineText)this.Field).WikiLinking)
			{
				text = "\r\ndocument.getElementById('{0}').ListId = '{2}';\r\ndocument.getElementById('{0}').WikiLinking = 'on';";
			}
			else
			{
				text = string.Empty;
			}
			string text2;
			if (base.List != null && SPListTemplateType.WebPageLibrary == base.List.BaseTemplate)
			{
				text2 = "\r\ndocument.getElementById('{0}').isWiki = true;";
			}
			else
			{
				text2 = string.Empty;
			}
			SPFieldMultiLineText spfieldMultiLineText = this.Field as SPFieldMultiLineText;
			SPRichTextMode sprichTextMode = SPRichTextMode.HtmlAsXml;
			if (spfieldMultiLineText != null)
			{
				sprichTextMode = spfieldMultiLineText.RichTextMode;
			}
			SPListTemplateType splistTemplateType = ((base.List != null) ? base.List.BaseTemplate : SPListTemplateType.NoListTemplate);
			string text3;
			if (sprichTextMode == SPRichTextMode.ThemeHtml || SPListTemplateType.WebPageLibrary == splistTemplateType || SPListTemplateType.Posts == splistTemplateType || SPListTemplateType.DiscussionBoard == splistTemplateType)
			{
				text3 = "\r\ndocument.getElementById('{0}').UseInlineStyle = 'False';";
			}
			else
			{
				text3 = "\r\ndocument.getElementById('{0}').UseInlineStyle = 'True';";
			}
			string text4 = "";
			if (this.WpHelper.MayHaveWebParts)
			{
				text4 = "\r\ndocument.getElementById('{0}').AllowWebParts = 'True';";
			}
			string text5 = "";
			if (spfieldMultiLineText != null && spfieldMultiLineText.SupportsEmbedding)
			{
				text5 = "\r\ndocument.getElementById('{0}').AllowEmbedding = 'True';";
			}
			string text6 = "";
			if (this.Web.AllowContributorsToEditScriptableParts || this.Web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
			{
				text6 = "\r\ndocument.getElementById('{0}').AllowScriptWebParts = 'True';\r\ndocument.getElementById('{0}').EmbeddingWPId = '{3}';";
			}
			string text7 = "";
			if (!string.IsNullOrEmpty(this.DefaultPasteModeResolver))
			{
				text7 = "\r\ndocument.getElementById('{0}').DefaultPasteModeResolver = '{4}';";
			}
			string text8 = string.Concat(new string[] { text, text2, text3, text4, text5, text6, text7, "\r\nif (typeof(_spRteScriptLoaded) != 'undefined' && _spRteScriptLoaded)\r\n{{\r\n    RTE.Canvas.fixRegion('{0}', false);\r\n}}\r\nelse\r\n{{\r\n    if (typeof(_spRteFieldEditableRegionIds) == 'undefined' || _spRteFieldEditableRegionIds == null)\r\n    {{\r\n        _spRteFieldEditableRegionIds = new Array();\r\n    }}\r\n    _spRteFieldEditableRegionIds.push('{0}');\r\n}}\r\nvar region = document.getElementById('{0}');\r\nregion.InputFieldId = '{1}';\r\nvar inputField = document.getElementById('{1}');\r\nif (inputField != null && inputField.value == '') {{ inputField.value = region.innerHTML; }}" });
			string text9 = "";
			if (this.HiddenInput != null)
			{
				text9 = this.HiddenInput.ClientID;
				this.ViewState["WikiTextHidden"] = this.HiddenInput.Name;
			}
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(RichTextField), this.V4RTEClientId, string.Format(CultureInfo.InvariantCulture, text8, new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.V4RTEClientId),
				SPHttpUtility.EcmaScriptStringLiteralEncode(text9),
				SPHttpUtility.EcmaScriptStringLiteralEncode(Convert.ToString(base.ListId, CultureInfo.InvariantCulture)),
				ScriptEditorWebPart.WebPartAdderId,
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.DefaultPasteModeResolver)
			}));
		}

		// Token: 0x06015C53 RID: 89171 RVA: 0x008567E0 File Offset: 0x008549E0
		private string ModifyEditableLayoutsZoneAttributes(string layoutsZoneHtml, string rteClientId)
		{
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "id=\"?" + rteClientId + "_layoutsData\"?", "id=\"layoutsData\"");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "id=\"?" + rteClientId + "_layoutsTable\"?", "id=\"layoutsTable\"");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)class=\"ms-rte-layoutszone-inner-editable\\s+ms-rtestate-write\"", "<div${other}class=\"ms-rte-layoutszone-inner\"");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)role=\"textbox\"", "<div${other}");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)aria-autocomplete=\"both\"", "<div${other}");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)aria-haspopup=\"true\"", "<div${other}");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)aria-multiline=\"true\"", "<div${other}");
			layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<span id=\"ms-rterange[^-]*-(end|start)\"[^\\>]*>(?<other>[^\\>\\<]*)</span>", "${other}");
			return layoutsZoneHtml;
		}

		// Token: 0x06015C54 RID: 89172 RVA: 0x00856894 File Offset: 0x00854A94
		internal int SaveWebPartsAndUpdateRichTextField(bool overwriteVersion)
		{
			string text = this.ViewState["WikiTextHidden"] as string;
			int num = 0;
			if (!string.IsNullOrEmpty(text))
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, text, SPRequestParameterSource.Form);
				num = this.WpHelper.SaveWebPartUpdates();
				string text2 = this.WpHelper.RemoveWebPartsRendering(value);
				string text3 = text.Replace('$', '_');
				if (text3.EndsWith("_spSave", StringComparison.InvariantCulture))
				{
					text3 = text3.Substring(0, text3.Length - "_spSave".Length);
				}
				text3 += "_inplacerte";
				text2 = this.ModifyEditableLayoutsZoneAttributes(text2, text3);
				SPListItem splistItem = base.Item as SPListItem;
				if (splistItem != null)
				{
					splistItem[this.Field.InternalName] = text2;
					if (overwriteVersion)
					{
						splistItem.UpdateOverwriteVersion();
					}
					else
					{
						splistItem.Update();
					}
					Control parent = this.Parent;
					string initWpcmScript = WikiEditPage.GetInitWpcmScript(this.WpHelper.Wpmgr, false);
					SPPageContentManager.RegisterStartupScript(parent, typeof(FormField), "rte4", "g_aToolBarButtons = null; g_fRTEFirstTimeGenerateCalled=true;g_fRTEFirstCallToGetMenu = true; if(typeof(InitWpcm) != 'undefined') {" + initWpcmScript + "}");
				}
			}
			return num;
		}

		// Token: 0x06015C55 RID: 89173 RVA: 0x008569BC File Offset: 0x00854BBC
		protected void RenderHtmlForDisplay(HtmlTextWriter output, string html)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (string.IsNullOrEmpty(html))
			{
				return;
			}
			if (this.WpHelper.MayHaveWebParts)
			{
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(html))
				{
					this.WpHelper.RenderHtmlWithWebParts(output, spchunkedStringBuffer);
					return;
				}
			}
			output.Write(html);
		}

		// Token: 0x06015C56 RID: 89174 RVA: 0x00856A24 File Offset: 0x00854C24
		protected override void RenderFieldForDisplay(HtmlTextWriter output)
		{
			SPFieldMultiLineText spfieldMultiLineText = (SPFieldMultiLineText)this.Field;
			if (spfieldMultiLineText == null)
			{
				return;
			}
			if (spfieldMultiLineText.WikiLinking && base.ItemContext.IsCurrentItemVersion)
			{
				output.Write("<div class=\"ms-wikicontent ms-rtestate-field\" style=\"padding-right: 10px\"");
				if (!string.IsNullOrEmpty(spfieldMultiLineText.Direction) && !spfieldMultiLineText.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
				{
					output.Write(" dir=\"" + spfieldMultiLineText.Direction + "\"");
				}
				output.Write(">");
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					if (this.WpHelper.MayHaveWebParts)
					{
						spfieldMultiLineText.GetFieldValueAsHtmlInternal(this.ItemFieldValue, this.ListItem, spchunkedStringBuffer);
						this.WpHelper.RenderHtmlWithWebParts(output, spchunkedStringBuffer);
					}
					else
					{
						spfieldMultiLineText.GetFieldValueAsHtmlInternal(this.ItemFieldValue, this.ListItem, spchunkedStringBuffer);
						spchunkedStringBuffer.WriteTo(output);
					}
				}
				output.Write("</div>");
				return;
			}
			output.Write("<div class=\"ms-rtestate-field\">");
			base.RenderFieldForDisplay(output);
			output.Write("</div>");
		}

		// Token: 0x06015C57 RID: 89175 RVA: 0x00856B44 File Offset: 0x00854D44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			if (this.Field == null)
			{
				return;
			}
			if (base.HandleTextField)
			{
				this.hiddenInput = (HtmlInputHidden)this.TemplateContainer.FindControl("TextField_spSave");
				if (this.hiddenInput != null)
				{
					this.hiddenInput.Value = string.Empty;
				}
			}
		}

		// Token: 0x0400E01D RID: 57373
		private const string EditableRegionSuffix = "_inplacerte";

		// Token: 0x0400E01E RID: 57374
		private const int LineHeight = 14;

		// Token: 0x0400E01F RID: 57375
		private const string HiddenInputRteFocusElementId = "ms-rtefocuselementid";

		// Token: 0x0400E020 RID: 57376
		private const string HiddenInputDirtyBitElementId = "ms-rtedirtybit";

		// Token: 0x0400E021 RID: 57377
		private const string RteCursorRegex = "<span id=\"ms-rterange[^-]*-(end|start)\"[^\\>]*>(?<other>[^\\>\\<]*)</span>";

		// Token: 0x0400E022 RID: 57378
		private const string RteCursorRegexReplacement = "${other}";

		// Token: 0x0400E023 RID: 57379
		private HtmlInputHidden hiddenInput;

		// Token: 0x0400E024 RID: 57380
		private WebPartInFieldHelper m_wpifh;

		// Token: 0x0400E025 RID: 57381
		private bool m_hideWikiLabel;

		// Token: 0x0400E026 RID: 57382
		private bool m_bSetFocus;

		// Token: 0x0400E027 RID: 57383
		internal static Guid RteNewValueChangeKillSwitch = new Guid("{BE81EB08-4398-46A6-9097-3A3F281DA2F8}");

		// Token: 0x0400E028 RID: 57384
		private bool m_valueHasChanged;

		// Token: 0x020022A1 RID: 8865
		private class RTEFlags
		{
			// Token: 0x0400E02A RID: 57386
			internal static int RteInitialFocus = 2;
		}
	}
}
