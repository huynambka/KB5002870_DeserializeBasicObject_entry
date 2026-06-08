using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EDB RID: 11995
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SilverlightToolPart : EditorPart
	{
		// Token: 0x0601D005 RID: 118789 RVA: 0x009ECC05 File Offset: 0x009EAE05
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs args)
		{
			base.OnInit(args);
			this.Title = SPResource.GetString("SilverlightToolPartCaption", new object[0]);
		}

		// Token: 0x0601D006 RID: 118790 RVA: 0x009ECC24 File Offset: 0x009EAE24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.m_hidUrl = new HiddenField();
			this.m_hidUrl.ID = "HidUrl";
			this.m_hidAppXml = new HiddenField();
			this.m_hidAppXml.ID = "HidAppXml";
			this.m_linkConfig = new Button();
			this.m_linkConfig.ID = "LnkConfig";
			this.m_linkConfig.CssClass = "UserButton";
			this.m_linkConfig.Text = this.RegistrationInfo.HyperlinkText;
			this.Controls.Add(this.m_hidUrl);
			this.Controls.Add(this.m_hidAppXml);
			this.Controls.Add(this.m_linkConfig);
			if (Utility.CheckForCustomToolpane(this.Page))
			{
				this.m_isWindowlessMode = new CheckBox();
				this.m_isWindowlessMode.ID = "ChkWindowlessMode";
				this.m_isWindowlessMode.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightToolPartWindowlessMode"));
				this.m_isWindowlessMode.CssClass = "UserInput";
				this.Controls.Add(this.m_isWindowlessMode);
				this.m_lblMinRuntimeVersion = new Label();
				this.m_lblMinRuntimeVersion.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightToolPartMinRuntimeVersion"));
				this.m_lblMinRuntimeVersion.CssClass = "UserInput";
				this.Controls.Add(this.m_lblMinRuntimeVersion);
				this.m_minRuntimeVersion = new TextBox();
				this.m_minRuntimeVersion.ID = "TxtMinRuntimeVersion";
				this.m_minRuntimeVersion.ToolTip = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightToolPartMinRuntimeVersion"));
				this.m_minRuntimeVersion.CssClass = "UserInput";
				this.Controls.Add(this.m_minRuntimeVersion);
			}
		}

		// Token: 0x170095F6 RID: 38390
		// (get) Token: 0x0601D007 RID: 118791 RVA: 0x009ECDDD File Offset: 0x009EAFDD
		private SPExternalApplicationRegistrationInformation RegistrationInfo
		{
			get
			{
				if (this.m_regInfo == null)
				{
					this.m_regInfo = SPExternalApplicationProvider.Provider.GetRegistrationInformation(SPContext.Current.Web);
				}
				return this.m_regInfo;
			}
		}

		// Token: 0x0601D008 RID: 118792 RVA: 0x009ECE08 File Offset: 0x009EB008
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			ScriptLink.RegisterScriptAfterUI(this, this.Page, "core.js", SPUtility.ContextCompatibilityLevel < 15, true);
			ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
			this.m_linkConfig.OnClientClick = string.Format(CultureInfo.InvariantCulture, "_ConfigSilverlightWebpart('{0}', '{1}', '{2}', {3}, {4}); return false;", new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_hidUrl.ClientID),
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_hidAppXml.ClientID),
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.RegistrationInfo.HyperlinkUrl),
				this.RegistrationInfo.DialogWidth,
				this.RegistrationInfo.DialogHeight
			});
			base.OnPreRender(e);
		}

		// Token: 0x0601D009 RID: 118793 RVA: 0x009ECECC File Offset: 0x009EB0CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter writer)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.RegistrationInfo.Description));
			writer.RenderEndTag();
			writer.WriteBreak();
			this.m_hidUrl.RenderControl(writer);
			this.m_hidAppXml.RenderControl(writer);
			writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_linkConfig.RenderControl(writer);
			writer.RenderEndTag();
			if (this.m_errorOccured && !string.IsNullOrEmpty(this.m_errorMessage))
			{
				writer.WriteBreak();
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorDescription")), false);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneError ms-ToolPaneBorder", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, "ApplyChangesErrorMessagesDiv");
				writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "middle");
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(this.m_errorMessage));
				writer.RenderEndTag();
			}
			if (Utility.CheckForCustomToolpane(this.Page))
			{
				writer.WriteBreak();
				this.m_isWindowlessMode.RenderControl(writer);
				writer.WriteBreak();
				this.m_lblMinRuntimeVersion.RenderControl(writer);
				writer.WriteBreak();
				this.m_minRuntimeVersion.RenderControl(writer);
				writer.WriteBreak();
			}
			writer.RenderEndTag();
		}

		// Token: 0x0601D00A RID: 118794 RVA: 0x009ED020 File Offset: 0x009EB220
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SyncChanges()
		{
			this.EnsureChildControls();
			SilverlightWebPart silverlightWebPart = base.WebPartToEdit as SilverlightWebPart;
			if (silverlightWebPart != null)
			{
				this.m_hidUrl.Value = ((silverlightWebPart.Url == null) ? string.Empty : silverlightWebPart.Url);
				this.m_hidAppXml.Value = ((silverlightWebPart.ApplicationXml == null) ? string.Empty : silverlightWebPart.ApplicationXml);
				if (Utility.CheckForCustomToolpane(this.Page))
				{
					this.m_isWindowlessMode.Checked = silverlightWebPart.WindowlessMode;
					this.m_minRuntimeVersion.Text = silverlightWebPart.MinRuntimeVersion;
				}
			}
		}

		// Token: 0x0601D00B RID: 118795 RVA: 0x009ED0B4 File Offset: 0x009EB2B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ApplyChanges()
		{
			this.EnsureChildControls();
			SilverlightWebPart silverlightWebPart = base.WebPartToEdit as SilverlightWebPart;
			if (silverlightWebPart != null)
			{
				silverlightWebPart.Url = this.m_hidUrl.Value;
				if (!string.IsNullOrEmpty(this.m_hidAppXml.Value))
				{
					try
					{
						SPExternalApplication.ParseFromXml(this.m_hidAppXml.Value);
					}
					catch (SPExternalApplicationRegistrationException ex)
					{
						this.m_errorOccured = true;
						this.m_errorMessage = string.Format(CultureInfo.InvariantCulture, (string)HttpContext.GetGlobalResourceObject("wss", "newslwp_invalidappxmladditionaldetails", CultureInfo.CurrentUICulture), new object[] { ex.Message });
						return false;
					}
					catch (SPException)
					{
						this.m_errorOccured = true;
						this.m_errorMessage = (string)HttpContext.GetGlobalResourceObject("wss", "newslwp_invalidappxml");
						return false;
					}
				}
				silverlightWebPart.ApplicationXml = this.m_hidAppXml.Value;
				if (Utility.CheckForCustomToolpane(this.Page))
				{
					silverlightWebPart.WindowlessMode = this.m_isWindowlessMode.Checked;
					silverlightWebPart.MinRuntimeVersion = this.m_minRuntimeVersion.Text;
				}
				return true;
			}
			return false;
		}

		// Token: 0x04018209 RID: 98825
		private HiddenField m_hidUrl;

		// Token: 0x0401820A RID: 98826
		private HiddenField m_hidAppXml;

		// Token: 0x0401820B RID: 98827
		private Button m_linkConfig;

		// Token: 0x0401820C RID: 98828
		private CheckBox m_isWindowlessMode;

		// Token: 0x0401820D RID: 98829
		private Label m_lblMinRuntimeVersion;

		// Token: 0x0401820E RID: 98830
		private TextBox m_minRuntimeVersion;

		// Token: 0x0401820F RID: 98831
		private bool m_errorOccured;

		// Token: 0x04018210 RID: 98832
		private string m_errorMessage;

		// Token: 0x04018211 RID: 98833
		private SPExternalApplicationRegistrationInformation m_regInfo;
	}
}
