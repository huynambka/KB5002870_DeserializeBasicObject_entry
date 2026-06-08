using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D51 RID: 3409
	[ValidationProperty("Text")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormTextBox : TextBox, IValidator
	{
		// Token: 0x17002BE6 RID: 11238
		// (get) Token: 0x06009269 RID: 37481 RVA: 0x003F0300 File Offset: 0x003EE500
		// (set) Token: 0x0600926A RID: 37482 RVA: 0x003F032D File Offset: 0x003EE52D
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = this.ViewState["ErrorMessage"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.ViewState["ErrorMessage"] = value;
			}
		}

		// Token: 0x17002BE7 RID: 11239
		// (get) Token: 0x0600926B RID: 37483 RVA: 0x003F0340 File Offset: 0x003EE540
		// (set) Token: 0x0600926C RID: 37484 RVA: 0x003F036D File Offset: 0x003EE56D
		public string ErrorMessageLabelControl
		{
			get
			{
				string text = this.ViewState["ErrorMessageLabelControl"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ErrorMessageLabelControl"] = value;
			}
		}

		// Token: 0x17002BE8 RID: 11240
		// (get) Token: 0x0600926D RID: 37485 RVA: 0x003F0380 File Offset: 0x003EE580
		// (set) Token: 0x0600926E RID: 37486 RVA: 0x003F0392 File Offset: 0x003EE592
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !this.Enabled || this.m_fIsValid;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_fIsValid = value;
			}
		}

		// Token: 0x17002BE9 RID: 11241
		// (get) Token: 0x06009270 RID: 37488 RVA: 0x003F03EA File Offset: 0x003EE5EA
		// (set) Token: 0x0600926F RID: 37487 RVA: 0x003F039C File Offset: 0x003EE59C
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Text;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				if (this.MaxLength > 0 && value != null && value.Length > this.MaxLength)
				{
					base.Text = SPHttpUtility.NoEncode(value.Substring(0, this.MaxLength + 1));
					return;
				}
				base.Text = SPHttpUtility.NoEncode(value);
			}
		}

		// Token: 0x17002BEA RID: 11242
		// (get) Token: 0x06009271 RID: 37489 RVA: 0x003F03F4 File Offset: 0x003EE5F4
		// (set) Token: 0x06009272 RID: 37490 RVA: 0x003F041D File Offset: 0x003EE61D
		public bool RichText
		{
			get
			{
				object obj = this.ViewState["RichText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RichText"] = value;
			}
		}

		// Token: 0x17002BEB RID: 11243
		// (get) Token: 0x06009273 RID: 37491 RVA: 0x003F0438 File Offset: 0x003EE638
		// (set) Token: 0x06009274 RID: 37492 RVA: 0x003F0461 File Offset: 0x003EE661
		public bool AllowHyperlink
		{
			get
			{
				object obj = this.ViewState["AllowHyperlink"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowHyperlink"] = value;
			}
		}

		// Token: 0x17002BEC RID: 11244
		// (get) Token: 0x06009275 RID: 37493 RVA: 0x003F047C File Offset: 0x003EE67C
		// (set) Token: 0x06009276 RID: 37494 RVA: 0x003F04A5 File Offset: 0x003EE6A5
		public SPRichTextMode RichTextMode
		{
			get
			{
				object obj = this.ViewState["RichTextMode"];
				if (obj == null)
				{
					return SPRichTextMode.Compatible;
				}
				return (SPRichTextMode)obj;
			}
			set
			{
				this.ViewState["RichTextMode"] = value;
			}
		}

		// Token: 0x17002BED RID: 11245
		// (get) Token: 0x06009277 RID: 37495 RVA: 0x003F04BD File Offset: 0x003EE6BD
		// (set) Token: 0x06009278 RID: 37496 RVA: 0x003F04C5 File Offset: 0x003EE6C5
		public ContentDirection Direction
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_direction;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_direction = value;
			}
		}

		// Token: 0x06009279 RID: 37497 RVA: 0x003F04CE File Offset: 0x003EE6CE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (this.TextMode == TextBoxMode.MultiLine && this.RichText)
			{
				this.m_bSetFocus = true;
				return;
			}
			base.Focus();
		}

		// Token: 0x0600927A RID: 37498 RVA: 0x003F04F0 File Offset: 0x003EE6F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Validate()
		{
			this.m_fIsValid = true;
			Label label = null;
			if (this.ErrorMessageLabelControl.Length > 0)
			{
				label = this.FindControl(this.ErrorMessageLabelControl) as Label;
			}
			if (this.Enabled && this.MaxLength > 0 && this.Text != null && this.Text.Length > this.MaxLength)
			{
				this.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("InputLengthGreaterThanMaxLength", new object[] { this.MaxLength }));
				this.m_fIsValid = false;
			}
			if (label != null)
			{
				if (this.m_fIsValid)
				{
					label.Text = string.Empty;
					return;
				}
				label.Text = SPHttpUtility.HtmlEncode(this.ErrorMessage);
			}
		}

		// Token: 0x0600927B RID: 37499 RVA: 0x003F05AC File Offset: 0x003EE7AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.Page.Validators.Add(this);
			base.OnInit(e);
		}

		// Token: 0x0600927C RID: 37500 RVA: 0x003F05C8 File Offset: 0x003EE7C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.TextMode == TextBoxMode.MultiLine && this.RichText)
			{
				ScriptLink.Register(this, this.Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(InputFormTextBox), "MultiLineTextBoxSupportSrcipt", SPHttpUtility.NoEncode("\r\n                function GetEffectTiveTextLengthInControl(ThisControl, SelectedText)\r\n                {\r\n                    var  EffectTiveTextLengthInControl = ThisControl.innerText.length;\r\n\r\n                    if (SelectedText != null && SelectedText.parentElement() == ThisControl)\r\n                    {\r\n                        EffectTiveTextLengthInControl -= SelectedText.text.length;\r\n                    }\r\n                    return EffectTiveTextLengthInControl;\r\n                }\r\n\r\n                function MultiLineTextBoxOnKeyPress(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0) \r\n                    {\r\n                        var  SelectedText = document.selection.createRange();\r\n                        var  EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        if (EffectTiveTextLengthInControl >= MaxLength)\r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function MultiLineTextBoxOnPaste(ThisControl, MaxLength)\r\n                {\r\n                    if (ThisControl.isMultiLine && MaxLength > 0)\r\n                    {\r\n                        var  SelectedText = document.selection.createRange();\r\n                        var  EffectTiveTextLengthInControl = GetEffectTiveTextLengthInControl(ThisControl, SelectedText);\r\n\r\n                        var  CanPasteLength = MaxLength - EffectTiveTextLengthInControl;\r\n\r\n                        if (CanPasteLength <= 0) \r\n                        {\r\n                            event.returnValue = false;\r\n                        }\r\n                        else \r\n                        {\r\n                            var TextToPaste = window.clipboardData.getData('Text');\r\n\r\n                            if (TextToPaste != null && TextToPaste.length > CanPasteLength)\r\n                            {\r\n                                TextToPaste = TextToPaste.substr(0, CanPasteLength);\r\n                                SelectedText.text = TextToPaste;\r\n                                event.returnValue = false;\r\n                            }\r\n                        }\r\n                    }\r\n                }\r\n"));
			if (this.RichText)
			{
				CssRegistration.Register(this, "forms.css");
			}
			if (this.Visible && this.TextMode == TextBoxMode.MultiLine && this.RichText)
			{
				SPUtility.RegisterRichTextOnSubmitClientScript(this.Page, this.ClientID);
			}
			base.OnPreRender(e);
		}

		// Token: 0x0600927D RID: 37501 RVA: 0x003F0668 File Offset: 0x003EE868
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			base.Attributes.Add("alwaysenablesilent", "true");
			if (this.TextMode == TextBoxMode.MultiLine && this.MaxLength > 0)
			{
				base.Attributes.Add("onkeypress", "MultiLineTextBoxOnKeyPress(this, " + SPHttpUtility.NoEncode(this.MaxLength) + ")");
				base.Attributes.Add("onpaste", "MultiLineTextBoxOnPaste(this, " + SPHttpUtility.NoEncode(this.MaxLength) + ")");
			}
			if (this.Direction == ContentDirection.NotSet)
			{
				base.Render(output);
			}
			else
			{
				output.Write("<span dir=\"");
				output.Write((this.Direction == ContentDirection.LeftToRight) ? "ltr" : "rtl");
				output.Write("\">");
				base.Render(output);
				output.Write("</span>");
			}
			if (!this.IsValid)
			{
				Label label = null;
				if (this.ErrorMessageLabelControl.Length > 0)
				{
					label = this.FindControl(this.ErrorMessageLabelControl) as Label;
				}
				if (label == null)
				{
					output.Write("<br/>");
					output.Write("<span class='ms-error'>");
					SPHttpUtility.HtmlEncode(this.ErrorMessage, output);
					output.Write("</span>");
				}
			}
			if (this.TextMode == TextBoxMode.MultiLine && this.RichText)
			{
				string text = SPUtility.TextAreaToRichTextClientScript(output, this.ClientID, true, this.AllowHyperlink, null, (uint)CultureInfo.CurrentUICulture.LCID, this.RichTextMode, this.m_bSetFocus, SPContext.Current.Web.ServerRelativeUrl, this.Enabled && !this.ReadOnly);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(InputFormTextBox), "inputFormScript" + Guid.NewGuid(), text);
				output.Write("<input type='hidden' id='{0}' name='{1}'/>", SPHttpUtility.NoEncode(this.ClientID + "_spSave"), SPHttpUtility.NoEncode(this.UniqueID + "_spSave"));
			}
		}

		// Token: 0x0600927E RID: 37502 RVA: 0x003F086C File Offset: 0x003EEA6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			bool flag = base.LoadPostData(postDataKey, postCollection);
			if (this.TextMode == TextBoxMode.MultiLine && this.RichText)
			{
				string text = postCollection[this.UniqueID + "_spSave"];
				if (!string.IsNullOrEmpty(text))
				{
					this.Text = text;
				}
			}
			return flag;
		}

		// Token: 0x04005180 RID: 20864
		private bool m_fIsValid = true;

		// Token: 0x04005181 RID: 20865
		private ContentDirection m_direction;

		// Token: 0x04005182 RID: 20866
		private bool m_bSetFocus;
	}
}
